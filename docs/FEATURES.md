# FMCG Project — Catalog kỹ thuật tính năng (As-Is)

> **Tài liệu BA/BRD chi tiết (khuyến nghị đọc trước):** [`ba/00-INDEX.md`](./ba/00-INDEX.md)

| | |
|---|---|
| **Ngày** | 2026-12-30 |
| **Root** | `/Users/huy.ngo/Documents/fmgc-project` |
| **Login dev** | `admin@authentication.local` / `ChangeMe!12345` |
| **BRD / BA** | [`ba/00-INDEX.md`](./ba/00-INDEX.md) |
| **Runbook** | [`run.md`](./run.md) |
| **Module map** | [`../fmcg-dms-portal/MODULES.md`](../fmcg-dms-portal/MODULES.md) |
| **Status** | [`IMPLEMENTATION_STATUS.md`](./IMPLEMENTATION_STATUS.md) |

**Phân biệt:** File này = catalog kỹ thuật API/FE. Bộ `docs/ba/*` = BRD nghiệp vụ (FR, UC, BR, process, data dictionary, traceability).

---

## 1. Tổng quan kiến trúc

```
┌─────────────────────────────────────┐
│  Authentication (Identity / IAM)    │
│  FE :4200 · API :8080 · PG :55432   │
│  Redis :6379                        │
└──────────────────┬──────────────────┘
                   │ JWT (HS256, SigningKey base64)
                   ▼
┌─────────────────────────────────────┐
│  FMCG Portal (Monolith nghiệp vụ)   │
│  FE :4300 · API :8081 · PG :55433   │
│  Modules: DMS · OMS · TM · WMS      │
│  Schemas DB: dms · oms · tws        │
└─────────────────────────────────────┘
```

| Ứng dụng | Path | Vai trò |
|----------|------|---------|
| **Authentication** | `authentication/` | Login, JWT, user/role/permission, tenant, session, MFA, access control |
| **FMCG Portal** | `fmcg-dms-portal/` | Toàn bộ nghiệp vụ DMS/OMS/Trade/WMS + UI admin |

### Ranh giới module nghiệp vụ

| Module | Tên đầy đủ | Có | Không thuộc |
|--------|------------|-----|-------------|
| **DMS** | Distribution Management | NPP, outlet, đơn bán field, tuyến, visit, tồn NPP, commercial | Fulfill tập trung, trade campaign |
| **OMS** | Order Management | Đơn lifecycle, fulfill, ship, return/refund, exception, kho fulfill | Chiến dịch / KM / ngân sách |
| **TM** (`/tms`) | Trade Marketing | Campaign, promotion, budget, POSM, claim, execution | Transport TMS; không phải OMS |
| **WMS** | Warehouse Management | Kho vật lý, tồn, GR, transfer | Kho fulfill OMS (khác vai trò) |
| **Platform** | Portal cross-cutting | Access-context, audit, scopes, permission catalog | — |
| **IAM** | Authentication | Identity & authz master | Nghiệp vụ bán hàng |

---

## 2. Authentication (IAM)

### 2.1. Ứng dụng & URL

| | |
|---|---|
| FE | http://localhost:4200 |
| API | http://localhost:8080 |
| Prefix | `/api/v1` |
| Health | `GET /health` |

### 2.2. FE màn hình

| Màn | Path FE | Mô tả |
|-----|---------|--------|
| Login | `/login` | Đăng nhập email/password |
| Home / Dashboard | `/home` | Trang chủ admin |
| Tài khoản | `/system/user` | CRUD user, invite, roles, unlock, reset password |
| Vai trò | `/system/role` | Role + gán permission, clone role |
| Permission catalog | `/system/permission` | Xem catalog quyền |
| Audit logs | `/system/audit` | Nhật ký audit IAM |

### 2.3. API Auth — `/api/v1/auth`

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| POST | `/auth/login` | Login → access + refresh token | Có |
| POST | `/auth/tenant/login` | Login theo tenant | API |
| POST | `/auth/mfa/verify` | Xác thực MFA | API |
| POST | `/auth/tenant/mfa/verify` | MFA theo tenant | API |
| POST | `/auth/refresh` | Refresh token | Có (interceptor) |
| POST | `/auth/logout` | Logout session | Có |
| POST | `/auth/logout-all` | Logout mọi session | API |
| GET | `/auth/me` | Profile user hiện tại | Có |
| POST | `/auth/switch-tenant` | Đổi tenant context | API |
| POST | `/auth/change-password` | Đổi mật khẩu | API |
| POST | `/auth/forgot-password` | Quên MK | API |
| POST | `/auth/reset-password` | Reset MK bằng token | API |
| POST | `/auth/register` | Đăng ký (nếu bật) | API |
| GET | `/auth/tenants` | Danh sách tenant của user | API |

