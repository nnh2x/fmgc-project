# PL-T-001 — Audit Trail Sensitive Actions

| | |
|---|---|
| **ID** | PL-T-001 |
| **Priority** | P0 |
| **Traceability** | NFR-04, BR-05, FR-IAM-056 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8 SP |

## 1. Mục tiêu nghiệp vụ

Phủ audit mọi action nhạy cảm; UI search/export audit thống nhất.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | IAM audit FE; portal partial. |
| **GAP** | Coverage matrix + unified UI + export. |

## 3. Actors

- Auditor
- Security Admin

## 4. Preconditions

- Actions instrumented

## 5. Main Flow

1. Danh sách sensitive actions.
2. Ghi audit middleware/events.
3. UI filter actor/action/date/resource.
4. Export CSV.

## 6. Alternate / Exception Flows

- Fail policy khi ghi audit lỗi — chốt BO (khuyến nghị fail-closed money).

## 7. Business Rules

- Immutable.
- Retention policy.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| ActorId | Y |  |
| Action | Y |  |
| ResourceType/Id | Y |  |
| Timestamp | Y |  |

## 9. Permissions

- `AUTHENTICATION.AUDIT.VIEW`
- `PORTAL.AUDIT.VIEW`

## 10. UI Requirements

- Unified audit screen

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Approve OMS order
- When query audit
- Then 1 entry actor+orderId

**AC2**
- Given Auditor
- When export CSV
- Then file downloaded

## 12. Audit & Side Effects

- Audit read access logged optional

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
