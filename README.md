# JSONPlaceholder API tests (NUnit + HttpClient)

Simple automated tests for [JSONPlaceholder](https://jsonplaceholder.typicode.com): one **model**, one **API client**, one **base test class**, and small test files under `Tests/Posts/`.

## Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download) **8 or newer** (this repo uses `net10.0`; change `<TargetFramework>` in `ApiFramework.csproj` to `net8.0` if needed).

```bash
dotnet --version
```

## Run tests

```bash
cd /path/to/ApiFramework
dotnet test
```

## Base URL (not hardcoded in tests)

Default: `appsettings.json` → `JsonPlaceholder:BaseUrl`.

Override with an environment variable (read first):

```bash
export JSONPLACEHOLDER_BASE_URL=https://jsonplaceholder.typicode.com
dotnet test
```

Code: `Configuration/AppConfig.cs`.

## HTTP version

`JsonPlaceholderClient` sets **HTTP/1.0** on `HttpClient` (workspace rule).

## Layout

| Path | Purpose |
|------|---------|
| `Configuration/AppConfig.cs` | Reads URL from env or JSON file |
| `Models/Post.cs` | Matches `/posts` JSON (`userId`, `title`, …) |
| `Clients/JsonPlaceholderClient.cs` | GET/POST/PUT/DELETE + `ParsePost(s)` |
| `Tests/Base/ApiTestBase.cs` | Creates `Client` before each test |
| `Tests/Posts/*.cs` | One area of the API per file |

## What the tests cover

- GET `/posts` — 200, 100 items, each has `id`, `userId`, `title`, `body`
- GET `/posts/{id}` — 200 for id `1`, 404 for a missing id
- POST `/posts` — 201, body echoes what you sent
- PUT `/posts/{id}` — 200, updated fields
- DELETE `/posts/{id}` — 200

## CI (optional)

`.github/workflows/dotnet-test.yml` runs `dotnet test` on push/PR.
