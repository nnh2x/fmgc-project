# TM-T-005 — Retail Execution Field Tasks

| | |
|---|---|
| **ID** | TM-T-005 |
| **Priority** | P1 |
| **Traceability** | FR-TM-050→051, UC-TM-07 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Giao task execution cho field, submit compliance score + notes trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API. |
| **GAP** | FE. |

## 3. Actors

- Trade Manager
- Merchandiser/Sales Rep

## 4. Preconditions

- Optional campaign/outlet

## 5. Main Flow

1. Manager creates task assignee+checklist.
2. Assignee submits score/notes.
3. Manager views status.

## 6. Alternate / Exception Flows

- Submit without assignee self → 403 if not assignee.

## 7. Business Rules

- Checklist schema versioned JSON.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Title | Y |  |
| AssigneeUserId | Y |  |
| ComplianceScore | N | 0-100 |
| Notes | N |  |

## 9. Permissions

- `TRADE.EXECUTION.VIEW`
- `TRADE.EXECUTION.SUBMIT`

## 10. UI Requirements

- Execution list my tasks / all

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Assignee
- When submit score 80
- Then Submitted

## 12. Audit & Side Effects

- Audit execution.submit

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
