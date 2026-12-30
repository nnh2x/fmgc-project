# BRD-06 — WMS (Warehouse Management)

| | |
|---|---|
| **Document** | BRD-WMS-001 |
| **Module** | WMS — `/wms/*`, API `/api/v1/wms` |
| **Priority** | P1 |

---

## 1. Mục tiêu nghiệp vụ

Quản lý **kho vật lý** và **tồn kho**:

- Master **site kho** và **vị trí** (location).
- Theo dõi **on-hand / reserved / available** theo SKU (± lot).
- **Nhập kho** (Goods Receipt) có xác nhận.
- **Chuyển kho** giữa 2 site có duyệt.

**Tách biệt OMS Warehouse:**  
- **WMS site** = kho vận hành tồn thật.  
- **OMS WH ref** = kho dùng allocate/fulfill đơn (có thể map 1-1 sau này).

---

## 2. Actors

| Actor | Việc |
|-------|------|
| Warehouse Manager | Master kho, duyệt transfer |
| WH Operator | GR, adjust stock |
| Inventory Controller | Đối soát tồn |
| OMS Allocator (gián tiếp) | Đọc available (tương lai tích hợp) |

---

## 3. Use Cases

| UC | Tên | Status |
|----|-----|--------|
| UC-WMS-01 | Tạo / list kho | DONE FE |
| UC-WMS-02 | Tạo location | API-ONLY |
| UC-WMS-03 | Xem / upsert tồn | DONE FE |
| UC-WMS-04 | Tạo & confirm GR | API DONE |
| UC-WMS-05 | Tạo & approve transfer | API DONE |
| UC-WMS-06 | Cycle count / FEFO | PLANNED |
| UC-WMS-07 | Serial / expiry full | PLANNED |

---

## 4. Functional Requirements

### 4.1. Warehouse Site

#### FR-WMS-001 — Tạo kho  
**Status:** DONE · FE `/wms/warehouses`

**Bắt buộc:** code, name  
**Tùy chọn:** address  

**Business rules:**
- **BR-WMS-01:** `(TenantId, Code)` unique.
- **BR-WMS-02:** Có cờ IsActive; list mặc định chỉ active.

#### FR-WMS-002 — Danh sách kho  
**Status:** DONE

---

### 4.2. Location

#### FR-WMS-010 — Tạo vị trí trong kho  
**Status:** API-ONLY  

**Fields:** warehouseId, code, type (`STORAGE`, `RECEIVING`, `PICKING`, …)

**BR-WMS-10:** Unique (tenant, warehouseId, code).

---

### 4.3. Stock Balance

#### FR-WMS-020 — Xem tồn  
**Status:** DONE · FE `/wms/stock`  
Filter theo warehouseId (API).

**Chỉ số:**
| Field | Ý nghĩa |
|-------|---------|
| OnHand | Tồn thực tế |
| Reserved | Đã giữ (OMS/khác) |
| Available | OnHand − Reserved |

#### FR-WMS-021 — Upsert tồn  
**Status:** DONE FE  

Tạo mới hoặc adjust delta để đạt onHand mong muốn (theo lot optional).

**Business rules:**
- **BR-WMS-20:** Không cho on-hand âm sau adjust.
- **BR-WMS-21:** Reserve không vượt Available (domain WhStock.Reserve).

---

### 4.4. Goods Receipt (Nhập kho)

#### FR-WMS-030 — Tạo phiếu nhập  
**Status:** API DONE  
documentNo, warehouseId, sku, qty>0, lot optional. Status Draft.

#### FR-WMS-031 — Confirm nhập  
**Status:** API DONE  

- Status → Confirmed  
- Cộng OnHand (tạo stock line nếu chưa có)

**Business rules:**
- **BR-WMS-30:** DocumentNo unique per tenant.
- **BR-WMS-31:** Qty > 0.
- **BR-WMS-32:** Confirm 1 lần (không double post — khuyến nghị idempotent).

---

### 4.5. Stock Transfer

#### FR-WMS-040 — Tạo phiếu chuyển  
**Status:** API DONE  
fromWarehouseId ≠ toWarehouseId, sku, qty>0, documentNo.

#### FR-WMS-041 — Approve transfer  
**Status:** API DONE  

- Trừ on-hand kho nguồn (phải đủ).  
- Cộng on-hand kho đích (tạo nếu thiếu).  
- Status Confirmed.

**Business rules:**
- **BR-WMS-40:** Không chuyển cùng một kho.
- **BR-WMS-41:** Nguồn thiếu hàng → fail `no_stock` / insufficient.
- **BR-WMS-42:** DocumentNo unique.

---

## 5. UI Inventory

| Màn | Path | UI |
|-----|------|-----|
| Kho hàng | `/wms/warehouses` | List + Create |
| Tồn kho | `/wms/stock` | List + Upsert drawer |

---

## 6. Permissions

| Permission | Hành động |
|------------|-----------|
| `WAREHOUSE.WAREHOUSE.VIEW/MANAGE` | Master kho |
| `WAREHOUSE.LOCATION.MANAGE` | Vị trí |
| `WAREHOUSE.INVENTORY.VIEW/ADJUST` | Tồn |
| `WAREHOUSE.GOODS_RECEIPT.CREATE/CONFIRM` | Nhập |
| `WAREHOUSE.TRANSFER.CREATE/APPROVE` | Chuyển |

---

## 7. UAT

| # | Scenario | Expected |
|---|----------|----------|
| 1 | Tạo WH-A, WH-B | List 2 kho |
| 2 | Upsert SKU1 onHand 100 tại A | Available 100 |
| 3 | GR + confirm +50 | OnHand 150 |
| 4 | Transfer 20 A→B approve | A 130, B 20 |
| 5 | Transfer quá tồn | Fail |
| 6 | Transfer A→A | Fail |

---

## 8. Gaps

| Gap | Status |
|-----|--------|
| FE GR / Transfer | API-ONLY |
| Đồng bộ OMS WH ↔ WMS site | PLANNED |
| Lot/expiry FEFO | PARTIAL lot field only |
| Cycle count | PLANNED |
