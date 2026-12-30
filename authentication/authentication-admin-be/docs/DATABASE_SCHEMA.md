# Database Schema

Schema name: **`authentication`**  
Primary keys: **UUID**  
Timestamps: **UTC**

## ER diagram

```mermaid
erDiagram
    USER ||--o| USER_CREDENTIAL : has
    USER ||--o| USER_PROFILE : has
    USER ||--o| USER_MFA : has
    USER ||--o{ TENANT_MEMBERSHIP : belongs
    USER ||--o{ USER_SESSION : has
    USER ||--o{ REFRESH_TOKEN : owns

    TENANT ||--o| TENANT_SETTINGS : has
    TENANT ||--o{ TENANT_MEMBERSHIP : has
    TENANT ||--o{ TENANT_INVITATION : sends
    TENANT ||--o{ ROLE : custom

    TENANT_MEMBERSHIP ||--o{ MEMBER_ROLE : assigned
    ROLE ||--o{ MEMBER_ROLE : granted
    ROLE ||--o{ ROLE_PERMISSION : contains
    PERMISSION ||--o{ ROLE_PERMISSION : granted

    USER_SESSION ||--o{ REFRESH_TOKEN : issues
    USER_MFA ||--o{ MFA_RECOVERY_CODE : has

    USER {
        uuid id PK
        string email
        string status
        bool email_confirmed
    }
    TENANT {
        uuid id PK
        string name
        string slug
        string status
    }
    TENANT_MEMBERSHIP {
        uuid id PK
        uuid tenant_id FK
        uuid user_id FK
        string status
        bool is_default
    }
    ROLE {
        uuid id PK
        string name
        string scope
        uuid tenant_id FK
        bool is_system
    }
    PERMISSION {
        uuid id PK
        string code UK
        string module
        string resource
        string action
    }
    REFRESH_TOKEN {
        uuid id PK
        string token_hash UK
        uuid family_id
        datetime expires_at_utc
        datetime consumed_at_utc
    }
```

## Core tables

| Table | Purpose |
|-------|---------|
| `users` | Global identity |
| `user_credentials` | Password hash only |
| `user_profiles` | Display attributes |
| `tenants` | Organizations |
| `tenant_settings` | Password/MFA/session policies |
| `tenant_memberships` | User–tenant link + status |
| `tenant_invitations` | Invite tokens (hashed) |
| `roles` | System + tenant-scoped roles |
| `permissions` | Catalog of `MODULE.RESOURCE.ACTION` |
| `role_permissions` | Role → permission |
| `member_roles` | Membership → role |
| `user_sessions` | Device/session state |
| `refresh_tokens` | Hashed RT + family |
| `login_attempts` | Brute-force analytics |
| `password_reset_tokens` | Hashed reset tokens |
| `email_verification_tokens` | Hashed email tokens |
| `user_mfa` / `mfa_recovery_codes` | TOTP secrets (encrypted) |
| `trusted_devices` | MFA remember-device |
| `audit_logs` | Admin action trail |
| `security_events` | Auth security trail |

## Important constraints

- Unique `(tenant_id, user_id)` on memberships
- Unique `normalized_email` on users
- Unique `slug` on tenants
- Unique `token_hash` on refresh / reset / invitation tokens
- Unique `(role_id, permission_id)`, `(membership_id, role_id)`
- Soft delete query filters on `users` and `tenants`

## Indexes

Frequently queried:

- `users(normalized_email)`, `users(status)`
- `tenant_memberships(user_id)`, `tenant_memberships(tenant_id, status)`
- `refresh_tokens(token_hash)`, `refresh_tokens(family_id)`
- `user_sessions(session_id)`, `user_sessions(user_id, revoked_at_utc)`
- `login_attempts(email, attempted_at_utc)`
- `audit_logs(tenant_id, occurred_at_utc)`, `security_events(event_type, occurred_at_utc)`

## Migrations

```bash
dotnet ef migrations add <Name> \
  --project src/Authentication.Infrastructure \
  --startup-project src/Authentication.Api \
  --output-dir Persistence/Migrations

dotnet ef database update \
  --project src/Authentication.Infrastructure \
  --startup-project src/Authentication.Api
```

Startup also applies migrations when `Database:ApplyMigrationsOnStartup` is true.
