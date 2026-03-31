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
    public class SaveBankingDetails : Activity<WorkflowOperationResult>
    {
        public Input<byte[]?> SerializedPrincipal { get; set; } = default!;
        public Input<string> FormDataJson { get; set; } = default!;
        public Output<List<ValidationError>?> ValidationErrors { get; set; } = default!;

        protected override async ValueTask ExecuteAsync(ActivityExecutionContext context)
        {
            var logger = context.GetRequiredService<ILogger<SaveBankingDetails>>();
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
                const string error = "SaveBankingDetails aborted: SerializedPrincipal is null or empty.";
                logger.LogError(error);
                var errors = new List<ValidationError> { new() { PropertyName = "Security", ErrorMessage = error } };
                Result.Set(context, new WorkflowOperationResult { IsSuccess = false, Errors = errors });
                ValidationErrors.Set(context, errors);
                return;
            }

            var json = FormDataJson.Get(context);
            string? bankId = null;
            string? accountNumber = null;

            // Extract IDs from JSON
            try
            {
                using var doc = JsonDocument.Parse(json);
                var root = doc.RootElement;
                var dataNode = root;
                if (root.TryGetProperty("data", out var dNode)) dataNode = dNode;

                if (JsonCslaMapper.TryGetJsonProperty(dataNode, "BankId", out var bNode))
                    bankId = bNode.GetString();

                if (JsonCslaMapper.TryGetJsonProperty(dataNode, "AccountNumber", out var aNode))
                    accountNumber = aNode.GetString();
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to parse IDs from JSON.");
            }

            if (string.IsNullOrEmpty(bankId) || string.IsNullOrEmpty(accountNumber))
            {
                const string error = "SaveBankingDetails aborted: BankId or AccountNumber not found in JSON.";
                logger.LogError(error);
                var errors = new List<ValidationError> { new() { PropertyName = "Identity", ErrorMessage = error } };
                Result.Set(context, new WorkflowOperationResult { IsSuccess = false, Errors = errors });
                ValidationErrors.Set(context, errors);
                return;
            }

            try
            {
                var bankAccountPortal = portal.GetPortal<BankAccount>();
                var bankAccount = await bankAccountPortal.CreateAsync();

                JsonCslaMapper.Map(json, bankAccount, logger);

                if (bankAccount.IsSavable)
                {
                    bankAccount = await bankAccount.SaveAsync();
                    logger.LogInformation("Successfully saved banking details for {BankId}, {AccountNumber}", bankId, accountNumber);
                }

                // Properly set the workflow variable
                context.SetVariable("bankingFormData", json);

                Result.Set(context, new WorkflowOperationResult { IsSuccess = true });
                ValidationErrors.Set(context, (List<ValidationError>?)null);

                await context.CompleteActivityAsync();
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error saving banking details for {BankId}, {AccountNumber}", bankId, accountNumber);
                var errors = new List<ValidationError> { new() { PropertyName = "General", ErrorMessage = ex.Message } };
                Result.Set(context, new WorkflowOperationResult { IsSuccess = false, Errors = errors });
                ValidationErrors.Set(context, errors);
            }
        }
    }
}
