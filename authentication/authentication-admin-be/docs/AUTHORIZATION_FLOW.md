# Authorization Flow

## Permission naming

```text
MODULE.RESOURCE.ACTION
```

Examples:

- `USER.PROFILE.READ`
- `TENANT.MEMBER.INVITE`
- `PROCUREMENT.PR.APPROVE`
- `Authentication.ADMIN.FULL` (platform super-power)

## Effective permissions

```mermaid
flowchart LR
    M[Membership] --> MR[MemberRoles]
    MR --> R[Roles]
    R --> RP[RolePermissions]
    RP --> P[Permissions]
    P --> E[Effective set]
    E --> Cache[(Redis perms:mid)]
```

## Request path

```mermaid
sequenceDiagram
    participant C as Client
    participant JWT as JwtBearer
    participant TC as TenantContextMiddleware
    participant RP as RequirePermission
    participant PS as PermissionService
    participant Ctrl as Controller

    C->>JWT: Authorization Bearer
    JWT->>TC: principal
    TC->>TC: Set user/tenant/membership/roles/perms
    TC->>RP: authorize
    alt claim/role grants
        RP->>Ctrl: allow
    else lookup membership
        RP->>PS: HasPermission(mid, code)
        PS-->>RP: true/false
        RP->>Ctrl: allow or 403
    end
```

## Usage

```csharp
[Authorize]
[RequirePermission("PROCUREMENT.PR.READ")]
public async Task<IActionResult> GetPurchaseRequests()
{
    // Business logic uses ITenantContext.TenantId
}
```

## Rules

- Never trust frontend-only guards.
- Never trust a client-sent tenant id without membership validation.
- Prefer checking **server** permissions for every mutating operation.
- Super Admin / `Authentication.ADMIN.FULL` short-circuits for platform operations.
- After role/permission changes, permission cache keys `perms:{membershipId}` are invalidated.
