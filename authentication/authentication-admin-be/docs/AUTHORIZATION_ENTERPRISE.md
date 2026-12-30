# Enterprise Authorization Extension

Extends the existing Authentication module with production RBAC + data-scope foundations.

## Permission convention

`MODULE.RESOURCE.ACTION` (uppercase), e.g. `Authentication.USER.VIEW`, `DMS.SALES_ORDER.CREATE`.

Catalog source: `Authentication.Domain/Authorization/PermissionCatalog.cs`  
Seed is **idempotent** — missing codes are added on every startup.

## System roles (demo roles removed)

| Role | Purpose |
|------|---------|
| Super Admin | Full catalog + `Authentication.ADMIN.FULL` |
| Tenant Admin | Tenant Authentication / members / settings |
| User Admin | Users, roles assign, scopes, groups |
| Trade Marketing | TRADE.* |
| DMS Manager / DMS Sales | DMS.* |
| OMS Manager | OMS.* |
| Retail Manager | RETAIL.* |
| Warehouse Manager | WAREHOUSE.* |
| AI Operator | AI.* |
| BI Analyst | BI.* |
| Integration Admin | INTEGRATION.* |
| Mobile Field | Default field role |
| Read Only | Cross-module *.VIEW / *.READ |

**Retired demo roles:** Tenant Owner, Manager, Employee, Viewer  
(reassigned to Tenant Admin / Mobile Field / Read Only on seed).

## New tables (`authentication` schema)

- `organizations`
- `user_data_scopes` (GLOBAL…OWN + temp window)
- `user_groups` / `user_group_members`
- `permission_overrides` (Grant/Deny + temp access)
- `approval_delegations`

## Effective permissions

`PermissionService`:

1. Union of active role permissions  
2. Apply overrides (**Deny wins**)  
3. Add temporary delegated permission codes  
4. `Authentication.ADMIN.FULL` short-circuits authorization checks  

Cache keys: `perms:{membershipId}`, `roles:{membershipId}`

## APIs

| Area | Base |
|------|------|
| Permissions | `GET /api/v1/permissions` |
| Roles | existing `/api/v1/roles` |
| User roles | `PUT /api/v1/users/{id}/roles` |
| Scopes | `/api/v1/scopes`, `/memberships/{id}/scopes` |
| Groups | `/api/v1/groups`, `/tenants/{id}/groups` |
| Overrides | `/api/v1/overrides` |
| Orgs | `/api/v1/organizations` |
| Audit | `GET /api/v1/audit-logs` |
| Effective | `GET /api/v1/memberships/{id}/effective-access` |

## Bootstrap admin

Configured via `Seed:*` in appsettings (not public registration):

```json
"Seed": {
  "BootstrapAdmin": true,
  "AdminEmail": "admin@authentication.local",
  "AdminPassword": "ChangeMe!12345",
  "TenantName": "Platform",
  "TenantSlug": "platform"
}
```

Disable `BootstrapAdmin` in production after first operator is provisioned.

## FE screens

- `/system/user` — users + role assignment  
- `/system/role` — roles  
- `/system/permission` — permission catalog  
- `/system/audit` — audit logs  

## Still to harden (next iterations)

- Full permission matrix editor UI for custom roles  
- Field-level policy engine  
- AI tool-level authz middleware in agent runtime  
- Automated authorization test suite expansions  
- Menu/route FE guards from `hasPermission`  
- Session admin for other users  
`)
