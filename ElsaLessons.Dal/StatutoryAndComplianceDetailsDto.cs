using System;

namespace ElsaLessons.Dal
{
    public class StatutoryAndComplianceDetailsDto
    {
        public string TenantId { get; set; } = string.Empty;
        public string TPIN { get; set; } = string.Empty;
        public string NAPSAAccountNumber { get; set; } = string.Empty;
        public string NHIMAAccountNumber { get; set; } = string.Empty;
        public byte[] TimeStamp { get; set; } = Array.Empty<byte>();
    }
}
