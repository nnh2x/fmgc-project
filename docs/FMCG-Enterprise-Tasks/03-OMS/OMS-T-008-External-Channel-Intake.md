# OMS-T-008 — Multi-channel Order Intake

| | |
|---|---|
| **ID** | OMS-T-008 |
| **Priority** | P1 |
| **Traceability** | FR-OMS-001 channel/externalOrderId |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 5 SP |

## 1. Mục tiêu nghiệp vụ

Tiếp nhận đơn từ channel (DMS/WEB/API) với externalOrderId + idempotency; UI import/manual channel selector.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Order Operator
- Integration

## 4. Preconditions

- Channel dictionary configured

## 5. Main Flow

1. Create with channel + externalOrderId.
2. Prevent duplicate external id per tenant.
3. Filter list by channel.

## 6. Alternate / Exception Flows

- Duplicate externalOrderId → return existing or conflict policy.

## 7. Business Rules

- IdempotencyKey + ExternalOrderId uniqueness policy chốt BO.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Channel | Y |  |
| ExternalOrderId | N | Unique optional |
| IdempotencyKey | N |  |

## 9. Permissions

- `OMS.ORDER.CREATE`

## 10. UI Requirements

- Channel select on create form

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Same externalOrderId twice
- When create
- Then 1 order only per policy

## 12. Audit & Side Effects

- Audit order.create channel

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
