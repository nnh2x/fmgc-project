namespace Authentication.Application.Options;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "authentication.platform";
    public string Audience { get; set; } = "authentication.api";
    /// <summary>Primary signing key (base64). Prefer key vault in production.</summary>
    public string SigningKey { get; set; } = null!;
    /// <summary>Optional previous signing keys for rotation validation.</summary>
    public string[]? PreviousSigningKeys { get; set; }
    public int AccessTokenMinutes { get; set; } = 15;
    public int RefreshTokenDays { get; set; } = 14;
    public int MfaChallengeMinutes { get; set; } = 5;
}
