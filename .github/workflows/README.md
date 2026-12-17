# CI: GitHub Actions

[`ci.yml`](ci.yml) runs on GitHub's servers whenever code is pushed or a pull request is opened ([details](#when-it-runs)). It checks two things: that the app **compiles**, and that it **works when started with Docker**: it starts up, shows the seeded movies, and caches them in Redis. If either check fails, the commit gets a red ✗ on GitHub.

Nothing is published or deployed. The workflow only reads the code.

```
 push / pull request
        │
        ▼
 ┌─────────────────┐   passes   ┌──────────────────────────────────────────────┐
 │ Build (.NET 11) │ ─────────► │ Docker smoke test                            │
 │  restore, build │            │  compose up → /Movies 200 → seed → Redis key │
 └─────────────────┘            └──────────────────────────────────────────────┘
      ~1 min                                      ~1 min
```

Each job runs on a fresh Ubuntu machine that is thrown away afterwards. Nothing carries over between runs.

---

## When it runs

| Event | Runs? |
|---|---|
| Push to `main` or `gitaction` | Yes |
| Pull request into `main` | Yes. It tests the code as it would be **after** the merge. |
| "Run workflow" button in the **Actions** tab | Yes. The button appears only once `ci.yml` is on `main`. |
| Push to any other branch | No. Add the branch to `on.push.branches` in `ci.yml`. |

A new push to the same branch cancels the run that is still going (`concurrency`), so only the latest commit is checked.

---

## Job 1: Build (.NET 11)

| Step | What it does |
|---|---|
| Check out code | Copies the repo onto the runner. The machine starts empty. |
| Install .NET 11 SDK | `actions/setup-dotnet` installs the newest `11.0.x` SDK, or uses it if the runner already has one. |
| Restore NuGet packages | `dotnet restore` |
| Build (Release) | `dotnet build --configuration Release`. Any compile error fails the job here. |

If this job fails, the Docker smoke test is skipped (`needs: build`). There's no point building an image from code that doesn't compile.

---

## Job 2: Docker smoke test

This job starts the app the same way you do locally, using [`compose.yaml`](../../compose.yaml) and the [`Dockerfile`](../../Dockerfile), and then checks it from the outside with `curl`.

| Step | What it checks |
|---|---|
| Build image and start web + Redis | The image builds, and Redis passes its healthcheck. `web` only starts after that. |
| Wait for `/Movies` to return 200 | The app starts. Startup runs the migrations and the seed, so it retries for up to 90 seconds. |
| Check the seeded movies are listed | `/Movies` contains **"When Harry Met Sally"**: the database was created, migrated and seeded inside the container. |
| Check Redis is used as the cache | After loading `/Movies`, Redis contains the key **`MvcMovie:movies:all`**. |
| Show container logs | Runs **only if a step failed** (`if: failure()`). It prints the web and Redis logs, so the cause is in the job output. |
| Stop and remove containers | Runs **every time** (`if: always()`), whether the job passed or failed. |

### Why the separate Redis check?

The app is built to keep working when Redis is down. `MovieCache` falls back to the database. So `/Movies` returns 200 **even if Redis is broken**. A status code alone can't tell you whether caching works.

Looking for the key in Redis can. We tested this by pointing the app at a Redis host that doesn't exist: the 200 check and the seed check both passed, the Redis check failed, and the logs step showed `Redis unavailable`.

### Things the smoke test depends on

If you change any of these, update `ci.yml` too, or the job will fail even though the app is fine:

- The seeded title **"When Harry Met Sally"** in `Models/SeedData.cs`
- The cache key **`movies:all`** in `Services/MovieCache.cs`, and the **`MvcMovie:`** prefix in `Program.cs`
- The service name **`redis`** and the port **8080** in `compose.yaml`

---

## Settings at the top of `ci.yml`

