using System;

namespace ElsaLessons.Dal
{
    public class OrganisationDto
    {
        public string OrganisationId { get; set; } = string.Empty;
        public string OrganisationName { get; set; } = string.Empty;
        public byte[] TimeStamp { get; set; } = Array.Empty<byte>();
    }
}
