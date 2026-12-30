# FMCG Portal — Module layout (monolith)

Một solution / một process, **folder tách theo business module**.

## Phân ranh giới nghiệp vụ (quan trọng)

| Module | Tên đầy đủ | Có | **Không** thuộc module này |
|--------|------------|-----|----------------------------|
| **DMS** | Distribution Management | NPP, outlet, đơn bán field, tuyến, visit, tồn NPP | Đơn fulfill tập trung, kho WMS, trade campaign |
| **OMS** | Order Management | Đơn hàng lifecycle, fulfill, vận chuyển, ngoại lệ đơn, kho fulfill | Chiến dịch / KM / ngân sách trade |
| **TM** (`/tms`) | **Trade Marketing** | Chiến dịch, khuyến mãi, ngân sách trade | **Không phải Transport TMS**; không phải OMS |
| **WMS** | Warehouse Management | Kho vật lý, tồn kho, GR, transfer | OMS fulfill WH (khác vai trò) |

> Code/API path vẫn là `/tms` (Trade Marketing). Sidebar hiển thị **Trade Marketing** để tránh nhầm với Transport Management System.

```
OMS  ≠  Trade Marketing
OMS  =  order / ship / exception
TM   =  campaign / promotion / budget (gift-KM, ngân sách)
WMS  =  warehouse stock
```

## Backend

```
Modules/
  Dms/   Oms/   Tms/   Wms/   Platform/
Controllers/
  Dms/   Oms/   Tms/   Wms/   Platform/
```

| Module | API |
|--------|-----|
| DMS | `/api/v1/dms/*` |
| OMS | `/api/v1/oms/*` |
| TM  | `/api/v1/tms/*` |
| WMS | `/api/v1/wms/*` |

## Frontend

```
features/
  dms/   oms/   tms/   wms/   system/
```

Mỗi feature:

```
components/<x>-list/  services/  models/  store/  <x>.routes.ts
```

Chuẩn UI: `role/AI_CODEGEN_ROLE.md`
