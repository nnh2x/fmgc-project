# OMS-T-006 — Order Hold / Unhold

| | |
|---|---|
| **ID** | OMS-T-006 |
| **Priority** | P1 |
| **Traceability** | FR-OMS-013 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 3–5 SP |

## 1. Mục tiêu nghiệp vụ

Giữ đơn OnHold với lý do (thiếu hàng, công nợ, fraud) và nhả hold khi xử lý xong.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Order Approver
- Risk/CS

## 4. Preconditions

- Order Confirmed/Submitted

## 5. Main Flow

1. Hold + reason → OnHold.
2. Unhold → quay trạng thái cho phép.
3. List filter OnHold.

## 6. Alternate / Exception Flows

- Hold khi Delivered → fail.

## 7. Business Rules

- HoldReason required.
- Audit hold/unhold.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| HoldReason | Y |  |

## 9. Permissions

- `OMS.ORDER.UPDATE`
- `OMS.ORDER.APPROVE`

## 10. UI Requirements

- Hold dialog reason required

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Confirmed
- When Hold reason X
- Then OnHold + reason stored

## 12. Audit & Side Effects

- Audit order.hold/unhold

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
