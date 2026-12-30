# DMS-T-005 — Route Planning Desk

| | |
|---|---|
| **ID** | DMS-T-005 |
| **Priority** | P0 |
| **Traceability** | FR-DMS-020→021, UC-DMS-03 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Lập tuyến: tạo route, gán/gỡ outlet, gán sales rep, xem coverage trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | List/create route cơ bản. |
| **GAP** | UI gán outlet/rep đầy đủ. |

## 3. Actors

- Sales Supervisor
- Route Planner

## 4. Preconditions

- Outlets master sẵn

## 5. Main Flow

1. List routes.
2. Create route code/name/region.
3. Màn detail: multi-select outlets add/remove.
4. Assign salesRepUserId.
5. Save.

## 6. Alternate / Exception Flows

- Outlet đã xóa soft → không add.
- Duplicate route-outlet → ignore.

## 7. Business Rules

- **BR-DMS-20/21**
- Tenant consistent.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Code/Name | Y |  |
| RegionCode | N |  |
| SalesRepUserId | N |  |
| OutletIds[] | N |  |

## 9. Permissions

- `DMS.ROUTE.VIEW`
- `DMS.ROUTE.CREATE`
- `DMS.ROUTE.UPDATE`
- `DMS.ROUTE.MANAGE`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Detail 2-pane: info + outlet transfer list.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Supervisor
- When tạo route + 3 outlets
- Then detail hiện 3

**AC2**
- Given Supervisor
- When gỡ 1 outlet
- Then còn 2

## 12. Audit & Side Effects

- Audit route.*

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

_Không có._

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
