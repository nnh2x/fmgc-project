using FmcgDms.Application.Authorization;
using FmcgDms.Application.Features.Access;
using FmcgDms.Application.Features.Audit;
using FmcgDms.Application.Features.Distributors;
using FmcgDms.Application.Features.Inventory;
using FmcgDms.Application.Features.Outlets;
using FmcgDms.Application.Features.Routes;
using FmcgDms.Application.Features.SalesOrders;
using FmcgDms.Application.Features.Scopes;
using FmcgDms.Application.Features.Visits;
using FluentValidation;
using Microsoft.Extensions.DependencyInjection;

namespace FmcgDms.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddValidatorsFromAssembly(typeof(DependencyInjection).Assembly);
        services.AddScoped<IAuthorizationGuard, AuthorizationGuard>();
        services.AddScoped<IDistributorService, DistributorService>();
        services.AddScoped<IOutletService, OutletService>();
        services.AddScoped<ISalesOrderService, SalesOrderService>();
        services.AddScoped<ISalesRouteService, SalesRouteService>();
        services.AddScoped<IVisitService, VisitService>();
        services.AddScoped<IInventoryService, InventoryService>();
        services.AddScoped<IUserScopeService, UserScopeService>();
        services.AddScoped<IAuditQueryService, AuditQueryService>();
        services.AddScoped<IAccessContextService, AccessContextService>();
        return services;
    }
}
