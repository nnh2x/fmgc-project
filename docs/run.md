# FMCG Project — Hướng dẫn chạy local

| | |
|---|---|
| **Root** | `/Users/huy.ngo/Documents/fmgc-project` |
| **Login** | `admin@authentication.local` / `ChangeMe!12345` |

---

## Tổng quan dự án

| Dự án | Path | Vai trò |
|-------|------|---------|
| **Authentication** | `authentication/` | Login, JWT, user/role/permission/scope |
| **DMS Portal** | `fmcg-dms-portal/` | Nghiệp vụ DMS (NPP, outlet, đơn, tồn…) |
| **Docs** | `docs/` | Tài liệu kiến trúc & runbook |

### Port map

| Port | Dự án | Service |
|------|-------|---------|
| **4200** | Authentication | Admin FE |
| **8080** | Authentication | API |
| **55432** | Authentication | Postgres |
| **6379** | Authentication | Redis |
| **4300** | DMS Portal | Admin FE |
| **8081** | DMS Portal | API |
| **55433** | DMS Portal | Postgres |

### Phụ thuộc

| Dự án | Phụ thuộc |
|-------|-----------|
| Authentication | Không |
| DMS Portal | Cần **Authentication API :8080** (cùng JWT) |

---

# A. Authentication

| Thành phần | Path |
|------------|------|
| Backend | `authentication/authentication-admin-be/` |
| Frontend | `authentication/authentication-admin-fe/` |
| Compose full | `authentication/docker-compose.yml` |
| Compose BE only | `authentication/authentication-admin-be/docker-compose.yml` |

## A1. Cách chạy (khuyến nghị)

| Cách | Lệnh | FE | API |
|------|------|----|-----|
| **Docker full** | xem bảng dưới | Docker nginx | Docker |
| Process thật | infra Docker + `dotnet` + `ng` | yarn | dotnet |

### Docker full (không cần yarn)

| Bước | Lệnh |
|------|------|
| Start | `cd authentication && docker compose up -d --build` |
| Stop | `cd authentication && docker compose down` |
| Stop + xóa DB | `cd authentication && docker compose down -v` |
| Logs | `cd authentication && docker compose logs -f api fe` |

| URL | Mô tả |
|-----|--------|
| http://localhost:4200 | Admin FE |
| http://localhost:8080 | API |
| http://localhost:8080/health | Health check |

| Container | Image / role | Port host |
|-----------|--------------|-----------|
| `authentication-fe` | nginx + Angular build | 4200 |
| `authentication-api` | .NET Auth API | 8080 |
| `authentication-postgres` | Postgres 16 | 55432 |
| `authentication-redis` | Redis 7 | 6379 |

## A2. Chạy tách (Docker infra + process)

### Infra

| Bước | Lệnh |
|------|------|
| Start PG + Redis | `cd authentication/authentication-admin-be && docker compose up -d postgres redis` |
| Stop | `cd authentication/authentication-admin-be && docker compose down` |

### API (port 8080)

| | |
|---|---|
| **Directory** | `authentication/authentication-admin-be` |
| **Lệnh** | xem block bên dưới |
| **Health** | http://localhost:8080/health |

```bash
cd /Users/huy.ngo/Documents/fmgc-project/authentication/authentication-admin-be

ASPNETCORE_URLS=http://localhost:8080 \
ASPNETCORE_ENVIRONMENT=Development \
ConnectionStrings__Default='Host=127.0.0.1;Port=55432;Database=authentication;Username=authentication;Password=authentication_dev_password' \
ConnectionStrings__Redis='127.0.0.1:6379' \
dotnet run --project src/Authentication.Api --no-launch-profile
```

| Biến môi trường | Giá trị |
|-----------------|---------|
| `ASPNETCORE_URLS` | `http://localhost:8080` |
| `ConnectionStrings__Default` | `Host=127.0.0.1;Port=55432;Database=authentication;Username=authentication;Password=authentication_dev_password` |
| `ConnectionStrings__Redis` | `127.0.0.1:6379` |

### FE yarn (chỉ khi không dùng Docker FE)

| | |
|---|---|
| **Directory** | `authentication/authentication-admin-fe` |
| **URL** | http://127.0.0.1:4200 |
| **Proxy** | `/api` → `http://127.0.0.1:8080` |

```bash
cd /Users/huy.ngo/Documents/fmgc-project/authentication/authentication-admin-fe
yarn install
npx ng serve --configuration development --host 127.0.0.1 --port 4200 --proxy-config proxy.conf.json
```