### 2.4. API Users — `/api/v1/users`

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/users` | List/search users (paged) | Có |
| GET | `/users/me/access-context` | Quyền + roles + tenant context | Có |
| GET | `/users/{id}` | Chi tiết user | Có |
| GET | `/users/{id}/access` | Effective access user | API |
| POST | `/users` | Tạo user (+ AccountType, force password change) | Có |
| POST | `/users/invite` | Mời user (temp password / email flow) | Có |
| PUT | `/users/{id}` | Cập nhật user | Có |
| PUT | `/users/{id}/roles` | Gán roles (chặn self-escalation / privileged) | Có |
| PATCH | `/users/{id}/status` | Active / lock status | Có |
| POST | `/users/{id}/unlock` | Mở khóa | Có |
| POST | `/users/{id}/force-password-change` | Bắt đổi MK lần sau | Có |
| POST | `/users/{id}/reset-password` | Admin reset MK | Có |

### 2.5. API Roles & Permissions — `/api/v1`

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/roles` | List roles | Có |
| GET | `/roles/{id}` | Chi tiết role | Có |
| POST | `/roles` | Tạo role | Có |
| PUT | `/roles/{id}` | Cập nhật role | Có |
| DELETE | `/roles/{id}` | Xóa role | Có |
| POST | `/roles/{id}/permissions` | Gán permissions cho role | Có |
| POST | `/roles/{id}/clone` | Clone role | Có |
| GET | `/permissions` | Permission catalog | Có |
| POST | `/memberships/{id}/roles` | Gán role vào membership | API |
| DELETE | `/memberships/{id}/roles/{roleId}` | Gỡ role membership | API |

### 2.6. API Tenants — `/api/v1/tenants`

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/tenants` | List tenants | API |
| POST | `/tenants` | Tạo tenant | API |
| GET | `/tenants/{id}` | Chi tiết | API |
| PUT | `/tenants/{id}` | Cập nhật | API |
| GET | `/tenants/{id}/members` | Thành viên | API |
| POST | `/tenants/{id}/invitations` | Mời vào tenant | API |
| POST | `/tenants/invitations/accept` | Accept invite | API |
| DELETE | `/tenants/{id}/members/{membershipId}` | Xóa member | API |
| POST | `.../members/{membershipId}/suspend` | Suspend member | API |

### 2.7. API Sessions — `/api/v1/sessions`

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/sessions` | List sessions user | API |
| DELETE | `/sessions/{id}` | Revoke session | API |

### 2.8. API Access Control — `/api/v1/access-control`

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET/POST/DELETE | `.../scopes` | User data scopes | API |
| GET/POST/PUT/DELETE | `.../groups` | Groups + members | API |
| GET/POST/DELETE | `.../overrides` | Permission overrides | API |
| GET/POST | `.../organizations` | Organizations tree | API |
| GET | `.../audit-logs` | Audit IAM | Có (audit screen) |
| GET | `.../effective-access` | Effective access membership | API |

### 2.9. Bảo mật token (dev)

| Setting | Giá trị local |
|---------|----------------|
| Access token | **1440 phút (24h)** |
| Refresh token | **30 ngày** |
| Session | **30 ngày** |
| MFA challenge | **15 phút** |
| Signing | HS256, key **base64** (`Convert.FromBase64String`) |
| Issuer | `authentication.platform` |
| Audience | `authentication.api` (+ portal audiences) |

### 2.10. Bootstrap

| | |
|---|---|
| Admin | `admin@authentication.local` |
| Password | `ChangeMe!12345` |
| System roles | Super Admin + các role nghiệp vụ seed (Retail Manager, Warehouse Manager, …) |

---

## 3. FMCG Portal — chung

### 3.1. Ứng dụng & URL

