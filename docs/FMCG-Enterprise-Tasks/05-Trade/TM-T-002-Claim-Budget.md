# TM-T-002 — Claim & Budget Control Desk

| | |
|---|---|
| **ID** | TM-T-002 |
| **Priority** | P0 |
| **Traceability** | FR-TM-020, FR-TM-040/041, BP-08 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8 SP |

## 1. Mục tiêu nghiệp vụ

Tạo/submit/approve claim gắn campaign; chặn vượt budget; quản lý budget kỳ trên cùng module.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Budget FE; claim API. |
| **GAP** | Claims FE + budget check UX. |

## 3. Actors

- Trade Executive
- Trade Manager
- Finance Trade

## 4. Preconditions

- Campaign Active optional
- Budget period exists

## 5. Main Flow

1. Budget list/create.
2. Claim create amount/costType/campaign.
3. Submit→Approve.
4. On approve: campaign spend += amount if linked.
5. Show available budget.

## 6. Alternate / Exception Flows

- Approve claim over budget → fail.
- Amount≤0 fail.

## 7. Business Rules

- **BR-TM-20/21/40/41/42**
- **BR-TM-04**

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| ClaimNumber | Y |  |
| Amount | Y | >0 |
| CostType | Y |  |
| CampaignId | N |  |
| Period/Category/ApprovedBudget | Y | Budget |

## 9. Permissions

- `TRADE.CLAIM.CREATE`
- `TRADE.CLAIM.APPROVE`
- `TRADE.BUDGET.VIEW`
- `TRADE.BUDGET.MANAGE`

## 10. UI Requirements

- Claims menu + budget cards
- Approve shows remaining budget

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Campaign budget 10tr spent 9tr
- When approve claim 2tr
- Then fail

**AC2**
- Given Claim 0.5tr
- When approve
- Then spent 9.5tr OK

## 12. Audit & Side Effects

- Audit claim/budget
- Campaign.Spent side effect

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
