using FluentAssertions;
using FluentValidation.TestHelper;
using Authentication.Application.DTOs;
using Authentication.Application.Validators;

namespace Authentication.UnitTests.Authorization;

public class TenantLoginRequestValidatorTests
{
    private readonly TenantLoginRequestValidator _sut = new();

    [Fact]
    public void Accepts_tenant_id_only()
    {
        var result = _sut.TestValidate(new TenantLoginRequest(
            "user@example.com",
            "Password123!@#",
            TenantId: Guid.NewGuid()));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Accepts_tenant_slug_only()
    {
        var result = _sut.TestValidate(new TenantLoginRequest(
            "user@example.com",
            "Password123!@#",
            TenantSlug: "acme-corp"));
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Rejects_missing_tenant()
    {
        var result = _sut.TestValidate(new TenantLoginRequest(
            "user@example.com",
            "Password123!@#"));
        result.ShouldHaveValidationErrorFor(x => x);
    }

    [Fact]
    public void Rejects_both_tenant_id_and_slug()
    {
        var result = _sut.TestValidate(new TenantLoginRequest(
            "user@example.com",
            "Password123!@#",
            TenantId: Guid.NewGuid(),
            TenantSlug: "acme-corp"));
        result.ShouldHaveValidationErrorFor(x => x);
    }
}