| | |
|---|---|
| FE | http://localhost:4300 |
| API | http://localhost:8081 |
| Health | `GET /health` |
| DB | Postgres `:55433` — schemas `dms`, `oms`, `tws` |

### 3.2. FE shell (mọi module)

| Thành phần | Mô tả |
|------------|--------|
| Layout | Sider + header + tabbar + content (100dvh) |
| Login | Dùng Auth API qua proxy |
| Preferences | Theme light/dark, primary, font, layout |
| Shared UI | `app-base-table`, `app-base-drawer`, `app-page-header`, … |
| State | NgRx Signal Store per feature |
| Authz | JWT + `RequirePermission` + Super Admin bypass |

### 3.3. Platform API (portal)

Prefix thường gắn dưới `/api/v1/dms` hoặc route platform:

| Method | Path (concept) | Tính năng | FE |
|--------|----------------|-----------|-----|
| GET | `.../me/access-context` hoặc `/access-context` | Context quyền portal | Có |
| GET | audit | Audit portal | Có (`/system/audit`) |
| GET/POST | scopes | User data scope DMS | API |
| GET | permissions | Catalog permission portal | Có (`/system/permission`) |

### 3.4. Hệ thống (FE Portal — proxy Auth)

| Màn FE | Path | Nguồn API |
|--------|------|-----------|
| Tài khoản | `/system/user` | Auth `/users` |
| Vai trò | `/system/role` | Auth `/roles` |
| Quyền hạn | `/system/permission` | Auth + portal catalog |
| Nhật ký | `/system/audit` | Auth/Portal audit |

---

## 4. Module DMS — Distribution

**API prefix:** `/api/v1/dms`  
**FE:** `/dms/*`

### 4.1. FE màn hình

| Màn | Path | Khả năng UI |
|-----|------|-------------|
| Nhà phân phối | `/dms/distributors` | List + tạo (drawer) |
| Điểm bán | `/dms/outlets` | List + tạo |
| Đơn bán | `/dms/sales-orders` | List + tạo / submit / approve (tùy store) |
| Tuyến BH | `/dms/routes` | List + tạo |
| Viếng thăm | `/dms/visits` | List + tạo / check-in / complete |
| Tồn NPP | `/dms/inventory` | List + tạo / adjust |

### 4.2. API Distributors

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/dms/distributors` | List/search paged | Có |
| GET | `/dms/distributors/{id}` | Chi tiết | API |
| POST | `/dms/distributors` | Tạo NPP | Có |
| PATCH | `/dms/distributors/{id}` | Cập nhật | API |

### 4.3. API Outlets

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/dms/outlets` | List paged | Có |
| GET | `/dms/outlets/{id}` | Chi tiết | API |
| POST | `/dms/outlets` | Tạo outlet (gắn distributor) | Có |
| PATCH | `/dms/outlets/{id}` | Cập nhật | API |

### 4.4. API Sales Orders (field / DMS order)

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/dms/sales-orders` | List | Có |
| GET | `/dms/sales-orders/{id}` | Chi tiết + lines | API |
| POST | `/dms/sales-orders` | Tạo đơn | Có |
| POST | `.../submit` | Submit | API/partial |
| POST | `.../approve` | Approve | API/partial |
| POST | `.../cancel` | Cancel | API/partial |

### 4.5. API Routes

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/dms/routes` | List tuyến | Có |
| GET | `/dms/routes/{id}` | Chi tiết + outlets | API |
| POST | `/dms/routes` | Tạo tuyến | Có |
| PATCH | `/dms/routes/{id}` | Cập nhật | API |

### 4.6. API Visits

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/dms/visits` | List | Có |
| GET | `/dms/visits/{id}` | Chi tiết | API |
| POST | `/dms/visits` | Tạo visit | Có |
| POST | `.../check-in` | Check-in | API |
| POST | `.../complete` | Hoàn thành | API |
| POST | `.../cancel` | Hủy | API |

### 4.7. API Inventory (tồn NPP)

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/dms/inventory` | List balances | Có |
| POST | `/dms/inventory` | Tạo balance | Có |
| POST | `.../{id}/adjust` | Điều chỉnh tồn | API |

