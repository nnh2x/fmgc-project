# OMS-T-001 — Order Workbench Full Actions

| | |
|---|---|
| **ID** | OMS-T-001 |
| **Priority** | P0 |
| **Traceability** | FR-OMS-001→014, UC-OMS-01..03/06, BP-04 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8–13 SP |

## 1. Mục tiêu nghiệp vụ

Order Ops thực hiện Create→Submit→Confirm→Allocate→Cancel trên UI; có history; idempotency; chọn WH fulfill.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API full; FE create/list. |
| **GAP** | Detail actions + history + WH picker. |

## 3. Actors

- Order Operator
- Order Approver
- Inventory Allocator

## 4. Preconditions

- JWT + perm order
- OMS warehouse master có ≥1 WH

## 5. Main Flow

1. List orders filter status/channel/customer.
2. Create order + multi lines + optional idempotencyKey/channel/address.
3. Submit / Confirm theo nút.
4. Allocate: chọn warehouse → confirm → reservation.
5. Cancel nếu cho phép → release reservation.
6. Xem status history timeline.

## 6. Alternate / Exception Flows

- Idempotency trùng → trả đơn cũ.
- Cancel sau Delivered → fail.
- Allocate WH sai tenant → fail.
- Thiếu line → không create.

## 7. Business Rules

- **BR-OMS-01/03/10/11/14**
- Tenant isolation.
- Total = f(lines, discount, tax, ship).

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| OrderNumber | Y | Unique/tenant |
| CustomerName | Y |  |
| Channel | N | Default DMS |
| IdempotencyKey | N |  |
| Lines | Y | qty>0 |
| WarehouseId | N | Khi allocate |

## 9. Permissions

- `OMS.ORDER.VIEW`
- `OMS.ORDER.CREATE`
- `OMS.ORDER.UPDATE`
- `OMS.ORDER.APPROVE`
- `OMS.ORDER.ALLOCATE`
- `OMS.ORDER.CANCEL`

## 10. UI Requirements

- List + detail workbench
- Action bar state machine
- History panel
- Confirm dialogs

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Draft
- When Submit→Confirm→Allocate
- Then status Processing + reservation exists

**AC2**
- Given 2 requests same idempotencyKey
- When create
- Then only 1 order

**AC3**
- Given Delivered
- When Cancel
- Then rejected

## 12. Audit & Side Effects

- Audit mỗi transition + reservation create/release
- Side effect: InventoryReservation rows

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
