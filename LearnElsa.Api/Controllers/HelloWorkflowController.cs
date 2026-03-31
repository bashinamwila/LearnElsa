using Elsa.Workflows.Management.Entities;
using Elsa.Workflows.Models;
using Elsa.Workflows.Runtime;
using Elsa.Workflows.Runtime.Messages;
using Microsoft.AspNetCore.Mvc;

namespace LearnElsa.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class HelloWorkflowController(IWorkflowRuntime runtime) :ControllerBase
    {
        private readonly IWorkflowRuntime _runtime=runtime;

        [HttpPost("start-workflow/{firstName}")]
        public async Task<IActionResult> StartWorkflow(string firstName)
        {
            var client =await _runtime.CreateClientAsync();
            await client.CreateAndRunInstanceAsync(new CreateAndRunWorkflowInstanceRequest
            {
                WorkflowDefinitionHandle = WorkflowDefinitionHandle.ByDefinitionId("HelloWorkflow"),
                Input = new Dictionary<string, object> { ["FirstName"] = firstName }
            });
            return Ok();
        }

    }
}
