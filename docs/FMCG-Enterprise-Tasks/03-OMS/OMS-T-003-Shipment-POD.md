# OMS-T-003 — Shipment Lifecycle & POD

| | |
|---|---|
| **ID** | OMS-T-003 |
| **Priority** | P0 |
| **Traceability** | FR-OMS-030→031, UC-OMS-05, BP-04 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Shipping Operator tạo vận đơn, cập nhật hành trình, xác nhận Delivered kèm POD note trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | FE create/list; status API. |
| **GAP** | Status stepper + POD UI. |

## 3. Actors

- Shipping Operator
- CS

## 4. Preconditions

- Order Fulfilled hoặc sẵn ship
- Carrier list (static config)

## 5. Main Flow

1. List shipments.
2. Create shipment: order, carrier, tracking, optional fulfillment.
3. Update status: PickedUp→InTransit→OutForDelivery→Delivered.
4. Delivered: nhập POD note + time.
5. Order = Delivered.

## 6. Alternate / Exception Flows

- Delivered không POD — policy WARN/REQUIRED.
- Failed delivery → status Failed + exception gợi ý.

## 7. Business Rules

- **BR-OMS-30/31**
- ShipmentNumber unique.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| ShipmentNumber | Y |  |
| Carrier | Y |  |
| TrackingNumber | N |  |
| Status | Y |  |
| PodNote | N/Y | Theo policy |

## 9. Permissions

- `OMS.SHIPPING.MANAGE`
- `OMS.DELIVERY.UPDATE_STATUS`
- `OMS.ORDER.VIEW`

## 10. UI Requirements

- Shipment list/detail
- Status stepper UI
- POD form

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Fulfilled order
- When create shipment + Delivered+POD
- Then order Delivered

**AC2**
- Given User no shipping perm
- When update status
- Then 403

## 12. Audit & Side Effects

- Audit shipment.create/status
- Order history shipped/delivered

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
