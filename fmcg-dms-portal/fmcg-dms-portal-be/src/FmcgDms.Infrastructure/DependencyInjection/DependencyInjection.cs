using System.Text;
using FmcgDms.Application.Authorization;
using FmcgDms.Application.Interfaces;
using FmcgDms.Application.Options;
using FmcgDms.Infrastructure.Persistence;
using FmcgDms.Infrastructure.Repositories;
using FmcgDms.Infrastructure.Security;
using FmcgDms.Application.Modules.Oms;
using FmcgDms.Application.Modules.Tms;
using FmcgDms.Application.Modules.Wms;
using FmcgDms.Infrastructure.Modules.Dms;
using FmcgDms.Infrastructure.Modules.Oms;
using FmcgDms.Infrastructure.Modules.Platform;
using FmcgDms.Infrastructure.Modules.Tms;
using FmcgDms.Infrastructure.Modules.Wms;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace FmcgDms.Infrastructure.DependencyInjection;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<JwtOptions>(configuration.GetSection(JwtOptions.SectionName));
        services.Configure<AuthenticationServiceOptions>(configuration.GetSection(AuthenticationServiceOptions.SectionName));

        var connectionString = configuration.GetConnectionString("Default")
            ?? throw new InvalidOperationException("Connection string 'Default' is missing.");

        services.AddDbContext<DmsDbContext>(options =>
        {
            options.UseNpgsql(connectionString, npgsql =>
            {
                npgsql.MigrationsHistoryTable("__ef_migrations_history", "dms");
                npgsql.EnableRetryOnFailure(3);
            });
        });

        services.AddHttpContextAccessor();
        services.AddScoped<ICurrentUser, CurrentUser>();
        services.AddScoped<ITenantContext, TenantContext>();
        services.AddScoped<IDataScopeService, DataScopeService>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();
        services.AddScoped<IDistributorRepository, DistributorRepository>();
        services.AddScoped<IOutletRepository, OutletRepository>();
        services.AddScoped<ISalesOrderRepository, SalesOrderRepository>();
        services.AddScoped<ISalesRouteRepository, SalesRouteRepository>();
        services.AddScoped<IVisitRepository, VisitRepository>();
        services.AddScoped<IInventoryRepository, InventoryRepository>();
        services.AddScoped<IUserDataScopeRepository, UserDataScopeRepository>();
        services.AddScoped<IAuditRepository, AuditRepository>();
        services.AddScoped<IAuditService, AuditService>();
        services.AddScoped<FmcgDms.Application.Modules.Dms.Commercial.ICommercialService, CommercialService>();
        services.AddScoped<IOmsService, OmsService>();
        services.AddScoped<ITmsService, TmsService>();
        services.AddScoped<IWmsService, WmsService>();
        services.AddScoped<FmcgDms.Application.Modules.Platform.IPlatformService, FmcgDms.Infrastructure.Modules.Platform.PlatformService>();
        services.AddScoped<FmcgDms.Application.Modules.Platform.IWmsAdvancedService, FmcgDms.Infrastructure.Modules.Platform.WmsAdvancedService>();

        var jwt = configuration.GetSection(JwtOptions.SectionName).Get<JwtOptions>()
            ?? throw new InvalidOperationException("Jwt options missing.");
        if (string.IsNullOrWhiteSpace(jwt.SigningKey))
            throw new InvalidOperationException("Jwt:SigningKey is required (must match Authentication service).");

        var audiences = jwt.ValidAudiences is { Length: > 0 } ? jwt.ValidAudiences : [jwt.Audience];
        // Must match Authentication: SigningKey is base64-encoded key material.
        var keys = new List<SecurityKey> { new SymmetricSecurityKey(Convert.FromBase64String(jwt.SigningKey)) };
        foreach (var prev in jwt.PreviousSigningKeys ?? [])
            if (!string.IsNullOrWhiteSpace(prev))
                keys.Add(new SymmetricSecurityKey(Convert.FromBase64String(prev)));

        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options =>
            {
                options.MapInboundClaims = false;
                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidIssuer = jwt.Issuer,
                    ValidateAudience = true,
                    ValidAudiences = audiences,
                    ValidateIssuerSigningKey = true,
                    IssuerSigningKeys = keys,
                    ValidateLifetime = true,
                    ClockSkew = TimeSpan.FromMinutes(1),
                    NameClaimType = "sub",
                    RoleClaimType = System.Security.Claims.ClaimTypes.Role
                };
            });

        services.AddAuthorization();
        return services;
    }
}
