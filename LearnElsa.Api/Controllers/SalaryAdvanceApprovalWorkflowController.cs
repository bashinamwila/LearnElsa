using Elsa.Workflows.Models;
using Elsa.Workflows.Runtime;
using Elsa.Workflows.Runtime.Filters;
using Elsa.Workflows.Runtime.Messages;
using Elsa.Workflows.Runtime.Options;
using Microsoft.AspNetCore.Mvc;
using LearnElsa.Workflows.Activities;

namespace LearnElsa.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SalaryAdvanceApprovalWorkflowController(IWorkflowRuntime runtime, IWorkflowResumer workflowResumer) : ControllerBase
    {
        private readonly IWorkflowRuntime _runtime = runtime;
        private readonly IWorkflowResumer _workflowResumer = workflowResumer;
        [HttpPost("submit-application/{employeeId}/{applicant}/{amount}")]
        public async Task<IActionResult> SubmitApplicationAsync(string employeeId, string applicant, decimal amount)
        {
            var client = await _runtime.CreateClientAsync();
            await client.CreateAndRunInstanceAsync(new CreateAndRunWorkflowInstanceRequest
            {
                WorkflowDefinitionHandle = WorkflowDefinitionHandle.ByDefinitionId("SalaryAdvanceApprovalWorkflow"),
                CorrelationId = employeeId,
                Input = new Dictionary<string, object>
                {
                    ["ApplicantName"] = applicant,
                    ["Amount"] = amount
                }
            });

            return Ok(new { EmployeeId = employeeId });
        }

        [HttpPost("approve-application/{employeeId}/{decision}")]
        public async Task<IActionResult> ApproveApplicationAsync(string employeeId, bool decision)
        {
            // Find and resume the workflow instance that is blocked on the UserTask activity,
            // using the employeeId as the correlation ID.
            var filter = new BookmarkFilter
            {
                CorrelationId = employeeId,
                Name = "LearnElsa.Workflows.Activities.UserTask" 
            };

            var input = new Dictionary<string, object>
            {
                ["Decision"] = decision
            };

            var results = await _workflowResumer.ResumeAsync(filter, new ResumeBookmarkOptions
            {
                Input = input
            });

            if (!results.Any())
                return NotFound($"No active workflow found for Employee ID: {employeeId}. It might have already been resumed or finished.");

            return Ok();
        }

    }
}
