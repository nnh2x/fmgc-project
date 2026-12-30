# IAM-T-004 — MFA Challenge Full UX

| | |
|---|---|
| **ID** | IAM-T-004 |
| **Priority** | P1 |
| **Traceability** | FR-IAM-004, UC-IAM-04 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

User bật MFA hoàn tất login bằng màn challenge OTP trên FE; admin có thể enforce MFA policy theo role (optional).

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API mfa/verify có. |
| **GAP** | FE challenge + policy enforce. |

## 3. Actors

- End User
- Security Admin

## 4. Preconditions

- User đã enable MFA hoặc policy bắt buộc

## 5. Main Flow

1. Login password OK → requiresMfa=true.
2. FE chuyển màn MFA, nhập OTP.
3. Verify thành công → cấp tokens đầy đủ.
4. Sai OTP → retry; hết challenge window → login lại.

## 6. Alternate / Exception Flows

- Hết hạn mfaToken → message + quay login.
- Quá số lần sai → lock tạm (policy).

## 7. Business Rules

- MFA challenge TTL cấu hình (local 15’).
- Không trả access token trước khi MFA xong.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| MfaToken | Y |  |
| OtpCode | Y |  |

## 9. Permissions

- `AUTHENTICATION.MFA.VERIFY`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Màn MFA riêng, resend/timeout UX, a11y.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given User MFA on
- When login + OTP đúng
- Then vào app, có access token

**AC2**
- Given OTP sai
- When verify
- Then lỗi, không token

## 12. Audit & Side Effects

- Audit mfa.success / mfa.fail.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
