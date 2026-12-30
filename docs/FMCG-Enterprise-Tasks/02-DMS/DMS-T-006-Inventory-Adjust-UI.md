# DMS-T-006 — NPP Inventory Adjust UI

| | |
|---|---|
| **ID** | DMS-T-006 |
| **Priority** | P0 |
| **Traceability** | FR-DMS-050→051, UC-DMS-06 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 3–5 SP |

## 1. Mục tiêu nghiệp vụ

Điều chỉnh tồn NPP trên UI với lý do, không cho âm, có lịch sử điều chỉnh tối thiểu.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | List/create; adjust API. |
| **GAP** | Adjust UI + reason + history. |

## 3. Actors

- Inventory Manager
- Distributor Manager

## 4. Preconditions

- NPP + SKU balance hoặc tạo mới

## 5. Main Flow

1. List tồn filter NPP/SKU.
2. Adjust: nhập delta hoặc new qty + reason.
3. Validate on-hand ≥ 0.
4. Lưu + audit.

## 6. Alternate / Exception Flows

- Delta làm âm → reject.
- NPP ngoài scope → 403.

## 7. Business Rules

- **BR-DMS-50/51**

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| DistributorId | Y |  |
| Sku | Y |  |
| Delta/OnHand | Y |  |
| Reason | Y | Khi adjust |

## 9. Permissions

- `DMS.INVENTORY.VIEW`
- `DMS.INVENTORY.ADJUST`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Adjust dialog bắt buộc reason.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given OnHand 10
- When adjust -3 reason
- Then OnHand 7 + audit

**AC2**
- Given OnHand 2
- When adjust -5
- Then reject

## 12. Audit & Side Effects

- Audit inventory.adjust.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
