# WMS-T-001 — Goods Receipt Full UI

| | |
|---|---|
| **ID** | WMS-T-001 |
| **Priority** | P0 |
| **Traceability** | FR-WMS-030→031, UC-WMS-04, BP-09 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

WH Operator tạo phiếu nhập Draft và Confirm trên UI; Confirm cộng tồn.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API done. |
| **GAP** | FE full. |

## 3. Actors

- Warehouse Operator
- Warehouse Manager

## 4. Preconditions

- Warehouse site tồn tại

## 5. Main Flow

1. List GR by status/WH.
2. Create GR: docNo, WH, sku, qty, lot.
3. Confirm → stock +OnHand.
4. Prevent double confirm.

## 6. Alternate / Exception Flows

- Qty≤0 fail.
- Confirm 2 lần → reject.

## 7. Business Rules

- **BR-WMS-30/31/32**
- DocumentNo unique.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| DocumentNo | Y |  |
| WarehouseId | Y |  |
| Sku/Qty | Y | qty>0 |
| Lot | N |  |
| Status | Y | Draft/Confirmed |

## 9. Permissions

- `WAREHOUSE.GOODS_RECEIPT.CREATE`
- `WAREHOUSE.GOODS_RECEIPT.CONFIRM`
- `WAREHOUSE.INVENTORY.VIEW`

## 10. UI Requirements

- GR list/detail
- Confirm button + stock impact preview

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Draft GR qty 50
- When Confirm
- Then status Confirmed + stock +50

**AC2**
- Given Confirm again
- When action
- Then rejected

## 12. Audit & Side Effects

- Audit gr.create/confirm
- Stock movement side effect

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
