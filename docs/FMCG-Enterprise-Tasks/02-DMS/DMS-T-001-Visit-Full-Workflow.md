# DMS-T-001 — Visit Full Workflow (Field Day)

| | |
|---|---|
| **ID** | DMS-T-001 |
| **Priority** | P0 |
| **Traceability** | FR-DMS-030→032, UC-DMS-04, BP-03 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Sales Rep hoàn tất ngày hiện trường trên UI: list theo ngày/tuyến → tạo visit → check-in → notes → complete/cancel; Supervisor theo dõi.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Create/list FE; check-in/complete API. |
| **GAP** | Nút UI full + filter ngày + notes. |

## 3. Actors

- Sales Representative
- Sales Supervisor

## 4. Preconditions

- Có outlet/route trong scope
- Permission visit

## 5. Main Flow

1. Xem list visit filter ngày/tuyến/status.
2. Tạo visit: outlet, plannedAt, rep (default self).
3. Check-in → CheckedIn + timestamp.
4. Nhập notes / checklist tối thiểu.
5. Complete → Completed.
6. Hoặc Cancel + lý do.

## 6. Alternate / Exception Flows

- Complete khi Cancelled → reject.
- Check-in 2 lần → reject hoặc idempotent.
- Ngoài scope → không thấy outlet.

## 7. Business Rules

- **BR-DMS-30** Không complete visit cancelled.
- **BR-DMS-31** Tenant + scope enforce.
- Visit gắn outlet thuộc NPP cùng tenant.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| OutletId | Y | Trong scope |
| SalesRepUserId | Y |  |
| PlannedAtUtc | Y |  |
| CheckInAtUtc | Auto |  |
| Notes | N |  |
| CancelReason | N | Khi cancel |
| Status | Y | Planned/CheckedIn/Completed/Cancelled |

## 9. Permissions

- `DMS.VISIT.VIEW`
- `DMS.VISIT.CREATE`
- `DMS.VISIT.CHECKIN`
- `DMS.VISIT.COMPLETE`
- `DMS.VISIT.CANCEL`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- List + detail actions theo status.
- Mobile-friendly buttons lớn cho check-in/complete.
- Empty state 'Chưa có visit hôm nay'.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Rep có outlet
- When tạo + check-in
- Then status CheckedIn, có CheckInAt

**AC2**
- Given Visit CheckedIn
- When complete
- Then Completed + audit

**AC3**
- Given Visit Cancelled
- When complete
- Then bị từ chối

## 12. Audit & Side Effects

- Audit visit.create/checkin/complete/cancel.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

GPS/photo = task P2 riêng DMS-T-011.

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
