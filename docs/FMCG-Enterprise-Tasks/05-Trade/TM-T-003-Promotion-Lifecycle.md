# TM-T-003 — Promotion Lifecycle UI

| | |
|---|---|
| **ID** | TM-T-003 |
| **Priority** | P0 |
| **Traceability** | FR-TM-010→011, UC-TM-03 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 3–5 SP |

## 1. Mục tiêu nghiệp vụ

Tạo promotion, gắn campaign, activate/deactivate trên UI; xem usageCount.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | FE create/list; activate API. |
| **GAP** | Activate UI + filters. |

## 3. Actors

- Promotion Manager
- Trade Executive

## 4. Preconditions

- Optional campaign

## 5. Main Flow

1. List/create promo mechanism+value+window.
2. Activate.
3. Filter Active/Draft.

## 6. Alternate / Exception Flows

- Activate outside date window — policy.

## 7. Business Rules

- **BR-TM-10/11**

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Code/Name/Mechanism | Y |  |
| Value | N |  |
| Start/End | Y |  |
| CampaignId | N |  |

## 9. Permissions

- `TRADE.PROMOTION.VIEW`
- `TRADE.PROMOTION.MANAGE`
- `TRADE.PROMOTION.APPROVE`

## 10. UI Requirements

- Promo desk under Trade Marketing

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Draft promo
- When Activate
- Then Active + audit

## 12. Audit & Side Effects

- Audit promotion.*

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
