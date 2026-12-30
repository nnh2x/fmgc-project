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

        // Ensure advanced platform tables exist (local/dev safety net when migration lag)
        await db.Database.ExecuteSqlRawAsync("""
DO $$ BEGIN
  CREATE SCHEMA IF NOT EXISTS platform;
  CREATE SCHEMA IF NOT EXISTS tws;
  CREATE SCHEMA IF NOT EXISTS oms;
EXCEPTION WHEN OTHERS THEN NULL;
END $$;
""");
        await db.Database.ExecuteSqlRawAsync("""
CREATE TABLE IF NOT EXISTS platform.feature_flags (
  "Id" uuid PRIMARY KEY, "TenantId" uuid NOT NULL, "FlagKey" varchar(64) NOT NULL,
  "Enabled" boolean NOT NULL, "Description" text NULL,
  "CreatedAtUtc" timestamptz NOT NULL, "CreatedBy" uuid NULL,
  "UpdatedAtUtc" timestamptz NULL, "UpdatedBy" uuid NULL
);
CREATE UNIQUE INDEX IF NOT EXISTS ix_feature_flags_tenant_key ON platform.feature_flags ("TenantId","FlagKey");
CREATE TABLE IF NOT EXISTS platform.notifications (
  "Id" uuid PRIMARY KEY, "TenantId" uuid NOT NULL, "UserId" uuid NOT NULL,
  "Type" varchar(32) NOT NULL, "Title" varchar(256) NOT NULL, "Body" varchar(1024) NULL,
  "Link" varchar(512) NULL, "IsRead" boolean NOT NULL,
  "CreatedAtUtc" timestamptz NOT NULL, "CreatedBy" uuid NULL,
  "UpdatedAtUtc" timestamptz NULL, "UpdatedBy" uuid NULL
);
CREATE TABLE IF NOT EXISTS platform.warehouse_links (
  "Id" uuid PRIMARY KEY, "TenantId" uuid NOT NULL, "OmsWarehouseId" uuid NOT NULL, "WmsWarehouseId" uuid NOT NULL,
  "CreatedAtUtc" timestamptz NOT NULL, "CreatedBy" uuid NULL,
  "UpdatedAtUtc" timestamptz NULL, "UpdatedBy" uuid NULL
);
CREATE TABLE IF NOT EXISTS tws.cycle_counts (
  "Id" uuid PRIMARY KEY, "TenantId" uuid NOT NULL, "WarehouseId" uuid NOT NULL,
  "DocumentNo" varchar(64) NOT NULL, "Sku" varchar(64) NOT NULL,
  "SystemQty" numeric(18,4) NOT NULL, "CountedQty" numeric(18,4) NULL, "Status" varchar(16) NOT NULL,
  "CreatedAtUtc" timestamptz NOT NULL, "CreatedBy" uuid NULL,
  "UpdatedAtUtc" timestamptz NULL, "UpdatedBy" uuid NULL
);
CREATE TABLE IF NOT EXISTS tws.stock_movements (
  "Id" uuid PRIMARY KEY, "TenantId" uuid NOT NULL, "WarehouseId" uuid NOT NULL,
  "Sku" varchar(64) NOT NULL, "MovementType" varchar(32) NOT NULL, "Quantity" numeric(18,4) NOT NULL,
  "Reference" varchar(128) NULL, "Reason" varchar(256) NULL,
  "CreatedAtUtc" timestamptz NOT NULL, "CreatedBy" uuid NULL,
  "UpdatedAtUtc" timestamptz NULL, "UpdatedBy" uuid NULL
);
""");
        logger.LogInformation("Ensured platform/advanced tables.");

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
