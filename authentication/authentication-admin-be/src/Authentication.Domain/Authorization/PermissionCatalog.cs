namespace Authentication.Domain.Authorization;

/// <summary>
/// Central permission master. Convention: MODULE.RESOURCE.ACTION (uppercase).
/// </summary>
public static class PermissionCatalog
{
    public sealed record Def(string Code, string Name, string? Description = null);

    public static IReadOnlyList<Def> All { get; } = Build();

    public static IReadOnlyList<string> AllCodes => All.Select(x => x.Code).ToList();

    private static IReadOnlyList<Def> Build()
    {
        var list = new List<Def>();

        void Add(string code, string? name = null, string? description = null)
            => list.Add(new Def(code, name ?? code.Replace('.', ' '), description));

        // ── Authentication / Platform ──────────────────────────────────────────
        Add("AUTHENTICATION.ADMIN.FULL", "Authentication full admin", "Break-glass platform administration");
        Add("AUTHENTICATION.USER.VIEW"); Add("AUTHENTICATION.USER.CREATE"); Add("AUTHENTICATION.USER.UPDATE"); Add("AUTHENTICATION.USER.DELETE");
        Add("AUTHENTICATION.USER.ASSIGN_ROLE"); Add("AUTHENTICATION.USER.ASSIGN_SCOPE"); Add("AUTHENTICATION.USER.INVITE");
        Add("AUTHENTICATION.USER.SUSPEND"); Add("AUTHENTICATION.USER.UNLOCK"); Add("AUTHENTICATION.USER.RESET_PASSWORD");
        Add("AUTHENTICATION.USER.EXPORT"); Add("AUTHENTICATION.USER.IMPORT");
        Add("AUTHENTICATION.ROLE.VIEW"); Add("AUTHENTICATION.ROLE.CREATE"); Add("AUTHENTICATION.ROLE.UPDATE"); Add("AUTHENTICATION.ROLE.DELETE");
        Add("AUTHENTICATION.ROLE.CLONE"); Add("AUTHENTICATION.ROLE.ASSIGN_PERMISSION"); Add("AUTHENTICATION.ROLE.ASSIGN_MEMBER");
        Add("AUTHENTICATION.PERMISSION.VIEW"); Add("AUTHENTICATION.PERMISSION.MANAGE");
        Add("AUTHENTICATION.GROUP.VIEW"); Add("AUTHENTICATION.GROUP.CREATE"); Add("AUTHENTICATION.GROUP.UPDATE"); Add("AUTHENTICATION.GROUP.DELETE");
        Add("AUTHENTICATION.GROUP.ASSIGN_MEMBER");
        Add("AUTHENTICATION.SCOPE.VIEW"); Add("AUTHENTICATION.SCOPE.ASSIGN"); Add("AUTHENTICATION.SCOPE.REVOKE");
        Add("AUTHENTICATION.ORG.VIEW"); Add("AUTHENTICATION.ORG.CREATE"); Add("AUTHENTICATION.ORG.UPDATE"); Add("AUTHENTICATION.ORG.DELETE");
        Add("AUTHENTICATION.SESSION.VIEW"); Add("AUTHENTICATION.SESSION.REVOKE");
        Add("AUTHENTICATION.AUDIT.VIEW"); Add("AUTHENTICATION.SECURITY.VIEW"); Add("AUTHENTICATION.SECURITY.MANAGE");
        Add("AUTHENTICATION.SERVICE.VIEW"); Add("AUTHENTICATION.SERVICE.MANAGE");
        Add("AUTHENTICATION.DELEGATION.VIEW"); Add("AUTHENTICATION.DELEGATION.MANAGE");

        // IAM aliases (doc convention module.resource.action → MODULE.RESOURCE.ACTION)
        Add("IAM.USER.VIEW"); Add("IAM.USER.CREATE"); Add("IAM.USER.UPDATE"); Add("IAM.USER.DELETE");
        Add("IAM.USER.INVITE"); Add("IAM.USER.ACTIVATE"); Add("IAM.USER.DEACTIVATE"); Add("IAM.USER.SUSPEND");
        Add("IAM.USER.UNLOCK"); Add("IAM.USER.RESET_PASSWORD"); Add("IAM.USER.FORCE_PASSWORD_CHANGE");
        Add("IAM.USER.ASSIGN_ROLE"); Add("IAM.USER.REVOKE_ROLE"); Add("IAM.USER.ASSIGN_SCOPE"); Add("IAM.USER.REVOKE_SCOPE");
        Add("IAM.USER.ASSIGN_GROUP"); Add("IAM.USER.REVOKE_GROUP");
        Add("IAM.USER.VIEW_ACTIVITY"); Add("IAM.USER.VIEW_SESSIONS"); Add("IAM.USER.REVOKE_SESSIONS");
        Add("IAM.USER.IMPORT"); Add("IAM.USER.EXPORT");

        // Legacy aliases kept for backward-compatible API attributes
        Add("USER.PROFILE.READ"); Add("USER.PROFILE.UPDATE");
        Add("TENANT.SETTINGS.READ"); Add("TENANT.SETTINGS.UPDATE");
        Add("TENANT.MEMBER.READ"); Add("TENANT.MEMBER.INVITE"); Add("TENANT.MEMBER.UPDATE");
        Add("TENANT.MEMBER.DELETE"); Add("TENANT.MEMBER.SUSPEND");
        Add("ROLE.CATALOG.READ"); Add("ROLE.CATALOG.CREATE"); Add("ROLE.CATALOG.UPDATE"); Add("ROLE.CATALOG.DELETE");
        Add("ROLE.PERMISSION.ASSIGN"); Add("ROLE.MEMBER.ASSIGN");
        Add("SESSION.DEVICE.READ"); Add("SESSION.DEVICE.REVOKE");
        Add("AUDIT.LOG.READ");

        // ── AI Intelligence Platform ────────────────────────────────
        Add("AI.AGENT.VIEW"); Add("AI.AGENT.CREATE"); Add("AI.AGENT.UPDATE"); Add("AI.AGENT.DELETE");
        Add("AI.AGENT.EXECUTE"); Add("AI.AGENT.DEPLOY");
        Add("AI.MODEL.VIEW"); Add("AI.MODEL.TRAIN"); Add("AI.MODEL.DEPLOY"); Add("AI.MODEL.DELETE");
        Add("AI.PROMPT.VIEW"); Add("AI.PROMPT.MANAGE");
        Add("AI.DATASET.VIEW"); Add("AI.DATASET.MANAGE");
        Add("AI.TOOL.VIEW"); Add("AI.TOOL.EXECUTE"); Add("AI.TOOL.MANAGE");
        Add("AI.WORKFLOW.VIEW"); Add("AI.WORKFLOW.EXECUTE"); Add("AI.WORKFLOW.MANAGE");

        // ── Trade Marketing ─────────────────────────────────────────
        Add("TRADE.CAMPAIGN.VIEW"); Add("TRADE.CAMPAIGN.CREATE"); Add("TRADE.CAMPAIGN.UPDATE");
        Add("TRADE.CAMPAIGN.DELETE"); Add("TRADE.CAMPAIGN.APPROVE"); Add("TRADE.CAMPAIGN.EXECUTE");
        Add("TRADE.PROMOTION.VIEW"); Add("TRADE.PROMOTION.MANAGE"); Add("TRADE.PROMOTION.APPROVE");
        Add("TRADE.BUDGET.VIEW"); Add("TRADE.BUDGET.MANAGE"); Add("TRADE.BUDGET.APPROVE");
        Add("TRADE.CLAIM.VIEW"); Add("TRADE.CLAIM.CREATE"); Add("TRADE.CLAIM.APPROVE");
        Add("TRADE.SCHEME.VIEW"); Add("TRADE.SCHEME.MANAGE");
        Add("TRADE.REPORT.VIEW"); Add("TRADE.REPORT.EXPORT");

        // ── DMS ─────────────────────────────────────────────────────
        Add("DMS.OUTLET.VIEW"); Add("DMS.OUTLET.CREATE"); Add("DMS.OUTLET.UPDATE"); Add("DMS.OUTLET.DELETE");
        Add("DMS.DISTRIBUTOR.VIEW"); Add("DMS.DISTRIBUTOR.CREATE"); Add("DMS.DISTRIBUTOR.UPDATE"); Add("DMS.DISTRIBUTOR.MANAGE");
        Add("DMS.SALES_ORDER.VIEW"); Add("DMS.SALES_ORDER.CREATE"); Add("DMS.SALES_ORDER.UPDATE");
        Add("DMS.SALES_ORDER.APPROVE"); Add("DMS.SALES_ORDER.CANCEL");
        Add("DMS.INVENTORY.VIEW"); Add("DMS.INVENTORY.ADJUST");
        Add("DMS.ROUTE.VIEW"); Add("DMS.ROUTE.MANAGE");
        Add("DMS.VISIT.VIEW"); Add("DMS.VISIT.CREATE"); Add("DMS.VISIT.MANAGE");
        Add("DMS.TARGET.VIEW"); Add("DMS.TARGET.MANAGE");
        Add("DMS.SELL_IN.VIEW"); Add("DMS.SELL_OUT.VIEW");
        Add("DMS.CREDIT.VIEW"); Add("DMS.CREDIT.MANAGE");
        Add("DMS.RETURN.MANAGE");
        Add("DMS.REPORT.VIEW"); Add("DMS.REPORT.EXPORT");

        // ── OMS ─────────────────────────────────────────────────────
        Add("OMS.ORDER.VIEW"); Add("OMS.ORDER.CREATE"); Add("OMS.ORDER.UPDATE");
        Add("OMS.ORDER.APPROVE"); Add("OMS.ORDER.CANCEL"); Add("OMS.ORDER.ALLOCATE");
        Add("OMS.FULFILLMENT.VIEW"); Add("OMS.FULFILLMENT.EXECUTE"); Add("OMS.FULFILLMENT.MANAGE");
        Add("OMS.RETURN.VIEW"); Add("OMS.RETURN.CREATE"); Add("OMS.RETURN.APPROVE");
        Add("OMS.PRICING.VIEW"); Add("OMS.PRICING.MANAGE");
        Add("OMS.CUSTOMER.VIEW"); Add("OMS.CUSTOMER.MANAGE");
        Add("OMS.REPORT.VIEW"); Add("OMS.REPORT.EXPORT");

        // ── Retail Operations ───────────────────────────────────────
        Add("RETAIL.STORE.VIEW"); Add("RETAIL.STORE.MANAGE");
        Add("RETAIL.POS.VIEW"); Add("RETAIL.POS.OPERATE"); Add("RETAIL.POS.MANAGE");
        Add("RETAIL.SHIFT.VIEW"); Add("RETAIL.SHIFT.MANAGE");
        Add("RETAIL.CASH.VIEW"); Add("RETAIL.CASH.MANAGE");
        Add("RETAIL.PROMOTION.VIEW"); Add("RETAIL.PROMOTION.MANAGE");
        Add("RETAIL.STAFF.VIEW"); Add("RETAIL.STAFF.MANAGE");
        Add("RETAIL.REPORT.VIEW"); Add("RETAIL.REPORT.EXPORT");

        // ── Warehouse & Inventory ───────────────────────────────────
        Add("WAREHOUSE.SITE.VIEW"); Add("WAREHOUSE.SITE.MANAGE");
        Add("WAREHOUSE.INVENTORY.VIEW"); Add("WAREHOUSE.INVENTORY.ADJUST");
        Add("WAREHOUSE.INVENTORY.TRANSFER"); Add("WAREHOUSE.INVENTORY.COUNT");
        Add("WAREHOUSE.RECEIPT.VIEW"); Add("WAREHOUSE.RECEIPT.CREATE"); Add("WAREHOUSE.RECEIPT.CONFIRM");
        Add("WAREHOUSE.SHIPMENT.VIEW"); Add("WAREHOUSE.SHIPMENT.CREATE"); Add("WAREHOUSE.SHIPMENT.CONFIRM");
        Add("WAREHOUSE.PICK.VIEW"); Add("WAREHOUSE.PICK.EXECUTE");
        Add("WAREHOUSE.REPORT.VIEW"); Add("WAREHOUSE.REPORT.EXPORT");

        // ── BI & Analytics ──────────────────────────────────────────
        Add("BI.DASHBOARD.VIEW"); Add("BI.DASHBOARD.CREATE"); Add("BI.DASHBOARD.MANAGE");
        Add("BI.REPORT.VIEW"); Add("BI.REPORT.CREATE"); Add("BI.REPORT.EXPORT"); Add("BI.REPORT.SHARE");
        Add("BI.DATASET.VIEW"); Add("BI.DATASET.MANAGE");
        Add("BI.METRIC.VIEW"); Add("BI.METRIC.MANAGE");

        // ── Mobile Workforce ────────────────────────────────────────
        Add("MOBILE.APP.ACCESS");
        Add("MOBILE.TASK.VIEW"); Add("MOBILE.TASK.EXECUTE"); Add("MOBILE.TASK.MANAGE");
        Add("MOBILE.CHECKIN.VIEW"); Add("MOBILE.CHECKIN.CREATE");
        Add("MOBILE.PHOTO.UPLOAD"); Add("MOBILE.OFFLINE.SYNC");

        // ── Integration & Administration ────────────────────────────
        Add("INTEGRATION.WEBHOOK.VIEW"); Add("INTEGRATION.WEBHOOK.MANAGE");
        Add("INTEGRATION.APIKEY.VIEW"); Add("INTEGRATION.APIKEY.MANAGE");
        Add("INTEGRATION.CONNECTOR.VIEW"); Add("INTEGRATION.CONNECTOR.MANAGE");
        Add("INTEGRATION.JOB.VIEW"); Add("INTEGRATION.JOB.EXECUTE"); Add("INTEGRATION.JOB.MANAGE");
        Add("INTEGRATION.LOG.VIEW");

        // ── Procurement / Budget (existing modules) ─────────────────
        Add("PROCUREMENT.PR.CREATE"); Add("PROCUREMENT.PR.READ"); Add("PROCUREMENT.PR.UPDATE"); Add("PROCUREMENT.PR.APPROVE");
        Add("BUDGET.LEDGER.READ"); Add("BUDGET.LEDGER.CREATE"); Add("BUDGET.LEDGER.APPROVE");

        return list
            .GroupBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .Select(g => g.First())
            .OrderBy(x => x.Code)
            .ToList();
    }
}
