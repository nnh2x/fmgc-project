# X-T-003 — OMS Return → WMS Goods Receipt

| | |
|---|---|
| **ID** | X-T-003 |
| **Priority** | P1 |
| **Traceability** | BP-06, FR-OMS-041, FR-WMS-030 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8 SP |

## 1. Mục tiêu nghiệp vụ

Return OMS approved → tạo GR WMS restock (theo policy lý do).

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Return Manager
- WH Op

## 4. Preconditions

- Return approved
- Target WH

## 5. Main Flow

1. On approve: nếu restockable → GR draft.
2. WH confirm GR.
3. Link documents 2 chiều.

## 6. Alternate / Exception Flows

- Lý do non-restock → không tạo GR.

## 7. Business Rules

- Policy restock theo reason code.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| Restockable | Y | derived |
| TargetWarehouseId | Y | khi restock |

## 9. Permissions

- `OMS.RETURN.APPROVE`
- `WAREHOUSE.GOODS_RECEIPT.CREATE`

## 10. UI Requirements

- Return detail hiện link GR

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Return approved restockable
- When auto
- Then GR draft exists

## 12. Audit & Side Effects

- Audit bridge

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
