# BRD-03 — DMS (Distributor Management System)

| | |
|---|---|
| **Document** | BRD-DMS-001 |
| **Module** | DMS — Portal `/dms/*`, API `/api/v1/dms` |
| **Priority** | P0 |

---

## 1. Mục tiêu nghiệp vụ

Số hóa quản lý **kênh phân phối gián tiếp**:

- Master **Nhà phân phối (NPP)** và **Điểm bán (Outlet)**.
- Tổ chức **lực lượng bán hàng hiện trường**: tuyến, viếng thăm.
- Ghi nhận **đơn hàng field (DMS Sales Order)**.
- Theo dõi **tồn kho tại NPP**, **sell-in/sell-out**, **target**, **công nợ**, **trả hàng**.

**Ranh giới:**  
DMS **không** thay OMS fulfill tập trung. Đơn DMS = đơn lấy hàng / đặt qua NPP-field. Đơn OMS = lifecycle kho–giao tập trung.

---

## 2. Actors

| Actor | Nhu cầu chính |
|-------|----------------|
| Distributor Manager | Master NPP, tồn, công nợ |
| Sales Supervisor | Tuyến, duyệt đơn field |
| Sales Rep / Field | Visit, tạo đơn, xem outlet |
| Credit Controller | Hạn mức công nợ |
| Inventory at Dist. | Điều chỉnh tồn NPP |
| Sales Ops | Target / sell-out |

---

## 3. Use Cases

| UC | Tên | Actor | Status |
|----|-----|-------|--------|
| UC-DMS-01 | Quản lý NPP | Dist. Manager | DONE |
| UC-DMS-02 | Quản lý Outlet | Sales Ops | DONE |
| UC-DMS-03 | Quản lý tuyến | Supervisor | DONE |
| UC-DMS-04 | Lập & thực hiện visit | Sales Rep | PARTIAL (API full actions) |
| UC-DMS-05 | Tạo & xử lý đơn field | Sales Rep / Manager | PARTIAL |
| UC-DMS-06 | Xem/điều chỉnh tồn NPP | Inventory | PARTIAL |
| UC-DMS-07 | Ghi sell-in/sell-out | Sales Ops | API-ONLY |
| UC-DMS-08 | Quản lý target | Sales Manager | API-ONLY |
| UC-DMS-09 | Quản lý credit limit | Credit | API-ONLY |
| UC-DMS-10 | Trả hàng DMS | Sales / Credit | API-ONLY |

---

## 4. Functional Requirements

### 4.1. Distributor Master

#### FR-DMS-001 — Danh sách NPP  
**Status:** DONE · FE `/dms/distributors`

Hiển thị danh sách NPP theo tenant, phân trang, tìm kiếm.

**Thông tin hiển thị tối thiểu:** Mã, Tên, Vùng, SĐT, Email, Trạng thái.

#### FR-DMS-002 — Tạo NPP  
**Status:** DONE

**Input bắt buộc:** `code`, `name`  
**Input tùy chọn:** taxCode, phone, email, address, regionCode

**Business rules:**
- **BR-DMS-01:** `(TenantId, Code)` unique.
- **BR-DMS-02:** Code chuẩn hóa (trim/upper tùy implement).
- **BR-DMS-03:** NPP thuộc đúng tenant người tạo.

**Acceptance:**
- [ ] Tạo thành công xuất hiện trong list.
- [ ] Trùng code → lỗi business rõ ràng.
- [ ] Tenant A không thấy NPP tenant B.

#### FR-DMS-003 — Cập nhật NPP  
**Status:** API-ONLY (PATCH)  
Cho phép sửa thông tin liên hệ/địa chỉ/vùng; không đổi tenant.

#### FR-DMS-004 — Ngừng hoạt động NPP  
**Status:** PARTIAL (soft delete / status tùy model)  
NPP ngừng không được chọn cho outlet/đơn mới (rule khuyến nghị — enforce khi siết UAT).

---

### 4.2. Outlet / Customer điểm bán

#### FR-DMS-010 — Danh sách outlet  
**Status:** DONE · FE `/dms/outlets`

#### FR-DMS-011 — Tạo outlet  
**Status:** DONE

**Bắt buộc:** code, name, **distributorId**  
**Tùy chọn:** phone, address, regionCode, areaCode

**Business rules:**
- **BR-DMS-10:** Outlet phải thuộc một NPP cùng tenant.
- **BR-DMS-11:** `(TenantId, Code)` unique.
- **BR-DMS-12:** Không gán outlet sang NPP khác tenant.

#### FR-DMS-012 — Cập nhật outlet  
**Status:** API-ONLY (PATCH)

---

### 4.3. Territory & Route

#### FR-DMS-020 — Danh sách tuyến  
**Status:** DONE · FE `/dms/routes`

#### FR-DMS-021 — Tạo / cập nhật tuyến  
**Status:** DONE create · PATCH API

**Khái niệm:** Tuyến = mã + tên + vùng + tập outlet + (optional) sales rep.

**Business rules:**
- **BR-DMS-20:** Outlet trên tuyến phải cùng tenant.
- **BR-DMS-21:** Một outlet có thể thuộc nhiều tuyến (nếu business cho phép) — hiện tại unique theo route-outlet pair.

#### FR-DMS-022 — Tối ưu tuyến / geo  
**Status:** PLANNED (vision)

---

### 4.4. Visit Management

#### FR-DMS-030 — Lập lịch visit  
**Status:** DONE create · FE list

