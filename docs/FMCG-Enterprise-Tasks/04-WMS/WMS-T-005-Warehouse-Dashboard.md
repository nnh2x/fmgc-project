# WMS-T-005 — Warehouse Ops Dashboard

| | |
|---|---|
| **ID** | WMS-T-005 |
| **Priority** | P1 |
| **Traceability** | BP-09 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Dashboard kho: GR draft count, transfer pending, low stock alerts (threshold config).

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- WH Manager

## 4. Preconditions

- Data GR/transfer/stock

## 5. Main Flow

1. Widgets counts.
2. Click-through to desks.
3. Low stock list.

## 6. Alternate / Exception Flows

- No data → empty widgets.

## 7. Business Rules

- Threshold per tenant config open point.

## 8. Fields / Data

_BRD-08._

## 9. Permissions

- `WAREHOUSE.REPORT.VIEW`
- `WAREHOUSE.INVENTORY.VIEW`

## 10. UI Requirements

- Dashboard cards

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Pending GR>0
- When open dashboard
- Then thấy số + link

## 12. Audit & Side Effects

- Read-only

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
