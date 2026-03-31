using Microsoft.EntityFrameworkCore;
using LearnElsa.BusinessLibrary;
using System.Threading.Tasks;

namespace LearnElsa.DalSqlite
{
    public class LearnElsaDbContext : DbContext
    {
        private readonly ITenantResolver<TenantInfo> _tenantResolver;

        public LearnElsaDbContext(DbContextOptions<LearnElsaDbContext> options, ITenantResolver<TenantInfo> tenantResolver)
            : base(options)
        {
            _tenantResolver = tenantResolver;
        }

        public DbSet<WorkLocationEntity> WorkLocations { get; set; } = null!;
        public DbSet<BankAccountEntity> BankAccounts { get; set; } = null!;
        public DbSet<StatutoryAndComplianceDetailsEntity> StatutoryDetails { get; set; } = null!;
        public DbSet<OrganisationEntity> Organisations { get; set; } = null!;
        public DbSet<UserEntity> Users { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BankAccountEntity>()
                .HasKey(b => new { b.TenantId, b.BankId, b.AccountNumber });

            // Global Query Filters for Multitenancy
            // Note: In a real app, you might want to handle the async resolution differently 
            // but for simple query filtering we assume it's available or null.
            
            // We can't await in OnModelCreating, so we use a sync approach or a service
            // However, EF Core filters usually work best with a property on the context.
            
            modelBuilder.Entity<WorkLocationEntity>().HasQueryFilter(x => x.TenantId == GetCurrentTenantId());
            modelBuilder.Entity<BankAccountEntity>().HasQueryFilter(x => x.TenantId == GetCurrentTenantId());
            modelBuilder.Entity<StatutoryAndComplianceDetailsEntity>().HasQueryFilter(x => x.TenantId == GetCurrentTenantId());

            modelBuilder.Entity<OrganisationEntity>().HasData(
                new OrganisationEntity { OrganisationId = "ORG-001", OrganisationName = "Acme Corp" },
                new OrganisationEntity { OrganisationId = "ORG-002", OrganisationName = "Globex Corp" }
            );

            modelBuilder.Entity<UserEntity>().HasData(
                new UserEntity { UserId = "user1", UserName = "admin1", Password = "password123", OrganisationId = "ORG-001" },
                new UserEntity { UserId = "user2", UserName = "admin2", Password = "password456", OrganisationId = "ORG-002" }
            );
        }

        private string GetCurrentTenantId()
        {
            // Note: Since ITenantResolver.GetTenantAsync is async, 
            // and query filters need a synchronous value, 
            // we'd typically use a Scoped service that holds the resolved tenant ID.
            // For this sample, we'll try to get it synchronously if possible or return empty.
            
            var tenantTask = _tenantResolver.GetTenantAsync();
            if (tenantTask.IsCompleted)
            {
                return tenantTask.Result?.Id ?? string.Empty;
            }
            
            // Fallback for migrations or initialization
            return string.Empty;
        }
    }
}