## A3. Build & test

| Việc | Lệnh |
|------|------|
| Build BE | `cd authentication/authentication-admin-be && dotnet build Authentication.sln` |
| Unit test BE | `cd authentication/authentication-admin-be && dotnet test tests/Authentication.UnitTests` |
| Build FE prod | `cd authentication/authentication-admin-fe && yarn build --configuration production` |

## A4. Cấu hình token

| Key | File / env | Giá trị local |
|-----|------------|---------------|
| Access token | `Jwt:AccessTokenMinutes` | **1440** (24h) |
| Refresh token | `Jwt:RefreshTokenDays` | **30** |
| Session | `Security:SessionDays` | **30** |
| MFA challenge | `Jwt:MfaChallengeMinutes` | **15** |

| File |
|------|
| `authentication/authentication-admin-be/src/Authentication.Api/appsettings.json` |

Docker env tương đương: `Jwt__AccessTokenMinutes=1440`, `Jwt__RefreshTokenDays=30`.

## A5. Connection / JWT

| Mục | Giá trị |
|-----|---------|
| Postgres | `Host=127.0.0.1;Port=55432;Database=authentication;Username=authentication;Password=authentication_dev_password` |
| Redis | `127.0.0.1:6379` |
| Jwt Issuer | `authentication.platform` |
| Jwt Audience | `authentication.api` |
| Jwt SigningKey | trong `appsettings.json` (DMS phải trùng) |

---

# B. DMS Portal

| Thành phần | Path |
|------------|------|
| Backend | `fmcg-dms-portal/fmcg-dms-portal-be/` |
| Frontend | `fmcg-dms-portal/fmcg-dms-portal-fe/` |
| Compose BE | `fmcg-dms-portal/fmcg-dms-portal-be/docker-compose.yml` |

## B1. Infra Docker

| Bước | Lệnh |
|------|------|
| Start Postgres | `cd fmcg-dms-portal/fmcg-dms-portal-be && docker compose up -d postgres` |
| Stop | `cd fmcg-dms-portal/fmcg-dms-portal-be && docker compose down` |

| Container | Port host |
|-----------|-----------|
| `fmcg-dms-postgres` | **55433** |

## B2. API (port 8081)

| | |
|---|---|
| **Directory** | `fmcg-dms-portal/fmcg-dms-portal-be` |
| **Health** | http://localhost:8081/health |
| **Phụ thuộc** | Auth API `:8080` đang chạy |

```bash
cd /Users/huy.ngo/Documents/fmgc-project/fmcg-dms-portal/fmcg-dms-portal-be

ASPNETCORE_URLS=http://localhost:8081 \
ASPNETCORE_ENVIRONMENT=Development \
ConnectionStrings__Default='Host=127.0.0.1;Port=55433;Database=fmcg_dms;Username=fmcg_dms;Password=fmcg_dms_dev_password' \
dotnet run --project src/FmcgDms.Api --no-launch-profile
```

| Biến môi trường | Giá trị |
|-----------------|---------|
| `ASPNETCORE_URLS` | `http://localhost:8081` |
| `ConnectionStrings__Default` | `Host=127.0.0.1;Port=55433;Database=fmcg_dms;Username=fmcg_dms;Password=fmcg_dms_dev_password` |

## B3. FE (port 4300)

| | |
|---|---|
| **Directory** | `fmcg-dms-portal/fmcg-dms-portal-fe` |
| **URL** | http://127.0.0.1:4300 |

```bash
cd /Users/huy.ngo/Documents/fmgc-project/fmcg-dms-portal/fmcg-dms-portal-fe
yarn install
npx ng serve --configuration development --host 127.0.0.1 --port 4300 --proxy-config proxy.conf.json
```

| Proxy path | Target |
|------------|--------|
| `/api/v1/auth`, `/users`, `/roles`, `/sessions`, … | Auth `:8080` |
| `/api/v1/dms` | DMS `:8081` |

## B4. Build & test

| Việc | Lệnh |
|------|------|
| Build BE | `cd fmcg-dms-portal/fmcg-dms-portal-be && dotnet build FmcgDms.sln` |
| Unit test | `cd fmcg-dms-portal/fmcg-dms-portal-be && dotnet test tests/FmcgDms.UnitTests` |

## B5. Connection / JWT (phải khớp Auth)

