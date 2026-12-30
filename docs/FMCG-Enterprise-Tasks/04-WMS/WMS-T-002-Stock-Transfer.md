# WMS-T-002 — Stock Transfer Full UI

| | |
|---|---|
| **ID** | WMS-T-002 |
| **Priority** | P0 |
| **Traceability** | FR-WMS-040→041, UC-WMS-05, BP-09 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Tạo và duyệt chuyển kho A→B trên UI; validate tồn nguồn.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API done. |
| **GAP** | FE. |

## 3. Actors

- WH Operator
- Warehouse Manager

## 4. Preconditions

- 2 WH + stock nguồn đủ

## 5. Main Flow

1. List transfers.
2. Create from≠to, sku, qty, docNo.
3. Approve → trừ nguồn cộng đích.

## 6. Alternate / Exception Flows

- Same WH fail.
- Insufficient stock fail.

## 7. Business Rules

- **BR-WMS-40/41/42**

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| From/ToWarehouseId | Y | ≠ |
| Sku/Qty | Y |  |
| DocumentNo | Y |  |
| Status | Y |  |

## 9. Permissions

- `WAREHOUSE.TRANSFER.CREATE`
- `WAREHOUSE.TRANSFER.APPROVE`

## 10. UI Requirements

- Transfer desk + approve confirm showing balances

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given A has 100
- When transfer 20 A→B approve
- Then A80 B20

**AC2**
- Given Transfer 999
- When approve
- Then fail

## 12. Audit & Side Effects

- Audit transfer.*

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
