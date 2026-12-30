using FmcgDms.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace FmcgDms.Infrastructure.Persistence.Seed;

public static class DbSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<DmsDbContext>();
        var logger = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        await db.Database.MigrateAsync();
        logger.LogInformation("DMS database migrated.");

        // Optional demo seed only when empty — uses a fixed demo tenant id for local dev.
        if (await db.Distributors.AnyAsync()) return;

        var demoTenant = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var distributor = Distributor.Create(demoTenant, "DIST-001", "Demo Distributor", regionCode: "HN");
        await db.Distributors.AddAsync(distributor);
        var outlet = Outlet.Create(demoTenant, distributor.Id, "OUT-001", "Demo Outlet", regionCode: "HN", areaCode: "CauGiay");
        await db.Outlets.AddAsync(outlet);
        await db.SaveChangesAsync();
        logger.LogInformation("Seeded demo distributor/outlet for tenant {TenantId}", demoTenant);
    }
}
