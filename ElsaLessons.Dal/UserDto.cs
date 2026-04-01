using System;

namespace ElsaLessons.Dal
{
    public class UserDto
    {
        public string UserId { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string TenantId { get; set; } = string.Empty;
        public string OrganisationName { get; set; } = string.Empty; // Flattened for convenience
    }
}
