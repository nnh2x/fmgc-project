using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace FmcgDms.Infrastructure.Persistence;

public sealed class DmsDbContextFactory : IDesignTimeDbContextFactory<DmsDbContext>
{
    public DmsDbContext CreateDbContext(string[] args)
    {
        var basePath = Path.Combine(Directory.GetCurrentDirectory(), "..", "FmcgDms.Api");
        if (!Directory.Exists(basePath)) basePath = Directory.GetCurrentDirectory();

        var config = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: true)
            .AddJsonFile("appsettings.Development.json", optional: true)
            .AddEnvironmentVariables()
            .Build();

        var cs = config.GetConnectionString("Default")
            ?? "Host=127.0.0.1;Port=55433;Database=fmcg_dms;Username=fmcg_dms;Password=fmcg_dms_dev_password";

        var options = new DbContextOptionsBuilder<DmsDbContext>()
            .UseNpgsql(cs, npgsql => npgsql.MigrationsHistoryTable("__ef_migrations_history", "dms"))
            .Options;
        return new DmsDbContext(options);
    }
}
