# Security Guidelines

## Must

- Hash passwords with Identity `PasswordHasher` (PBKDF2).
- Store only **hashes** of refresh, reset, invitation, and recovery tokens.
- Encrypt TOTP secrets at rest (AES-GCM with dedicated key).
- Use short access token TTL (≤ 15 minutes).
- Rotate refresh tokens; revoke family on reuse.
- Validate JWT signature, issuer, audience, lifetime.
- Enforce lockout after repeated failures.
- Return **generic** login errors (no account enumeration).
- Clear/revoke sessions after password change or reset.
- Serve refresh tokens via **HttpOnly** + `Secure` + `SameSite` cookies in production.
- Require HTTPS in production (`HSTS` enabled).
- Rate-limit authentication endpoints.
- Never log passwords, tokens, or MFA secrets.
- Never trust client tenant IDs or permission claims alone for authorization decisions on sensitive ops (re-check membership/permissions server-side when needed).

## Secrets

| Secret | Config key | Notes |
|--------|------------|-------|
| JWT signing key | `Jwt:SigningKey` | Base64, ≥ 256-bit; support `PreviousSigningKeys` for rotation |
| MFA data key | `Security:DataProtectionKey` | Base64, ≥ 256-bit |
| DB / Redis | connection strings | Prefer managed secrets |

Generate:

```bash
openssl rand -base64 32
```

## CORS

- Explicit origin allow-list.
- `AllowCredentials` only with known SPA origins.

## Frontend integration notes

- Store access token in memory (not `localStorage` if XSS is a concern).
- Rely on cookie for refresh; call `/auth/refresh` on 401 once.
- Use permission list from `/auth/me` for **UI only**.
- Always enforce permissions on API.

## Threat mitigations covered

| Threat | Control |
|--------|---------|
| Credential stuffing | rate limit + lockout + generic errors |
| RT theft replay | rotation + reuse detection |
| XSS token theft | HttpOnly refresh cookie |
| CSRF on cookie RT | SameSite=Strict + path scoped to `/api/v1/auth` |
| Privilege escalation | membership-scoped roles + permission checks |
| Cross-tenant access | `tid`/`mid` validation + membership status |
| Token leakage in logs | structured logging policy |

## Remaining / roadmap

- Full WebAuthn/passkeys endpoints
- PostgreSQL Row-Level Security policies per tenant
- OIDC/OAuth external IdP (SSO)
- Step-up auth for sensitive actions
- Automated security test pack in CI with Testcontainers
