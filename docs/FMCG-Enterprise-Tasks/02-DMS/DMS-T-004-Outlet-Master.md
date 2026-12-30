# DMS-T-004 — Outlet Master Complete

| | |
|---|---|
| **ID** | DMS-T-004 |
| **Priority** | P0 |
| **Traceability** | FR-DMS-010→012, UC-DMS-02 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 3–5 SP |

## 1. Mục tiêu nghiệp vụ

Master điểm bán đầy đủ: CRUD UI, bắt buộc NPP, filter theo NPP/region.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | List/create. |
| **GAP** | Edit/deactivate/filter NPP. |

## 3. Actors

- Sales Ops
- Sales Rep (view)

## 4. Preconditions

- NPP active tồn tại

## 5. Main Flow

1. List filter distributor/region.
2. Create/Edit outlet gắn distributorId.
3. Deactivate outlet.

## 6. Alternate / Exception Flows

- NPP khác tenant → 403.
- Code trùng → lỗi.

## 7. Business Rules

- **BR-DMS-10/11/12**

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Code | Y |  |
| Name | Y |  |
| DistributorId | Y |  |
| Region/Area | N |  |
| Phone/Address | N |  |

## 9. Permissions

- `DMS.OUTLET.VIEW`
- `DMS.OUTLET.CREATE`
- `DMS.OUTLET.UPDATE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Picker NPP
- map list columns

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Ops
- When tạo outlet thuộc DIST-01
- Then OK

**AC2**
- Given Ops
- When trùng code
- Then fail

## 12. Audit & Side Effects

- Audit outlet.*

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
