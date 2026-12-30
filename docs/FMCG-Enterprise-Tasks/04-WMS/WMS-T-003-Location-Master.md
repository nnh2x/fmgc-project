# WMS-T-003 — Warehouse Location Master UI

| | |
|---|---|
| **ID** | WMS-T-003 |
| **Priority** | P0 |
| **Traceability** | FR-WMS-010, UC-WMS-02 |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 3–5 SP |

## 1. Mục tiêu nghiệp vụ

Quản lý vị trí trong kho (RECEIVING/STORAGE/PICKING) trên UI.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | API create location. |
| **GAP** | FE. |

## 3. Actors

- WH Manager

## 4. Preconditions

- WH site exists

## 5. Main Flow

1. List locations by WH.
2. Create code+type.
3. Deactivate location.

## 6. Alternate / Exception Flows

- Duplicate code in WH fail.

## 7. Business Rules

- **BR-WMS-10** unique tenant+WH+code.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| WarehouseId | Y |  |
| Code | Y |  |
| Type | Y | STORAGE/… |

## 9. Permissions

- `WAREHOUSE.LOCATION.MANAGE`
- `WAREHOUSE.WAREHOUSE.VIEW`

## 10. UI Requirements

- Nested under WH detail

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given Manager
- When tạo LOC-A STORAGE
- Then thấy list

## 12. Audit & Side Effects

- Audit location.*

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
