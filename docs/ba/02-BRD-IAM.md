# BRD-02 — IAM / Authentication & Access Management

| | |
|---|---|
| **Document** | BRD-IAM-001 |
| **Module** | Authentication (`authentication/`) |
| **Priority** | P0 — nền tảng bắt buộc |

---

## 1. Mục tiêu nghiệp vụ

Cung cấp **một nguồn danh tính** và **khung phân quyền** cho toàn hệ sinh thái FMCG:

- Xác thực người dùng (Authentication).
- Quản lý tài khoản, vai trò, quyền, phạm vi dữ liệu.
- Cấp JWT để các hệ nghiệp vụ (Portal) ủy thác tin cậy.
- Ghi nhận audit các thao tác nhạy cảm.

**Không** thuộc IAM: nghiệp vụ bán hàng, đơn, kho, campaign.

---

## 2. Actors & Use Cases

### 2.1. Actors

| Actor | Mô tả |
|-------|--------|
| Guest | Chưa đăng nhập |
| End User | Đã có tài khoản, dùng Portal/Auth FE |
| User Admin | Quản lý user trong tenant |
| Security Admin / Super Admin | Cấu hình role, unlock, reset |
| Auditor | Xem audit, không sửa master |

### 2.2. Use Case catalog

| UC | Tên | Actor chính | Priority | Status |
|----|-----|-------------|----------|--------|
| **UC-IAM-01** | Đăng nhập | End User | P0 | DONE |
| **UC-IAM-02** | Đăng xuất / đăng xuất mọi thiết bị | End User | P0 | DONE |
| **UC-IAM-03** | Làm mới phiên (refresh token) | System/FE | P0 | DONE |
| **UC-IAM-04** | Xác thực MFA | End User | P1 | API-ONLY |
| **UC-IAM-05** | Đổi mật khẩu | End User | P0 | API-ONLY / partial FE |
| **UC-IAM-06** | Quên / reset mật khẩu | End User | P1 | API-ONLY |
| **UC-IAM-07** | Xem / quản lý danh sách user | User Admin | P0 | DONE |
| **UC-IAM-08** | Tạo user trực tiếp | User Admin | P0 | DONE |
| **UC-IAM-09** | Mời user (invite) | User Admin | P0 | DONE |
| **UC-IAM-10** | Gán / thu hồi role | User Admin | P0 | DONE |
| **UC-IAM-11** | Khóa / mở khóa / đổi status | User Admin | P0 | DONE |
| **UC-IAM-12** | Bắt buộc đổi MK | User Admin | P0 | DONE |
| **UC-IAM-13** | Admin reset password | User Admin | P0 | DONE |
| **UC-IAM-14** | Quản lý role & permission matrix | User Admin | P0 | DONE |
| **UC-IAM-15** | Clone role | User Admin | P1 | DONE |
| **UC-IAM-16** | Xem access-context (effective) | End User / App | P0 | DONE |
| **UC-IAM-17** | Quản lý session | End User / Admin | P1 | API-ONLY |
| **UC-IAM-18** | Quản lý tenant & invitation | Tenant Admin | P1 | API-ONLY |
| **UC-IAM-19** | Data scope / group / override | Security Admin | P1 | API-ONLY |
| **UC-IAM-20** | Xem audit log | Auditor | P0 | DONE (FE) |

---

## 3. Functional Requirements chi tiết

### 3.1. Đăng nhập & phiên

#### FR-IAM-001 — Login bằng email/password  
**Status:** DONE  

**Mô tả:**  
Người dùng nhập email + mật khẩu. Hệ thống xác thực credential, tạo session, cấp **access token** (JWT) và **refresh token**.

**Precondition:** User tồn tại, không bị lock (hoặc cho phép unlock flow).  

**Main flow:**
1. User mở màn Login (Auth FE `:4200` hoặc Portal FE `:4300`).
2. Nhập email, password, Submit.
3. Hệ thống validate input (email format, password not empty).
4. Kiểm tra user + password hash.
5. Nếu OK: tạo session, phát hành token pair.
6. Trả về profile tối thiểu + tokens (hoặc set cookie refresh tùy config).
7. FE lưu access token, điều hướng home.

**Alternate:**
- Sai MK → thông báo lỗi chung (không tiết lộ user tồn tại hay không — khuyến nghị).
- User locked → thông báo bị khóa, hướng dẫn admin.
- MFA bật → trả `requiresMfa` + mfaToken; chuyển UC-IAM-04.

