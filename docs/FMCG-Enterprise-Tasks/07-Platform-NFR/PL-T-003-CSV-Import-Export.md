# PL-T-003 — CSV Import/Export Masters

| | |
|---|---|
| **ID** | PL-T-003 |
| **Priority** | P1 |
| **Traceability** | Master data ops |
| **Status** | TO-BE |
| **Estimate (gợi ý)** | 8–13 SP |

## 1. Mục tiêu nghiệp vụ

Import/export CSV NPP/Outlet/opening stock; validate; error report file.

## 2. AS-IS / GAP

| | |
|---|---|
| **AS-IS** | Baseline FEATURES/BRD. |
| **GAP** | Full UI + enterprise workflow. |

## 3. Actors

- Master Data Admin

## 4. Preconditions

- Template

## 5. Main Flow

1. Download template.
2. Upload.
3. Validate.
4. Commit OK rows.
5. Error file.

## 6. Alternate / Exception Flows

- Partial success OK with report.

## 7. Business Rules

- Max rows.
- Tenant stamp.

## 8. Fields / Data

| Field | Required | Rule |
|-------|----------|------|
| File | Y | CSV UTF-8 |

## 9. Permissions

- `MASTER.IMPORT`
- `MASTER.EXPORT`

## 10. UI Requirements

- Import wizard 3 steps

**Chuẩn UI:** page-container, page-header, base-table/detail, OnPush, Signal Store, loading/empty/error, confirm nhạy cảm.

## 11. Acceptance Criteria

**AC1**
- Given 100 valid outlets
- When import
- Then 100 created

**AC2**
- Given 1 bad row
- When import
- Then error file lists row

## 12. Audit & Side Effects

- Audit import job

## 13. UAT Scenario

1. Chuẩn bị master + user đúng role.
2. Chạy Main Flow trên UI.
3. Verify toàn bộ AC + audit.
4. Negative tests: 403, sai status, validation.

## 14. Notes / Open points

_Không có._

---
*FMCG Enterprise Tasks v2*
