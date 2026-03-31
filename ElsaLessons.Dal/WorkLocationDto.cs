using System;

namespace ElsaLessons.Dal
{
    public class WorkLocationDto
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
}