**Business rules:**
- **BR-IAM-01:** Access token có TTL cấu hình (local 24h).
- **BR-IAM-02:** Refresh token TTL dài hơn access (local 30 ngày).
- **BR-IAM-03:** Password policy tối thiểu theo cấu hình Auth.

**Acceptance:**
- [ ] Login đúng → `success=true` + accessToken.
- [ ] Login sai → không cấp token.
- [ ] Token decode được `sub`, `tid`, `perm`/`role` claims cần thiết cho Portal.

#### FR-IAM-002 — Refresh token  
**Status:** DONE  

FE/API client dùng refresh để lấy access mới khi hết hạn, không bắt user gõ lại password mỗi lần access hết hạn (trong TTL refresh).

**Acceptance:** Refresh hợp lệ → access mới; refresh revoke/hết hạn → 401.

#### FR-IAM-003 — Logout  
**Status:** DONE  

Hủy session/refresh hiện tại. **Logout-all** hủy mọi session của user.

#### FR-IAM-004 — MFA verify  
**Status:** API-ONLY  

Sau login, nếu bật MFA, user nhập OTP/challenge trong thời gian MFA challenge (local 15 phút).

---

### 3.2. Quản lý tài khoản (User Directory)

#### FR-IAM-010 — Danh sách & tìm user  
**Status:** DONE  

Admin xem danh sách user phân trang, tìm theo email/tên, lọc status.

**UI:** `/system/user` (Auth FE & Portal FE).

**Acceptance:**
- [ ] Phân trang.
- [ ] Không hiển thị password/hash.

#### FR-IAM-011 — Tạo user  
**Status:** DONE  

**Fields nghiệp vụ (tối thiểu):**
- Email (unique)
- Họ tên / display name
- Account Type (INTERNAL, …)
- (Optional) gán role ban đầu
- Force password change (flag)
- Trạng thái kích hoạt

**Main flow:**
1. Admin mở form tạo user.
2. Nhập thông tin bắt buộc.
3. Hệ thống tạo user + membership tenant (nếu apply).
4. Gán role nếu có (kiểm privileged).
5. Audit “user.created”.

**Business rules:**
- **BR-IAM-10:** Email unique trong hệ thống/tenant theo policy.
- **BR-IAM-11:** Không cho tạo user với role cao hơn quyền người tạo (privileged guard).
- **BR-IAM-12:** Account Type ≠ Role.

#### FR-IAM-012 — Invite user  
**Status:** DONE  

Mời user chưa có password chính thức: tạo invitation / temporary password flow; user phải đổi MK khi vào (nếu force).

#### FR-IAM-013 — Cập nhật user & status  
**Status:** DONE  

Sửa profile; đổi status active/inactive/locked.

#### FR-IAM-014 — Gán role cho user  
**Status:** DONE  

**Business rules:**
- **BR-IAM-20:** Cấm self-escalation.
- **BR-IAM-21:** Gán Super Admin / privileged role chỉ Super Admin.

#### FR-IAM-015 — Unlock  
**Status:** DONE  
Mở khóa user bị lock do sai MK nhiều lần / admin lock.

#### FR-IAM-016 — Force password change  
**Status:** DONE  
Đánh dấu user phải đổi MK ở lần đăng nhập/đổi MK tiếp theo.

#### FR-IAM-017 — Admin reset password  
**Status:** DONE  
Admin đặt lại MK (tạm); khuyến nghị force change.

#### FR-IAM-018 — Access context  
**Status:** DONE  

`GET .../me/access-context` trả về roles, permissions, tenant — Portal/FE dùng để render menu & guard UX.

---

### 3.3. Role & Permission

#### FR-IAM-030 — Role catalog CRUD  
**Status:** DONE  

Tạo/sửa/xóa role; gán tập permission; clone role.

**UI:** `/system/role`.

**Business rules:**
- **BR-IAM-30:** System role có thể protected (không xóa).
- **BR-IAM-31:** Clone copy permission set, tên mới unique.

#### FR-IAM-031 — Permission catalog  
**Status:** DONE  

Danh mục permission dạng `DOMAIN.RESOURCE.ACTION` (vd `DMS.OUTLET.UPDATE`, `OMS.ORDER.ALLOCATE`).

**UI:** `/system/permission` (xem).

**Business rules:**
- **BR-IAM-40:** Permission là atomic action; Role là nhóm permission.
- **BR-IAM-41:** Portal enforce cùng mã permission trong JWT claim `perm`.

