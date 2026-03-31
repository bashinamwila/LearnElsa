using Microsoft.EntityFrameworkCore;

namespace LearnElsa.DalSqlite
{
    public class LearnElsaDbContext : DbContext
    {
        public LearnElsaDbContext(DbContextOptions<LearnElsaDbContext> options)
            : base(options)
        {
        }

        public DbSet<WorkLocationEntity> WorkLocations { get; set; } = null!;
        public DbSet<BankAccountEntity> BankAccounts { get; set; } = null!;
        public DbSet<StatutoryAndComplianceDetailsEntity> StatutoryDetails { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BankAccountEntity>()
                .HasKey(b => new { b.BankId, b.AccountNumber });
        }
    }
}
