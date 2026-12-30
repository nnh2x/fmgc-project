# PL-T-004 — Observability & Health

| | |
|---|---|
| **ID** | PL-T-004 |
| **Priority** | P1 |
| **Traceability** | NFR-03/09 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Health dependencies, correlation id, structured logs không PII, metrics cơ bản.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- DevOps
- Tech Lead

## 4. Preconditions

- APIs deploy

## 5. Main Flow

1. Mở rộng /health (DB, Redis).
2. Propagate X-Correlation-Id request→logs→error body.
3. Serilog levels + redaction.
4. Optional metrics endpoint.

## 6. Alternate / Exception Flows

- DB down → health degraded/unhealthy.

## 7. Business Rules

- No password/token in logs.
- Correlation bắt buộc trên 5xx.

## 8. Fields / Data

_Xem BRD-08 / NFR._

## 9. Permissions

- `ops.internal`

## 10. UI Requirements

- Internal status page optional

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error.

## 11. Acceptance Criteria

**AC1**
- Given Postgres stopped
- When GET /health
- Then returns degraded or 503

**AC2**
- Given API 500
- When response
- Then contains correlationId also in logs

## 12. Audit & Side Effects

- N/A

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI (trừ task thuần ops).
3. Verify AC + audit.
4. Negative: 403 / validation / sai status.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
