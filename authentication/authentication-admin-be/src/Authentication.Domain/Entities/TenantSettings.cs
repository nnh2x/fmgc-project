using Authentication.Domain.Common;

namespace Authentication.Domain.Entities;

public class TenantSettings : Entity
{
    public Guid TenantId { get; private set; }
    public bool RequireMfa { get; private set; }
    public int SessionTimeoutMinutes { get; private set; } = 480;
    public int PasswordMinLength { get; private set; } = 12;
    public bool PasswordRequireDigit { get; private set; } = true;
    public bool PasswordRequireLowercase { get; private set; } = true;
    public bool PasswordRequireUppercase { get; private set; } = true;
    public bool PasswordRequireNonAlphanumeric { get; private set; } = true;
    public int? PasswordExpirationDays { get; private set; }
    public int MaxFailedLoginAttempts { get; private set; } = 5;
    public int LockoutDurationMinutes { get; private set; } = 15;
    public string? AllowedEmailDomains { get; private set; }
    public string? BrandingJson { get; private set; }

    public Tenant Tenant { get; private set; } = null!;

    private TenantSettings() { }

    public static TenantSettings CreateDefault(Guid tenantId)
    {
        var settings = new TenantSettings { TenantId = tenantId };
        settings.SetCreated();
        return settings;
    }

    public void Update(
        bool requireMfa,
        int sessionTimeoutMinutes,
        int passwordMinLength,
        bool passwordRequireDigit,
        bool passwordRequireLowercase,
        bool passwordRequireUppercase,
        bool passwordRequireNonAlphanumeric,
        int? passwordExpirationDays,
        int maxFailedLoginAttempts,
        int lockoutDurationMinutes,
        string? allowedEmailDomains,
        string? brandingJson,
        Guid? actorId = null)
    {
        RequireMfa = requireMfa;
        SessionTimeoutMinutes = Math.Clamp(sessionTimeoutMinutes, 5, 10080);
        PasswordMinLength = Math.Clamp(passwordMinLength, 8, 128);
        PasswordRequireDigit = passwordRequireDigit;
        PasswordRequireLowercase = passwordRequireLowercase;
        PasswordRequireUppercase = passwordRequireUppercase;
        PasswordRequireNonAlphanumeric = passwordRequireNonAlphanumeric;
        PasswordExpirationDays = passwordExpirationDays;
        MaxFailedLoginAttempts = Math.Clamp(maxFailedLoginAttempts, 3, 20);
        LockoutDurationMinutes = Math.Clamp(lockoutDurationMinutes, 1, 1440);
        AllowedEmailDomains = allowedEmailDomains;
        BrandingJson = brandingJson;
        SetUpdated(actorId);
    }
}
