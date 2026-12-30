# DMS-T-007 — Sell-in / Sell-out Desk

| | |
|---|---|
| **ID** | DMS-T-007 |
| **Priority** | P1 |
| **Traceability** | FR-DMS-060, UC-DMS-07 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Ghi nhận giao dịch sell-in/sell-out trên UI (document, hướng, SKU, qty, giá).

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API commercial sell-transactions. |
| **GAP** | FE module commercial. |

## 3. Actors

- Sales Ops
- Distributor Manager

## 4. Preconditions

- NPP/Outlet master

## 5. Main Flow

1. List transactions filter direction/date.
2. Create sell-in hoặc sell-out.
3. Save documentNo unique.

## 6. Alternate / Exception Flows

- Qty≤0 fail.
- Direction invalid fail.

## 7. Business Rules

- Document + direction integrity.
- Tenant isolation.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Direction | Y | SellIn/SellOut |
| DocumentNo | Y |  |
| Sku/Qty/Price | Y |  |
| Distributor/Outlet | N |  |

## 9. Permissions

- `DMS.SELL.VIEW`
- `DMS.SELL.CREATE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Menu Commercial > Sell transactions

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Ops
- When tạo sell-out
- Then thấy list đúng direction

## 12. Audit & Side Effects

- Audit sell.create

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
