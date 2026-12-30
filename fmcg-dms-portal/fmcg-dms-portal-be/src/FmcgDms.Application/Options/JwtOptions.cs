namespace FmcgDms.Application.Options;

/// <summary>
/// Must match Authentication service JWT settings (issuer + signing key).
/// Audience may include authentication.api and fmcg.dms.api.
/// </summary>
public sealed class JwtOptions
{
    public const string SectionName = "Jwt";
    public string Issuer { get; set; } = "authentication.platform";
    public string Audience { get; set; } = "authentication.api";
    public string[] ValidAudiences { get; set; } = ["authentication.api", "fmcg.dms.api"];
    public string SigningKey { get; set; } = null!;
    public string[] PreviousSigningKeys { get; set; } = [];
}

public sealed class AuthenticationServiceOptions
{
    public const string SectionName = "AuthenticationService";
    /// <summary>Base URL of Authentication API, e.g. http://localhost:8080</summary>
    public string BaseUrl { get; set; } = "http://localhost:8080";
    public string MePermissionsPath { get; set; } = "/api/v1/auth/me";
}
