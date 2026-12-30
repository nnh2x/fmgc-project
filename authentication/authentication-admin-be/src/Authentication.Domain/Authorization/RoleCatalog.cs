namespace Authentication.Domain.Authorization;

/// <summary>
/// Enterprise system role catalog + permission mappings.
/// Demo roles (Manager / Employee / Viewer / Tenant Owner) are retired.
/// </summary>
public static class RoleCatalog
{
    public const string SuperAdmin = "Super Admin";
    public const string TenantAdmin = "Tenant Admin";
    public const string UserAdmin = "User Admin";
    public const string TradeMarketing = "Trade Marketing";
    public const string DmsManager = "DMS Manager";
    public const string DmsSales = "DMS Sales";
    public const string OmsManager = "OMS Manager";
    public const string RetailManager = "Retail Manager";
    public const string WarehouseManager = "Warehouse Manager";
    public const string AiOperator = "AI Operator";
    public const string BiAnalyst = "BI Analyst";
    public const string IntegrationAdmin = "Integration Admin";
    public const string MobileField = "Mobile Field";
    public const string ReadOnly = "Read Only";

    /// <summary>Legacy demo role names to remove on seed upgrade.</summary>
    public static readonly string[] RetiredDemoRoles =
    [
        "Tenant Owner",
        "Manager",
        "Employee",
        "Viewer"
    ];

    public sealed record RoleDef(
        string Name,
        string Description,
        bool IsDefault,
        Func<IReadOnlyList<string>, IReadOnlyList<string>> ResolvePermissions);

    public static IReadOnlyList<RoleDef> SystemRoles { get; } =
    [
        new(SuperAdmin, "Platform super administrator — full Authentication break-glass access", false,
            all => all.ToList()),

        new(TenantAdmin, "Tenant administrator — manage users, roles, org and tenant settings", false,
            all => Filter(all,
                "AUTHENTICATION.", "TENANT.", "USER.", "ROLE.", "SESSION.", "AUDIT.",
                "USER.PROFILE.")),

        new(UserAdmin, "User administrator — invite/manage users, assign roles and scopes", false,
            all => Filter(all,
                "AUTHENTICATION.USER.", "AUTHENTICATION.ROLE.VIEW", "AUTHENTICATION.ROLE.ASSIGN_MEMBER", "AUTHENTICATION.SCOPE.",
                "AUTHENTICATION.GROUP.", "AUTHENTICATION.SESSION.", "AUTHENTICATION.AUDIT.VIEW",
                "USER.PROFILE.", "TENANT.MEMBER.", "ROLE.CATALOG.READ", "ROLE.MEMBER.ASSIGN",
                "SESSION.DEVICE.")),

        new(TradeMarketing, "Trade marketing campaigns, promotions and claims", false,
            all => Filter(all, "TRADE.", "USER.PROFILE.READ", "BI.DASHBOARD.VIEW", "BI.REPORT.VIEW")),

        new(DmsManager, "DMS manager — outlets, distributors, orders, routes", false,
            all => Filter(all, "DMS.", "USER.PROFILE.READ", "BI.DASHBOARD.VIEW", "MOBILE.APP.ACCESS")),

        new(DmsSales, "DMS field sales — orders, visits, check-in", false,
            all => Filter(all,
                "DMS.OUTLET.VIEW", "DMS.SALES_ORDER.", "DMS.VISIT.", "DMS.ROUTE.VIEW",
                "DMS.INVENTORY.VIEW", "DMS.REPORT.VIEW",
                "MOBILE.", "USER.PROFILE.")),

        new(OmsManager, "OMS manager — orders, fulfillment, returns", false,
            all => Filter(all, "OMS.", "USER.PROFILE.READ", "BI.DASHBOARD.VIEW")),

        new(RetailManager, "Retail store operations and POS", false,
            all => Filter(all, "RETAIL.", "USER.PROFILE.READ", "WAREHOUSE.INVENTORY.VIEW")),

        new(WarehouseManager, "Warehouse inventory, receipts and shipments", false,
            all => Filter(all, "WAREHOUSE.", "USER.PROFILE.READ", "DMS.INVENTORY.VIEW")),

        new(AiOperator, "AI platform — agents, models, tools and workflows", false,
            all => Filter(all, "AI.", "USER.PROFILE.READ")),

        new(BiAnalyst, "BI dashboards, reports and datasets (read/create)", false,
            all => Filter(all, "BI.", "USER.PROFILE.READ")),

        new(IntegrationAdmin, "Integration webhooks, connectors and jobs", false,
            all => Filter(all, "INTEGRATION.", "USER.PROFILE.READ", "AUTHENTICATION.AUDIT.VIEW")),

        new(MobileField, "Mobile workforce field access", true,
            all => Filter(all, "MOBILE.", "USER.PROFILE.", "DMS.VISIT.", "DMS.OUTLET.VIEW", "DMS.SALES_ORDER.VIEW", "DMS.SALES_ORDER.CREATE")),

        new(ReadOnly, "Cross-module read-only access", false,
            all => all.Where(c =>
                    c.EndsWith(".VIEW", StringComparison.OrdinalIgnoreCase) ||
                    c.EndsWith(".READ", StringComparison.OrdinalIgnoreCase) ||
                    c.Equals("MOBILE.APP.ACCESS", StringComparison.OrdinalIgnoreCase) ||
                    c.Equals("USER.PROFILE.READ", StringComparison.OrdinalIgnoreCase))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .OrderBy(c => c)
                .ToList())
    ];

    private static IReadOnlyList<string> Filter(IReadOnlyList<string> all, params string[] prefixesOrExact)
    {
        var set = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var code in all)
        {
            foreach (var p in prefixesOrExact)
            {
                if (p.EndsWith('.'))
                {
                    if (code.StartsWith(p, StringComparison.OrdinalIgnoreCase))
                        set.Add(code);
                }
                else if (code.Equals(p, StringComparison.OrdinalIgnoreCase))
                {
                    set.Add(code);
                }
                else if (code.StartsWith(p + ".", StringComparison.OrdinalIgnoreCase))
                {
                    set.Add(code);
                }
            }
        }
        return set.OrderBy(x => x).ToList();
    }
}
