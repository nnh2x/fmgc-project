# FMCG Enterprise Tasks — Index

| | |
|---|---|
| **Phiên bản** | **2.0** |
| **Ngày** | 2026-12-31 |
| **Tổng task** | **48** |
| **Mục tiêu** | Full backlog enterprise: UI workflow + rules + AC + audit + tính năng bổ sung |
| **Nguồn** | `docs/ba` BRD-01…09, FEATURES, codebase |
| **Chuẩn** | `00-Overview/00-TASK-STANDARD.md` (14 mục bắt buộc) |

## Cấu trúc folder

| Folder | Domain |
|--------|--------|
| `00-Overview` | Chuẩn viết task + Wave A/B/C |
| `01-IAM` | User lifecycle, scope, role matrix, MFA, tenant, session |
| `02-DMS` | Master, visit, order desk, inventory, commercial, credit, GPS |
| `03-OMS` | Workbench, fulfill, ship/POD, return, exception, hold, timeline, channel |
| `04-WMS` | GR, transfer, location, stock history, dashboard, cycle count |
| `05-Trade` | Campaign, claim/budget, promo, POSM, execution, budget commit |
| `06-Cross-Module` | DMS→OMS, OMS↔WMS, return→GR, promo on order, customer master |
| `07-Platform-NFR` | Audit, notify, CSV import, observability, flags, mobile field |

## Mã task

`IAM-T` · `DMS-T` · `OMS-T` · `WMS-T` · `TM-T` · `X-T` · `PL-T`

## Ưu tiên

| Mức | Wave | Ý nghĩa |
|-----|------|---------|
| **P0** | A | Full luồng chính usable trên UI |
| **P1** | B | Kiểm soát sâu + liên module + commercial |
| **P2** | C | Nâng cao (GPS, cycle count, promo engine, flags…) |

## Cách dùng

1. `00-TASK-STANDARD.md` → 2. `01-PRIORITY.md` → 3. `TASK-LIST.md` → 4. file task  
5. Trace FR: `docs/ba/09-FR-TRACEABILITY.md`

## Liên kết

- BRD: [`../ba/00-INDEX.md`](../ba/00-INDEX.md)
- Features tech: [`../FEATURES.md`](../FEATURES.md)
- Run: [`../run.md`](../run.md)

---

**v2 notes:** Viết full 14 mục/task; mở rộng từ 15 → 48 task; tự thêm credit control, handoff, notify, CSV, flags, mobile field, cycle count, promo-on-order, customer master, hold, timeline, channel intake, POSM, execution, budget commit, stock history, WH dashboard…
