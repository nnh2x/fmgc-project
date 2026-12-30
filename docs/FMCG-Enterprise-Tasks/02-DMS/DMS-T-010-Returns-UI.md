# DMS-T-010 — DMS Returns Desk

| | |
|---|---|
| **ID** | DMS-T-010 |
| **Priority** | P1 |
| **Traceability** | FR-DMS-063, UC-DMS-10 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Tạo/submit/approve phiếu trả hàng field trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API returns. |
| **GAP** | FE. |

## 3. Actors

- Sales Rep
- Credit/Sales Mgr

## 4. Preconditions

- Outlet/NPP + order ref optional

## 5. Main Flow

1. List returns.
2. Create returnNumber/reason/sku/qty.
3. Submit → Approve.

## 6. Alternate / Exception Flows

- Qty≤0 fail.
- Sai status transition fail.

## 7. Business Rules

- Unique returnNumber/tenant.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| ReturnNumber | Y |  |
| Reason | Y |  |
| Sku/Qty | Y |  |
| Status | Y |  |

## 9. Permissions

- `DMS.RETURN.VIEW`
- `DMS.RETURN.CREATE`
- `DMS.RETURN.APPROVE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Returns menu under DMS

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Rep
- When create+submit
- Then Submitted

**AC2**
- Given Mgr
- When approve
- Then Approved

## 12. Audit & Side Effects

- Audit return.*

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
