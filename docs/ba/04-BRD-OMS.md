# BRD-04 — OMS (Order Management System)

| | |
|---|---|
| **Document** | BRD-OMS-001 |
| **Module** | OMS — `/oms/*`, API `/api/v1/oms` |
| **Priority** | P0 |

---

## 1. Mục tiêu nghiệp vụ

Quản lý **vòng đời đơn hàng tập trung** từ tiếp nhận đến giao hàng và xử lý sau bán:

1. Tiếp nhận đơn (nhiều kênh: DMS, manual, future e-com).
2. Xác nhận & phân bổ kho (allocate + reservation).
3. Soạn hàng (pick/pack).
4. Vận chuyển & POD.
5. Hủy / trả / hoàn tiền.
6. Hàng đợi ngoại lệ (exception) cho CS/Ops.

**Tách biệt DMS Sales Order:** OMS order có fulfillment warehouse, shipment carrier, refund — không phải đơn viếng thăm field thuần.

---

## 2. Actors

| Actor | Trách nhiệm |
|-------|-------------|
| Order Operator | Tạo/sửa/submit đơn |
| Order Approver | Confirm |
| Inventory Allocator | Allocate WH |
| Picker / Packer | Fulfillment |
| Shipping Operator | Shipment + status |
| Return Manager | Return/refund |
| Customer Service | Exception queue |
| Customer (gián tiếp) | Nhận hàng / yêu cầu trả |

---

## 3. Use Cases

| UC | Tên | Status |
|----|-----|--------|
| UC-OMS-01 | Tạo đơn + dòng hàng | DONE |
| UC-OMS-02 | Submit / Confirm đơn | API-ONLY actions (API DONE) |
| UC-OMS-03 | Allocate kho + giữ chỗ | API DONE |
| UC-OMS-04 | Tạo & chạy fulfillment pick/pack | API DONE |
| UC-OMS-05 | Tạo shipment & cập nhật giao | PARTIAL FE create |
| UC-OMS-06 | Hủy đơn + nhả reservation | API DONE |
| UC-OMS-07 | Trả hàng & refund | API DONE |
| UC-OMS-08 | Quản lý exception | PARTIAL FE |
| UC-OMS-09 | Master kho fulfill | DONE FE |
| UC-OMS-10 | Idempotent create (tránh double order) | DONE |

---

## 4. Order Lifecycle (chuẩn)

```
Draft
  │ submit
  ▼
Submitted
  │ confirm
  ▼
Confirmed ──hold──► OnHold
  │ allocate
  ▼
Allocated
  │ (auto/mark)
  ▼
Processing
  │ fulfill complete pack
  ▼
Fulfilled
  │ ship
  ▼
Shipped
  │ deliver (POD)
  ▼
Delivered
  │
  ├── return/refund path ──► Returned / Closed
  └── close ──► Closed

Cancel: cho phép trước Shipped/Delivered/Closed (rule domain)
```

| Status | Ý nghĩa nghiệp vụ |
|--------|-------------------|
| Draft | Đang soạn |
| Submitted | Đã gửi, chờ xác nhận |
| Confirmed | Đã xác nhận bán |
| OnHold | Tạm giữ (thiếu hàng, công nợ, fraud…) |
| Allocated | Đã gán kho & reserve |
| Processing | Đang xử lý kho |
| Fulfilled | Đã pick/pack xong |
| Shipped | Đã xuất giao |
| Delivered | Giao thành công (POD) |
| Cancelled | Hủy |
| Returned | Có trả hàng |
| Closed | Đóng sổ |

---

## 5. Functional Requirements

### 5.1. Order Intake

#### FR-OMS-001 — Tạo đơn  
**Status:** DONE · FE `/oms/orders`

**Bắt buộc:** orderNumber, customerName, ≥1 line (sku, name, qty>0, unitPrice)  
**Tùy chọn:** channel (mặc định DMS), externalOrderId, shippingAddress, **idempotencyKey**

**Tính toán:**  
`lineAmount = qty * unitPrice`  
`subtotal = Σ lineAmount`  
`total = subtotal - discount + tax + shippingFee` (các thành phần mở rộng có thể 0).

**Business rules:**
- **BR-OMS-01:** `(TenantId, OrderNumber)` unique.
- **BR-OMS-02:** Qty phải > 0.
- **BR-OMS-03:** IdempotencyKey: nếu gửi lại cùng key → trả đơn đã tạo, **không** tạo trùng.
- **BR-OMS-04:** Channel lưu dạng chuẩn hóa (vd DMS).

**Acceptance:**
- [ ] Tạo đơn hiện trên list đúng total.
- [ ] Gửi 2 lần cùng idempotencyKey → 1 đơn.

#### FR-OMS-002 — Xem danh sách / chi tiết  
**Status:** DONE list · API get by id  
Lọc theo status (API).

#### FR-OMS-003 — Sửa dòng khi Draft/Submitted/OnHold  
**Status:** PARTIAL domain (editable states) — UI edit lines hạn chế

---

### 5.2. Confirm & Allocate

#### FR-OMS-010 — Submit  
**Status:** API DONE  
Draft → Submitted. Ghi history.

#### FR-OMS-011 — Confirm  
**Status:** API DONE  
Submitted → Confirmed.

#### FR-OMS-012 — Allocate  
**Status:** API DONE  

**Input:** `warehouseId` (phải tồn tại trong OMS warehouses tenant).

**Hệ thống:**
1. Gán WH cho đơn.
2. Reserve tồn theo line (inventory reservation TTL, vd 24h).
3. Đánh dấu line allocated qty.
4. Chuyển Allocated → Processing (implement hiện tại).

