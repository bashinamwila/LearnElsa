using Elsa.Workflows;
using Elsa.Workflows.Activities;
using Elsa.Workflows.Models;
using Elsa.Extensions;
using System;
using System.Collections.Generic;
using System.Text;
using Elsa.Workflows.Runtime.Activities;
using LearnElsa.Workflows.Activities;

namespace LearnElsa.Workflows
{
    public class SalaryAdvanceApprovalWorkflow :
        WorkflowBase
    {
        protected override void Build(IWorkflowBuilder builder)
        {
            builder.DefinitionId = "SalaryAdvanceApprovalWorkflow";
            var decision = builder.WithVariable<bool>();
            var applicantName = builder.WithVariable<string>();
            var amount = builder.WithVariable<decimal>();

            builder.Root = new Sequence
            {
                Activities =
                {
                    new SetVariable<string>
                    {
                        Variable=applicantName,
                        Value=new Input<string>(context=>context.GetInput<string>("ApplicantName")!)
                    },
                    new SetVariable<decimal>
                    {
                        Variable=amount,
                        Value=new Input<decimal>(context=>context.GetInput<decimal>("Amount"))
                    },
                    new WriteLine(context => 
                    {
                        var correlationId = context.GetWorkflowExecutionContext().CorrelationId;
                        return $"Hey {applicantName.Get(context)}, your salary advance of {amount.Get(context)} (Employee ID: {correlationId}) has been submitted for approval!";
                    }),
                    new UserTask
                    {
                        Result=new Output<object?>(decision)!
                    },
                    
                    new If(context => decision.Get(context) == true)
                    {
                        Then=new WriteLine(context=>$"Congratulations!,your salary advance of {amount.Get(context)},has been approved!"),
                        Else=new WriteLine(context=>$"Sorry your salary advance of {amount.Get(context)} has been rejected")
                    }

                }
            };
        }
    }
}