| Setting | Why |
|---|---|
| `permissions: contents: read` | Every run gets an automatic `GITHUB_TOKEN`. This limits it to reading the repo. |
| `concurrency` | Cancels an older run on the same branch when you push again. |
| `timeout-minutes` (10 and 15) | A stuck container fails the job after 10–15 minutes, instead of the default 6 hours. |
| `COMPOSE_PROJECT_NAME: mvcmovie-ci` | Gives the CI containers and volume their own names. That way, running the same commands on your machine can't touch your real `mvcmovie` stack or its data. |

---

## Seeing the results

- **On GitHub:** the **Actions** tab lists every run. Open one to see each job and the log of each step. Commits and pull requests show ✓ or ✗ next to them.
- **From the terminal**, with the [GitHub CLI](https://cli.github.com):

```sh
gh run list --limit 5          # recent runs
gh run watch                   # follow a run live
gh run view --log-failed       # only the log of the step that failed
```

### When a run fails

Open the failed job and find the first red step. Failed checks also print a one-line `::error::` message, which GitHub shows in the run summary.

| Failing step | Usual cause |
|---|---|
| Build (Release) | A compile error. The log shows the file and line. |
| Build image and start web + Redis | A problem in the `Dockerfile`, or Redis never became healthy. |
| Wait for `/Movies` to return 200 | The app crashed on startup, often in a migration or the seed. Check **Show container logs**. |
| Check the seeded movies are listed | The seed data changed. See [Things the smoke test depends on](#things-the-smoke-test-depends-on). |
| Check Redis is used as the cache | The app can't reach Redis. The logs show `Redis unavailable`. Check `ConnectionStrings__Redis` in `compose.yaml`. |

### Lines in the log that are **not** problems

| You see | Meaning |
|---|---|
| `curl: (56) Recv failure: Connection reset by peer` | An early retry while the app was still starting. The step passes once the app answers. |
| `echo "::error::..."` inside a step's script | GitHub prints each script before running it. This is the script text, not an error. |
| `warning NU1608` / `NU1901` during the build | Package warnings from the scaffolding packages. They don't fail the build. |
| `Failed to determine the https port for redirect` | The container serves plain HTTP on 8080. The same warning appears locally. |

---

## Run the same checks on your machine

Run these from the repo root. The CI stack uses ports **8080** and **6379**, the same as your own, so stop your stack first: `stop` keeps your data.

```sh
docker compose stop                         # your stack (data is kept)

# Job 1: build
dotnet restore
dotnet build --configuration Release --no-restore

# Job 2: smoke test, under its own project name
export COMPOSE_PROJECT_NAME=mvcmovie-ci
docker compose up --detach --build
curl -fsS -o /dev/null --retry 45 --retry-delay 2 --retry-all-errors http://localhost:8080/Movies && echo "App is up"
curl -fsS http://localhost:8080/Movies | grep -q "When Harry Met Sally" && echo "Seed data found"
docker compose exec -T redis redis-cli --scan --pattern 'MvcMovie:*'   # expect MvcMovie:movies:all
docker compose down --volumes               # removes the mvcmovie-ci containers and volume only
unset COMPOSE_PROJECT_NAME

docker compose start                        # your stack again
```

> **Careful:** run `docker compose down --volumes` only while `COMPOSE_PROJECT_NAME=mvcmovie-ci` is set. Without it, the command deletes **your** `mvcmovie_movie-data` volume and every movie in it.

---

## Changing the workflow

| To… | Edit `ci.yml` |
|---|---|
| Run CI on another branch | Add it to `on.push.branches` |
| Run unit tests (once a test project exists) | Add `- run: dotnet test --configuration Release --no-build` after the Build step |
| Stop double runs when a PR from `gitaction` is open | Remove `gitaction` from `on.push.branches`. The PR trigger already covers it. |

Check the file before pushing with [actionlint](https://github.com/rhysd/actionlint). It also runs shellcheck on the scripts, and prints nothing when there are no problems:

```sh
docker run --rm -v "$PWD:/repo" --workdir /repo rhysd/actionlint:1.7.12
```
