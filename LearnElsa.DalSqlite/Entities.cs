using System;
using System.ComponentModel.DataAnnotations;

namespace LearnElsa.DalSqlite
{
    public class WorkLocationEntity
    {
        public int Id { get; set; }
        public string TenantId { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public decimal Latitude { get; set; }
        public decimal Longitude { get; set; }
        public double RadiusMetres { get; set; }
        public string? BoundaryGeoJson { get; set; }
        public bool IsActive { get; set; }
        public double ExitBufferMetres { get; set; }
        public string TimeZoneId { get; set; } = string.Empty;
        public DateTimeOffset CreatedAt { get; set; }
        public DateTimeOffset ModifiedAt { get; set; }
        public byte[] LastChanged { get; set; } = Array.Empty<byte>();
    }

    public class BankAccountEntity
    {
        [Key]
        public string TenantId { get; set; } = string.Empty;
        [Key]
        public string BankId { get; set; } = string.Empty;
        [Key]
        public string AccountNumber { get; set; } = string.Empty;
        public int BranchId { get; set; }
        public string AccountName { get; set; } = string.Empty;
        public byte[] TimeStamp { get; set; } = Array.Empty<byte>();
    }

    public class StatutoryAndComplianceDetailsEntity
    {
        [Key]
        public string TenantId { get; set; } = string.Empty;
        public string TPIN { get; set; } = string.Empty;
        public string NAPSAAccountNumber { get; set; } = string.Empty;
        public string NHIMAAccountNumber { get; set; } = string.Empty;
        public byte[] TimeStamp { get; set; } = Array.Empty<byte>();
    }

    public class OrganisationEntity
    {
        [Key]
        public string OrganisationId { get; set; } = string.Empty;
        public string OrganisationName { get; set; } = string.Empty;
        public byte[] TimeStamp { get; set; } = Array.Empty<byte>();
    }

    public class UserEntity
    {
        [Key]
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty; // In a real app, use hashing
        public string OrganisationId { get; set; } = string.Empty;
    }
}
