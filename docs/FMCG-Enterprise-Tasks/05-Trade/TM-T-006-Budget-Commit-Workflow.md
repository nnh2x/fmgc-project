# TM-T-006 — Budget Commit & Actual Posting

| | |
|---|---|
| **ID** | TM-T-006 |
| **Priority** | P1 |
| **Traceability** | FR-TM-020 domain Commit/Actual |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Cam kết ngân sách (commit) khi approve campaign/plan; post actual khi chi thật; Available realtime trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Finance Trade
- Trade Manager

## 4. Preconditions

- Budget period exists

## 5. Main Flow

1. Commit amount reserved from Available.
2. Post actual: giảm Committed, tăng Actual.
3. UI hiển thị Approved/Committed/Actual/Available.

## 6. Alternate / Exception Flows

- Commit > Available → fail.
- Actual âm → fail.

## 7. Business Rules

- **BR-TM-21** Available = Approved − Committed − Actual.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| CommitAmount | Y | >0 ≤ Available |
| ActualAmount | Y | >0 |

## 9. Permissions

- `TRADE.BUDGET.MANAGE`
- `TRADE.BUDGET.APPROVE`

## 10. UI Requirements

- Budget ledger lines + meters

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Available 100
- When commit 40
- Then Available 60 Committed 40

**AC2**
- Given Committed 40
- When post actual 40
- Then Committed 0 Actual 40 Available 60

## 12. Audit & Side Effects

- Audit budget.commit / budget.actual

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