Tạo visit gắn outlet, sales rep, thời điểm planned.

#### FR-DMS-031 — Check-in visit  
**Status:** API-ONLY  
Ghi nhận bắt đầu thực địa (tương lai: GPS, photo).

#### FR-DMS-032 — Hoàn thành / hủy visit  
**Status:** API-ONLY  
Complete với notes; cancel với lý do.

**Business rules:**
- **BR-DMS-30:** Không complete visit đã cancel.
- **BR-DMS-31:** Visit thuộc tenant + scope sales rep.

#### FR-DMS-033 — Checklist / GPS policy  
**Status:** PLANNED

---

### 4.5. DMS Sales Order (đơn field)

#### FR-DMS-040 — Tạo đơn field  
**Status:** DONE create · FE `/dms/sales-orders`

Đơn gắn outlet/NPP, lines (SKU, qty, price), tổng tiền.

#### FR-DMS-041 — Submit đơn  
**Status:** API-ONLY  
Chuyển trạng thái chờ duyệt / xác nhận.

#### FR-DMS-042 — Approve / Cancel đơn  
**Status:** API-ONLY

**Business rules:**
- **BR-DMS-40:** Chỉ approve đơn đang ở trạng thái cho phép.
- **BR-DMS-41:** Cancel không áp dụng đơn đã hoàn tất giao (nếu có trạng thái closed).
- **BR-DMS-42:** (Khuyến nghị) Kiểm credit trước approve — **PARTIAL/PLANNED** depth.

#### FR-DMS-043 — Pricing phức tạp / tax  
**Status:** PLANNED

---

### 4.6. Inventory tại NPP

#### FR-DMS-050 — Xem tồn  
**Status:** DONE · FE `/dms/inventory`  
On-hand / reserved theo distributor + SKU.

#### FR-DMS-051 — Tạo balance & adjust  
**Status:** DONE create · adjust API  
Điều chỉnh tăng/giảm có kiểm không âm (domain).

**Business rules:**
- **BR-DMS-50:** Unique (tenant, distributor, SKU).
- **BR-DMS-51:** Adjust không làm on-hand < 0.

---

### 4.7. Commercial — Sell-in/out, Target, Credit, Returns

#### FR-DMS-060 — Sell-in / Sell-out transaction  
**Status:** API-ONLY  
Ghi document hướng sell-in hoặc sell-out, qty, giá, nguồn.

#### FR-DMS-061 — Sales target  
**Status:** API-ONLY  
Target theo period, metric, NPP/rep; cập nhật actual.

#### FR-DMS-062 — Credit limit  
**Status:** API-ONLY  
Hạn mức và outstanding theo NPP.

**Business rules:**
- **BR-DMS-60:** Một NPP một credit limit (unique tenant+distributor).
- **BR-DMS-61:** (Khuyến nghị) Chặn đơn vượt available credit — depth PLANNED.

#### FR-DMS-063 — DMS Returns  
**Status:** API-ONLY  
Tạo / submit / approve phiếu trả hàng field.

---

## 5. UI Inventory (DMS)

| Màn | Path | FR | Thao tác UI hiện có |
|-----|------|-----|---------------------|
| NPP | `/dms/distributors` | 001-002 | List, Create drawer |
| Outlet | `/dms/outlets` | 010-011 | List, Create |
| Đơn bán | `/dms/sales-orders` | 040 | List, Create |
| Tuyến | `/dms/routes` | 020-021 | List, Create |
| Visit | `/dms/visits` | 030 | List, Create |
| Tồn NPP | `/dms/inventory` | 050-051 | List, Create |

**Chuẩn UI:** page-container, page-header, base-table, base-drawer, signal store.

---

## 6. Permissions (mẫu)

| Permission | Ý nghĩa |
|------------|---------|
| `DMS.DISTRIBUTOR.VIEW/CREATE/UPDATE/MANAGE` | NPP |
| `DMS.OUTLET.*` | Outlet |
| `DMS.ORDER.*` / sales order perms | Đơn field |
| `DMS.ROUTE.*` | Tuyến |
| `DMS.VISIT.*` | Visit |
| `DMS.INVENTORY.*` | Tồn |
| Commercial perms (sell/target/credit/return) | Theo catalog Auth seed |

Super Admin / `AUTHENTICATION.ADMIN.FULL` bypass.

---

## 7. UAT scenarios

| # | Scenario | Expected |
|---|----------|----------|
| UAT-DMS-01 | Tạo NPP DIST-01 | Thấy trên list |
| UAT-DMS-02 | Tạo outlet thuộc DIST-01 | OK; sai distributor khác tenant → fail |
| UAT-DMS-03 | Tạo tuyến gắn outlet | OK |
| UAT-DMS-04 | Tạo visit | OK trên list |
| UAT-DMS-05 | Tạo đơn field + lines | Tổng tiền đúng |
| UAT-DMS-06 | API submit/approve đơn | Đúng status transition |
| UAT-DMS-07 | Adjust tồn âm | Bị chặn |
| UAT-DMS-08 | User tenant B | Không thấy data tenant A |

---

## 8. Gaps

| Gap | Status |
|-----|--------|
| FE commercial (sell/target/credit/return) | API-ONLY |
| FE nút submit/approve đơn/visit đầy đủ | PARTIAL |
| GPS + checklist visit | PLANNED |
| Credit check cứng khi order | PLANNED |
| Incentive engine | PLANNED |
