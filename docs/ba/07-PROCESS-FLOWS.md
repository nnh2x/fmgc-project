# BRD-07 — Business Process Flows & User Journeys

| | |
|---|---|
| **Document** | BRD-FLOW-001 |
| **Mục đích** | Mô tả luồng nghiệp vụ end-to-end giữa các module đã triển khai |

---

## 1. BP-01 — Onboarding user vào hệ thống

**Actors:** User Admin, End User  
**Systems:** Authentication FE/API, Portal FE

```
[Admin] Tạo user / Invite
    │
    ├─ Gán Role (Sales / Order Ops / Trade / WH…)
    ├─ (Optional) Gán Data Scope
    │
    ▼
[User] Nhận credential / temp password
    │
    ▼
[User] Login Auth (hoặc Portal login → Auth API)
    │
    ├─ MFA? ──yes──► Verify MFA
    │
    ▼
Nhận JWT (access + refresh)
    │
    ├─ Force password change? ──yes──► Đổi MK
    │
    ▼
Vào Portal FE — load access-context
    │
    ▼
Menu hiển thị theo permission (UX) + API enforce (truth)
```

**FR:** FR-IAM-001, 011, 012, 014, 016, 018  
**Status:** DONE core

**Exception paths:**
- Sai password / locked → không vào được.
- Thiếu role → vào được nhưng API 403 / menu trống.

---

## 2. BP-02 — Master dữ liệu phân phối (DMS setup)

**Actors:** Sales Ops, Distributor Manager

```
1. Tạo NPP (Distributor)
       │
       ▼
2. Tạo Outlet thuộc NPP
       │
       ▼
3. Tạo Route + gắn Outlet (+ Sales Rep)
       │
       ▼
4. (Optional) Seed tồn NPP theo SKU
       │
       ▼
Sẵn sàng cho visit & đơn field
```

**FR:** FR-DMS-001…021, 050  
**FE:** `/dms/distributors` → `outlets` → `routes` → `inventory`  
**Status:** DONE setup path

**Business value:** Có “bản đồ” kênh trước khi chạy field force.

---

## 3. BP-03 — Ngày làm việc Sales Rep (Field day)

**Actors:** Sales Rep, Supervisor

```
[Sáng] Xem tuyến / outlet được giao
    │
    ▼
Tạo Visit (planned)
    │
    ▼
Đến outlet → Check-in (API)
    │
    ├─ Ghi nhận tồn / ghi chú (tương lai checklist)
    │
    ▼
Tạo DMS Sales Order (đơn field) + lines
    │
    ▼
Submit đơn (API) → Supervisor Approve (API)
    │
    ▼
Complete Visit (API)
```

**FR:** FR-DMS-030…042  
**Status:** PARTIAL — tạo visit/order trên FE; check-in/approve chủ yếu API

**KPI liên quan:** số visit/ngày, % visit complete, đơn/field.

---

## 4. BP-04 — OMS Happy Path (Order to Cash physical)

**Actors:** Order Ops, Allocator, Picker, Packer, Shipper, Customer  
**Đây là luồng E2E đã verify API.**

```
[Order Ops] Tạo OMS Order + lines
        │  (idempotencyKey chống double-submit)
        ▼
     Submit
        ▼
     Confirm
        ▼
[Allocator] Chọn OMS Warehouse → Allocate
        │  + Inventory Reservation
        ▼
[Fulfillment] Tạo Fulfillment
        │
        ├─ Start Picking → Complete Picking
        ├─ Start Packing → Complete Packing  ⇒ Order = Fulfilled
        ▼
[Shipping] Tạo Shipment (carrier, tracking)
        │  ⇒ Order = Shipped
        ▼
Cập nhật status InTransit / OutForDelivery
        ▼
Delivered + POD note
        │  ⇒ Order = Delivered
        ▼
   (Hết happy path)
```

**FR:** FR-OMS-001…031  
**Status:** DONE API · FE list/create phần đầu

**SLA gợi ý (business):**  
- Confirm trong X giờ sau submit  
- Allocate trong Y giờ sau confirm  
- Deliver trong Z ngày theo vùng

---

## 5. BP-05 — Hủy đơn OMS

```
Order ở trạng thái < Shipped/Delivered/Closed
        │
        ▼
Cancel (perm OMS.ORDER.CANCEL)
        │
        ├─ Release inventory reservations
        │
        ▼
Status = Cancelled
```

**BR-OMS-14** enforce.  
**Status:** API DONE

---

## 6. BP-06 — Trả hàng & hoàn tiền (OMS)

```
[CS/Return Mgr] Tạo Return (order, sku, qty, reason)
        ▼
     Approve Return
        ▼
     Refund (số tiền)  ⇒ status Refunded
        │
        ▼
(Optional) Nhập lại kho WMS — PLANNED bridge
```

