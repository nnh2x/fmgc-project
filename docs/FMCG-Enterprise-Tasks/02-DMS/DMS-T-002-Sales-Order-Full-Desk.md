# DMS-T-002 — DMS Sales Order Full Desk

| | |
|---|---|
| **ID** | DMS-T-002 |
| **Priority** | P0 |
| **Traceability** | FR-DMS-040→042, UC-DMS-05, BP-03 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8 SP |

## 1. Mục tiêu nghiệp vụ

Sales Rep tạo/sửa đơn field; Submit; Supervisor Approve/Reject/Cancel trên UI với hiển thị tiền và lịch sử trạng thái.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Create/list FE; submit/approve API. |
| **GAP** | Action UI + reject reason + history. |

## 3. Actors

- Sales Representative
- Sales Supervisor

## 4. Preconditions

- Outlet + NPP tồn tại
- SKU lines hợp lệ

## 5. Main Flow

1. Tạo đơn gắn outlet/NPP + nhiều lines (sku, qty, price).
2. Hệ thống tính lineAmount + total.
3. Lưu Draft → Submit → Submitted.
4. Supervisor filter 'Chờ duyệt' → Approve hoặc Reject (+ lý do).
5. Approve → Approved.
6. Cancel theo rule trạng thái.

## 6. Alternate / Exception Flows

- Qty ≤ 0 → không lưu.
- Trùng orderNumber → lỗi.
- (Khuyến nghị) Vượt credit → warn/block — cấu hình BO.
- Không có quyền approve → 403.

## 7. Business Rules

- **BR-DMS-40** Transition hợp lệ.
- **BR-DMS-41** Cancel rule.
- **BR-DMS-01** Tenant isolation.
- OrderNumber unique per tenant.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| OrderNumber | Y | Unique/tenant |
| OutletId/DistributorId | Y |  |
| Lines[] | Y | qty>0 |
| TotalAmount | Auto |  |
| Status | Y |  |
| RejectReason | N |  |

## 9. Permissions

- `DMS.ORDER.VIEW`
- `DMS.ORDER.CREATE`
- `DMS.ORDER.SUBMIT`
- `DMS.ORDER.APPROVE`
- `DMS.ORDER.CANCEL`

> Backend enforce; FE chỉ ẩn/hiện theo access-context. Super Admin bypass theo policy.

## 10. UI Requirements

- List filter status.
- Detail: lines table, totals, action bar theo state machine.
- Reject requires reason.

**Chuẩn UI (bắt buộc):**
- `app-page-container` + `app-page-header` + `app-base-table` / detail
- OnPush, Signal Store, loading / empty / error
- Confirmation cho action nhạy cảm
- Responsive desktop-first; field task ưu tiên mobile-friendly

## 11. Acceptance Criteria

**AC1**
- Given Draft
- When Submit
- Then Submitted

**AC2**
- Given Submitted
- When Supervisor Approve
- Then Approved + audit

**AC3**
- Given User thiếu APPROVE
- When Approve
- Then 403

## 12. Audit & Side Effects

- Audit order.submit/approve/reject/cancel.

## 13. UAT Scenario (Business Owner)

1. Chuẩn bị user + data master theo preconditions.
2. Chạy Main Flow end-to-end trên UI (không Postman cho bước user-facing).
3. Verify AC1…ACn + audit log.
4. Negative: thiếu quyền → 403; sai trạng thái → message rõ.

## 14. Notes / Open points

Credit hard-block = DMS-T-009.

---

*Task chuẩn BA — FMCG Enterprise Tasks v2*
