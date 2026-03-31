using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace LearnElsa.Workflows.Activities
{
    public class UserTask :Activity<object>
    {
        public Input<Dictionary<string, object?>> Decision { get; set; } = new(default(Dictionary<string, object?>?)!);

        protected override void Execute(ActivityExecutionContext context)
        {
            Dictionary<string, object?>? decision = null;
            try
            {
                decision = Decision?.Get(context);
            }
            catch
            {
                //Do nothing
            }

            var instanceId = context.WorkflowExecutionContext.Id;
            var payload=new UserTaskPayload(decision!, instanceId);
            context.CreateBookmark(payload, OnResumeAsync);
        }

        private async ValueTask OnResumeAsync(ActivityExecutionContext context)
        {
            var input = context.WorkflowExecutionContext.Input.GetValueOrDefault("Decision");
            context.Set(Result, input);
            await context.CompleteActivityAsync();

        }
    }
}
