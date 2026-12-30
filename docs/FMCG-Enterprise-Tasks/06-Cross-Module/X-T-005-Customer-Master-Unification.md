# X-T-005 — Unified Customer/Outlet on OMS

| | |
|---|---|
| **ID** | X-T-005 |
| **Priority** | P2 |
| **Traceability** | BP-10 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8 SP |

## 1. Mục tiêu nghiệp vụ

OMS order chọn Outlet/Customer master thay free-text dần; lưu CustomerId.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Master Data
- Order Ops

## 4. Preconditions

- Outlet master

## 5. Main Flow

1. Picker outlet trên OMS create.
2. Lưu CustomerId.
3. Search code/name.

## 6. Alternate / Exception Flows

- Legacy customerName vẫn hiển thị read-only.

## 7. Business Rules

- Migration soft.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| CustomerId | Y | preferred |

## 9. Permissions

- `OMS.ORDER.CREATE`
- `DMS.OUTLET.VIEW`

## 10. UI Requirements

- Customer/outlet picker

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Create OMS
- When pick outlet
- Then CustomerId saved

## 12. Audit & Side Effects

- Audit

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
