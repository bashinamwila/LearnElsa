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

            modelBuilder.Entity<WorkLocationEntity>().HasQueryFilter(x => x.TenantId == GetCurrentTenantId());
            modelBuilder.Entity<BankAccountEntity>().HasQueryFilter(x => x.TenantId == GetCurrentTenantId());
            modelBuilder.Entity<StatutoryAndComplianceDetailsEntity>().HasQueryFilter(x => x.TenantId == GetCurrentTenantId());

            modelBuilder.Entity<OrganisationEntity>().HasData(
                new OrganisationEntity { TenantId = "ORG-001", OrganisationName = "Acme Corp" },
                new OrganisationEntity { TenantId = "ORG-002", OrganisationName = "Globex Corp" }
            );

            modelBuilder.Entity<UserEntity>().HasData(
                new UserEntity { UserId = "user1", UserName = "admin1", Password = "password123", TenantId = "ORG-001" },
                new UserEntity { UserId = "user2", UserName = "admin2", Password = "password456", TenantId = "ORG-002" }
            );
        }

        private string GetCurrentTenantId()
        {
            var tenantTask = _tenantResolver.GetTenantAsync();
            if (tenantTask.IsCompleted)
            {
                return tenantTask.Result?.Id ?? string.Empty;
            }
            return string.Empty;
        }
    }
}