### 4.8. API Commercial

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET/POST | `/dms/sell-transactions` | Sell-in / sell-out | API |
| GET/POST | `/dms/targets` | Target doanh số | API |
| POST | `/dms/targets/{id}/actual` | Ghi actual | API |
| GET/POST | `/dms/credit` | Hạn mức công nợ NPP | API |
| GET/POST | `/dms/returns` | Trả hàng DMS | API |
| POST | `.../returns/{id}/submit` | Submit return | API |
| POST | `.../returns/{id}/approve` | Approve return | API |

> Commercial đã có API; **chưa** có menu FE riêng (có thể gọi qua API/Postman).

### 4.9. Maturity DMS

| Hạng mục | Mức |
|----------|-----|
| CRUD core entities | ✅ Basic–Solid |
| Data scope filter | ✅ Có (backend) |
| Permission guard | ✅ Có |
| GPS visit / checklist UI | ❌ Chưa full |
| Territory optimize | ❌ Chưa |

---

## 5. Module OMS — Order Management

**API prefix:** `/api/v1/oms`  
**FE:** `/oms/*`

### 5.1. FE màn hình

| Màn | Path | UI |
|-----|------|-----|
| Đơn hàng | `/oms/orders` | List + tạo (lines demo) |
| Vận chuyển | `/oms/shipments` | List + tạo |
| Kho fulfill | `/oms/warehouses` | List + tạo |
| Ngoại lệ đơn | `/oms/exceptions` | List + tạo |

### 5.2. Order lifecycle (API)

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/oms/orders` | List (filter status) | Có |
| GET | `/oms/orders/{id}` | Chi tiết + lines | API |
| POST | `/oms/orders` | Tạo + lines + **idempotencyKey** | Có |
| POST | `.../submit` | Draft → Submitted | API |
| POST | `.../confirm` | → Confirmed | API |
| POST | `.../allocate` | Allocate WH + reservation + Processing | API |
| POST | `.../cancel` | Hủy + release reservation | API |

**Trạng thái domain:**  
`Draft → Submitted → Confirmed → Allocated → Processing → Fulfilled → Shipped → Delivered`  
(+ `OnHold`, `Cancelled`, `Returned`, `Closed`, …)

### 5.3. Fulfillment

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| POST | `/oms/fulfillments` | Tạo fulfillment | API |
| POST | `.../start-picking` | Bắt đầu pick | API |
| POST | `.../complete-picking` | Xong pick | API |
| POST | `.../start-packing` | Bắt đầu pack | API |
| POST | `.../complete-packing` | Xong pack → order Fulfilled | API |

### 5.4. Shipping

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/oms/shipments` | List | Có |
| POST | `/oms/shipments` | Tạo shipment (carrier, tracking) | Có |
| POST | `.../status` | Cập nhật status / POD → Delivered | API |

### 5.5. Returns & refund

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| POST | `/oms/returns` | Tạo return | API |
| POST | `.../approve` | Approve return | API |
| POST | `.../refund` | Refund amount | API |

### 5.6. Exceptions

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/oms/exceptions` | List | Có |
| POST | `/oms/exceptions` | Tạo case | Có |
| POST | `.../resolve` | Resolve | API |

### 5.7. OMS Warehouses (fulfill ref)

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/oms/warehouses` | List | Có |
| POST | `/oms/warehouses` | Tạo WH ref | Có |

### 5.8. E2E đã verify (API)

1. Tạo WH → tạo order + lines  
2. submit → confirm → allocate  
3. fulfillment pick/pack  
4. shipment → Delivered  
5. return → approve → refund  

### 5.9. Maturity OMS

| Hạng mục | Mức |
|----------|-----|
| Happy-path lifecycle | ✅ API E2E |
| Idempotency create | ✅ |
| Inventory reservation | ✅ Basic |
| FE full action buttons (submit/allocate…) | ⚠️ List/create chính; action sâu qua API |
| Pricing engine / split multi-WH | ❌ |

---

## 6. Module Trade Marketing (TM)

**API prefix:** `/api/v1/tms`  
**FE menu:** **Trade Marketing** · path `/tms/*`  
*(Code folder `tms` = Trade Marketing, **không** phải Transport TMS)*

### 6.1. FE màn hình

| Màn | Path | UI |
|-----|------|-----|
| Chiến dịch | `/tms/campaigns` | List + tạo |
| Khuyến mãi | `/tms/promotions` | List + tạo |
| Ngân sách | `/tms/budgets` | List + tạo |

