# PL-T-002 — In-app Notification Center

| | |
|---|---|
| **ID** | PL-T-002 |
| **Priority** | P1 |
| **Traceability** | Ops BP |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8 SP |

## 1. Mục tiêu nghiệp vụ

Chuông thông báo: đơn/claim chờ duyệt, GR chờ confirm, exception mới; deep link.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- All users

## 4. Preconditions

- Events published

## 5. Main Flow

1. Bell unread count.
2. List + mark read.
3. Click deep link.

## 6. Alternate / Exception Flows

- Aggregate spam.

## 7. Business Rules

- Per-user tenant-safe inbox.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Type/Title | Y |  |
| Link | N |  |
| IsRead | Y |  |

## 9. Permissions

- `NOTIFICATION.VIEW`

## 10. UI Requirements

- Header bell drawer

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given New exception
- When open bell
- Then unread + link works

## 12. Audit & Side Effects

- Email later OUT

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
