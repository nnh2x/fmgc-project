# WMS-T-006 — Cycle Count / Inventory Count

| | |
|---|---|
| **ID** | WMS-T-006 |
| **Priority** | P2 |
| **Traceability** | UC-WMS-06 vision |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 13 SP |

## 1. Mục tiêu nghiệp vụ

Tạo phiếu kiểm kê, nhập counted qty, post variance adjust.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Inventory Controller

## 4. Preconditions

- Stock baseline

## 5. Main Flow

1. Create count sheet
2. Enter counted
3. Post variance

## 6. Alternate / Exception Flows

- Post 2 lần fail

## 7. Business Rules

- Variance = counted - onhand
- Approval if |variance| > threshold optional

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| CountedQty | Y |  |

## 9. Permissions

- `WAREHOUSE.CYCLE_COUNT.EXECUTE`

## 10. UI Requirements

- Count worksheet UI

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given OnHand 10 counted 9
- When post
- Then OnHand 9 + variance -1

## 12. Audit & Side Effects

- Audit cycle_count.post

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
