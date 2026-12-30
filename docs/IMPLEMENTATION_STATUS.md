# Implementation status

## Architecture

```
Authentication (:8080)
       │ JWT
       ▼
FMCG Portal monolith  fmcg-dms-portal/
  API :8081   FE :4300   DB :55433
  Modules: DMS | OMS | Trade Marketing (/tms) | WMS | Platform
```

| Module | API | FE |
|--------|-----|-----|
| DMS | `/api/v1/dms` | `/dms/*` |
| OMS | `/api/v1/oms` | `/oms/*` |
| Trade | `/api/v1/tms` | `/tms/*` |
| WMS | `/api/v1/wms` + `/platform/wms/*` | `/wms/*` |
| Platform | `/api/v1/platform` | `/system/*` |

| Doc | |
|-----|--|
| **BA / BRD** | [`ba/00-INDEX.md`](./ba/00-INDEX.md) |
| **Enterprise Tasks** | [`FMCG-Enterprise-Tasks/00-INDEX.md`](./FMCG-Enterprise-Tasks/00-INDEX.md) |
| Technical catalog | [`FEATURES.md`](./FEATURES.md) |
| Run | [`run.md`](./run.md) |

---

## Full task coverage (2026-12-31) — P0 + P1 + P2 core

### OMS
| Path / API | Capability |
|------------|------------|
| `/oms/orders` | Submit / Confirm / Allocate / Hold / Unhold / Cancel / Promo / Timeline |
| `/oms/fulfillments` | Pick & pack |
| `/oms/shipments` | Status + POD |
| `/oms/returns` | Approve / Refund (+ auto GR draft restock) |
| `/oms/exceptions` | Resolve |
| `POST .../push-from-dms` | DMS→OMS handoff |
| Allocate + WH link | OMS↔WMS availability check |

### DMS
| Path | Capability |
|------|------------|
| distributors/outlets | Create + Edit |
| routes | Outlet assignment |
| visits | Check-in (GPS) / Complete / Cancel |
| sales-orders | Submit / Approve / Cancel / **Đẩy OMS** |
| inventory | Upsert + Adjust |
| sell / targets / credit / returns | Commercial full |

### Trade Marketing (`/tms`)
| Path | Capability |
|------|------------|
| campaigns | Submit → Approve → Publish |
| promotions | Activate |
| budgets | Create + Commit + Actual |
| claims | Submit / Approve |
| posm | Create + Adjust |
| executions | Create + Submit score |

### WMS
| Path | Capability |
|------|------------|
| dashboard | Counts + low stock |
| warehouses / locations / stock | Master |
| goods-receipts / transfers | Confirm / Approve + stock movements |
| cycle-counts | Create → Count → Post variance |
| stock-movements | History |
| warehouse-links | Map OMS WH ↔ WMS site |

### Platform / System
| Path | Capability |
|------|------------|
| scopes | Data scope assign/deactivate |
| notifications | Inbox + mark read |
| feature-flags | Upsert flags (e.g. AUTO_DMS_OMS) |
| import | CSV NPP / Outlet |
| audit | Auth + Portal merge |
| health | Postgres check + X-Correlation-Id |

### Cross-module
- **X-T-001** DMS order → OMS (`push-to-oms`)
- **X-T-002** Allocate checks WMS when linked
- **X-T-003** OMS return approve → WMS GR draft
- **X-T-004** Apply promo on OMS order
- **X-T-005** CustomerId from outlet on handoff

### Still out of product scope (optional polish)
- Auth Admin MFA challenge / Tenant admin / Session UI (Auth product FE separate)
- Full offline mobile PWA
- AI planogram / complex pricing engine

**Restart API + FE + hard refresh** to load full menu.
