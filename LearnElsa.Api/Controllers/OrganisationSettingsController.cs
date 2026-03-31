using Elsa.Workflows;
using Elsa.Workflows.Models;
using Elsa.Workflows.Runtime;
using Elsa.Workflows.Runtime.Filters;
using Elsa.Workflows.Runtime.Messages;
using Elsa.Workflows.Runtime.Options;
using Elsa.Workflows.Runtime.Entities;
using Elsa.Workflows.Management;
using Elsa.Workflows.Management.Filters;
using Elsa.Workflows.Management.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.DependencyInjection;
using LearnElsa.Workflows.Activities;
using LearnElsa.Workflows;
using Csla;
using Csla.Serialization;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using LearnElsa.BusinessLibrary;

namespace LearnElsa.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrganisationSettingsController : ControllerBase
    {
        private readonly IWorkflowRuntime _runtime;
        private readonly IWorkflowResumer _workflowResumer;
        private readonly IBookmarkStore _bookmarkStore;
        private readonly IWorkflowInstanceStore _workflowInstanceStore;
        private readonly IDataPortalFactory _portalFactory;

        public OrganisationSettingsController(
            IWorkflowRuntime runtime,
            IWorkflowResumer workflowResumer,
            IBookmarkStore bookmarkStore,
            IWorkflowInstanceStore workflowInstanceStore,
            IDataPortalFactory portalFactory)
        {
            _runtime = runtime;
            _workflowResumer = workflowResumer;
            _bookmarkStore = bookmarkStore;
            _workflowInstanceStore = workflowInstanceStore;
            _portalFactory = portalFactory;
        }

        [HttpPost("start/{organisationId}")]
        public async Task<IActionResult> StartWorkflowAsync(string organisationId)
        {
            var serializer = HttpContext.RequestServices.GetRequiredService<ISerializationFormatter>();
            var applicationContext = HttpContext.RequestServices.GetRequiredService<ApplicationContext>();
            var principal = applicationContext.User;
            var serializedPrincipal = serializer.Serialize(principal);

            var client = await _runtime.CreateClientAsync();
            var response = await client.CreateAndRunInstanceAsync(new CreateAndRunWorkflowInstanceRequest
            {
                WorkflowDefinitionHandle = WorkflowDefinitionHandle.ByDefinitionId("OrganisationSettingsWorkflow"),
                CorrelationId = organisationId,
                Input = new Dictionary<string, object>
                {
                    ["organisationId"] = organisationId,
                    ["serializedPrincipal"] = serializedPrincipal
                }
            });

            return Ok(new { WorkflowInstanceId = response.WorkflowInstanceId });
        }

        [HttpGet("status/{organisationId}")]
        public async Task<IActionResult> GetStatusAsync(string organisationId)
        {
            var instanceFilter = new WorkflowInstanceFilter
            {
                CorrelationId = organisationId,
                DefinitionId = "OrganisationSettingsWorkflow"
            };

            var instances = await _workflowInstanceStore.FindManyAsync(instanceFilter);
            var instance = instances.OrderByDescending(x => x.CreatedAt).FirstOrDefault();

            if (instance == null)
                return NotFound($"No workflow found for Organisation ID: {organisationId}");

            var bookmarkFilter = new BookmarkFilter { WorkflowInstanceId = instance.Id };
            var allBookmarks = await _bookmarkStore.FindManyAsync(bookmarkFilter);

            // Extract active task IDs from bookmarks
            var activeTaskNames = allBookmarks
                .Where(x => x.Name != null && x.Name.Contains(':'))
                .Select(x => x.Name!.Split(':').Last())
                .ToHashSet(); // faster lookup

            var taskDefinitions = new[]
            {
        new { Id = "WorkLocations", Label = "Work Locations" },
        new { Id = "BankingDetails", Label = "Banking Details" },
        new { Id = "StatutoryAndComplianceDetails", Label = "Statutory & Compliance Details" }
    };

            var taskStatuses = taskDefinitions.Select(task =>
            {
                string status;

                if (activeTaskNames.Contains(task.Id))
                {
                    // Bookmark exists → waiting for user → Pending
                    status = "Pending";
                }
                else
                {
                    // Bookmark removed → task already executed → Completed
                    status = "Completed";
                }

                return new
                {
                    TaskId = task.Id,
                    Task = task.Label,
                    Status = status
                };
            });

            // Optional: derive a more meaningful workflow status
            var derivedWorkflowStatus = instance.Status.ToString();

            if (instance.Status == WorkflowStatus.Running && activeTaskNames.Any())
            {
                derivedWorkflowStatus = "Suspended"; // your business-friendly label
            }

            return Ok(new
            {
                OrganisationId = organisationId,
                WorkflowInstanceId = instance.Id,
                WorkflowStatus = derivedWorkflowStatus,
                Tasks = taskStatuses,
                AllBookmarks = allBookmarks.Select(x => new { x.Name, x.Id }).ToList()
            });
        }

        [HttpPost("resume/{organisationId}/{taskName}")]
        public async Task<IActionResult> ResumeTaskAsync(string organisationId, string taskName, [FromBody] JsonElement formData)
        {
            // Reconstruct the explicit bookmark name
            var bookmarkName = $"{typeof(OrganisationSettingsUserTask).FullName}:{taskName}";
            
            var bookmarkFilter = new BookmarkFilter
            {
                CorrelationId = organisationId,
                Name = bookmarkName
            };

            var input = new Dictionary<string, object>
            {
                ["Result"] = formData.GetRawText()
            };

            var resumeOptions = new ResumeBookmarkOptions { Input = input };
            var results = await _workflowResumer.ResumeAsync(bookmarkFilter, resumeOptions);

            if (!results.Any())
                return NotFound($"Task '{taskName}' not found or already completed for Organisation ID: {organisationId}");

            return Ok();
        }

        [HttpGet("work-locations")]
        public async Task<IActionResult> GetWorkLocations()
        {
            var locations=await _portalFactory.GetPortal<WorkLocations>().FetchAsync();
            var banks = await _portalFactory.GetPortal<BankAccount>().FetchAsync("ZANACO", "1234567890");
            var complianceDetails = await _portalFactory.GetPortal<StatutoryAndComplianceDetails>().FetchAsync("ORG-001");
            return Ok(locations);
        }
    }
}