### 6.2. Campaigns

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/tms/campaigns` | List | Có |
| POST | `/tms/campaigns` | Tạo (code, budget, dates, brand) | Có |
| POST | `.../submit` | Submit | API |
| POST | `.../approve` | Approve | API |
| POST | `.../publish` | Publish → Active | API |

**Spend guard:** approve claim có thể `AddSpend` vào campaign (không vượt budget).

### 6.3. Promotions

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/tms/promotions` | List | Có |
| POST | `/tms/promotions` | Tạo (PERCENT/AMOUNT/…) | Có |
| POST | `.../activate` | Kích hoạt | API |

### 6.4. Budgets

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/tms/budgets` | List (period/category) | Có |
| POST | `/tms/budgets` | Tạo ngân sách kỳ | Có |

Domain: `Approved / Committed / Actual / Available`.

### 6.5. POSM / Claims / Execution (API — chưa menu FE)

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET/POST | `/tms/posm` | POSM items + on-hand | API |
| POST | `/tms/claims` | Tạo claim chi phí | API |
| POST | `.../claims/{id}/submit` | Submit claim | API |
| POST | `.../claims/{id}/approve` | Approve (+ spend campaign) | API |
| POST | `/tms/executions` | Task thực thi retail | API |
| POST | `.../executions/{id}/submit` | Submit score/notes | API |

### 6.6. Maturity TM

| Hạng mục | Mức |
|----------|-----|
| Campaign lifecycle API | ✅ |
| Promo / budget core | ✅ |
| Claim ↔ campaign spend | ✅ API |
| FE POSM/Claim/Execution | ❌ Chưa menu |
| Planogram AI / photo compliance | ❌ |

---

## 7. Module WMS — Warehouse

**API prefix:** `/api/v1/wms`  
**FE:** `/wms/*`

### 7.1. FE màn hình

| Màn | Path | UI |
|-----|------|-----|
| Kho hàng | `/wms/warehouses` | List + tạo |
| Tồn kho | `/wms/stock` | List + upsert |

### 7.2. Warehouses & locations

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/wms/warehouses` | List sites | Có |
| POST | `/wms/warehouses` | Tạo site | Có |
| POST | `/wms/locations` | Tạo location (STORAGE/…) | API |

### 7.3. Stock

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| GET | `/wms/stock` | List (filter warehouseId) | Có |
| POST | `/wms/stock` | Upsert on-hand / lot | Có |

Domain: `OnHand`, `Reserved`, `Available`.

### 7.4. Goods receipt & transfer

| Method | Path | Tính năng | FE |
|--------|------|-----------|-----|
| POST | `/wms/goods-receipts` | Tạo phiếu nhập | API |
| POST | `.../confirm` | Confirm → cộng tồn | API |
| POST | `/wms/transfers` | Tạo chuyển kho | API |
| POST | `.../approve` | Approve → trừ nguồn / cộng đích | API |

### 7.5. Maturity WMS

| Hạng mục | Mức |
|----------|-----|
| WH + stock basic | ✅ |
| GR / transfer API | ✅ |
| FE GR/transfer screens | ❌ |
| Cycle count / FEFO advanced | ❌ |

---

## 8. Shared platform & cross-cutting

| Tính năng | Nơi | Mô tả |
|-----------|-----|--------|
| JWT validate | Portal + Auth | Cùng issuer/signing key (base64) |
| Tenant middleware | Portal | `tid` claim + `X-Tenant-Id` |
| Permission attribute | Portal | `[RequirePermission("...")]` |
| Super Admin | Portal/Auth | Bypass permission checks |
| Exception middleware | Portal | Map domain → HTTP JSON |
| Serilog | Both APIs | Console structured logs |
| CORS | Both | Local FE origins |
| Health checks | Both | `/health` + Postgres |
| EF migrations | Portal | Apply on startup (config) |
| Docker compose Auth full | Auth | PG+Redis+API+FE nginx |
| Docker PG Portal | Portal | Postgres only |
| Base Table UX | Portal FE | Toolbar, resize col, settings, filter, pagination, a11y |
| Design tokens / dark mode | Portal FE | PreferencesStore |

---

## 9. Ma trận FE vs API (tóm tắt)

| Khu vực | API | FE list/create | FE full workflow |
|---------|-----|----------------|------------------|
| Auth login/session | ✅ | ✅ | ✅ |
| Users / roles | ✅ | ✅ | ✅ phần lớn |
| Tenants / groups / orgs | ✅ | ⚠️ | API-heavy |
| DMS core 6 màn | ✅ | ✅ | ⚠️ actions sâu API |
| DMS commercial | ✅ | ❌ menu | API |
| OMS order E2E | ✅ | ✅ list/create | ⚠️ actions API |
| OMS fulfill/return | ✅ | ❌ | API |
| TM campaign/promo/budget | ✅ | ✅ | ⚠️ approve/publish API |
| TM POSM/claim/exec | ✅ | ❌ | API |
| WMS WH/stock | ✅ | ✅ | ✅ basic |
| WMS GR/transfer | ✅ | ❌ | API |

**Chú thích:**  
✅ Done · ⚠️ Partial · ❌ Chưa có UI

---

## 10. Ports & credentials

| Port | Service |
|------|---------|
| 4200 | Auth Admin FE |
| 8080 | Auth API |
| 55432 | Auth Postgres |
| 6379 | Auth Redis |
| 4300 | Portal FE |
| 8081 | Portal API |
| 55433 | Portal Postgres |

| Login | |
|-------|--|
| Email | `admin@authentication.local` |
| Password | `ChangeMe!12345` |

---

## 11. Cấu trúc thư mục chính

```
fmgc-project/
├── authentication/
│   ├── authentication-admin-be/     # .NET Auth API
│   ├── authentication-admin-fe/     # Angular Auth Admin
│   └── docker-compose.yml           # full Auth stack
├── fmcg-dms-portal/
│   ├── fmcg-dms-portal-be/          # Monolith API (DMS|OMS|TM|WMS)
│   ├── fmcg-dms-portal-fe/          # Monolith FE
│   ├── MODULES.md
│   └── README.md
└── docs/
    ├── FEATURES.md                  # (file này)
    ├── run.md
    ├── IMPLEMENTATION_STATUS.md
    └── enterprise-retail-ai-authorization-update.md
```

### Portal BE modules

```
Domain/Modules/{Dms,Oms,Tms,Wms}
Application/Modules/{Dms,Oms,Tms,Wms,Platform}
Infrastructure/Modules/{Dms,Oms,Tms,Wms,Platform}
Api/Controllers/{Dms,Oms,Tms,Wms,Platform}
```

### Portal FE features

```
features/{dms,oms,tms,wms,system,auth,layout}/...
  components/ · services/ · models/ · store/ · *.routes.ts
```

---

## 12. E2E smoke gợi ý

### Auth
1. Login FE `:4200` hoặc curl login  
2. Mở Users / Roles  

### Portal
1. Login FE `:4300`  
2. DMS: tạo NPP → outlet  
3. OMS: tạo WH fulfill → order (API full lifecycle nếu cần)  
4. Trade: tạo campaign / promo / budget  
5. WMS: tạo kho → upsert stock  

### API one-liner

```bash
# login
curl -s -X POST http://127.0.0.1:8080/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@authentication.local","password":"ChangeMe!12345"}'
```

---

## 13. Chưa làm / ngoài scope hiện tại

- AI agents / BI full modules  
- Transport TMS thật (routing xe)  
- Event bus DMS order → OMS auto  
- Pricing engine phức tạp, multi-warehouse split  
- Planogram AI compliance photo  
- GPS visit policy UI  
- Bulk import/export  
- FE đầy đủ cho mọi action API (commercial, fulfill steps, GR/transfer, claims…)  
- Production hardening (secrets, HTTPS, key rotation UI)

---

## 14. Liên kết nhanh

| Doc | Nội dung |
|-----|----------|
| [`run.md`](./run.md) | Lệnh chạy local |
| [`MODULES.md`](../fmcg-dms-portal/MODULES.md) | Ranh giới folder module |
| [`IMPLEMENTATION_STATUS.md`](./IMPLEMENTATION_STATUS.md) | Status ngắn |
| [`enterprise-retail-ai-authorization-update.md`](./enterprise-retail-ai-authorization-update.md) | Spec sản phẩm gốc |
| `fmcg-dms-portal-fe/role/AI_CODEGEN_ROLE.md` | Chuẩn gen FE |
