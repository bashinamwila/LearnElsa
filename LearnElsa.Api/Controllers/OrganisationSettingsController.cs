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
using Microsoft.AspNetCore.Authorization;

using Elsa.Workflows.Runtime.Requests;
using Elsa.Workflows.Runtime.Stimuli;

namespace LearnElsa.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // Require authentication for all endpoints
    public class OrganisationSettingsController : ControllerBase
    {
        private readonly IWorkflowRuntime _runtime;
        private readonly IWorkflowResumer _workflowResumer;
        private readonly IBookmarkStore _bookmarkStore;
        private readonly IWorkflowInstanceStore _workflowInstanceStore;
        private readonly IDataPortalFactory _portalFactory;
        private readonly ITenantResolver<TenantInfo> _tenantResolver;
        private readonly IStimulusSender _stimulusSender;

        public OrganisationSettingsController(
            IWorkflowRuntime runtime,
            IWorkflowResumer workflowResumer,
            IBookmarkStore bookmarkStore,
            IWorkflowInstanceStore workflowInstanceStore,
            IDataPortalFactory portalFactory,
            ITenantResolver<TenantInfo> tenantResolver,
            IStimulusSender stimulusSender)
        {
            _runtime = runtime;
            _workflowResumer = workflowResumer;
            _bookmarkStore = bookmarkStore;
            _workflowInstanceStore = workflowInstanceStore;
            _portalFactory = portalFactory;
            _tenantResolver = tenantResolver;
            _stimulusSender = stimulusSender;
        }

        private async Task<string> GetTenantIdAsync()
        {
            var tenant = await _tenantResolver.GetTenantAsync();
            if (tenant == null) throw new System.UnauthorizedAccessException("Tenant could not be resolved.");
            return tenant.Id;
        }

        [HttpPost("complete-onboarding")]
        public async Task<IActionResult> CompleteOnboardingAsync()
        {
            var organisationId = await GetTenantIdAsync();
            
            await _stimulusSender.SendAsync("Elsa.Event", new EventStimulus("CompleteOnboarding"), new StimulusMetadata
            {
                CorrelationId = organisationId
            });

            return Ok();
        }

        [HttpPost("start")]
        public async Task<IActionResult> StartWorkflowAsync()
        {
            try
            {
                var organisationId = await GetTenantIdAsync();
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
                        ["serializedPrincipal"] = serializedPrincipal
                    }
                });

                return Ok(new { WorkflowInstanceId = response.WorkflowInstanceId });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { Error = ex.Message, StackTrace = ex.StackTrace });
            }
        }

        [HttpGet("status")]
        public async Task<IActionResult> GetStatusAsync()
        {
            var organisationId = await GetTenantIdAsync();
            var instanceFilter = new WorkflowInstanceFilter
            {
                CorrelationId = organisationId,
                DefinitionId = "OrganisationSettingsWorkflow"
            };

            var instances = await _workflowInstanceStore.FindManyAsync(instanceFilter);
            var instance = instances.OrderByDescending(x => x.CreatedAt).FirstOrDefault();

            if (instance == null)
                return NotFound($"No workflow found for current Organisation.");

            var bookmarkFilter = new BookmarkFilter { WorkflowInstanceId = instance.Id };
            var allBookmarks = await _bookmarkStore.FindManyAsync(bookmarkFilter);

            // Extract active task IDs from bookmarks
            var activeTaskNames = allBookmarks
                .Where(x => x.Name != null && x.Name.Contains(':'))
                .Select(x => x.Name!.Split(':').Last())
                .ToHashSet();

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
                    status = "Pending";
                }
                else
                {
                    status = "Completed";
                }

                return new
                {
                    TaskId = task.Id,
                    Task = task.Label,
                    Status = status
                };
            });

            return Ok(new
            {
                OrganisationId = organisationId,
                WorkflowInstanceId = instance.Id,
                WorkflowStatus = instance.SubStatus.ToString(),
                Tasks = taskStatuses,
                AllBookmarks = allBookmarks.Select(x => new { x.Name, x.Id }).ToList()
            });
        }

        [HttpPost("resume/{taskName}")]
        public async Task<IActionResult> ResumeTaskAsync(string taskName, [FromBody] JsonElement formData)
        {
            var organisationId = await GetTenantIdAsync();
            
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
                return NotFound($"Task '{taskName}' not found or already completed for current Organisation.");

            return Ok();
        }

        [HttpGet("work-locations")]
        public async Task<IActionResult> GetWorkLocations()
        {
            var locations = await _portalFactory.GetPortal<WorkLocations>().FetchAsync();
            return Ok(locations);
        }
    }
}