---

### 3.4. Tenant, Session, Access Control nâng cao

#### FR-IAM-050 — Tenant management  
**Status:** API-ONLY  

CRUD tenant, members, invitation accept/suspend.

#### FR-IAM-051 — Sessions  
**Status:** API-ONLY  

List / revoke session.

#### FR-IAM-052 — Data scopes  
**Status:** API-ONLY  

Gán scope (region/distributor/…) cho membership.

#### FR-IAM-053 — Groups  
**Status:** API-ONLY  

Nhóm user trong tenant + members.

#### FR-IAM-054 — Permission overrides  
**Status:** API-ONLY  

Allow/deny permission lẻ ngoài role.

#### FR-IAM-055 — Organizations  
**Status:** API-ONLY  

Cây tổ chức phục vụ scope/ABAC.

#### FR-IAM-056 — Audit logs  
**Status:** DONE (FE list)  

Xem nhật ký: ai làm gì, khi nào, trên resource nào.

**UI:** `/system/audit`.

---

## 4. Màn hình FE (Auth Admin)

| Màn | Path | FR liên quan | Mô tả BA |
|-----|------|--------------|----------|
| Login | `/login` | FR-IAM-001 | Form email/password |
| Home | `/home` | — | Landing sau login |
| Users | `/system/user` | FR-IAM-010…017 | Directory + actions |
| Roles | `/system/role` | FR-IAM-030 | Role matrix |
| Permissions | `/system/permission` | FR-IAM-031 | Catalog read-only UX |
| Audit | `/system/audit` | FR-IAM-056 | Nhật ký |

Portal FE tái sử dụng các màn system tương tự (proxy Auth).

---

## 5. API map (nghiệp vụ)

Xem chi tiết path trong [`../FEATURES.md`](../FEATURES.md) §2.  
Tóm tắt nhóm:

| Nhóm | Prefix |
|------|--------|
| Auth | `/api/v1/auth/*` |
| Users | `/api/v1/users/*` |
| Roles/Permissions | `/api/v1/roles`, `/permissions` |
| Tenants | `/api/v1/tenants/*` |
| Sessions | `/api/v1/sessions/*` |
| Access control | `/api/v1/access-control/*` |

---

## 6. Data (nghiệp vụ)

| Thực thể | Mô tả |
|----------|--------|
| User | Tài khoản đăng nhập |
| Tenant | Đơn vị cô lập |
| Membership | User thuộc tenant |
| Role | Nhóm permission |
| Permission | Hành động atomic |
| RolePermission | Quan hệ N-N |
| Session / RefreshToken | Phiên |
| Invitation | Lời mời |
| UserDataScope | Phạm vi dữ liệu |
| Group / GroupMember | Nhóm |
| PermissionOverride | Ghi đè |
| Organization | Đơn vị tổ chức |
| AuditLog | Nhật ký |

Chi tiết field: [`08-DATA-DICTIONARY.md`](./08-DATA-DICTIONARY.md).

---

## 7. Non-functional riêng IAM

| ID | Yêu cầu |
|----|---------|
| NFR-IAM-01 | Không log password/token full |
| NFR-IAM-02 | Rate limit login (khuyến nghị production) |
| NFR-IAM-03 | Secure cookie khi HTTPS |
| NFR-IAM-04 | Key rotation support (`PreviousSigningKeys`) |

---

## 8. UAT scenarios (mẫu)

| # | Scenario | Expected |
|---|----------|----------|
| UAT-IAM-01 | Admin login | Vào home, có token |
| UAT-IAM-02 | Tạo user + gán role Sales | User login được, thấy permission sales |
| UAT-IAM-03 | User thường cố gán Super Admin | Bị từ chối |
| UAT-IAM-04 | Lock user → login | Thất bại; unlock → OK |
| UAT-IAM-05 | Invite user | Nhận temp / force change |
| UAT-IAM-06 | Clone role | Role mới đủ permission |
| UAT-IAM-07 | Portal gọi API với token | 200 nếu đúng perm; 403 nếu thiếu |

---

## 9. Gaps so với vision

| Gap | Mô tả | Status |
|-----|--------|--------|
| UI MFA full | Challenge UX | API-ONLY |
| UI Tenant admin | Quản lý tenant trên FE | API-ONLY |
| UI Scope matrix | Gán scope trực quan | API-ONLY |
| Approval delegation | Ủy quyền duyệt | PLANNED |
| Bulk import user | CSV | PLANNED |
