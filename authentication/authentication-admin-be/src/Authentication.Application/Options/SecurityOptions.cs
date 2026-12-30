namespace Authentication.Application.Options;

public sealed class SecurityOptions
{
    public const string SectionName = "Security";

    public int MaxFailedLoginAttempts { get; set; } = 5;
    public int LockoutDurationMinutes { get; set; } = 15;
    public int PasswordMinLength { get; set; } = 12;
    public bool PasswordRequireDigit { get; set; } = true;
    public bool PasswordRequireLowercase { get; set; } = true;
    public bool PasswordRequireUppercase { get; set; } = true;
    public bool PasswordRequireNonAlphanumeric { get; set; } = true;
    public int PasswordResetTokenHours { get; set; } = 1;
    public int EmailVerificationTokenHours { get; set; } = 24;
    public int InvitationTokenDays { get; set; } = 7;
    public int SessionDays { get; set; } = 14;
    public bool UseSecureCookies { get; set; } = true;
    public string RefreshTokenCookieName { get; set; } = "authentication_rt";
    public string? CookieDomain { get; set; }
    /// <summary>Data-protection key for encrypting MFA secrets (base64, 32 bytes).</summary>
    public string DataProtectionKey { get; set; } = null!;
}
