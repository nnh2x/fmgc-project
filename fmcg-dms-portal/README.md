# FMCG DMS Portal

Enterprise **Distributor Management System** — structure mirrors `authentication`, identity from Authentication service, authorization per `docs/enterprise-retail-ai-authorization.md`.

## Layout

| Path | Role |
|------|------|
| `fmcg-dms-portal-be` | .NET 10 Clean Architecture DMS API (`:8081`) |
| `fmcg-dms-portal-fe` | Angular 22 admin UI (`:4300`) |
| `../authentication` | Login / JWT / users / roles / permissions (`:8080`) |

## Auth model

- **Do not** reimplement Authentication.
- DMS validates JWT (`Issuer` + `SigningKey` shared with Authentication).
- Permissions from JWT `perm` claims (`DMS.*`).
- Tenant from `tid`.
- Data scope via local `user_data_scopes` + role heuristics (Tenant Admin / DMS Manager = unrestricted).

## Backend modules

| Area | APIs |
|------|------|
| Distributors | `GET/POST/PATCH /api/v1/dms/distributors` |
| Outlets | `GET/POST/PATCH /api/v1/dms/outlets` |
| Sales orders | `.../sales-orders` + submit/approve/cancel |
| Routes | `.../routes` |
| Visits | `.../visits` + check-in/complete/cancel |
| Inventory | `.../inventory` + adjust |
| Scopes | `.../scopes` assign/revoke |
| Audit | `.../audit-logs` |
| Access | `GET .../me/access-context` |
| Permission catalog | `GET .../permissions` |

## Frontend menus

- DMS: Nhà phân phối, Điểm bán, Đơn hàng, Tuyến BH, Viếng thăm, Tồn kho
- Hệ thống: User / Role / Permission / Audit (via Authentication API)

## Run

```bash
# Authentication
cd ../authentication/authentication-admin-be && docker compose up -d
dotnet run --project src/Authentication.Api

# DMS
cd ../../fmcg-dms-portal/fmcg-dms-portal-be
docker compose up -d postgres
dotnet run --project src/FmcgDms.Api

# FE
cd ../fmcg-dms-portal-fe && yarn && yarn dev
```

Login: `admin@authentication.local` / `ChangeMe!12345`

## Tests

```bash
cd fmcg-dms-portal-be && dotnet test
```

## Doc coverage

| Phase (enterprise-retail-ai-authorization) | Status |
|--------------------------------------------|--------|
| 1 Authorization foundation + JWT reuse | Done |
| 2 Account management | Via Authentication admin screens |
| 3 Auth engine (perm + tenant + scope) | Done |
| 4 Admin UI (DMS + system) | Done (DMS modules + system from template) |
| 5 Full business depth (targets, credit, returns…) | Partial — core DMS flows only |
| 6 Security UAT suite | Unit tests for domain + guard; expand e2e next |
