using Elsa;
using Elsa.Extensions;
using LearnElsa.Workflows;
using LearnElsa.Workflows.Activities;
using LearnElsa.DalSqlite;
using ElsaLessons.Dal;
using Csla.Configuration;
using Microsoft.EntityFrameworkCore;
using Elsa.Persistence.EFCore.Extensions;
using Elsa.Persistence.EFCore.Modules.Management;
using Elsa.Persistence.EFCore.Modules.Runtime;
using Elsa.Persistence.EFCore.Sqlite;



var builder = WebApplication.CreateBuilder(args);

var elsaConnection = builder.Configuration.GetConnectionString("ElsaDb") ?? "Data Source=elsa.db;Cache=Shared";

// DB Connection
var dbConnection = "Data Source=LearnElsa.db";

// Add services to the container.
builder.Services.AddDbContext<LearnElsaDbContext>(options => options.UseSqlite(dbConnection));
builder.Services.AddScoped<IWorkLocationDal, WorkLocationDal>();
builder.Services.AddScoped<IBankDal, BankDal>();
builder.Services.AddScoped<IStatutoryAndComplianceDetailsDal, StatutoryAndComplianceDetailsDal>();

builder.Services.AddElsa(Elsa =>
{

    Elsa.UseWorkflowManagement(m => m.UseEntityFrameworkCore(ef => ef.UseSqlite(elsaConnection)));
    Elsa.UseWorkflowRuntime(r => r.UseEntityFrameworkCore(ef => ef.UseSqlite(elsaConnection)));
    Elsa.AddWorkflow<HelloWorkflow>();
    Elsa.AddWorkflow<SalaryAdvanceApprovalWorkflow>();
    Elsa.AddWorkflow<OrganisationSettingsWorkflow>();
    
    Elsa.AddActivity<UserTask>();
    Elsa.AddActivity<OrganisationSettingsUserTask>();
    Elsa.AddActivity<SaveWorkLocations>();
    Elsa.AddActivity<SaveBankingDetails>();
    Elsa.AddActivity<SaveStatutoryAndComplianceDetails>();
    
    Elsa.UseWorkflowsApi();
    Elsa.UseRealTimeWorkflows();
    
    // Identity for Hubs
    Elsa.UseIdentity(identity =>
    {
        identity.TokenOptions = options => options.SigningKey = "secret-signing-key-for-samples-only-256-bits-minimum";
        identity.UseAdminUserProvider();
    });
    Elsa.UseDefaultAuthentication(auth => auth.UseAdminApiKey());
});

builder.Services.AddCsla(o => o.AddAspNetCore());

builder.Services.AddControllers();

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var dbContext = scope.ServiceProvider.GetRequiredService<LearnElsaDbContext>();
    await dbContext.Database.EnsureCreatedAsync();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication(); // Added authentication
app.UseAuthorization();

app.MapControllers();

app.UseWorkflowsSignalRHubs();

app.Run();

// Make the implicit Program class public so test projects can access it
public partial class Program { }
