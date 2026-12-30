# API Documentation

Base path: `/api/v1`  
Response envelope:

```json
{
  "success": true,
  "data": { },
  "message": null,
  "errors": null,
  "traceId": "..."
}
```

## Auth

### POST `/auth/login`

```json
{
  "email": "admin@authentication.local",
  "password": "ChangeMe!12345",
  "tenantId": null,
  "deviceName": "Chrome macOS"
}
```

Success:

```json
{
  "success": true,
  "data": {
    "requiresMfa": false,
    "mfaToken": null,
    "tokens": {
      "accessToken": "<jwt>",
      "refreshToken": null,
      "accessTokenExpiresAtUtc": "...",
      "refreshTokenExpiresAtUtc": "...",
      "tokenType": "Bearer",
      "sessionId": "..."
    },
    "user": { "id": "...", "email": "...", "roles": [], "permissions": [] },
    "tenants": [],
    "selectedTenantId": "..."
  }
}
```

`Set-Cookie: authentication_rt=...; HttpOnly; Path=/api/v1/auth`

### POST `/auth/refresh`

Body optional if cookie present:

```json
{ "refreshToken": null }
```

### POST `/auth/switch-tenant`

```json
{ "tenantId": "uuid" }
```

### POST `/auth/change-password`

```json
{
  "currentPassword": "ChangeMe!12345",
  "newPassword": "N3wSecure!Pass1"
}
```

### POST `/auth/forgot-password` / `/auth/reset-password`

```json
{ "email": "user@example.com" }
```

```json
{ "token": "...", "newPassword": "N3wSecure!Pass1" }
```

## Tenants

| Method | Path | Permission |
|--------|------|------------|
| GET | `/tenants` | `Authentication.ADMIN.FULL` |
| POST | `/tenants` | authenticated |
| GET | `/tenants/{id}` | authenticated |
| PUT | `/tenants/{id}` | `TENANT.SETTINGS.UPDATE` |
| GET | `/tenants/{id}/members` | `TENANT.MEMBER.READ` |
| POST | `/tenants/{id}/invitations` | `TENANT.MEMBER.INVITE` |
| POST | `/tenants/invitations/accept` | anonymous/authenticated |
| DELETE | `/tenants/{id}/members/{membershipId}` | `TENANT.MEMBER.DELETE` |
| POST | `/tenants/{id}/members/{membershipId}/suspend` | `TENANT.MEMBER.SUSPEND` |

Create tenant:

```json
{ "name": "Acme Corp", "slug": "acme-corp" }
```

Invite:

```json
{ "email": "new.user@acme.com", "roleId": null }
```

## Roles & permissions

| Method | Path | Permission |
|--------|------|------------|
| GET | `/roles?tenantId=` | `ROLE.CATALOG.READ` |
| POST | `/roles` | `ROLE.CATALOG.CREATE` |
| PUT | `/roles/{id}` | `ROLE.CATALOG.UPDATE` |
| DELETE | `/roles/{id}` | `ROLE.CATALOG.DELETE` |
| POST | `/roles/{id}/permissions` | `ROLE.PERMISSION.ASSIGN` |
| GET | `/permissions` | `ROLE.CATALOG.READ` |
| POST | `/memberships/{id}/roles` | `ROLE.MEMBER.ASSIGN` |
| DELETE | `/memberships/{id}/roles/{roleId}` | `ROLE.MEMBER.ASSIGN` |

Assign permissions:

```json
{ "permissionCodes": ["PROCUREMENT.PR.READ", "PROCUREMENT.PR.CREATE"] }
```

## Sessions

| Method | Path |
|--------|------|
| GET | `/sessions` |
| DELETE | `/sessions/{id}` |

## Errors

| HTTP | Code examples |
|------|----------------|
| 400 | `validation_failed`, `invalid_token` |
| 401 | `authentication_failed` |
| 403 | `forbidden`, `mfa_required`, `password_change_required` |
| 404 | `not_found` |
| 409 | `conflict` |
| 429 | rate limited |
