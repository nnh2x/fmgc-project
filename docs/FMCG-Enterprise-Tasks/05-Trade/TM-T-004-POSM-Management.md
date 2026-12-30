# TM-T-004 — POSM Management UI

| | |
|---|---|
| **ID** | TM-T-004 |
| **Priority** | P1 |
| **Traceability** | FR-TM-030, UC-TM-05 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Master POSM + điều chỉnh on-hand trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API. |
| **GAP** | FE. |

## 3. Actors

- POSM Manager
- Merchandiser

## 4. Preconditions

- Permission POSM

## 5. Main Flow

1. List POSM.
2. Create item cost/type.
3. Adjust qty with reason.

## 6. Alternate / Exception Flows

- OnHand âm fail.

## 7. Business Rules

- Unique code/tenant.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Code/Name | Y |  |
| UnitCost | Y |  |
| OnHandQty | Y |  |
| Type | N |  |

## 9. Permissions

- `TRADE.POSM.VIEW`
- `TRADE.POSM.MANAGE`

## 10. UI Requirements

- POSM menu

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Create POSM onHand 10
- When adjust -2
- Then 8

## 12. Audit & Side Effects

- Audit posm.*

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
