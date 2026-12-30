# BRD-08 — Data Dictionary (Nghiệp vụ)

| | |
|---|---|
| **Document** | BRD-DATA-001 |
| **Phạm vi** | Thực thể đã có trong Auth DB + Portal DB (schemas dms/oms/tws) |

> Đây là **từ điển nghiệp vụ**, không thay ERD kỹ thuật. Tên field theo domain code.

**Quy ước cột Status:** DONE = có trong DB/API.

---

## 1. Nhóm IAM (Authentication DB)

### 1.1. User

| Field (logic) | Kiểu NV | Bắt buộc | Mô tả |
|---------------|---------|----------|--------|
| Id | UUID | Y | Định danh user |
| Email | string | Y | Đăng nhập, unique |
| PasswordHash | secret | Y | Không expose API |
| DisplayName | string | N | Tên hiển thị |
| AccountType | enum | N | INTERNAL, DISTRIBUTOR, … |
| Status | enum | Y | Active/Locked/… |
| ForcePasswordChange | bool | N | Bắt đổi MK |
| CreatedAt | datetime | Y | |

### 1.2. Tenant

| Field | Mô tả |
|-------|--------|
| Id, Code, Name | Định danh tenant |
| Status | Active/Suspended |

### 1.3. Membership

| Field | Mô tả |
|-------|--------|
| UserId + TenantId | User thuộc tenant |
| Status | Active/Suspended |

### 1.4. Role / Permission / RolePermission

| Entity | Field chính | Mô tả |
|--------|-------------|--------|
| Role | Code, Name, IsSystem | Vai trò |
| Permission | Code (`DOM.RES.ACT`) | Quyền atomic |
| RolePermission | RoleId, PermissionId | N-N |

### 1.5. Session / Token

| Field | Mô tả |
|-------|--------|
| SessionId | Phiên đăng nhập |
| RefreshToken hash | Làm mới access |
| ExpiresAt | Hết hạn |
| Revoked | Đã thu hồi |

### 1.6. Invitation / Scope / Group / Override / Org / Audit

| Entity | Mục đích NV |
|--------|-------------|
| Invitation | Mời user vào tenant |
| UserDataScope | Giới hạn data (region, distributor…) |
| Group | Nhóm user |
| PermissionOverride | Allow/deny lẻ |
| Organization | Cây đơn vị |
| AuditLog | Ai–làm gì–khi nào–resource |

---

## 2. Nhóm DMS (schema `dms`)

### 2.1. Distributor (NPP)

| Field | Kiểu NV | Bắt buộc | Rule |
|-------|---------|----------|------|
| Id | UUID | Y | PK |
| TenantId | UUID | Y | Isolation |
| Code | string | Y | Unique per tenant |
| Name | string | Y | |
| TaxCode | string | N | MST |
| Phone, Email | string | N | |
| Address | string | N | |
| RegionCode | string | N | Vùng |
| Status | enum/int | Y | |
| IsDeleted | bool | N | Soft delete |
| Audit | created/updated | Y | |

### 2.2. Outlet

| Field | Bắt buộc | Rule |
|-------|----------|------|
| Code, Name | Y | Unique code/tenant |
| DistributorId | Y | FK NPP cùng tenant |
| RegionCode, AreaCode | N | Phân vùng nhỏ |
| Phone, Address | N | |

### 2.3. SalesOrder (field) + SalesOrderLine

| Field | Mô tả |
|-------|--------|
| OrderNumber | Số đơn field |
| Outlet/Distributor refs | Gắn điểm bán |
| Status | Draft/Submitted/Approved/… |
| TotalAmount, Currency | Tiền |
| Lines: Sku, ProductName, Qty, UnitPrice, LineAmount | Chi tiết |

### 2.4. SalesRoute + SalesRouteOutlet

| Field | Mô tả |
|-------|--------|
| Code, Name, RegionCode | Tuyến |
| SalesRepUserId | NVBH (optional) |
| OutletId links | Tập điểm bán |

### 2.5. Visit

| Field | Mô tả |
|-------|--------|
| OutletId | Điểm ghé |
| SalesRepUserId | Người đi |
| PlannedAtUtc | Lịch |
| Status | Planned/CheckedIn/Completed/Cancelled |
| CheckIn/Out times, Notes | Thực địa |

