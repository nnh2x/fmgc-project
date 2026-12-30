# X-T-002 — OMS Allocate ↔ WMS Availability

| | |
|---|---|
| **ID** | X-T-002 |
| **Priority** | P1 |
| **Traceability** | BP-10, FR-OMS-012, FR-WMS-020 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 13 SP |

## 1. Mục tiêu nghiệp vụ

Allocate OMS check WMS Available; đồng bộ reserved; cancel/ship cập nhật tồn theo policy.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Allocator
- WH Manager

## 4. Preconditions

- Mapping OMS WH ↔ WMS site
- Stock WMS

## 5. Main Flow

1. Cấu hình mapping WH.
2. Allocate check Available.
3. Reserve WMS.
4. Ship/deliver trừ tồn theo policy.
5. Cancel nhả reserve.

## 6. Alternate / Exception Flows

- Available thiếu → allocate fail.

## 7. Business Rules

- Single stock truth = WMS.
- Không âm Available.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| OMS_WH_ID | Y | map |
| WMS_WH_ID | Y | map |

## 9. Permissions

- `OMS.ORDER.ALLOCATE`
- `WAREHOUSE.INVENTORY.VIEW`

## 10. UI Requirements

- Allocate UI hiện available WMS

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given WMS avail 5
- When allocate qty 10
- Then fail

**AC2**
- Given avail 10
- When allocate 10
- Then reserved 10

## 12. Audit & Side Effects

- Audit allocate + stock.reserve

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
