# BRD-01 — Business Requirements Document (Tổng thể)

| Mục | Giá trị |
|-----|---------|
| **Document ID** | BRD-FMCG-PLATFORM-001 |
| **Version** | 1.0 |
| **Date** | 2026-12-30 |
| **Owner** | Product / BA |
| **System name** | FMCG Retail Platform (Authentication + Portal Monolith) |
| **Baseline** | Implemented codebase as of 2026-12-30 |

---

## 1. Executive Summary

Doanh nghiệp FMCG / bán lẻ hiện đại cần một nền tảng số để:

1. **Quản lý danh tính & phân quyền** thống nhất (một lần đăng nhập, nhiều module).
2. **Quản lý kênh phân phối** (DMS): NPP, điểm bán, tuyến, viếng thăm, đơn field, tồn & công nợ.
3. **Quản lý đơn tập trung** (OMS): tiếp nhận → phân bổ → soạn hàng → giao → trả/hoàn.
4. **Trade Marketing**: chiến dịch, khuyến mãi, ngân sách, thực thi & claim.
5. **Kho** (WMS): master kho, tồn, nhập, chuyển kho.

**Giải pháp hiện tại (As-Is)** gồm hai ứng dụng:

| Hệ thống | Chức năng kinh doanh |
|----------|----------------------|
| **Authentication** | Xác thực, phiên, MFA, user/role/permission, tenant, audit IAM |
| **FMCG Portal (monolith)** | Toàn bộ nghiệp vụ DMS + OMS + Trade Marketing + WMS trên một portal |

Người dùng đăng nhập qua Authentication, nhận JWT, dùng Portal để thao tác nghiệp vụ. Portal **không** tự cấp identity; chỉ **xác thực JWT** và **kiểm permission + tenant**.

---

## 2. Business Context & Problem Statement

### 2.1. Bối cảnh

- Hệ thống phân phối FMCG có nhiều vai trò: nội bộ, NPP, sales field, kho, trade marketing.
- Dữ liệu phải **cô lập theo tenant** (nhà sản xuất / brand owner / multi-company).
- Quyền không chỉ “vào module” mà còn **phạm vi dữ liệu** (vùng, NPP, kho…).
- Cần audit hành vi nhạy cảm (tạo user, duyệt đơn, refund…).

### 2.2. Vấn đề cần giải quyết

| # | Vấn đề kinh doanh | Hệ quả nếu không có hệ thống |
|---|-------------------|------------------------------|
| P1 | Quản lý tài khoản rời rạc | Rủi ro bảo mật, khó thu hồi quyền |
| P2 | Master NPP/outlet/tuyến trên Excel | Sai dữ liệu, chậm cập nhật |
| P3 | Đơn hàng không có lifecycle chuẩn | Mất đơn, giao trễ, khó tra soát |
| P4 | Trade campaign / budget không kiểm soát | Vượt ngân sách, KM chồng chéo |
| P5 | Tồn kho không realtime | Bán quá tồn, chênh lệch kiểm kê |

### 2.3. Mục tiêu kinh doanh (Business Goals)

| ID | Mục tiêu | KPI gợi ý |
|----|----------|-----------|
| G1 | Một identity cho mọi module | 100% module dùng JWT Auth |
| G2 | Vận hành DMS số hóa master + field | % NPP/outlet trên hệ thống |
| G3 | Chuẩn hóa vòng đời đơn OMS | Lead time order→deliver |
| G4 | Kiểm soát ngân sách trade | % campaign trong budget |
| G5 | Minh bạch tồn kho | Độ lệch kiểm kê |

---

## 3. Stakeholders

| Nhóm | Quan tâm | Ảnh hưởng |
|------|----------|-----------|
| Ban lãnh đạo thương mại | Doanh số, coverage outlet | Cao |
| IT / Security | IAM, audit, tenant isolation | Cao |
| Sales / Field force | Tuyến, visit, đơn field | Cao |
| Order / CS | OMS, exception, return | Cao |
| Trade Marketing | Campaign, promo, budget | Trung bình–Cao |
| Warehouse | Nhập xuất tồn | Cao |
| Finance / Credit | Công nợ, refund | Trung bình |
| Auditor | Nhật ký, không sửa dữ liệu | Trung bình |

