# DMS-T-008 — Sales Target Management

| | |
|---|---|
| **ID** | DMS-T-008 |
| **Priority** | P1 |
| **Traceability** | FR-DMS-061, UC-DMS-08 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Thiết lập target theo kỳ/NPP/rep và cập nhật actual trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API targets. |
| **GAP** | FE. |

## 3. Actors

- Sales Manager

## 4. Preconditions

- Master NPP/rep

## 5. Main Flow

1. List targets by period.
2. Create target values.
3. Update actual.
4. Xem % đạt.

## 6. Alternate / Exception Flows

- Actual âm → reject (policy).

## 7. Business Rules

- Period format chuẩn.
- Tenant bind.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Period | Y |  |
| Metric | Y |  |
| TargetValue | Y |  |
| ActualValue | N |  |
| Distributor/Rep | N |  |

## 9. Permissions

- `DMS.TARGET.VIEW`
- `DMS.TARGET.MANAGE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Target grid + progress

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Manager
- When tạo target 100 ghi actual 40
- Then % = 40%

## 12. Audit & Side Effects

- Audit target.*

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
