# Seed dữ liệu demo toàn hệ thống

## Chạy

```bash
# Cần Auth API :8080 + Portal API :8081
python3 scripts/seed-full-system.py
```

| | |
|--|--|
| Login | `admin@authentication.local` / `ChangeMe!12345` |
| Portal | http://localhost:4300 |
| Auth | http://localhost:4200 |

## Phạm vi dữ liệu (tenant Platform)

| Module | Nội dung |
|--------|----------|
| **DMS** | 3 NPP, 6 outlet, 1 tuyến, 12 tồn, visit, 2 đơn field, sell-in/out, target, credit, return field |
| **OMS** | 3 kho fulfill, đơn Draft→Submitted→Delivered, fulfillment, shipment, return+refund, exception, push từ DMS |
| **WMS** | 2 kho, location, stock, GR, transfer, map OMS↔WMS |
| **Trade Marketing** | Campaign, promo, budget, claim, POSM, execution (`/trade`) |
| **TMS Vận tải** | 5 carriers (`/transport`) |
| **Platform** | Feature flags, notifications |

Script **idempotent một phần** (tạo thêm nếu thiếu; không xóa data cũ).