---

## 4. Scope

### 4.1. In scope (release hiện tại — đã build)

| Miền | In scope |
|------|----------|
| IAM | Login/logout/refresh, MFA API, user CRUD/invite, role/permission, clone role, unlock/reset password, force change password, sessions, tenants, groups/scopes/overrides API, audit |
| DMS | Distributor, outlet, sales order field, route, visit, inventory NPP, sell-in/out, target, credit, DMS returns (API) |
| OMS | Order + lines + idempotency, submit/confirm/allocate/cancel, fulfillment pick/pack, shipment/POD, return/refund, exception, WH fulfill ref |
| Trade | Campaign lifecycle, promotion, budget, POSM, claim, retail execution (API) |
| WMS | Warehouse site, location, stock upsert, goods receipt confirm, stock transfer approve |
| Portal UX | Monolith FE: menu DMS/OMS/Trade/WMS/System; list+create theo shared UI; theme/preferences |

### 4.2. Out of scope (vision — chưa build)

| Miền | Out |
|------|-----|
| AI Platform | Agents, prompts, KB, guardrails |
| Retail POS | POS transaction, loyalty |
| BI | Dashboard analytics nâng cao, scheduled reports |
| Transport TMS | Điều phối xe / route optimization logistics |
| Integration hub | Webhook marketplace, iPaaS |
| Mobile native | App field GPS full policy |

### 4.3. Giả định (Assumptions)

| ID | Giả định |
|----|----------|
| A1 | Mỗi công ty vận hành = 1 **Tenant** |
| A2 | Backend là nguồn sự thật phân quyền; FE chỉ ẩn/hiện UX |
| A3 | Môi trường local/dev dùng password bootstrap; production phải đổi |
| A4 | OMS và DMS order là **hai luồng đơn khác nhau** (field vs centralized) |
| A5 | Trade Marketing path kỹ thuật `/tms` ≠ Transport Management |

### 4.4. Ràng buộc (Constraints)

| ID | Ràng buộc |
|----|-----------|
| C1 | Auth và Portal tách process; chung JWT signing |
| C2 | Portal monolith 1 DB multi-schema |
| C3 | Default deny permission |
| C4 | Không self-elevation role/permission |

---

## 5. Success Criteria (Acceptance tổng)

| # | Tiêu chí | Cách đo |
|---|----------|---------|
| S1 | User login nhận JWT và gọi Portal API thành công | UAT login + API 200 |
| S2 | User thiếu permission bị 403 | Security test |
| S3 | Cross-tenant data không đọc được | IDOR test |
| S4 | Tạo NPP/outlet/order trên Portal FE | UAT màn hình |
| S5 | OMS happy path API: create→deliver→refund | E2E script |
| S6 | Campaign không chi vượt budget khi approve claim | Unit/API test |

---

## 6. Personas & quyền sử dụng chính

### 6.1. Super Admin

- Toàn quyền bootstrap, quản lý user/role, bypass permission business (dev/local).
- **BR:** Không dùng Super Admin cho thao tác nghiệp vụ hàng ngày ở production.

### 6.2. Sales Representative (DMS)

- Xem outlet/tuyến được giao, tạo visit, tạo đơn field, xem tồn NPP trong scope.
- **Không:** Duyệt refund OMS lớn, publish campaign toàn quốc (trừ khi được gán).

### 6.3. Order Operator (OMS)

- Tạo/xử lý đơn OMS, allocate, theo dõi shipment, mở exception.
- **Không:** Sửa master NPP ngoài scope; sửa budget trade.

### 6.4. Trade Marketing Executive

- Tạo campaign/promo/budget draft, submit; xem POSM/execution.
- **Không:** Approve campaign nếu chưa có quyền APPROVE; không fulfill đơn OMS.

### 6.5. Warehouse Operator

- Tạo GR, confirm nhập, transfer, xem/adjust stock.
- **Không:** Publish promotion.

---

## 7. Business Rules chung (toàn platform)

