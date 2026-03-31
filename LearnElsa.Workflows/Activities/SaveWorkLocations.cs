using Csla;
using Csla.Serialization;
using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using LearnElsa.BusinessLibrary;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Security.Principal;
using System.Text.Json;
using System.Threading.Tasks;
using System.Security.Cryptography;
using System.Text;

namespace LearnElsa.Workflows.Activities
{
    public class SaveWorkLocations : Activity<WorkflowOperationResult>
    {
        public Input<byte[]?> SerializedPrincipal { get; set; } = default!;
        public Input<string> FormDataJson { get; set; } = default!;
        public Input<string> OrganisationId { get; set; } = default!;
        public Output<List<ValidationError>?> ValidationErrors { get; set; } = default!;

        protected override async ValueTask ExecuteAsync(ActivityExecutionContext context)
        {
            var logger = context.GetRequiredService<ILogger<SaveWorkLocations>>();
            var portal = context.GetRequiredService<IDataPortalFactory>();
            var applicationContext = context.GetRequiredService<ApplicationContext>();

            // --- Rehydrate Principal ---
            var serializedPrincipal = SerializedPrincipal.Get(context);
            if (serializedPrincipal != null && serializedPrincipal.Length > 0)
            {
                var serializer = applicationContext.GetRequiredService<ISerializationFormatter>();
                var principal = (IPrincipal)serializer.Deserialize(serializedPrincipal)!;
                applicationContext.User = principal;
            }
            else
            {
                const string error = "SaveWorkLocations aborted: SerializedPrincipal is null or empty.";
                logger.LogError(error);
                var errors = new List<ValidationError> { new() { PropertyName = "Security", ErrorMessage = error } };
                Result.Set(context, new WorkflowOperationResult { IsSuccess = false, Errors = errors });
                ValidationErrors.Set(context, errors);
                return;
            }

            var json = FormDataJson.Get(context);
            var orgIdString = OrganisationId.Get(context);

            // Create a deterministic Guid from the OrganisationId string (e.g., "ORG-007")
            // because WorkLocation.OrganisationId is a Guid.
            Guid orgGuid;
            using (var md5 = MD5.Create())
            {
                var hash = md5.ComputeHash(Encoding.UTF8.GetBytes(orgIdString));
                orgGuid = new Guid(hash);
            }

            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                JsonElement dataNode = root;
                if (root.TryGetProperty("data", out var dNode)) dataNode = dNode;

                if (dataNode.TryGetProperty("workLocations", out var locationsArray) && locationsArray.ValueKind == JsonValueKind.Array)
                {
                    logger.LogInformation("Processing {Count} work locations for Organisation {OrganisationId} (Guid: {OrgGuid})", 
                        locationsArray.GetArrayLength(), orgIdString, orgGuid);

                    foreach (var locationElement in locationsArray.EnumerateArray())
                    {
                        // 1. Create a new child WorkLocation via WorkLocationCreator
                        var creator = await portal.GetPortal<WorkLocationCreator>().FetchAsync();
                        var workLocation = creator.Result;

                        // 2. Map properties from JSON element to the CSLA object
                        JsonCslaMapper.Map(locationElement.GetRawText(), workLocation, logger);
                        
                        // Ensure the OrganisationId is set correctly as a Guid
                        workLocation.OrganisationId = orgGuid;

                        // 3. Save the WorkLocation using WorkLocationUpdater (CommandBase)
                        await portal.GetPortal<WorkLocationUpdater>().ExecuteAsync(workLocation);
                        
                        logger.LogInformation("Successfully saved work location: {LocationName}", workLocation.Name);
                    }
                }

                // Properly set the workflow variable
                context.SetVariable("organisationFormData", json);

                Result.Set(context, new WorkflowOperationResult { IsSuccess = true });
                ValidationErrors.Set(context, (List<ValidationError>?)null);

                await context.CompleteActivityAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error saving work locations for {OrganisationId}", orgIdString);
                var errors = new List<ValidationError> { new() { PropertyName = "General", ErrorMessage = ex.Message } };
                Result.Set(context, new WorkflowOperationResult { IsSuccess = false, Errors = errors });
                ValidationErrors.Set(context, errors);
            }
        }
    }
}
