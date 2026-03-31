using Elsa.Workflows;
using Elsa.Workflows.Activities;
using Elsa.Workflows.Models;
using Elsa.Workflows.Runtime.Activities;
using Elsa.Extensions;
using LearnElsa.Workflows.Activities;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnElsa.Workflows
{
    public class OrganisationSettingsWorkflow :
        WorkflowBase
    {
        protected override void Build(IWorkflowBuilder builder)
        {
            builder.DefinitionId = "OrganisationSettingsWorkflow";
            
            // Shared variables
            var serializedPrincipal = builder.WithVariable<byte[]>().WithName("serializedPrincipal");
            var organisationId = builder.WithVariable<string>().WithName("organisationId");
            
            // Form Data variables (captured from UserTasks)
            var organisationFormData = builder.WithVariable<string>().WithName("organisationFormData");
            var bankingFormData = builder.WithVariable<string>().WithName("bankingFormData");
            var statutoryFormData = builder.WithVariable<string>().WithName("statutoryFormData");

            builder.Root = new Sequence
            {
                Variables = { serializedPrincipal, organisationId, organisationFormData, bankingFormData, statutoryFormData },
                Activities =
                {
                    new SetVariable
                    {
                        Variable = organisationId,
                        Value = new(context => context.GetInput<string>("organisationId"))
                    },
                    new SetVariable
                    {
                        Variable = serializedPrincipal,
                        Value = new(context => context.GetInput<byte[]>("serializedPrincipal"))
                    },
                    new Elsa.Workflows.Activities.Parallel
                    {
                        Id = "SettingsParallel",
                        Activities =
                        {
                            new Sequence
                            {
                                Id = "WorkLocationsBranch",
                                Activities =
                                {
                                    new OrganisationSettingsUserTask
                                    {
                                        Id = "WorkLocationsUserTask",
                                        TaskName = new("WorkLocations"),
                                        Result = new(organisationFormData)
                                    },
                                    new SaveWorkLocations
                                    {
                                        Id = "SaveWorkLocationsActivity",
                                        SerializedPrincipal = new(serializedPrincipal),
                                        OrganisationId = new(organisationId),
                                        FormDataJson = new(organisationFormData)
                                    }
                                }
                            },
                            new Sequence
                            {
                                Id = "BankingDetailsBranch",
                                Activities =
                                {
                                    new OrganisationSettingsUserTask
                                    {
                                        Id = "BankingDetailsUserTask",
                                        TaskName = new("BankingDetails"),
                                        Result = new(bankingFormData)
                                    },
                                    new SaveBankingDetails
                                    {
                                        Id = "SaveBankingDetailsActivity",
                                        SerializedPrincipal = new(serializedPrincipal),
                                        FormDataJson = new(bankingFormData)
                                    }
                                }
                            },
                            new Sequence
                            {
                                Id = "StatutoryDetailsBranch",
                                Activities =
                                {
                                    new OrganisationSettingsUserTask
                                    {
                                        Id = "StatutoryDetailsUserTask",
                                        TaskName = new("StatutoryAndComplianceDetails"),
                                        Result = new(statutoryFormData)
                                    },
                                    new SaveStatutoryAndComplianceDetails
                                    {
                                        Id = "SaveStatutoryDetailsActivity",
                                        SerializedPrincipal = new(serializedPrincipal),
                                        OrganisationId = new(organisationId),
                                        FormDataJson = new(statutoryFormData)
                                    }
                                }
                            }
                        }
                    },
                    new WriteLine("Organisation settings completed!")
                }
            };
        }
    }
}