**Business rules:**
- **BR-OMS-10:** Warehouse phải thuộc tenant.
- **BR-OMS-11:** Không allocate đơn không đúng trạng thái (domain transition).
- **BR-OMS-12:** Reservation gắn order+sku+WH.

#### FR-OMS-013 — Hold  
**Status:** Domain hỗ trợ OnHold — API surface tùy expose

#### FR-OMS-014 — Cancel  
**Status:** API DONE  
Nhả reservation còn hiệu lực.  
**BR-OMS-14:** Không cancel khi đã Shipped/Delivered/Closed.

---

### 5.3. Fulfillment (Pick / Pack)

#### FR-OMS-020 — Tạo fulfillment  
**Status:** API DONE  
Gắn orderId + warehouseId + fulfillmentNumber unique per tenant.

#### FR-OMS-021 — Start/Complete picking  
**Status:** API DONE  
Ghi picker user.

#### FR-OMS-022 — Start/Complete packing  
**Status:** API DONE  
Complete packing → order **Fulfilled**.

**Business rules:**
- **BR-OMS-20:** Fulfillment number unique `(tenant, number)`.
- **BR-OMS-21:** Chỉ user có perm PICKING/PACKING/EXECUTE.

---

### 5.4. Shipping & Delivery

#### FR-OMS-030 — Tạo shipment  
**Status:** DONE FE create · API  

**Bắt buộc:** orderId, shipmentNumber, carrier  
**Tùy chọn:** fulfillmentId, trackingNumber

Khi tạo: có thể mark fulfillment shipped + order **Shipped**.

#### FR-OMS-031 — Cập nhật trạng thái giao  
**Status:** API DONE  

Status: Created → PickedUp → InTransit → OutForDelivery → **Delivered** / Failed / Returned.

Khi **Delivered**: lưu POD note + deliveredAt; order → **Delivered**.

**Business rules:**
- **BR-OMS-30:** Shipment number unique per tenant.
- **BR-OMS-31:** POD bắt buộc khi Delivered (khuyến nghị — note optional hiện tại).

---

### 5.5. Return & Refund

#### FR-OMS-040 — Tạo return  
**Status:** API DONE  
orderId, returnNumber, reason, sku, qty>0.

#### FR-OMS-041 — Approve return  
**Status:** API DONE

#### FR-OMS-042 — Refund  
**Status:** API DONE  
Chỉ khi Approved/Received; ghi refundAmount; status Refunded.

**Business rules:**
- **BR-OMS-40:** Return number unique.
- **BR-OMS-41:** Qty > 0.
- **BR-OMS-42:** Refund cần quyền `OMS.REFUND.APPROVE`.

---

### 5.6. Exception Management

#### FR-OMS-050 — Tạo exception case  
**Status:** DONE FE  
type, title, orderId, priority, description.

#### FR-OMS-051 — Resolve exception  
**Status:** API DONE

**Business rules:**
- **BR-OMS-50:** Exception luôn gắn order cùng tenant.
- **BR-OMS-51:** Priority dùng sắp xếp queue (thấp số = ưu tiên hơn — theo implement).

---

### 5.7. OMS Warehouse master (fulfill)

#### FR-OMS-060 — CRUD kho fulfill  
**Status:** DONE list/create FE  

Kho tham chiếu để allocate — **khác** master WMS site (có thể đồng bộ sau).

**BR-OMS-60:** Code unique per tenant.

---

## 6. UI Inventory

| Màn | Path | Thao tác UI |
|-----|------|-------------|
| Đơn hàng | `/oms/orders` | List, Create (kèm line demo) |
| Vận chuyển | `/oms/shipments` | List, Create |
| Kho fulfill | `/oms/warehouses` | List, Create |
| Ngoại lệ | `/oms/exceptions` | List, Create |

> Các bước submit/confirm/allocate/pick/pack/deliver/refund: **API sẵn** — FE action buttons full workflow = PARTIAL (bổ sung phase UI).

---

## 7. Permissions (chính)

| Permission | Hành động |
|------------|-----------|
| `OMS.ORDER.VIEW` | Xem đơn |
| `OMS.ORDER.CREATE` | Tạo |
| `OMS.ORDER.UPDATE` | Sửa / submit |
| `OMS.ORDER.APPROVE` | Confirm |
| `OMS.ORDER.ALLOCATE` | Allocate |
| `OMS.ORDER.CANCEL` | Hủy |
| `OMS.FULFILLMENT.*` / `PICKING.*` / `PACKING.*` | Soạn hàng |
| `OMS.SHIPPING.MANAGE` | Shipment |
| `OMS.DELIVERY.UPDATE_STATUS` | POD status |
| `OMS.RETURN.*` / `OMS.REFUND.APPROVE` | Trả & hoàn |
| `OMS.EXCEPTION.MANAGE` | Exception |

---

## 8. UAT / E2E (bắt buộc)

| # | Bước | Expected |
|---|------|----------|
| 1 | Tạo WH fulfill | Có id |
| 2 | Tạo order + 1 line | Draft, total đúng |
| 3 | POST idempotency trùng | Cùng order |
| 4 | submit → confirm | Status đúng |
| 5 | allocate(WH) | Processing + reservation |
| 6 | fulfillment pick→pack | Fulfilled |
| 7 | shipment | Shipped |
| 8 | status Delivered | Delivered + POD |
| 9 | return → approve → refund | Refunded |
| 10 | cancel sau Delivered | Fail |

---

## 9. Gaps

| Gap | Status |
|-----|--------|
| FE wizard full lifecycle | PARTIAL |
| Pricing engine / promo validate | PLANNED |
| Multi-WH split allocation | PLANNED |
| Carrier rate shop | PLANNED |
| Auto DMS→OMS bridge | PLANNED |
