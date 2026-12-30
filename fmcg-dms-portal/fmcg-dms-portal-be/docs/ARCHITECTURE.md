# DMS Portal Architecture

## Trust boundary

```
[ FE :4300 ]
    |  login / users / roles
    v
[ Authentication API :8080 ]  -- issues JWT (sub, tid, mid, role, perm)
    |
    |  Bearer JWT
    v
[ DMS API :8081 ]  -- validates JWT, enforces DMS.* permissions, owns business DB
```

## Authorization chain

1. JWT valid (issuer/audience/signature from Authentication)
2. User authenticated
3. Tenant context (`tid` claim)
4. Permission claim (`perm`) or Super Admin
5. Service-layer tenant isolation on every query
6. Audit sensitive writes

## Why no local users table

Per enterprise-retail-ai-authorization.md: Authentication already owns users/tenants/roles/permissions. DMS reuses that identity plane and only stores business resources.
