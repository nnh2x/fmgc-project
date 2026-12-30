# WMS-T-004 — Stock Movement History & Adjust Audit

| | |
|---|---|
| **ID** | WMS-T-004 |
| **Priority** | P1 |
| **Traceability** | FR-WMS-020/021 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Xem lịch sử biến động tồn (GR/transfer/adjust) và điều chỉnh có lý do + audit trail.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Inventory Controller

## 4. Preconditions

- Stock exists

## 5. Main Flow

1. Stock detail movements timeline.
2. Manual adjust with reason.
3. Export CSV optional.

## 6. Alternate / Exception Flows

- Adjust to negative fail.

## 7. Business Rules

- **BR-WMS-20**
- Every movement auditable.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Reason | Y | Adjust |

## 9. Permissions

- `WAREHOUSE.INVENTORY.VIEW`
- `WAREHOUSE.INVENTORY.ADJUST`

## 10. UI Requirements

- Timeline + adjust dialog

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Stock 10
- When adjust -2 reason cycle
- Then 8 + movement row

## 12. Audit & Side Effects

- Audit inventory.adjust

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
