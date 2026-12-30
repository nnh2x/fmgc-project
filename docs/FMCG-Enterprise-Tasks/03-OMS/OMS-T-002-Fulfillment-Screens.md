# OMS-T-002 — Fulfillment Pick & Pack Screens

| | |
|---|---|
| **ID** | OMS-T-002 |
| **Priority** | P0 |
| **Traceability** | FR-OMS-020→022, UC-OMS-04, BP-04 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8 SP |

## 1. Mục tiêu nghiệp vụ

Picker/Packer làm việc trên UI: tạo fulfillment, start/complete picking & packing; cập nhật order Fulfilled.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API done. |
| **GAP** | Toàn bộ FE fulfillment. |

## 3. Actors

- Picker
- Packer
- Fulfillment Manager

## 4. Preconditions

- Order đã allocate/processing
- WH xác định

## 5. Main Flow

1. List fulfillments by WH/status.
2. Create fulfillment từ order.
3. Start picking → Complete picking.
4. Start packing → Complete packing.
5. Order chuyển Fulfilled.

## 6. Alternate / Exception Flows

- Sai thứ tự (pack trước pick) → reject.
- User thiếu perm → 403.

## 7. Business Rules

- **BR-OMS-20/21**
- FulfillmentNumber unique/tenant.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| FulfillmentNumber | Y |  |
| OrderId | Y |  |
| WarehouseId | Y |  |
| Status | Y |  |
| Picker/PackerUserId | Auto |  |

## 9. Permissions

- `OMS.FULFILLMENT.VIEW`
- `OMS.FULFILLMENT.MANAGE`
- `OMS.PICKING.EXECUTE`
- `OMS.PACKING.EXECUTE`

## 10. UI Requirements

- Queue screens for picker/packer
- Large action buttons
- Scan SKU optional P2

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Order Processing
- When full pick/pack flow
- Then fulfillment Packed/Shipped path + order Fulfilled

**AC2**
- Given Pack before pick
- When action
- Then rejected

## 12. Audit & Side Effects

- Audit fulfillment.* + order status history

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
