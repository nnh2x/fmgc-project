# IAM-T-001 — Full User Lifecycle Management

| | |
|---|---|
| **ID** | IAM-T-001 |
| **Priority** | P0 |
| **Traceability** | FR-IAM-010→017, UC-IAM-07→13, BP-01 |
| **Status** | TO-BE (nâng cấp baseline DONE list/create) |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

User Admin quản lý vòng đời tài khoản end-to-end trên UI: list/filter, create, invite, update, assign role, lock/unlock, force password change, admin reset password — không cần API tool.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | List/create/invite/unlock/reset/force/role đã có API+FE cơ bản. |
| **GAP** | Filter sâu, confirmation UX, scope gán kèm create, audit UI chi tiết. |

## 3. Actors

- User Admin
- Security Admin
- End User

## 4. Preconditions

- Đã login đúng tenant
- Có permission quản lý user

## 5. Main Flow

1. Vào màn Users, xem list paged + filter status/role/keyword.
2. Create User: email, displayName, accountType, optional roles, forcePasswordChange.
3. Hoặc Invite User (temp credential / invitation).
4. Hệ thống tạo user + membership + audit.
5. Assign/remove roles (privileged guard).
6. Lock / Unlock / change status.
7. Force password change / Admin reset password + confirmation.
8. End User login; nếu force change → bắt đổi MK trước khi vào app.

## 6. Alternate / Exception Flows

- Email trùng → lỗi field-level.
- Self-escalation / gán Super Admin không đủ quyền → 403 + audit.
- User locked không login được.
- Không hard-delete user đã có giao dịch (soft deactivate).

## 7. Business Rules

- **BR-IAM-10** Email unique theo policy.
- **BR-IAM-11** Không gán role vượt quyền người tạo.
- **BR-IAM-20** Cấm self-escalation.
- **BR-IAM-21** Privileged role chỉ Super Admin.
- **BR-01/03** JWT + tenant isolation.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Email | Y | Format email, unique |
| DisplayName | Y |  |
| AccountType | Y | INTERNAL/DISTRIBUTOR/… |
| Roles[] | N | Kiểm privileged |
| ForcePasswordChange | N | Boolean |
| Status | Y | Active/Locked/Suspended |

## 9. Permissions

- `AUTHENTICATION.USER.VIEW`
- `AUTHENTICATION.USER.CREATE`
- `AUTHENTICATION.USER.UPDATE`
- `AUTHENTICATION.USER.ASSIGN_ROLE`
- `AUTHENTICATION.USER.RESET_PASSWORD`
- `AUTHENTICATION.USER.UNLOCK`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- List: base-table, filter, pagination, row actions icon-only.
- Create/Edit: drawer/page + reactive form + shared controls.
- Confirm dialog cho unlock/reset/force-change.
- Hiển thị badge status rõ ràng.
- Empty/loading/error states.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Admin có quyền
- When tạo user email mới hợp lệ
- Then user xuất hiện list
- And audit user.created

**AC2**
- Given User Locked
- When Admin Unlock
- Then user login được
- And audit user.unlocked

**AC3**
- Given User Admin thường
- When gán role Super Admin
- Then bị từ chối 403
- And không đổi role

**AC4**
- Given User force change
- When login lần đầu
- Then bắt đổi MK
- And vào app sau khi đổi

## 12. Audit & Side Effects

- Audit: create/update/role/unlock/reset/force-change với actor, target, before/after, timestamp, correlationId.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

Map permission code thực tế theo catalog Auth seed (có thể alias IAM.*).

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
