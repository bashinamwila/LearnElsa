using Elsa.Extensions;
using Elsa.Workflows;
using Elsa.Workflows.Models;
using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Threading.Tasks;


namespace LearnElsa.Workflows.Activities
{
    public class OrganisationSettingsUserTask : Activity<string>
    {
        public Input<string> TaskName { get; set; } = default!;
        public Input<string?> UiSchema { get; set; } = default!;
        public Input<List<ValidationError>?> ValidationErrors { get; set; } = default!;
        public Input<Dictionary<string, object>?> FormData { get; set; } = default!;

        protected override void Execute(ActivityExecutionContext context)
        {
            var taskName = context.Get(TaskName) ?? string.Empty;
            var schema = context.Get(UiSchema);
            var errors = context.Get(ValidationErrors);
            var formData = context.Get(FormData);
            var instanceId = context.WorkflowExecutionContext.Id;

            var payload = new OrganisationSettingsUserTaskPayload(taskName, schema, instanceId, errors, formData);

            // Create bookmark
            context.CreateBookmark(new CreateBookmarkArgs
            {
                Stimulus = payload,
                BookmarkName = $"{typeof(OrganisationSettingsUserTask).FullName}:{taskName}",
                Callback = OnResumeAsync
            });

            // IMPORTANT: suspend the workflow
            
        }

        private async ValueTask OnResumeAsync(ActivityExecutionContext context)
        {
            var input = context.WorkflowExecutionContext.Input.GetValueOrDefault("Result") as string;
            Console.WriteLine(JsonSerializer.Serialize(input));
                   
            context.Set(Result, input);
            await context.CompleteActivityAsync();
        }
    }
}
