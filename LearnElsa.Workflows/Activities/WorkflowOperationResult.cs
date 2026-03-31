using System.Collections.Generic;

namespace LearnElsa.Workflows.Activities
{
    public class WorkflowOperationResult
    {
        public bool IsSuccess { get; set; }
        public List<ValidationError>? Errors { get; set; }
    }
}
