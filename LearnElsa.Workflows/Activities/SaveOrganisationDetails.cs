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

namespace LearnElsa.Workflows.Activities
{
    public class SaveOrganisationDetails : Activity<WorkflowOperationResult>
    {
        public Input<byte[]?> SerializedPrincipal { get; set; } = default!;
        public Input<string> FormDataJson { get; set; } = default!;
        public Input<string> OrganisationId { get; set; } = default!;
        public Output<List<ValidationError>?> ValidationErrors { get; set; } = default!;

        protected override async ValueTask ExecuteAsync(ActivityExecutionContext context)
        {
            var logger = context.GetRequiredService<ILogger<SaveOrganisationDetails>>();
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
                const string error = "SaveOrganisationDetails aborted: SerializedPrincipal is null or empty.";
                logger.LogError(error);
                var errors = new List<ValidationError> { new() { PropertyName = "Security", ErrorMessage = error } };
                Result.Set(context, new WorkflowOperationResult { IsSuccess = false, Errors = errors });
                ValidationErrors.Set(context, errors);
                return;
            }

            var json = FormDataJson.Get(context);
            var orgId = OrganisationId.Get(context);

            try
            {
                var orgPortal = portal.GetPortal<Organisation>();
                var org = await orgPortal.FetchAsync(orgId);

                JsonCslaMapper.Map(json, org);
                
                if (org.IsDirty)
                {
                    org = await org.SaveAsync();
                    logger.LogInformation("Successfully saved organisation details for {OrganisationId}", orgId);
                   
                }
                
                Result.Set(context, new WorkflowOperationResult { IsSuccess = true });
                ValidationErrors.Set(context, (List<ValidationError>?)null);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error saving organisation details for {OrganisationId}", orgId);
                var errors = new List<ValidationError> { new() { PropertyName = "General", ErrorMessage = ex.Message } };
                Result.Set(context, new WorkflowOperationResult { IsSuccess = false, Errors = errors });
                ValidationErrors.Set(context, errors);
            }
        }
    }
}
