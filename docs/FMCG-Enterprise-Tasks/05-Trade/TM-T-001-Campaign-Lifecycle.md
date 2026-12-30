# TM-T-001 — Campaign Full Lifecycle UI

| | |
|---|---|
| **ID** | TM-T-001 |
| **Priority** | P0 |
| **Traceability** | FR-TM-001→003, UC-TM-01/02, BP-08 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5–8 SP |

## 1. Mục tiêu nghiệp vụ

Trade Executive/Manager chạy Draft→Submit→Approve→Publish trên UI; theo dõi Budget vs Spent.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | FE create/list; lifecycle API. |
| **GAP** | Action buttons + budget UI. |

## 3. Actors

- Trade Executive
- Trade Marketing Manager

## 4. Preconditions

- Permission campaign

## 5. Main Flow

1. Create campaign fields.
2. Submit.
3. Approve/Reject.
4. Publish → Active.
5. Dashboard spent/budget bar.

## 6. Alternate / Exception Flows

- end < start fail.
- budget < 0 fail.
- Publish khi chưa approve fail.

## 7. Business Rules

- **BR-TM-01..04**
- Spent ≤ Budget.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Code/Name | Y |  |
| Start/End | Y |  |
| Budget | Y | ≥0 |
| Brand/Objective | N |  |
| Status | Y |  |

## 9. Permissions

- `TRADE.CAMPAIGN.VIEW`
- `TRADE.CAMPAIGN.CREATE`
- `TRADE.CAMPAIGN.SUBMIT`
- `TRADE.CAMPAIGN.APPROVE`
- `TRADE.CAMPAIGN.PUBLISH`

## 10. UI Requirements

- Campaign detail action bar + budget meter
- Sidebar label Trade Marketing

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Draft
- When Submit→Approve→Publish
- Then Active

**AC2**
- Given Spent would exceed on claim
- When see TM-T-002
- Then blocked

## 12. Audit & Side Effects

- Audit campaign transitions

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
