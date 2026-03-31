using System;
using System.ComponentModel.DataAnnotations;

namespace LearnElsa.DalSqlite
{
    public class WorkLocationEntity
    {
        public int Id { get; set; }
        public Guid OrganisationId { get; set; }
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
        public string OrganisationId { get; set; } = string.Empty;
        public string TPIN { get; set; } = string.Empty;
        public string NAPSAAccountNumber { get; set; } = string.Empty;
        public string NHIMAAccountNumber { get; set; } = string.Empty;
        public byte[] TimeStamp { get; set; } = Array.Empty<byte>();
    }
}
