# Implementation status vs enterprise-retail-ai-authorization-update.md

Date: 2026-12-30

## Audit (existing Authentication)

Already present and **reused** (not rewritten):

- Users, tenants, memberships, roles, permissions, role_permissions
- JWT + refresh cookies, MFA, sessions
- User data scopes, groups, permission overrides, organizations
- Audit logs, invitations
- Admin FE: user / role / permission / audit screens

## Delivered in this pass (update doc focus)

### IAM (Authentication) — §8 / §13

| Feature | Status |
|---------|--------|
| Create user + Account Type | Done |
| Invite without password + temp password email | Done |
| Force password change | Done |
| Assign roles with self-escalation block | Done |
| Privileged role assign only Super Admin | Done |
| Unlock / admin reset password | Done |
| GET `/api/v1/users/me/access-context` | Done |
| Role clone `POST /api/v1/roles/{id}/clone` | Done |
| IAM.* permission aliases in catalog | Done |
| FE: Account Type, invitation, force change checkbox | Done (auth-admin-fe + dms-portal-fe) |

### DMS (fmcg-dms-portal) — §15

| Feature | Status |
|---------|--------|
| Distributor / Outlet / Route / Visit / Order / Inventory | Done (prior) |
| Sell-in / Sell-out transactions | Done |
| Sales targets + actual | Done |
| Credit limit | Done |
| Returns submit/approve | Done |
| Data scope filter on queries | Done |
| Permission + tenant guards | Done |

### APIs added (DMS commercial)

- `GET/POST /api/v1/dms/sell-transactions`
- `GET/POST /api/v1/dms/targets`, `POST .../actual`
- `GET/POST /api/v1/dms/credit`
- `GET/POST /api/v1/dms/returns` + submit/approve

## Not fully built (doc depth)

- Trade Marketing / OMS / Retail / Warehouse / AI / BI full product modules
- Approval delegation UI + full temporary scope UI matrix
- User import/export bulk
- E2E security suite (cross-tenant IDOR automation)
- Visit checklist / GPS policy UI
- Territory auto-optimization

## Builds

- `authentication-admin-be`: build OK, 22 unit tests pass
- `fmcg-dms-portal-be`: build OK

## Run

```bash
# Auth :8080
cd authentication/authentication-admin-be && docker compose up -d
dotnet run --project src/Authentication.Api

# DMS :8081
cd fmcg-dms-portal/fmcg-dms-portal-be && docker compose up -d postgres
dotnet run --project src/FmcgDms.Api

# FE
# Auth admin :4200 or DMS portal :4300
```
