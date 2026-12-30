# Enterprise Identity & Access Management (Authentication)

Production-oriented multi-tenant Authentication platform built with **.NET 10**, **PostgreSQL**, **Redis**, **JWT**, and **Clean Architecture**.

Reusable authentication and authorization service for SaaS products (callable from .NET, Node.js, Go, Angular, React).

## Features

- Email/password authentication with secure password hashing (ASP.NET Identity `PasswordHasher`)
- Short-lived JWT access tokens + opaque refresh tokens (hashed at rest)
- Refresh token **rotation** and **reuse detection** (family revocation)
- Multi-tenant memberships (user ↔ many tenants, roles per membership)
- RBAC with `MODULE.RESOURCE.ACTION` permissions
- `[RequirePermission("...")]` authorization filter
- Tenant context (`tid` / `mid` / `sid` claims) with server-side validation
- Session management (list / revoke / logout-all)
- Password change / forgot / reset
- TOTP MFA foundation (enable/verify path)
- Rate limiting, security events, audit logs
- Health checks, Serilog, Docker Compose

## Solution structure

```text
src/
  Authentication.Api/             # HTTP host, controllers, middleware, auth policies
  Authentication.Application/     # Use cases, DTOs, validators, interfaces
  Authentication.Domain/          # Entities, enums, domain rules
  Authentication.Infrastructure/  # EF Core, PostgreSQL, Redis, JWT, seed
tests/
  Authentication.UnitTests/
  Authentication.IntegrationTests/
  Authentication.SecurityTests/
docs/                  # Architecture & flow docs
```

## Quick start

### Prerequisites

- .NET 10 SDK
- Docker (PostgreSQL + Redis)

### 1. Start infrastructure

```bash
docker compose up -d postgres redis
```

> **Note:** Postgres is published on host port **55432** (not 5432) so it does not collide with a local Homebrew/system Postgres. Connection string: `Host=localhost;Port=55432;...`

### 2. Run API

```bash
dotnet run --project src/Authentication.Api
```

On startup the API applies EF migrations and seeds:

| Item | Value |
|------|--------|
| Admin email | `admin@authentication.local` |
| Admin password | `ChangeMe!12345` |
| Demo tenant | `demo` |

OpenAPI document: `http://localhost:5xxx/openapi/v1.json`  
Health: `http://localhost:5xxx/health`

### 3. Login example

```bash
curl -c cookies.txt -X POST http://localhost:5080/api/v1/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@authentication.local","password":"ChangeMe!12345"}'
```

Refresh token is set as **HttpOnly cookie** (`authentication_rt`). Access token is returned in the JSON body.

```bash
curl -b cookies.txt -X POST http://localhost:5080/api/v1/auth/refresh
```

```bash
curl -H "Authorization: Bearer <access_token>" \
  http://localhost:5080/api/v1/auth/me
```

## Configuration

Key settings in `src/Authentication.Api/appsettings.json`:

| Section | Purpose |
|---------|---------|
| `ConnectionStrings:Default` | PostgreSQL |
| `ConnectionStrings:Redis` | Redis (optional; falls back to memory cache) |
| `Jwt:*` | Issuer, audience, signing key (base64 ≥ 256-bit), lifetimes |
| `Security:*` | Lockout, password policy, cookie flags, data-protection key |
| `Cors:Origins` | Allowed SPA origins (credentials enabled) |

**Never commit production secrets.** Use environment variables / secret store:

```bash
export Jwt__SigningKey="..."
export Security__DataProtectionKey="..."
export ConnectionStrings__Default="..."
```

## Main API surface

| Method | Path | Auth |
|--------|------|------|
| POST | `/api/v1/auth/login` | Anonymous |
| POST | `/api/v1/auth/mfa/verify` | Anonymous |
| POST | `/api/v1/auth/refresh` | Cookie/body RT |
| POST | `/api/v1/auth/logout` | Bearer |
| POST | `/api/v1/auth/logout-all` | Bearer |
| GET | `/api/v1/auth/me` | Bearer |
| POST | `/api/v1/auth/switch-tenant` | Bearer |
| POST | `/api/v1/auth/change-password` | Bearer |
| POST | `/api/v1/auth/forgot-password` | Anonymous |
| POST | `/api/v1/auth/reset-password` | Anonymous |
| POST | `/api/v1/auth/register` | Anonymous |
| GET | `/api/v1/auth/tenants` | Bearer |
| CRUD | `/api/v1/tenants` … | Bearer + permission |
| CRUD | `/api/v1/roles` … | Bearer + permission |
| GET | `/api/v1/permissions` | Bearer + permission |
| GET/DELETE | `/api/v1/sessions` | Bearer |

## Tests

```bash
dotnet test tests/Authentication.UnitTests
# Integration/Security tests require Docker (Testcontainers)
dotnet test tests/Authentication.IntegrationTests
dotnet test tests/Authentication.SecurityTests
```

## Documentation

- [ARCHITECTURE.md](docs/ARCHITECTURE.md)
- [DATABASE_SCHEMA.md](docs/DATABASE_SCHEMA.md)
- [API_DOCUMENTATION.md](docs/API_DOCUMENTATION.md)
- [AUTHENTICATION_FLOW.md](docs/AUTHENTICATION_FLOW.md)
- [AUTHORIZATION_FLOW.md](docs/AUTHORIZATION_FLOW.md)
- [SECURITY_GUIDELINES.md](docs/SECURITY_GUIDELINES.md)
- [DEPLOYMENT_GUIDE.md](docs/DEPLOYMENT_GUIDE.md)

## Default roles

`Super Admin`, `Tenant Owner`, `Tenant Admin`, `Manager`, `Employee`, `Viewer`

Permission convention: `MODULE.RESOURCE.ACTION` (e.g. `PROCUREMENT.PR.APPROVE`).

## License

Proprietary — internal enterprise platform.
