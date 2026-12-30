# OMS-T-004 — Return & Refund Desk

| | |
|---|---|
| **ID** | OMS-T-004 |
| **Priority** | P0 |
| **Traceability** | FR-OMS-040→042, UC-OMS-07, BP-06 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

CS/Return Manager tạo return, approve, refund trên UI; ghi số tiền hoàn; phân quyền tách approve return vs refund.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API full. |
| **GAP** | FE desk. |

## 3. Actors

- Customer Service
- Return Manager
- Finance (refund)

## 4. Preconditions

- Order đã giao hoặc policy cho phép return

## 5. Main Flow

1. List returns filter status.
2. Create return (order, sku, qty, reason).
3. Approve/Reject.
4. Refund amount → Refunded.

## 6. Alternate / Exception Flows

- Refund khi chưa approve → fail.
- Qty≤0 fail.
- Refund > order total — policy.

## 7. Business Rules

- **BR-OMS-40/41/42**
- Separation of duties: return approve ≠ refund (khuyến nghị 2 role).

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| ReturnNumber | Y |  |
| OrderId | Y |  |
| Sku/Qty/Reason | Y |  |
| RefundAmount | Y | Khi refund |

## 9. Permissions

- `OMS.RETURN.CREATE`
- `OMS.RETURN.APPROVE`
- `OMS.REFUND.APPROVE`
- `OMS.ORDER.VIEW`

## 10. UI Requirements

- Returns menu under OMS
- Refund confirm + amount

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Return Requested
- When approve→refund 1000
- Then status Refunded, amount stored

**AC2**
- Given Refund without approve
- When action
- Then rejected

## 12. Audit & Side Effects

- Audit return/refund
- Optional: create WMS GR — X-T-003

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
