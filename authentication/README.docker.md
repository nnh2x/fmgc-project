# Auth local via Docker (no yarn dev)

```bash
cd authentication
docker compose up -d --build
```

| Service | URL |
|---------|-----|
| Admin FE | http://localhost:4200 |
| API | http://localhost:8080 |
| Postgres | localhost:55432 |
| Redis | localhost:6379 |

**Login:** `admin@authentication.local` / `ChangeMe!12345`

```bash
# logs
docker compose logs -f api fe

# stop
docker compose down
```
