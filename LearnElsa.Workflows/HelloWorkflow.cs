using Elsa.Workflows;
using Elsa.Workflows.Activities;
using Elsa.Workflows.Memory;
using Elsa.Workflows.Models;
using Elsa.Extensions;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnElsa.Workflows
{
    public class HelloWorkflow : WorkflowBase
    {
        
        protected override void Build(IWorkflowBuilder builder)
        {
            builder.DefinitionId = "HelloWorkflow";

            var firstName = builder.WithVariable<string>(); // ← declare variable this way

            builder.Root = new Sequence
            {
                Activities =
            {
                new SetVariable<string>  // ← read from input and assign to variable
                {
                    Variable = firstName,
                    Value = new Input<string>(context=>context.GetInput<string>("FirstName")!)
                },
                new WriteLine(context => $"Hello {firstName.Get(context)}, from Elsa!"),
                new WriteLine(context => $"Bye {firstName.Get(context)}")
            }
            };
        }
    }
}