| Mục | Giá trị |
|-----|---------|
| Postgres | `Host=127.0.0.1;Port=55433;Database=fmcg_dms;Username=fmcg_dms;Password=fmcg_dms_dev_password` |
| Jwt Issuer | `authentication.platform` |
| Jwt Audience | `authentication.api` |
| Jwt SigningKey | **Giống Auth** `appsettings.json` |

### API DMS chính

| Method | Path | Ghi chú |
|--------|------|---------|
| GET/POST | `/api/v1/dms/distributors` | Nhà phân phối |
| GET/POST | `/api/v1/dms/outlets` | Điểm bán |
| GET/POST | `/api/v1/dms/sales-orders` | Đơn hàng |
| GET/POST | `/api/v1/dms/routes` | Tuyến |
| GET/POST | `/api/v1/dms/visits` | Viếng thăm |
| GET/POST | `/api/v1/dms/inventory` | Tồn kho |
| GET/POST | `/api/v1/dms/sell-transactions` | Sell-in / sell-out |
| GET/POST | `/api/v1/dms/targets` | Target |
| GET/POST | `/api/v1/dms/credit` | Công nợ hạn mức |
| GET/POST | `/api/v1/dms/returns` | Trả hàng |
| GET | `/api/v1/dms/me/access-context` | Quyền + scope |

---

# C. Full stack — checklist

| # | Việc | Dự án | Lệnh tóm tắt |
|---|------|-------|--------------|
| 1 | Auth Docker full **hoặc** PG+Redis | Authentication | `cd authentication && docker compose up -d --build` |
| 2 | (Nếu không Docker FE) Auth API | Authentication | `dotnet run` → `:8080` |
| 3 | DMS Postgres | DMS | `cd fmcg-dms-portal-be && docker compose up -d postgres` |
| 4 | DMS API | DMS | `dotnet run` → `:8081` |
| 5 | DMS FE | DMS | `ng serve` → `:4300` |

| Mở browser | URL |
|------------|-----|
| Auth Admin | http://localhost:4200 |
| DMS Portal | http://localhost:4300 |

---

# D. Dọn port / stop

| Mục tiêu | Lệnh |
|----------|------|
| Kill process theo port | xem block dưới |
| Stop Auth compose | `cd authentication && docker compose down` |
| Stop DMS compose | `cd fmcg-dms-portal/fmcg-dms-portal-be && docker compose down` |
| Xóa container lẻ | `docker rm -f authentication-fe authentication-api authentication-postgres authentication-redis fmcg-dms-postgres` |

```bash
for p in 4200 4300 5080 8080 8081 55432 55433 6379 6380; do
  pids=$(lsof -tiTCP:$p -sTCP:LISTEN 2>/dev/null)
  [ -n "$pids" ] && kill -9 $pids 2>/dev/null && echo "killed $p" || echo "free $p"
done
```

| Port | Service bị kill |
|------|-----------------|
| 4200 | Auth FE |
| 4300 | DMS FE |
| 8080 | Auth API |
| 8081 | DMS API |
| 55432 | Auth Postgres |
| 55433 | DMS Postgres |
| 6379 | Auth Redis |

---

# E. Smoke test

| Test | Lệnh | Kỳ vọng |
|------|------|---------|
| Auth health | `curl -s http://127.0.0.1:8080/health` | `200` |
| DMS health | `curl -s http://127.0.0.1:8081/health` | `200` |
| Auth FE | `curl -s -o /dev/null -w '%{http_code}' http://127.0.0.1:4200/` | `200` |
| DMS FE | `curl -s -o /dev/null -w '%{http_code}' http://127.0.0.1:4300/` | `200` |
| Login API | block dưới | `success: true` |
| Login qua FE nginx | đổi host thành `:4200` | `success: true` |

```bash
curl -s -X POST http://127.0.0.1:8080/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@authentication.local","password":"ChangeMe!12345"}'
```

```bash
# Qua Docker FE proxy
curl -s -X POST http://127.0.0.1:4200/api/v1/auth/login \
  -H 'Content-Type: application/json' \
  -d '{"email":"admin@authentication.local","password":"ChangeMe!12345"}'
```

---

# F. Tóm tắt một dòng

| Muốn | Làm |
|------|-----|
| **Chỉ Auth, nhanh nhất** | `cd authentication && docker compose up -d --build` → http://localhost:4200 |
| **Auth + DMS dev** | Auth Docker (hoặc API :8080) + DMS PG + API :8081 + FE :4300 |
| **Dọn sạch** | Kill ports bảng D + `docker compose down` từng dự án |
