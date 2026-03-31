using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Threading.Channels;
using System.Linq;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.SignalR.Client;
using Xunit;
using System.Collections.Generic;
using System;
using System.Threading;
using Elsa.Workflows;

namespace LearnElsa.IntegrationTests;

public class OrganisationSettingsWorkflowTests : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly WebApplicationFactory<Program> _factory;
    private readonly HttpClient _client;

    public OrganisationSettingsWorkflowTests(WebApplicationFactory<Program> factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task FullOrganisationSettingsFlow_Integration()
    {
        // 1. Setup SignalR Connection
        var hubConnection = new HubConnectionBuilder()
            .WithUrl("http://localhost/elsa/hubs/workflow-instance", options => 
            {
                options.HttpMessageHandlerFactory = _ => _factory.Server.CreateHandler();
                // Elsa 3.6.0 default admin API key
                options.Headers.Add("Authorization", "ApiKey 00000000-0000-0000-0000-000000000000");
            })
            .Build();

        // Channel for notifications
        var notificationChannel = Channel.CreateUnbounded<string>();

        hubConnection.On<WorkflowInstanceUpdatedMessage>("WorkflowInstanceUpdatedAsync", (msg) =>
        {
            notificationChannel.Writer.TryWrite(msg.WorkflowInstanceId);
        });

        await hubConnection.StartAsync();

        // 2. Start Workflow
        var organisationId = "ORG-" + Guid.NewGuid().ToString();
        
        var startResponse = await _client.PostAsync($"/api/OrganisationSettings/start/{organisationId}", null);
        startResponse.EnsureSuccessStatusCode();
        var startResult = await startResponse.Content.ReadFromJsonAsync<JsonElement>();
        var workflowInstanceId = startResult.GetProperty("workflowInstanceId").GetString()!;

        // Observe this instance
        await hubConnection.SendAsync("ObserveInstanceAsync", workflowInstanceId);

        // 3. Wait for parallel tasks to be pending
        await WaitForTasksPendingAsync(organisationId, new[] { "WorkLocations", "BankingDetails", "StatutoryAndComplianceDetails" }, TimeSpan.FromSeconds(30));

        // 4. Resume "WorkLocations"
        var workLocationsData = new 
        {
            data = new 
            {
                workLocations = new[]
                {
                    new { Name = "Headquarters", Address = "123 Main St", RadiusMetres = 150.0 }
                }
            }
        };
        var resumeWorkResponse = await _client.PostAsJsonAsync($"/api/OrganisationSettings/resume/{organisationId}/WorkLocations", workLocationsData);
        resumeWorkResponse.EnsureSuccessStatusCode();

        // 5. Resume "BankingDetails"
        var bankingData = new 
        {
            data = new 
            {
                BankId = "B001",
                AccountNumber = "ACC123",
                AccountName = "Main Operating Account",
                BranchId = 101
            }
        };
        var resumeBankResponse = await _client.PostAsJsonAsync($"/api/OrganisationSettings/resume/{organisationId}/BankingDetails", bankingData);
        resumeBankResponse.EnsureSuccessStatusCode();

        // 6. Resume "StatutoryAndComplianceDetails"
        var statutoryData = new 
        {
            data = new 
            {
                TPIN = "123456789",
                NAPSAAccountNumber = "NAPSA-999",
                NHIMAAccountNumber = "NHIMA-888"
            }
        };
        var resumeStatResponse = await _client.PostAsJsonAsync($"/api/OrganisationSettings/resume/{organisationId}/StatutoryAndComplianceDetails", statutoryData);
        resumeStatResponse.EnsureSuccessStatusCode();

        // 7. Wait for Workflow Finished
        await WaitForStatusAsync(notificationChannel.Reader, workflowInstanceId, organisationId, "Finished", TimeSpan.FromSeconds(60));

        // Final verification
        var finalStatusResult = await _client.GetFromJsonAsync<JsonElement>($"/api/OrganisationSettings/status/{organisationId}");
        Assert.Equal("Finished", finalStatusResult.GetProperty("workflowStatus").GetString());
        
        var tasks = finalStatusResult.GetProperty("tasks").EnumerateArray();
        foreach (var task in tasks)
        {
            Assert.Equal("Completed", task.GetProperty("status").GetString());
        }

        await hubConnection.StopAsync();
    }

    private async Task WaitForTasksPendingAsync(string organisationId, string[] expectedTasks, TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource(timeout);
        while (!cts.Token.IsCancellationRequested)
        {
            var response = await _client.GetFromJsonAsync<JsonElement>($"/api/OrganisationSettings/status/{organisationId}");
            var tasks = response.GetProperty("tasks").EnumerateArray().ToList();
            
            bool allPending = expectedTasks.All(et => tasks.Any(t => t.GetProperty("taskId").GetString() == et && t.GetProperty("status").GetString() == "Pending"));
            
            if (allPending) return;
            
            await Task.Delay(1000, cts.Token);
        }
        throw new TimeoutException($"Timed out waiting for tasks {string.Join(", ", expectedTasks)} to reach 'Pending' status.");
    }

    private async Task WaitForStatusAsync(ChannelReader<string> reader, string workflowInstanceId, string organisationId, string expectedStatus, TimeSpan timeout)
    {
        using var cts = new CancellationTokenSource(timeout);
        
        if (await CheckStatusAsync(workflowInstanceId, organisationId, expectedStatus)) return;

        // Hybrid Wait: Polling fallback + SignalR events
        var pollTask = Task.Run(async () => {
            while (!cts.Token.IsCancellationRequested)
            {
                await Task.Delay(2000, cts.Token);
                if (await CheckStatusAsync(workflowInstanceId, organisationId, expectedStatus))
                    return true;
            }
            return false;
        }, cts.Token);

        var signalRTask = Task.Run(async () => {
            try
            {
                while (await reader.WaitToReadAsync(cts.Token))
                {
                    while (reader.TryRead(out var id))
                    {
                        if (id == workflowInstanceId)
                        {
                            await Task.Delay(200, cts.Token);
                            if (await CheckStatusAsync(workflowInstanceId, organisationId, expectedStatus))
                                return true;
                        }
                    }
                }
            }
            catch (OperationCanceledException) { }
            return false;
        }, cts.Token);

        var resultTask = await Task.WhenAny(pollTask, signalRTask);
        if (await resultTask) return;

        throw new TimeoutException($"Timed out waiting for workflow to reach status '{expectedStatus}' via SignalR/Polling.");
    }

    private async Task<bool> CheckStatusAsync(string workflowInstanceId, string organisationId, string expectedStatus)
    {
        try
        {
            var response = await _client.GetAsync($"/elsa/api/workflow-instances/{workflowInstanceId}");
            if (!response.IsSuccessStatusCode) return false;
            
            var content = await response.Content.ReadAsStringAsync();
            using var doc = JsonDocument.Parse(content);
            var actualStatus = doc.RootElement.GetProperty("status").GetString();
            
            if (actualStatus != expectedStatus)
            {
                var bookmarksResponse = await _client.GetAsync($"/api/OrganisationSettings/status/{organisationId}");
                if (bookmarksResponse.IsSuccessStatusCode)
                {
                    var bContent = await bookmarksResponse.Content.ReadAsStringAsync();
                    Console.WriteLine($"Workflow {workflowInstanceId} status is {actualStatus}. Expected {expectedStatus}. Active Bookmarks Content: {bContent}");
                }
            }
            
            return actualStatus == expectedStatus;
        }
        catch { return false; }
    }


    public record WorkflowInstanceUpdatedMessage(string WorkflowInstanceId);
}
