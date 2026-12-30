using FluentValidation;
using Authentication.Application.Features.Authentication;
using Authentication.Application.Features.Roles;
using Authentication.Application.Features.Sessions;
using Authentication.Application.Features.Tenants;
using Authentication.Application.Features.Users;
using Microsoft.Extensions.DependencyInjection;

namespace Authentication.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IAuthService, AuthService>();
        services.AddScoped<ITenantService, TenantService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<ISessionService, SessionService>();
        services.AddScoped<IUserAdminService, UserAdminService>();
        return services;
    }
}
