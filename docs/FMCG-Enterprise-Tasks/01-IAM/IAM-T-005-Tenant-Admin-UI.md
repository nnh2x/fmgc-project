# IAM-T-005 — Tenant & Membership Admin UI

| | |
|---|---|
| **ID** | IAM-T-005 |
| **Priority** | P1 |
| **Traceability** | FR-IAM-050, UC-IAM-18 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8–13 SP |

## 1. Mục tiêu nghiệp vụ

Tenant Admin quản lý tenant profile, members, invitation accept/suspend trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API tenants đầy đủ. |
| **GAP** | Toàn bộ FE tenant admin. |

## 3. Actors

- Tenant Admin
- Super Admin

## 4. Preconditions

- Có quyền tenant admin

## 5. Main Flow

1. List/create/edit tenant (Super Admin).
2. Xem members, invite member, suspend/remove membership.
3. Accept invitation flow cho user được mời.

## 6. Alternate / Exception Flows

- Suspend member → không access tenant.
- Invite hết hạn.

## 7. Business Rules

- Tenant isolation tuyệt đối.
- Membership status enforce login tenant.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Tenant.Code/Name | Y |  |
| Membership.Status | Y |  |

## 9. Permissions

- `AUTHENTICATION.TENANT.MANAGE`
- `AUTHENTICATION.MEMBERSHIP.MANAGE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Tenant list/detail, members table, invite dialog.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Super Admin
- When tạo tenant
- Then tenant xuất hiện

**AC2**
- Given Admin
- When suspend member
- Then member không vào được tenant

## 12. Audit & Side Effects

- Audit tenant/member changes.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
