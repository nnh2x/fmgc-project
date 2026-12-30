# Implementation status

## Architecture

```
Authentication (:8080)
       │ JWT
       ▼
FMCG Portal monolith  fmcg-dms-portal/
  API :8081   FE :4300   DB :55433
  Modules (folders): DMS | OMS | TMS | WMS
```

See `fmcg-dms-portal/MODULES.md` for folder map.

| Module | API | FE |
|--------|-----|-----|
| DMS | `/api/v1/dms` | `/dms/*` |
| OMS | `/api/v1/oms` | `/oms/*` |
| TMS | `/api/v1/tms` | `/tms/*` |
| WMS | `/api/v1/wms` | `/wms/*` |

| Doc | |
|-----|--|
| **BA / BRD (chi tiết)** | [`ba/00-INDEX.md`](./ba/00-INDEX.md) |
| Technical feature catalog | [`FEATURES.md`](./FEATURES.md) |
| Run | [`run.md`](./run.md) |
| Modules | [`../fmcg-dms-portal/MODULES.md`](../fmcg-dms-portal/MODULES.md) |
