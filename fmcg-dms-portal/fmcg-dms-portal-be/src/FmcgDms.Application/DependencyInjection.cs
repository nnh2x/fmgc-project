
using FmcgDms.Application.Authorization;
using FmcgDms.Application.Modules.Dms.Distributors;
using FmcgDms.Application.Modules.Dms.Inventory;
using FmcgDms.Application.Modules.Dms.Outlets;
using FmcgDms.Application.Modules.Dms.Routes;
using FmcgDms.Application.Modules.Dms.SalesOrders;
using FmcgDms.Application.Modules.Dms.Visits;
using FmcgDms.Application.Modules.Platform.Access;
using FmcgDms.Application.Modules.Platform.Audit;
using FmcgDms.Application.Modules.Platform.Scopes;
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
