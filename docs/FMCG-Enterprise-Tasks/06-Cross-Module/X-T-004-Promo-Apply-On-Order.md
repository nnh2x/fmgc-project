# X-T-004 — Promotion Apply on Order

| | |
|---|---|
| **ID** | X-T-004 |
| **Priority** | P2 |
| **Traceability** | FR-TM-012 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 13 SP |

## 1. Mục tiêu nghiệp vụ

Áp promotion active vào đơn OMS/DMS; recalc total; usageCount++.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Order Ops
- Trade

## 4. Preconditions

- Promotion Active in date window

## 5. Main Flow

1. Chọn promo trên form đơn.
2. Validate mechanism.
3. Recalc total.
4. usageCount++.

## 6. Alternate / Exception Flows

- Promo hết hạn → fail.
- Stacking policy open.

## 7. Business Rules

- Engine versioned rules.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| PromotionCode | N |  |

## 9. Permissions

- `OMS.ORDER.CREATE`
- `TRADE.PROMOTION.VIEW`

## 10. UI Requirements

- Promo picker

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Active 10% on 100000
- When apply
- Then total 90000 usage+1

## 12. Audit & Side Effects

- Audit promo.apply

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
