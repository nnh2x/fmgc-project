# OMS-T-005 — Order Exception Workbench

| | |
|---|---|
| **ID** | OMS-T-005 |
| **Priority** | P0 |
| **Traceability** | FR-OMS-050→051, UC-OMS-08, BP-07 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

CS/Ops quản lý queue exception: tạo, gán, đổi priority, resolve; filter Open/InProgress.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | FE create/list; resolve API. |
| **GAP** | Assign + resolve UI + filters. |

## 3. Actors

- Customer Service
- Order Ops

## 4. Preconditions

- Order tồn tại

## 5. Main Flow

1. List exceptions sort priority.
2. Create linked order.
3. Assign to user.
4. Resolve with note.
5. Deep link to order detail.

## 6. Alternate / Exception Flows

- Resolve already closed → no-op/reject.

## 7. Business Rules

- **BR-OMS-50/51**
- Priority queue ordering.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Type/Title | Y |  |
| OrderId | Y |  |
| Priority | Y | 1..n |
| AssigneeUserId | N |  |
| Status | Y |  |

## 9. Permissions

- `OMS.EXCEPTION.MANAGE`
- `OMS.ORDER.VIEW`

## 10. UI Requirements

- Kanban or priority table
- Assign dropdown

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Open exception
- When assign+resolve
- Then Resolved + audit

**AC2**
- Given Filter Open
- When list
- Then only open

## 12. Audit & Side Effects

- Audit exception.*

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
