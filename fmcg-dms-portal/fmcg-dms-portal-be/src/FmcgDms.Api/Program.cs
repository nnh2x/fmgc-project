using FmcgDms.Api.Middleware;
using FmcgDms.Application;
using FmcgDms.Infrastructure.DependencyInjection;
using FmcgDms.Infrastructure.Persistence.Seed;
using Serilog;

Log.Logger = new LoggerConfiguration()
    .WriteTo.Console()
    .CreateBootstrapLogger();

try
{
    var builder = WebApplication.CreateBuilder(args);

    builder.Host.UseSerilog((ctx, services, cfg) => cfg
        .ReadFrom.Configuration(ctx.Configuration)
        .ReadFrom.Services(services)
        .Enrich.FromLogContext()
        .WriteTo.Console());

    builder.Services.AddApplication();
    builder.Services.AddInfrastructure(builder.Configuration);
    builder.Services.AddControllers();
    builder.Services.AddOpenApi();

    builder.Services.AddCors(options =>
    {
        options.AddPolicy("Frontend", policy =>
        {
            var origins = builder.Configuration.GetSection("Cors:Origins").Get<string[]>()
                          ?? ["http://localhost:4200", "http://localhost:4300"];
            policy.WithOrigins(origins).AllowAnyHeader().AllowAnyMethod().AllowCredentials();
        });
    });

    var connectionString = builder.Configuration.GetConnectionString("Default")!;
    builder.Services.AddHealthChecks().AddNpgSql(connectionString, name: "postgres");

    var app = builder.Build();

    app.Use(async (ctx, next) =>
    {
        if (!ctx.Request.Headers.TryGetValue("X-Correlation-Id", out var cid) || string.IsNullOrWhiteSpace(cid))
            cid = Guid.NewGuid().ToString("N");
        ctx.Response.Headers["X-Correlation-Id"] = cid!;
        using (Serilog.Context.LogContext.PushProperty("CorrelationId", cid.ToString()))
            await next();
    });
    app.UseSerilogRequestLogging();
    app.UseMiddleware<ExceptionHandlingMiddleware>();

    if (app.Environment.IsDevelopment())
        app.MapOpenApi();
    else
    {
        app.UseHsts();
        app.UseHttpsRedirection();
    }

    app.UseCors("Frontend");
    app.UseAuthentication();
    app.UseMiddleware<TenantContextMiddleware>();
    app.UseAuthorization();
    app.MapControllers();
    app.MapHealthChecks("/health");

    if (app.Configuration.GetValue("Database:ApplyMigrationsOnStartup", true))
        await DbSeeder.SeedAsync(app.Services);

    app.Run();
}
catch (Exception ex)
{
    Log.Fatal(ex, "FMCG DMS API terminated unexpectedly");
}
finally
{
    Log.CloseAndFlush();
}

public partial class Program;
