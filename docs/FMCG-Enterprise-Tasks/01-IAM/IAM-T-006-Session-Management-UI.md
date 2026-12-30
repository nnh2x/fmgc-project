# IAM-T-006 — Session Management UI

| | |
|---|---|
| **ID** | IAM-T-006 |
| **Priority** | P1 |
| **Traceability** | FR-IAM-051, UC-IAM-17 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 3–5 SP |

## 1. Mục tiêu nghiệp vụ

User xem và revoke session thiết bị; Admin revoke session user khác khi sự cố bảo mật.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API sessions GET/DELETE. |
| **GAP** | FE sessions. |

## 3. Actors

- End User
- Security Admin

## 4. Preconditions

- Đã login

## 5. Main Flow

1. Màn Sessions: list device/IP/lastSeen.
2. Revoke 1 session hoặc logout all.
3. Admin mở user → revoke sessions.

## 6. Alternate / Exception Flows

- Revoke session hiện tại → logout ngay.

## 7. Business Rules

- Refresh token revoke đồng bộ.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| SessionId | Y |  |
| UserAgent/IP | N |  |

## 9. Permissions

- `AUTHENTICATION.SESSION.VIEW`
- `AUTHENTICATION.SESSION.REVOKE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- List sessions + revoke confirm.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given User
- When revoke session khác
- Then session đó 401 refresh

**AC2**
- Given User
- When logout all
- Then mọi refresh fail

## 12. Audit & Side Effects

- Audit session.revoke.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
