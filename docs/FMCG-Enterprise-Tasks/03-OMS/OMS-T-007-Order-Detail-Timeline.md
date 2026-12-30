# OMS-T-007 — Order Detail Timeline & Documents

| | |
|---|---|
| **ID** | OMS-T-007 |
| **Priority** | P1 |
| **Traceability** | FR-OMS-002, history entity |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Màn detail đơn: timeline status, lines, reservations, fulfillments, shipments, returns, exceptions — one-stop ops.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- All OMS actors

## 4. Preconditions

- Order exists

## 5. Main Flow

1. Open detail by id.
2. Timeline from OrderStatusHistory.
3. Tabs: Lines, Fulfillment, Shipment, Returns, Exceptions, Reservations.

## 6. Alternate / Exception Flows

- Missing related docs → empty tab.

## 7. Business Rules

- Read models tenant-safe.

## 8. Fields / Data

_BRD-08._

## 9. Permissions

- `OMS.ORDER.VIEW`

## 10. UI Requirements

- Timeline UI vertical
- Tabs

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Order after full E2E
- When open detail
- Then thấy đủ history + linked docs

## 12. Audit & Side Effects

- Read-only audit trail display

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
