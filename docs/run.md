# FMCG Project — Chạy local (Monolith)

| | |
|---|---|
| **Root** | `/Users/huy.ngo/Documents/fmgc-project` |
| **Login** | `admin@authentication.local` / `ChangeMe!12345` |
| **Kiến trúc** | **Auth (identity) tách** + **1 Portal monolith** (DMS + OMS + Trade + WMS) |
| **BA / BRD** | [`ba/00-INDEX.md`](./ba/00-INDEX.md) |

---

## Tổng quan

| Dự án | Path | Vai trò |
|-------|------|---------|
| **Authentication** | `authentication/` | Login, JWT, user/role/permission |
| **FMCG Portal** | `fmcg-dms-portal/` | **Monolith** DMS + OMS + TMS + WMS — 1 BE, 1 FE, 1 DB |

### Port map

| Port | Service |
|------|---------|
| **4200** | Auth Admin FE |
| **8080** | Authentication API |
| **55432** | Auth Postgres |
| **6379** | Auth Redis |
| **4300** | **Portal FE** (DMS / OMS / TWS) |
| **8081** | **Portal API** (`/api/v1/dms`, `/oms`, `/tms`, `/wms`) |
| **55433** | Portal Postgres (schemas `dms`, `oms`, `tws` (TMS+WMS tables)) |

### Phụ thuộc

| App | Cần |
|-----|-----|
| Auth | — |
| Portal | Auth API `:8080` + cùng JWT SigningKey (base64) |

---

# A. Authentication

### Docker full (khuyến nghị)

```bash
cd /Users/huy.ngo/Documents/fmgc-project/authentication
docker compose up -d --build
```

| URL | |
|-----|--|
| FE | http://localhost:4200 |
| API | http://localhost:8080/health |

### Process (infra Docker)

```bash
cd authentication/authentication-admin-be
docker compose up -d postgres redis

ASPNETCORE_URLS=http://localhost:8080 ASPNETCORE_ENVIRONMENT=Development \
ConnectionStrings__Default='Host=127.0.0.1;Port=55432;Database=authentication;Username=authentication;Password=authentication_dev_password' \
ConnectionStrings__Redis='127.0.0.1:6379' \
dotnet run --project src/Authentication.Api --no-launch-profile
```

---

# B. FMCG Portal monolith

| | Path |
|---|------|
| BE | `fmcg-dms-portal/fmcg-dms-portal-be/` |
| FE | `fmcg-dms-portal/fmcg-dms-portal-fe/` |

```bash
# Postgres
cd /Users/huy.ngo/Documents/fmgc-project/fmcg-dms-portal/fmcg-dms-portal-be
docker compose up -d postgres

# API :8081
ASPNETCORE_URLS=http://localhost:8081 ASPNETCORE_ENVIRONMENT=Development \
ConnectionStrings__Default='Host=127.0.0.1;Port=55433;Database=fmcg_dms;Username=fmcg_dms;Password=fmcg_dms_dev_password' \
dotnet run --project src/FmcgDms.Api --no-launch-profile

# FE :4300
cd ../fmcg-dms-portal-fe
yarn install   # lần đầu
npx ng serve --configuration development --host 127.0.0.1 --port 4300 --proxy-config proxy.conf.json
```

| URL | |
|-----|--|
| Portal | http://127.0.0.1:4300 |
| Health | http://127.0.0.1:8081/health |

### API (cùng process)

| Module | Prefix |
|--------|--------|
| DMS | `/api/v1/dms/*` |
| OMS | `/api/v1/oms/*` |
| TMS | `/api/v1/tms/*` |
| WMS | `/api/v1/wms/*` |

### FE menu

| Nhóm | Màn |
|------|-----|
| DMS | NPP, outlet, đơn bán, tuyến, visit, tồn |
| OMS | Orders, shipments, WH, exceptions |
| TMS | Campaigns, promotions, budgets |
| WMS | Warehouses, stock |
| System | User / role (proxy Auth) |

### DB

```text
Host=127.0.0.1;Port=55433;Database=fmcg_dms;Username=fmcg_dms;Password=fmcg_dms_dev_password
```

Schemas: **`dms`** · **`oms`** · **`tws`**

JWT: Auth `SigningKey` base64 → Portal `Convert.FromBase64String`.

---

# C. Full stack

| # | Việc |
|---|------|
| 1 | Auth Docker → `:4200` / `:8080` |
| 2 | Portal PG → `:55433` |
| 3 | Portal API → `:8081` |
| 4 | Portal FE → `:4300` |

---

# D. Kill ports

```bash
for p in 4200 4300 8080 8081 55432 55433 6379; do
  pids=$(lsof -tiTCP:$p -sTCP:LISTEN 2>/dev/null)
  [ -n "$pids" ] && kill -9 $pids && echo "killed $p" || echo "free $p"
done
```

---

# E. Smoke

```bash
curl -s http://127.0.0.1:8080/health
curl -s http://127.0.0.1:8081/health

TOKEN=$(curl -s -X POST http://127.0.0.1:8080/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@authentication.local","password":"ChangeMe!12345"}' \
  | python3 -c "import sys,json; print(json.load(sys.stdin)['data']['tokens']['accessToken'])")

curl -s http://127.0.0.1:8081/api/v1/dms/distributors -H "Authorization: Bearer $TOKEN" | head -c 120; echo
curl -s http://127.0.0.1:8081/api/v1/oms/warehouses -H "Authorization: Bearer $TOKEN" | head -c 120; echo
curl -s "http://127.0.0.1:8081/api/v1/tws/campaigns?page=1" -H "Authorization: Bearer $TOKEN" | head -c 120; echo
```

---

# F. Build

```bash
cd authentication/authentication-admin-be && dotnet build
cd fmcg-dms-portal/fmcg-dms-portal-be && dotnet build FmcgDms.sln
```
