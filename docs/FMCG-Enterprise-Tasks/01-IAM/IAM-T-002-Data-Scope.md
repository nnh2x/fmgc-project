# IAM-T-002 — Data Scope Management UI

| | |
|---|---|
| **ID** | IAM-T-002 |
| **Priority** | P0 |
| **Traceability** | FR-IAM-052, UC-IAM-19, BR-02 |
| **Status** | TO-BE (API scopes có; FE matrix chưa) |
| **Estimate (gợi ý)** | 8–13 SP |

## 1. Mục tiêu nghiệp vụ

Security/User Admin gán và thu hồi **phạm vi dữ liệu** (region, distributor, warehouse, assigned) cho membership trên UI, để user chỉ thấy data trong scope khi dùng DMS/OMS/WMS.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API access-control scopes + portal UserDataScope. |
| **GAP** | UI matrix + enforce đồng bộ mọi module list API. |

## 3. Actors

- Security Admin
- User Admin
- Auditor

## 4. Preconditions

- User đã có membership tenant
- Master region/NPP/WH tồn tại (nếu scope theo master)

## 5. Main Flow

1. Mở user detail → tab **Data Scopes**.
2. Xem danh sách scope đang active.
3. Thêm scope: chọn loại (REGION/DISTRIBUTOR/WAREHOUSE/ASSIGNED…) + giá trị.
4. Lưu → backend tạo scope assignment + audit.
5. Deactivate scope hết hiệu lực.
6. Portal API DMS/OMS filter theo scope khi user không Super Admin.

## 6. Alternate / Exception Flows

- Scope trùng → reject hoặc no-op idempotent.
- User ngoài scope gọi API id ngoài phạm vi → 403/404 theo policy.
- Super Admin có thể bypass (ghi rõ policy).

## 7. Business Rules

- **BR-02** Mọi query business filter tenant (+ scope).
- Scope không thay permission; kết hợp RBAC + scope.
- Default deny ngoài scope.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| MembershipId | Y |  |
| ScopeType | Y | REGION/DISTRIBUTOR/… |
| ScopeKey / ScopeValue | Y | Mã vùng/NPP/… |
| IsActive | Y |  |
| ValidFrom/To | N | Optional thời hạn |

## 9. Permissions

- `AUTHENTICATION.SCOPE.VIEW`
- `AUTHENTICATION.SCOPE.MANAGE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Tab Scopes trên user detail.
- Form add scope + table list + deactivate confirm.
- Hiển thị effective access preview (optional P1).

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given User có scope REGION=HN
- When gọi list outlet
- Then chỉ outlet HN
- And không thấy miền khác

**AC2**
- Given Admin deactivate scope
- When user reload
- Then mất quyền data đó

**AC3**
- Given User không có SCOPE.MANAGE
- When thêm scope
- Then 403

## 12. Audit & Side Effects

- Audit scope.add / scope.deactivate.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

Cần chốt dictionary ScopeType với Business Owner.

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