### 2.6. InventoryBalance

| Field | Mô tả |
|-------|--------|
| DistributorId + Sku | Unique |
| ProductName, Uom | |
| OnHandQty, ReservedQty | Tồn |

### 2.7. SellTransaction

| Field | Mô tả |
|-------|--------|
| Direction | SellIn / SellOut |
| DocumentNo, DocumentDate | Chứng từ |
| Sku, Qty, UnitPrice | |
| Distributor/Outlet optional | |
| Source, ExternalRef | Tích hợp |

### 2.8. SalesTarget

| Field | Mô tả |
|-------|--------|
| Period | Kỳ (2026-01, 2026-Q1) |
| Metric | Doanh số / SKU / … |
| TargetValue, ActualValue | |
| DistributorId / SalesRepUserId | Đối tượng |

### 2.9. CreditLimit

| Field | Mô tả |
|-------|--------|
| DistributorId | Unique với tenant |
| LimitAmount | Hạn mức |
| OutstandingAmount | Đã sử dụng |
| Currency | |

### 2.10. ReturnRequest (DMS)

| Field | Mô tả |
|-------|--------|
| ReturnNumber | Unique |
| Reason, Sku, Qty | |
| Status | Draft/Submitted/Approved |
| Notes | |

### 2.11. UserDataScope / AuditEntry (portal)

Phục vụ scope & audit nghiệp vụ portal.

---

## 3. Nhóm OMS (schema `oms`)

### 3.1. Order

| Field | Bắt buộc | Mô tả NV |
|-------|----------|----------|
| OrderNumber | Y | Số đơn OMS |
| Channel | Y | Nguồn (DMS, …) |
| ExternalOrderId | N | ID hệ ngoài |
| IdempotencyKey | N | Chống tạo trùng |
| CustomerId | N | KH master (tương lai) |
| CustomerName | Y | Tên KH/outlet text |
| ShippingAddress | N | Địa chỉ giao |
| Status | Y | Lifecycle |
| Subtotal, Discount, Tax, ShippingFee, Total | Y | Tiền |
| Currency | Y | Mặc định VND |
| HoldReason | N | Lý do hold |
| WarehouseId | N | Kho allocate |

### 3.2. OrderLine

| Field | Mô tả |
|-------|--------|
| Sku, ProductName | Hàng |
| Quantity, UnitPrice, LineAmount | |
| AllocatedQty | Đã allocate |

### 3.3. OrderStatusHistory

| Field | Mô tả |
|-------|--------|
| Status, Note, ActorUserId, CreatedAt | Audit chuyển trạng thái |

### 3.4. FulfillmentOrder

| Field | Mô tả |
|-------|--------|
| FulfillmentNumber | Số phiếu soạn |
| OrderId, WarehouseId | |
| Status | Pending→Picking→…→Shipped |
| PickerUserId, PackerUserId | |

### 3.5. Shipment

| Field | Mô tả |
|-------|--------|
| ShipmentNumber, Carrier, TrackingNumber | Vận đơn |
| Status | Created…Delivered |
| DeliveredAtUtc, PodNote | POD |

### 3.6. OmsReturn

| Field | Mô tả |
|-------|--------|
| ReturnNumber, Reason, Sku, Quantity | |
| Status | Requested…Refunded |
| RefundAmount | Số hoàn |

### 3.7. OrderExceptionCase

| Field | Mô tả |
|-------|--------|
| Type, Title, Description | Phân loại sự cố |
| Status, Priority, AssigneeUserId | Queue CS |

### 3.8. WarehouseRef (OMS)

| Field | Mô tả |
|-------|--------|
| Code, Name, Address, IsActive | Kho fulfill tham chiếu |

### 3.9. InventoryReservation

| Field | Mô tả |
|-------|--------|
| OrderId, WarehouseId, Sku, Quantity | Giữ chỗ |
| ExpiresAtUtc, IsReleased | TTL & nhả |

---

## 4. Nhóm Trade + WMS (schema `tws` — legacy name)

### 4.1. Campaign

| Field | Mô tả |
|-------|--------|
| Code, Name, Brand, Objective | |
| StartDateUtc, EndDateUtc | Thời cửa sổ |
| Budget, Spent | Ngân sách & đã chi |
| Status | Draft…Active… |
| OwnerUserId | Chủ sở hữu |

