# Architecture

## Overview

Enterprise Authentication is a **Clean Architecture** backend that centralizes identity, multi-tenancy, and authorization for multiple SaaS products.

```text
┌─────────────┐     ┌─────────────┐     ┌─────────────┐
│  Angular /  │     │  Node / Go  │     │  .NET APIs  │
│   React     │     │  services   │     │             │
└──────┬──────┘     └──────┬──────┘     └──────┬──────┘
       │ JWT / cookies      │ JWT               │ JWT
       └────────────┬───────┴───────────────────┘
                    ▼
              ┌──────────┐
              │ Authentication.Api  │
              └────┬─────┘
                   │
       ┌───────────┼───────────┐
       ▼           ▼           ▼
 Application   Domain      Infrastructure
 (use cases)   (rules)     (EF/Redis/JWT)
       │                       │
       └───────────┬───────────┘
                   ▼
            PostgreSQL + Redis
```

## Layer responsibilities

| Layer | Responsibility | Depends on |
|-------|----------------|------------|
| **Api** | HTTP, auth middleware, rate limits, cookies, OpenAPI | Application, Infrastructure |
| **Application** | Auth/tenant/role use cases, DTOs, FluentValidation, ports | Domain |
| **Domain** | Entities, invariants, enums, domain exceptions | nothing |
| **Infrastructure** | EF Core, repositories, JWT, password/MFA, Redis cache, email | Application, Domain |

## Multi-tenancy model

- **User** is global (identity).
- **Tenant** is an organization boundary.
- **TenantMembership** links user ↔ tenant with status (`Active`, `Suspended`, …).
- **Roles** attach to **membership** (not bare user), so the same user can be Admin in Tenant A and Viewer in Tenant B.
- JWT carries `tid` (tenant id) and `mid` (membership id). Frontend-supplied tenant IDs are never trusted without membership checks.

## Token model

| Token | Format | Storage | Lifetime |
|-------|--------|---------|----------|
| Access | Signed JWT | Client memory | 5–15 min |
| Refresh | Opaque random | Hash in DB + HttpOnly cookie | days |
| MFA challenge | Short JWT (`amr=mfa_pending`) | Client | minutes |

Refresh tokens:

1. Issued with a **family id**.
2. On refresh, old token is **consumed**, new token issued in same family.
3. Presenting a consumed/revoked token **revokes the entire family** (reuse detection).

## Authorization

1. Authenticate JWT (signature, iss, aud, exp).
2. Populate `ITenantContext` from claims.
3. `[RequirePermission("X.Y.Z")]` checks claim `perm` / role Super Admin / membership effective permissions (cached in Redis).

## Cross-cutting

- **Serilog** structured logging (no secrets).
- **Rate limiting** on auth endpoints and global limiter.
- **Health checks** for PostgreSQL and Redis.
- **AuditLog** for admin actions; **SecurityEvent** for auth anomalies.

## Design choices (and non-goals)

- Custom identity schema instead of full ASP.NET Identity UI stack — portable for multi-product Authentication.
- No direct DbContext in controllers.
- CQRS not forced; services are explicit use-case facades (can split to MediatR later).
- PostgreSQL RLS is documented as a future hardening layer; application-level tenant filters are mandatory today.
