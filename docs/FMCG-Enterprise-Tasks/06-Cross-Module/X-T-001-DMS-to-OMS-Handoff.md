# X-T-001 — DMS Order → OMS Handoff

| | |
|---|---|
| **ID** | X-T-001 |
| **Priority** | P1 |
| **Traceability** | BP-10, FR-DMS-042, FR-OMS-001 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8–13 SP |

## 1. Mục tiêu nghiệp vụ

Khi đơn field DMS Approved, tạo OMS order channel=DMS với externalOrderId; idempotent; UI badge đã đẩy OMS.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Sales Supervisor
- Order Ops
- Integration

## 4. Preconditions

- DMS order Approved
- System/integration có OMS.ORDER.CREATE

## 5. Main Flow

1. Trigger auto hoặc nút Push to OMS.
2. Map lines SKU/qty/price.
3. Set channel=DMS, externalOrderId=DMS id.
4. Idempotent.
5. UI link sang OMS order.

## 6. Alternate / Exception Flows

- Push 2 lần → cùng OMS order.
- SKU không map → exception OMS.

## 7. Business Rules

- Tối đa 1 OMS order / 1 DMS order.
- Giữ TenantId.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| ExternalOrderId | Y | DMS order id |
| Channel | Y | DMS |

## 9. Permissions

- `DMS.ORDER.APPROVE`
- `OMS.ORDER.CREATE`

## 10. UI Requirements

- Nút Push to OMS trên DMS detail
- Badge trạng thái handoff

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given DMS Approved
- When push
- Then OMS order created

**AC2**
- Given Push twice
- When push
- Then same OMS id

## 12. Audit & Side Effects

- Audit handoff both modules

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

Chốt auto vs manual với BO.

---
*FMCG Enterprise Tasks v2*
