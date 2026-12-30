# FMCG DMS Portal – Backend

Clean Architecture **.NET 10** service for Distributor Management System (DMS).

## Architecture principle

| Concern | Owner |
|--------|--------|
| Login, password, MFA, JWT, refresh, users, roles, permissions | **Authentication** service (`authentication-admin-be`) |
| DMS business data + permission enforcement on APIs | **This service** |

This API **does not re-implement Authentication**. It validates JWT tokens issued by Authentication (same `Issuer` + `SigningKey`) and enforces `perm` claims (`DMS.*`).

See enterprise design: `../../docs/enterprise-retail-ai-authorization.md`

## Structure

```
src/
  FmcgDms.Api/             # HTTP, JWT auth, permission filters
  FmcgDms.Application/     # Use cases, DTOs
  FmcgDms.Domain/          # Entities, permission catalog
  FmcgDms.Infrastructure/  # EF Core, PostgreSQL, JWT validation
tests/
  FmcgDms.UnitTests/
```

## Quick start

```bash
# DB
docker compose up -d postgres

# Run API (port 8081)
dotnet run --project src/FmcgDms.Api

# Tests
dotnet test
```

Authentication API should run on **8080**. Login from the FE, then call DMS APIs with `Authorization: Bearer <access_token>`.

## Main APIs

| Method | Path | Permission |
|--------|------|------------|
| GET/POST | `/api/v1/dms/distributors` | `DMS.DISTRIBUTOR.*` |
| GET/POST | `/api/v1/dms/outlets` | `DMS.OUTLET.*` |
| GET/POST | `/api/v1/dms/sales-orders` | `DMS.SALES_ORDER.*` |
| POST | `/api/v1/dms/sales-orders/{id}/approve` | `DMS.SALES_ORDER.APPROVE` |
| GET | `/api/v1/dms/me/access-context` | authenticated |

## Config

`Jwt:SigningKey` / `Jwt:Issuer` **must match** Authentication service.

Default DB: PostgreSQL `localhost:55433`, database `fmcg_dms`.
