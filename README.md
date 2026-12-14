# MvcMovie: Week 12 (Redis cache + Docker)

This branch adds two things to the MvcMovie app:

1. **A Redis cache** for the movie pages that are read most often.
2. **Docker**: the app and Redis both run in containers, started together with one `docker compose` command.

```
 Browser ──► web  (ASP.NET Core MVC, port 8080)
               │
               ├─ 1. look in Redis first ──────────► redis  (cache only, nothing saved to disk)
               │
               └─ 2. on a miss, read SQLite ───────► /app/data/mvcmovie.db
                                                     (Docker volume "movie-data", survives restarts)
```

---

## What's happening where

| File | What it does |
|---|---|
| `Services/MovieCache.cs` | **All the cache logic.** `GetOrCreateAsync` checks Redis and, if the data isn't there, loads it from the database and stores it. `InvalidateAsync` deletes cached entries after a change. If Redis is down, it logs a warning and uses the database instead. |
| `Controllers/MoviesController.cs` | Uses `MovieCache`. **Index** caches the genre list and the full movie list. **Details** caches each movie. **Create / Edit / Delete** clear the cache after saving. |
| `Program.cs` | Registers the Redis cache (every key starts with `MvcMovie:`) and `MovieCache`. At startup it runs `Database.Migrate()`, then `SeedData`. |
| `appsettings.json` | Connection strings for SQLite and Redis (`localhost:6379`). Also turns down EF Core's SQL logging so the cache messages are easy to see. |
| `Migrations/*_AddMovieValidation.cs` | Applies `[Required]` and `[StringLength]` (Title, Genre, Rating) to the database. Those attributes were added after `InitialCreate`, and EF refuses to migrate until the database matches the model. |
| `Dockerfile` | Builds the app in two stages: the SDK image compiles it, then a smaller runtime image runs it. Creates `/app/data` for the database and runs as the non-root `app` user on port 8080. |
| `.dockerignore` | Keeps `bin/`, `obj/`, `.git` and local `.db` files out of the image. |
| `compose.yaml` | Defines two services: `redis` and `web`. It points `web` at Redis and at the database in the volume (using environment variables), and starts `web` only once Redis is healthy. |

---

## How the cache works

**Reading:** the app checks Redis first. On a **miss** it reads the database, saves the result in Redis, and returns it. Next time it's a **hit**: no database query.

| Data | Redis key | Used by |
|---|---|---|
| Genre dropdown | `MvcMovie:movies:genres` | `/Movies` |
| Full movie list (no search or filter) | `MvcMovie:movies:all` | `/Movies` |
| One movie | `MvcMovie:movies:{id}` | `/Movies/Details/{id}` |

**Writing:** after a movie is created, edited or deleted, the app **deletes** these three keys: `movies:all`, `movies:genres` and `movies:{id}`. The next read loads fresh data. Deleting keys is safer than updating them, because the cache can never hold a half-updated value.

**What's not cached:**
- Searches and genre filters: there are too many combinations, and the same one is rarely repeated.
- The Edit and Delete pages: they should always show what's in the database.

**Safety nets:**
- Every entry **expires after 5 minutes**, even if a delete is missed.
- If **Redis is down**, the site keeps working from the database. Pages are just slower, and the log shows `Redis unavailable`.
- Redis saves nothing to disk, so after a restart the cache is empty and fills up again as pages are visited.

---

## How the database works in Docker

- The container uses **its own SQLite database**, at `/app/data/mvcmovie.db` inside the `movie-data` volume. Your local `.db` file is not used or changed.
- On first start, `Database.Migrate()` creates the tables and `SeedData` adds 4 movies.
- On later starts, `Migrate()` applies only migrations that haven't run yet, and the seed sees movies already exist and skips. **Your data is kept.**
- The data survives `docker compose down`, restarts and rebuilds. Only `docker compose down -v` deletes it.

---

## Run it

**You need:** Docker Desktop running. The .NET 11 SDK is needed only for Option B.

### Option A: everything in Docker

```sh
export JWT_KEY="$(openssl rand -base64 48)"
docker compose up --build
```

In PowerShell, set the key before starting Compose:

```powershell
$bytes = New-Object byte[] 48
$rng = [Security.Cryptography.RandomNumberGenerator]::Create()
$rng.GetBytes($bytes)
$env:JWT_KEY = [Convert]::ToBase64String($bytes)
docker compose up --build
```

Open **http://localhost:8080/Movies**

| To… | Run |
|---|---|
| Stop it (keep data) | `Ctrl+C`, or `docker compose down` |
| Start it again | `docker compose up` (add `--build` after code changes) |
| Delete all data and start fresh | `docker compose down -v` |

### Option B: app on your machine, Redis in Docker

```sh
docker compose up -d redis     # start only Redis
dotnet run                     # app connects to localhost:6379
```

Open **http://localhost:5003/Movies**

> The first `dotnet run` applies the `AddMovieValidation` migration to your local `.db` file. Your movies are kept.

Stop Redis afterwards with `docker compose down`.

---

## JWT API

`POST /api/auth/token` accepts the demo credentials `demo` / `password` and
returns a bearer token that expires after 30 minutes. Send that token in the
`Authorization: Bearer <token>` header when calling `GET /api/movies`.

For local development, store the signing key outside the repository:

```sh
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "<random secret of at least 32 characters>"
```

The app fails at startup if `Jwt:Key` is missing or shorter than 32 characters.

---

## See the cache working

```sh
# Watch cache messages (Option A)
docker compose logs -f web | grep Cache

# List what's in Redis
docker compose exec redis redis-cli --scan --pattern 'MvcMovie:*'

# Seconds until a key expires (starts at 300)
docker compose exec redis redis-cli ttl MvcMovie:movies:all
```

Try this:

1. Open `/Movies` twice. The log shows `Cache MISS movies:all`, then `Cache HIT  movies:all`.
2. Edit a movie. The log shows `Cache INVALIDATED ...`, and the key list is empty.
3. Run `docker compose stop redis` and reload `/Movies`. The page still works, and the log shows `Redis unavailable`.
4. Run `docker compose start redis`. Caching starts again.

---

## Expected warnings in the logs

| Warning | Meaning |
|---|---|
| `Failed to determine the https port for redirect` | The container serves plain HTTP on port 8080. Nothing to fix for local use. |
| `Storing keys in a directory ... may not be persisted` / `No XML encryptor configured` | ASP.NET's encryption keys live inside the container, so they're replaced when the container is recreated. If a form was opened before a restart, submitting it gives a 400 error. Reload the page and try again. |
| `... cannot be executed in a transaction` (first start only) | SQLite rebuilds the `Movie` table to apply `AddMovieValidation`. This is normal. |

## Troubleshooting

| Problem | Fix |
|---|---|
| `Cannot connect to the Docker daemon` | Start Docker Desktop. |
| `port is already allocated` (8080 or 6379) | Something else is using the port. Stop it, or change the left-hand port number in `compose.yaml`, e.g. `"8081:8080"`. |
| `unable to open database file` | Rebuild the image with `docker compose up --build`. If the volume was created by an older image, reset it with `docker compose down -v`. |
