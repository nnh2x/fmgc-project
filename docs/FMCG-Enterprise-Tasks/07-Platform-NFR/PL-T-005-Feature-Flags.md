# PL-T-005 — Feature Flags Soft Launch

| | |
|---|---|
| **ID** | PL-T-005 |
| **Priority** | P2 |
| **Traceability** | Platform vision |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Bật/tắt theo tenant: credit HARD block, GPS HARD, auto DMS→OMS handoff.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Tenant Admin
- Product Owner

## 4. Preconditions

- Flag registry seeded

## 5. Main Flow

1. Admin UI list flags per tenant.
2. Runtime check flag.
3. Default safe OFF.

## 6. Alternate / Exception Flows

- Unknown flag key → treat as OFF.

## 7. Business Rules

- Mọi thay đổi flag ghi audit.
- Flag không thay permission.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| FlagKey | Y | unique |
| Enabled | Y | bool |
| TenantId | Y |  |

## 9. Permissions

- `FEATURE_FLAG.MANAGE`
- `FEATURE_FLAG.VIEW`

## 10. UI Requirements

- Settings > Feature flags

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error.

## 11. Acceptance Criteria

**AC1**
- Given Flag AUTO_DMS_OMS=off
- When open DMS order approved
- Then không hiện nút auto handoff

**AC2**
- Given Flag on
- When reload
- Then hiện nút/auto

## 12. Audit & Side Effects

- Audit flag.change

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI (trừ task thuần ops).
3. Verify AC + audit.
4. Negative: 403 / validation / sai status.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
