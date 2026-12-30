# FMCG Portal (monolith)

**1 BE · 1 FE · 1 DB** — module folders: **DMS · OMS · TMS · WMS**

| | |
|---|---|
| API | http://localhost:8081 |
| FE | http://localhost:4300 |
| DB | Postgres `:55433` |

Auth identity: `../authentication` (`:8080`).

## Modules

| Module | Ý nghĩa | API | FE |
|--------|---------|-----|-----|
| **DMS** | Distribution (NPP, outlet, đơn bán, tuyến…) | `/api/v1/dms` | `/dms/*` |
| **OMS** | Order management (lifecycle, fulfill, ship) | `/api/v1/oms` | `/oms/*` |
| **TMS** | Trade marketing (campaign, promo, budget) | `/api/v1/tms` | `/tms/*` |
| **WMS** | Warehouse (site, stock, GR, transfer) | `/api/v1/wms` | `/wms/*` |

Chi tiết folder: [`MODULES.md`](./MODULES.md)  
Chạy: [`../docs/run.md`](../docs/run.md)