| ID | Rule | Enforce |
|----|------|---------|
| **BR-01** | Mọi API nghiệp vụ yêu cầu JWT hợp lệ | Auth middleware |
| **BR-02** | Mọi bản ghi nghiệp vụ gắn `TenantId`; query luôn filter tenant | Backend |
| **BR-03** | Thiếu permission → 403; không leak existence cross-tenant | Backend |
| **BR-04** | User không tự gán role đặc quyền cho mình | Auth privileged guard |
| **BR-05** | Hành động nhạy cảm ghi audit (tối thiểu IAM) | Audit log |
| **BR-06** | FE không phải nguồn phân quyền | Design principle |
| **BR-07** | Default deny | Permission catalog |
| **BR-08** | Token hết hạn → refresh hoặc login lại | FE interceptor + Auth |

---

## 8. Non-Functional Requirements

| ID | Hạng mục | Yêu cầu | Status |
|----|----------|---------|--------|
| **NFR-01** | Bảo mật | JWT HS256, HTTPS production, secure cookie flag | PARTIAL (dev HTTP) |
| **NFR-02** | Hiệu năng list | Phân trang server-side các list chính | DONE (API paged) |
| **NFR-03** | Khả dụng local | Health check `/health` | DONE |
| **NFR-04** | Auditability | Audit IAM; portal audit entries | PARTIAL |
| **NFR-05** | UX nhất quán | Shared table/drawer/page shell | DONE |
| **NFR-06** | Đa ngôn ngữ | Mặc định vi-VN | PARTIAL |
| **NFR-07** | Token lifetime dev | Access 24h, refresh 30d (config) | DONE local |
| **NFR-08** | Multi-tenant isolation | Bắt buộc | DONE core |
| **NFR-09** | Observability | Serilog console | PARTIAL |
| **NFR-10** | Deploy | Docker Auth full; Portal PG docker + process API/FE | DONE local |

---

## 9. System Context (Business view)

**Actors bên ngoài**

- Nhân viên nội bộ (web admin/portal)
- (Tương lai) Mobile field, NPP portal, POS, 3PL

**Hệ thống**

1. **Authentication Service** — Identity Provider nội bộ
2. **FMCG Portal** — Ứng dụng nghiệp vụ monolith
3. **PostgreSQL Auth** — User, role, session…
4. **PostgreSQL Portal** — Dữ liệu DMS/OMS/TM/WMS
5. **Redis** — Session/cache Auth

**Luồng tin cậy**

```
User → Portal FE → (proxy) Auth API (login)
                 → Portal API (Bearer JWT) → DB Portal
```

---

## 10. Glossary (thuật ngữ)

| Thuật ngữ | Định nghĩa nghiệp vụ |
|-----------|----------------------|
| **Tenant** | Đơn vị cô lập dữ liệu (thường = công ty / brand owner) |
| **NPP / Distributor** | Nhà phân phối |
| **Outlet** | Điểm bán / khách hàng kênh truyền thống |
| **Tuyến (Route)** | Tập outlet + sales rep theo lịch |
| **Visit** | Lượt viếng thăm outlet |
| **Sell-in** | Hàng NPP nhập từ NSX |
| **Sell-out** | Hàng bán ra từ NPP/outlet |
| **OMS Order** | Đơn tập trung (khác đơn field DMS) |
| **Allocate** | Gán kho & giữ chỗ tồn cho đơn |
| **Fulfillment** | Phiếu soạn hàng (pick/pack) |
| **POD** | Proof of Delivery |
| **Campaign** | Chiến dịch trade |
| **Promotion** | Cơ chế KM (%, amount, BXGY…) |
| **Trade Budget** | Ngân sách trade theo kỳ/category |
| **POSM** | Point-of-sales material |
| **Claim** | Đề nghị thanh toán chi phí trade |
| **GR** | Goods Receipt — phiếu nhập kho |
| **Data Scope** | Giới hạn dữ liệu theo vùng/NPP/kho… |

---

## 11. Document approval (placeholder)

| Vai trò | Họ tên | Ngày | Ký |
|---------|--------|------|-----|
| Product Owner | | | |
| BA | | | |
| Tech Lead | | | |
| Security | | | |

---

## 12. Lịch sử thay đổi

| Ver | Ngày | Mô tả |
|-----|------|--------|
| 1.0 | 2026-12-30 | Baseline BRD theo codebase implemented |
