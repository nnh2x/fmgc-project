# DMS-T-011 — Visit GPS & Checklist

| | |
|---|---|
| **ID** | DMS-T-011 |
| **Priority** | P2 |
| **Traceability** | FR-DMS-033 |
| **Status** | TO-BE / PLANNED |
| **Estimate (gợi ý)** | 8–13 SP |

## 1. Mục tiêu nghiệp vụ

Check-in bắt buộc tọa độ trong geofence outlet; checklist bắt buộc trước complete.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Xem BRD / FEATURES baseline. |
| **GAP** | Cần full UI + workflow enterprise theo task này. |

## 3. Actors

- Sales Rep

## 4. Preconditions

- Outlet có lat/long

## 5. Main Flow

1. Check-in capture GPS
2. Validate radius
3. Checklist required fields
4. Complete only if checklist done

## 6. Alternate / Exception Flows

- Ngoài geofence → block hoặc warn policy

## 7. Business Rules

- Geofence radius cấu hình tenant

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Lat/Long | Y | Check-in |
| ChecklistJson | Y |  |

## 9. Permissions

- `DMS.VISIT.CHECKIN`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- Map preview optional
- Checklist form

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Trong radius
- When check-in
- Then OK

**AC2**
- Given Ngoài radius HARD
- When check-in
- Then fail

## 12. Audit & Side Effects

- Audit gps + checklist

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

Cần BO chốt radius & HARD/WARN.

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