### 4.2. Promotion

| Field | Mô tả |
|-------|--------|
| Code, Name, Mechanism, Value | Cơ chế KM |
| CampaignId | Optional link |
| Start/End, Status, UsageCount | |

### 4.3. TradeBudget

| Field | Mô tả |
|-------|--------|
| Period, Category | Kỳ & loại |
| ApprovedBudget, Committed, Actual | |
| Available | Computed |

### 4.4. PosmItem

| Field | Mô tả |
|-------|--------|
| Code, Name, Type, UnitCost, OnHandQty | Vật phẩm trưng bày |

### 4.5. Planogram

| Field | Mô tả |
|-------|--------|
| Code, Name, Channel, Version, IsActive | Bố trí kệ |

### 4.6. RetailExecutionTask

| Field | Mô tả |
|-------|--------|
| Title, AssigneeUserId | Task |
| CampaignId, OutletId | Ngữ cảnh |
| ChecklistJson | Bộ câu hỏi |
| Status, ComplianceScore, Notes | Kết quả |

### 4.7. TradeClaim

| Field | Mô tả |
|-------|--------|
| ClaimNumber, CostType, Amount | Đề nghị chi |
| CampaignId, Status, Notes | |

### 4.8. WhSite (WMS warehouse)

| Field | Mô tả |
|-------|--------|
| Code, Name, Address, IsActive | Kho vật lý |

### 4.9. WhLocation

| Field | Mô tả |
|-------|--------|
| WarehouseId, Code, Type | Vị trí trong kho |

### 4.10. WhStock

| Field | Mô tả |
|-------|--------|
| WarehouseId, Sku, ProductName | |
| OnHand, Reserved, Available | |
| Lot, LocationId | Chi tiết |

### 4.11. GoodsReceipt

| Field | Mô tả |
|-------|--------|
| DocumentNo, WarehouseId, Sku, Qty, Lot | Phiếu nhập |
| Status | Draft/Confirmed |

### 4.12. StockTransfer

| Field | Mô tả |
|-------|--------|
| DocumentNo, From/To Warehouse, Sku, Qty | Chuyển kho |
| Status | Draft/Confirmed |

---

## 5. Quan hệ nghiệp vụ chính (ER logic)

```
Tenant 1──* Distributor 1──* Outlet
                │              │
                │              *── Visit
                │              *── (Route via RouteOutlet)
                *── InventoryBalance
                *── CreditLimit

Tenant 1──* OMS.Order 1──* OrderLine
                │
                *── Fulfillment
                *── Shipment
                *── Return
                *── Exception
                *── Reservation

Tenant 1──* Campaign 1──* Promotion
                │
                *── Claim (spend)
                *── Execution

Tenant 1──* WhSite 1──* WhLocation
                │
                *── WhStock
                *── GoodsReceipt
                *── Transfer (from/to)
```

---

## 6. Mã trạng thái — bảng tra cứu

### OMS OrderStatus
Draft, Submitted, Confirmed, OnHold, Allocated, Processing, PartiallyFulfilled, Fulfilled, Shipped, Delivered, Cancelled, Returned, Closed

### FulfillmentStatus
Pending, Picking, Picked, Packing, Packed, Shipped, Cancelled

### ShipmentStatus
Created, PickedUp, InTransit, OutForDelivery, Delivered, Failed, Returned

### OmsReturnStatus
Requested, Approved, Rejected, Received, Refunded, Closed

### CampaignStatus
Draft, Submitted, UnderReview, Approved, Rejected, Scheduled, Active, Completed, Cancelled

### PromotionStatus
Draft, Active, Expired, Cancelled

### ClaimStatus
Draft, Submitted, UnderReview, Approved, Rejected, Paid, Closed

### StockDocStatus
Draft, Confirmed, Cancelled

---

## 7. Quy tắc chất lượng dữ liệu (Data quality)

| ID | Rule |
|----|------|
| DQ-01 | Mọi business entity có TenantId |
| DQ-02 | Business code unique trong tenant |
| DQ-03 | Số lượng/ tiền không âm trừ khi rule cho phép |
| DQ-04 | Timestamp UTC |
| DQ-05 | Soft-delete NPP/Outlet khi có IsDeleted |
| DQ-06 | Không hard-delete audit |
