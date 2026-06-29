# RedisDemo (.NET Web API)

This is a minimal production-ready .NET 8 Web API sample demonstrating Redis usage for distributed caching and simple distributed locking.

Quick start

- Run with Docker (includes Redis):

```bash
docker-compose up --build
```

- Or run locally against a Redis instance (set `REDIS_CONNECTION` env var):

```bash
cd "d:/Umesh/.NET Redis/RedisDemo"
dotnet restore
dotnet run --project RedisDemo.csproj
```

API endpoints

- `GET /cache/{key}` — get cached value
- `POST /cache/{key}` — set cached value (body raw string), query `ttlSeconds` optional
- `GET /cache/compute/{key}` — compute, cache and use distributed lock to prevent thundering herd
- `GET /health` — health checks (includes Redis)

Notes for production

- Supply `REDIS_CONNECTION` via secrets or environment variables (e.g. `redis:6379` for compose)
- Use managed, monitored Redis (clustered or managed services) in production
- Tune connection options in `RedisConnectionFactory` (timeouts, pool, sentinel/cluster)
- Consider using a robust RedLock library for strong distributed locks across clusters

