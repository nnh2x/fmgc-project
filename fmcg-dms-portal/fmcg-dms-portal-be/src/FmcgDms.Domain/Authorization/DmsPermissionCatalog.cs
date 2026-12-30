namespace FmcgDms.Domain.Authorization;

public static class DmsPermissionCatalog
{
    public const string AdminFull = "AUTHENTICATION.ADMIN.FULL";

    public const string DistributorView = "DMS.DISTRIBUTOR.VIEW";
    public const string DistributorCreate = "DMS.DISTRIBUTOR.CREATE";
    public const string DistributorUpdate = "DMS.DISTRIBUTOR.UPDATE";
    public const string DistributorManage = "DMS.DISTRIBUTOR.MANAGE";

    public const string OutletView = "DMS.OUTLET.VIEW";
    public const string OutletCreate = "DMS.OUTLET.CREATE";
    public const string OutletUpdate = "DMS.OUTLET.UPDATE";
    public const string OutletDelete = "DMS.OUTLET.DELETE";

    public const string SalesOrderView = "DMS.SALES_ORDER.VIEW";
    public const string SalesOrderCreate = "DMS.SALES_ORDER.CREATE";
    public const string SalesOrderUpdate = "DMS.SALES_ORDER.UPDATE";
    public const string SalesOrderApprove = "DMS.SALES_ORDER.APPROVE";
    public const string SalesOrderCancel = "DMS.SALES_ORDER.CANCEL";

    public const string RouteView = "DMS.ROUTE.VIEW";
    public const string RouteManage = "DMS.ROUTE.MANAGE";
    public const string VisitView = "DMS.VISIT.VIEW";
    public const string VisitCreate = "DMS.VISIT.CREATE";
    public const string VisitManage = "DMS.VISIT.MANAGE";

    public const string InventoryView = "DMS.INVENTORY.VIEW";
    public const string InventoryAdjust = "DMS.INVENTORY.ADJUST";
    public const string TargetView = "DMS.TARGET.VIEW";
    public const string TargetManage = "DMS.TARGET.MANAGE";
    public const string ReportView = "DMS.REPORT.VIEW";
    public const string ReportExport = "DMS.REPORT.EXPORT";
    public const string SellInView = "DMS.SELL_IN.VIEW";
    public const string SellOutView = "DMS.SELL_OUT.VIEW";
    public const string CreditView = "DMS.CREDIT.VIEW";
    public const string CreditManage = "DMS.CREDIT.MANAGE";
    public const string ReturnManage = "DMS.RETURN.MANAGE";

    public const string AuditView = "AUTHENTICATION.AUDIT.VIEW";

    public static IReadOnlyList<string> All { get; } =
    [
        DistributorView, DistributorCreate, DistributorUpdate, DistributorManage,
        OutletView, OutletCreate, OutletUpdate, OutletDelete,
        SalesOrderView, SalesOrderCreate, SalesOrderUpdate, SalesOrderApprove, SalesOrderCancel,
        RouteView, RouteManage, VisitView, VisitCreate, VisitManage,
        InventoryView, InventoryAdjust, TargetView, TargetManage, ReportView, ReportExport,
        SellInView, SellOutView, CreditView, CreditManage, ReturnManage
    ];
}
