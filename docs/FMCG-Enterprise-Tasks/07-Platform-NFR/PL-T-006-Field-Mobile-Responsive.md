# PL-T-006 — Field Mobile Responsive Pack

| | |
|---|---|
| **ID** | PL-T-006 |
| **Priority** | P1 |
| **Traceability** | DMS-T-001, DMS-T-002 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Visit + DMS Order tối ưu mobile web: touch target ≥44px, sticky actions, không scroll ngang.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Sales Representative

## 4. Preconditions

- Mobile browser / responsive mode

## 5. Main Flow

1. Layout visit/order mobile.
2. Sticky bottom Check-in/Complete/Submit.
3. Ẩn cột phụ trên small screen.

## 6. Alternate / Exception Flows

- Desktop layout không regress.

## 7. Business Rules

- WCAG touch target.
- Không phụ thuộc hover-only.

## 8. Fields / Data

_Xem BRD-08 / NFR._

## 9. Permissions

- `DMS.VISIT.*`
- `DMS.ORDER.*`

## 10. UI Requirements

- Dedicated mobile styles for field pages

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error.

## 11. Acceptance Criteria

**AC1**
- Given Viewport 390px
- When complete visit check-in→complete
- Then usable, no horizontal scroll

**AC2**
- Given Desktop 1440
- When same pages
- Then layout OK

## 12. Audit & Side Effects

- —

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI (trừ task thuần ops).
3. Verify AC + audit.
4. Negative: 403 / validation / sai status.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
