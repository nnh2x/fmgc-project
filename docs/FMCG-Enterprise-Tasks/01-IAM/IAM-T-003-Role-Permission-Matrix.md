# IAM-T-003 — Role & Permission Matrix Usable

| | |
|---|---|
| **ID** | IAM-T-003 |
| **Priority** | P0 |
| **Traceability** | FR-IAM-030, FR-IAM-031, UC-IAM-14/15 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Admin quản lý role, gán permission dạng matrix, clone role, xem catalog — đủ để cấu hình phân quyền doanh nghiệp trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Role CRUD + clone + catalog FE cơ bản. |
| **GAP** | Matrix UX group theo module, search, protected system role rõ ràng. |

## 3. Actors

- User Admin
- Security Admin

## 4. Preconditions

- Login Super Admin hoặc USER_ADMIN

## 5. Main Flow

1. List roles + filter system/custom.
2. Create/Edit role (code, name, description).
3. Màn matrix: group permission theo module (IAM/DMS/OMS/TM/WMS).
4. Tick/untick permission → save.
5. Clone role → nhập tên mới → copy permission set.
6. Xem catalog permission read-only.

## 6. Alternate / Exception Flows

- Xóa system role → chặn.
- Clone trùng code → lỗi.
- User không privileged không sửa Super Admin role.

## 7. Business Rules

- **BR-IAM-30** System role protected.
- **BR-IAM-31** Clone copy permissions, unique name/code.
- Permission code chuẩn DOMAIN.RESOURCE.ACTION.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Role.Code | Y | Unique |
| Role.Name | Y |  |
| Permissions[] | Y | Set mã permission |

## 9. Permissions

- `AUTHENTICATION.ROLE.VIEW`
- `AUTHENTICATION.ROLE.MANAGE`
- `AUTHENTICATION.PERMISSION.VIEW`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Role list + detail matrix (checkbox groups).
- Search permission trong matrix.
- Clone dialog.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Admin
- When tạo role SALES_REP + gán DMS.VISIT.*
- Then role lưu đúng set

**AC2**
- Given Admin
- When clone role
- Then role mới đủ permission, code khác

**AC3**
- Given Admin thường
- When xóa SUPER_ADMIN
- Then bị chặn

## 12. Audit & Side Effects

- Audit role.create/update/clone/permission.change.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
