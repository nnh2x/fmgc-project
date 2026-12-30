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

Run: `docs/run.md`
