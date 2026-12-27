using Microsoft.AspNetCore.Identity;

namespace Petroflow.Models
{
    public class ApplicationUser : IdentityUser
    {
        public string DisplayName { get; set; } = string.Empty;

        public string? VerificationCodeHash { get; set; }

        public DateTimeOffset? VerificationCodeExpiresAtUtc { get; set; }

        public DateTimeOffset? VerificationCodeSentAtUtc { get; set; }

        public int VerificationCodeAttempts { get; set; }
    }
}
