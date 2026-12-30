# Deployment Guide

## Local (Docker Compose)

```bash
docker compose up -d postgres redis
dotnet run --project src/Authentication.Api
```

Full stack:

```bash
docker compose up --build
```

API: `http://localhost:8080`

## Environment variables

```bash
ASPNETCORE_ENVIRONMENT=Production
ASPNETCORE_URLS=http://+:8080
ConnectionStrings__Default=Host=...;Port=5432;Database=authentication;Username=...;Password=...
ConnectionStrings__Redis=redis:6379
Jwt__Issuer=authentication.platform
Jwt__Audience=authentication.api
Jwt__SigningKey=<base64-32+>
Jwt__AccessTokenMinutes=15
Jwt__RefreshTokenDays=14
Security__DataProtectionKey=<base64-32+>
Security__UseSecureCookies=true
Security__CookieDomain=.example.com
Cors__Origins__0=https://app.example.com
Database__ApplyMigrationsOnStartup=true
```

## Production checklist

1. Generate unique signing + data-protection keys; store in vault/KMS.
2. Enable TLS termination (ingress / reverse proxy).
3. Set `UseSecureCookies=true`.
4. Restrict CORS origins.
5. Run PostgreSQL with backups and least-privilege DB user.
6. Run Redis with AUTH and network isolation.
7. Disable demo seed in production (seed only permissions/roles; no default admin password).
8. Configure log shipping (no PII/secrets).
9. Probe `/health` for readiness/liveness.
10. Horizontal scale API (stateless); sessions/tokens in PostgreSQL/Redis.

## Migrations in CI/CD

Prefer explicit migrate job before rolling out new pods:

```bash
dotnet ef database update \
  --project src/Authentication.Infrastructure \
  --startup-project src/Authentication.Api \
  --connection "$ConnectionStrings__Default"
```

Or keep `ApplyMigrationsOnStartup` for small deployments (single leader recommended).

## Kubernetes sketch

- Deployment: Authentication.Api
- Service: ClusterIP
- Ingress: TLS + optional WAF
- Secrets: connection strings, JWT key
- PDB + HPA on CPU/RPS
- NetworkPolicy: API → Postgres/Redis only

## Observability

- Serilog → console/OTLP collector
- OpenTelemetry packages are referenced for future traces/metrics wiring
- Alert on: login failure spikes, refresh reuse events, 5xx rate
