# DMS-T-003 — Distributor Master Complete

| | |
|---|---|
| **ID** | DMS-T-003 |
| **Priority** | P0 |
| **Traceability** | FR-DMS-001→004, UC-DMS-01 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 3–5 SP |

## 1. Mục tiêu nghiệp vụ

Quản lý master NPP: list/search/create/edit/deactivate trên UI đủ field nghiệp vụ.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | List/create DONE. |
| **GAP** | Edit UI + deactivate policy. |

## 3. Actors

- Distributor Manager
- Sales Ops

## 4. Preconditions

- Permission distributor

## 5. Main Flow

1. List + search code/name/region.
2. Create/Edit drawer đủ field.
3. Deactivate NPP (soft) — chặn chọn cho outlet/đơn mới.

## 6. Alternate / Exception Flows

- Trùng code → lỗi.
- Deactivated NPP không hiện trong picker active.

## 7. Business Rules

- **BR-DMS-01** unique code/tenant.
- **BR-DMS-03** tenant bind.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Code | Y | Unique |
| Name | Y |  |
| RegionCode | N |  |
| TaxCode | N |  |
| Phone/Email/Address | N |  |
| Status | Y |  |

## 9. Permissions

- `DMS.DISTRIBUTOR.VIEW`
- `DMS.DISTRIBUTOR.CREATE`
- `DMS.DISTRIBUTOR.UPDATE`
- `DMS.DISTRIBUTOR.MANAGE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- base-table + drawer edit
- status badge

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Admin
- When tạo DIST-01
- Then thấy list

**AC2**
- Given Admin
- When tạo trùng code
- Then lỗi

**AC3**
- Given NPP deactivated
- When tạo outlet
- Then không chọn được

## 12. Audit & Side Effects

- Audit distributor.*

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
