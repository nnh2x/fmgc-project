# Authentication Flow

## Login (password)

```mermaid
sequenceDiagram
    participant C as Client
    participant API as Authentication.Api
    participant S as AuthService
    participant DB as PostgreSQL

    C->>API: POST /auth/login {email,password,tenantId?}
    API->>S: LoginAsync
    S->>DB: Load user + credential
    alt invalid credentials
        S->>DB: LoginAttempt failure
        S-->>C: 401 generic message
    else MFA enabled
        S-->>C: { requiresMfa:true, mfaToken }
    else success
        S->>DB: Session + hashed refresh token
        S-->>API: access + refresh
        API-->>C: access token + Set-Cookie authentication_rt
    end
```

## Token refresh (rotation)

```mermaid
sequenceDiagram
    participant C as Client
    participant API as Authentication.Api
    participant S as AuthService
    participant DB as PostgreSQL

    C->>API: POST /auth/refresh (cookie RT)
    API->>S: RefreshAsync(hash(RT))
    S->>DB: Load refresh token
    alt reused / revoked
        S->>DB: Revoke family + session
        S-->>C: 401
    else active
        S->>DB: Consume old, insert new RT
        S-->>C: new access + rotate cookie
    end
```

## Switch tenant

1. Validate JWT user.
2. Load membership for `(userId, tenantId)` — must be **Active**.
3. Ensure tenant is operational.
4. Update session tenant/membership.
5. Issue new access token with new `tid`/`mid`/roles/permissions.
6. Rotate refresh token bound to new tenant context.
7. Write audit + security event.

## Logout

- **Current**: revoke session + refresh token, clear cookie.
- **All devices**: revoke every active session for the user.

## Password reset

1. `forgot-password` always returns success (anti-enumeration).
2. If user exists, store **hash** of reset token; email plain token (dev: log).
3. `reset-password` validates hash, updates password, revokes all sessions.

## Tenant login (for other services)

Use this when a **backend service** authenticates a user into **one explicit tenant**.
Tenant context is never auto-picked (unlike browser `/auth/login` with multiple memberships).

```mermaid
sequenceDiagram
    participant Svc as Other service
    participant API as Authentication.Api
    participant Auth as AuthService
    participant DB as PostgreSQL

    Svc->>API: POST /auth/tenant/login {email,password,tenantId|tenantSlug,clientId?}
    API->>Auth: TenantLoginAsync
    Auth->>DB: Verify credentials
    Auth->>DB: Resolve tenant (id XOR slug)
    Auth->>DB: Membership by (tenantId, userId) only
    alt no membership / wrong tenant
        Auth-->>Svc: 401 generic (no tenant leak)
    else MFA
        Auth-->>Svc: { requiresMfa, mfaToken, tenant }
        Svc->>API: POST /auth/tenant/mfa/verify
    else success
        Auth->>DB: Session + RT bound to tid+mid
        Auth-->>Svc: access + refresh in body + tenant bound context
    end
```

### Guarantees against tenant mix-up

1. **Exactly one** of `tenantId` or `tenantSlug` is required (validator).
2. Membership is loaded only via composite key `(tenantId, userId)` — never “first membership”.
3. Integrity checks: `membership.TenantId == tenant.Id` and `membership.UserId == user.Id`.
4. Access JWT always pairs **`tid` + `mid`** (both or neither); optional **`tslug`**.
5. Refresh token row stores the same `TenantId`/`MembershipId`; refresh rejects mismatch and revokes family.
6. MFA challenge token embeds the same `tid`/`mid`; tenant MFA verify refuses unbound challenges.
7. Response includes `tenant: { tenantId, tenantSlug, membershipId, roles, permissions }` so the caller can assert context before calling downstream APIs.
8. Refresh token is returned **in JSON body** (service-friendly); browser `/login` still strips RT to cookie-only.

### Example request

```http
POST /api/v1/auth/tenant/login
Content-Type: application/json

{
  "email": "user@example.com",
  "password": "...",
  "tenantSlug": "acme-corp",
  "clientId": "procurement-api"
}
```

### Refresh as a service

```http
POST /api/v1/auth/refresh
Content-Type: application/json

{ "refreshToken": "<from tenant login>" }
```

Rotated refresh token is returned in the body when the client sent RT in the body (or `?includeRefreshToken=true`).

## JWT claims

| Claim | Meaning |
|-------|---------|
| `sub` | User id |
| `tid` | Tenant id (always with `mid` when tenant-scoped) |
| `mid` | Membership id |
| `tslug` | Tenant slug (optional, tenant-scoped tokens) |
| `sid` | Session entity id |
| `role` | Role names |
| `perm` | Permission codes (capped) |
| `jti` | Token id |
| `iss` / `aud` / `exp` / `iat` | Standard |