**FR:** FR-OMS-040…042  
**Status:** API DONE · FE chưa dedicated return screen

---

## 7. BP-07 — Xử lý ngoại lệ đơn

```
Phát sinh vấn đề (thiếu hàng, giao fail, khiếu nại…)
        │
        ▼
Tạo Exception Case (type, title, priority, orderId)
        │
        ▼
Assign / InProgress (domain support)
        │
        ▼
Resolve
```

**FE:** `/oms/exceptions` tạo/list  
**Status:** PARTIAL

---

## 8. BP-08 — Trade Campaign to Spend

**Actors:** Trade Executive, Manager, Finance

```
[Exec] Tạo Campaign (budget)
    │
    ▼
Submit → [Manager] Approve → Publish (Active)
    │
    ├─ Tạo Promotion gắn campaign → Activate
    ├─ Tạo Budget kỳ (control finance)
    │
    ▼
Chi phí thực tế phát sinh (POSM, display…)
    │
    ▼
[Exec] Tạo Claim (amount, costType, campaignId)
    │
    ▼
Submit → [Manager/Finance] Approve
    │
    ├─ Campaign.Spent += amount  (không vượt Budget)
    │
    ▼
(Optional) Mark Paid / Close — PARTIAL
```

**FR:** FR-TM-001…041  
**Status:** Campaign/Promo/Budget FE + Claim API

**Điểm kiểm soát tài chính:** BR-TM-04, BR-TM-42.

---

## 9. BP-09 — Nhập kho & chuyển kho (WMS)

```
[WH Op] Tạo Warehouse A, B (nếu chưa có)
    │
    ▼
Tạo Goods Receipt (Draft) tại A
    │
    ▼
Confirm GR  ⇒ Stock A OnHand tăng
    │
    ▼
(Optional) Tạo Transfer A → B
    │
    ▼
Approve Transfer
    │
    ├─ A OnHand giảm
    └─ B OnHand tăng
```

**FR:** FR-WMS-001…041  
**Status:** WH/Stock FE · GR/Transfer API

---

## 10. BP-10 — Liên module (hiện tại & tương lai)

### 10.1. Hiện tại (As-Is)

| Từ | Đến | Mức tích hợp |
|----|-----|--------------|
| Auth | Portal | JWT bắt buộc |
| DMS master | OMS customerName | **Thủ công** (gõ tên) |
| OMS WH | WMS site | **Tách master** |
| Trade promo | OMS/DMS order | **Chưa** apply auto |
| OMS return | WMS GR | **Chưa** auto |

### 10.2. Tương lai (To-Be gợi ý)

```
DMS Order Approved ──event──► OMS Order Draft (channel=DMS)
OMS Allocate ──check──► WMS Available
OMS Delivered ──event──► Sell-out hint / BI
Promotion Active ──validate──► Order pricing
Claim Approved ──post──► Finance export
```

**Status:** PLANNED

---

## 11. User Journey — “Ngày đầu Super Admin local”

| Bước | Hành động | Màn / API |
|------|-----------|-----------|
| 1 | Mở Auth FE, login bootstrap admin | `:4200` |
| 2 | Kiểm Users / Roles / Permissions | System |
| 3 | Mở Portal FE, login cùng account | `:4300` |
| 4 | Tạo NPP + Outlet | DMS |
| 5 | Tạo OMS WH + Order demo | OMS |
| 6 | Tạo Campaign + Budget | Trade |
| 7 | Tạo WMS kho + stock | WMS |
| 8 | (API) Chạy full OMS lifecycle | curl/Postman |

---

## 12. Exception catalog (nghiệp vụ)

| Mã | Tình huống | Xử lý hệ thống |
|----|------------|----------------|
| EX-01 | JWT hết hạn | 401 → refresh/login |
| EX-02 | Thiếu permission | 403 |
| EX-03 | Sai tenant | 403 / empty data |
| EX-04 | Trùng business code | 409/400 domain |
| EX-05 | Transition status sai | 400 invalid_status |
| EX-06 | Vượt budget trade | 400 budget_exceeded |
| EX-07 | Tồn không đủ transfer | 400 no_stock / insufficient |
| EX-08 | Double submit order | Idempotency trả đơn cũ |

---

## 13. RACI tóm tắt (gợi ý vận hành)

| Hoạt động | Sales Rep | Sales Mgr | Order Ops | Trade Mgr | WH Op | Admin |
|-----------|-----------|-----------|-----------|-----------|-------|-------|
| Tạo outlet | C | A | I | I | I | I |
| Duyệt đơn field | C | A/R | I | I | I | I |
| Allocate OMS | I | I | R | I | C | I |
| Publish campaign | I | I | I | A/R | I | I |
| Confirm GR | I | I | I | I | R | I |
| Tạo user | I | I | I | I | I | A/R |

R=Responsible A=Accountable C=Consulted I=Informed
