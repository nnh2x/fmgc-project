# DMS-T-009 — Credit Limit Control

| | |
|---|---|
| **ID** | DMS-T-009 |
| **Priority** | P1 |
| **Traceability** | FR-DMS-062, BR-DMS-60/61 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Quản lý hạn mức công nợ NPP; cảnh báo/chặn khi duyệt đơn field vượt available credit (policy cấu hình).

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API credit GET/POST. |
| **GAP** | FE + enforce lúc approve. |

## 3. Actors

- Credit Controller
- Sales Supervisor

## 4. Preconditions

- NPP tồn tại

## 5. Main Flow

1. Màn credit: set LimitAmount, xem Outstanding/Available.
2. Khi Approve đơn field: check available.
3. Policy: WARN only | HARD BLOCK.

## 6. Alternate / Exception Flows

- Outstanding > Limit → block đơn mới nếu HARD.

## 7. Business Rules

- **BR-DMS-60** one credit per NPP.
- Available = Limit − Outstanding.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| DistributorId | Y | Unique |
| LimitAmount | Y | ≥0 |
| OutstandingAmount | Y |  |

## 9. Permissions

- `DMS.CREDIT.VIEW`
- `DMS.CREDIT.MANAGE`
- `DMS.ORDER.APPROVE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Credit card trên NPP detail + check lúc approve.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Limit 10tr outstanding 9tr
- When approve đơn 2tr HARD
- Then bị chặn

**AC2**
- Given WARN mode
- When approve
- Then cảnh báo nhưng cho qua nếu confirm

## 12. Audit & Side Effects

- Audit credit.set + order.approve credit_check

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

Chốt WARN vs HARD với BO trước code.

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
