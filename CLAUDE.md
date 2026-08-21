# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## What this is

Backend API for a personal "skill tree" website (SkillTreeAPI). ASP.NET Core 9 / EF Core, SQL Server. A separate Vue 3 + TypeScript + Vite frontend lives at `D:\SideProject\SkillTree-FrontEnd\FrontEnd` (sibling directory, separate git repo). The read side is fully wired up: frontend's `getSkills()`/`getSkillNotes()`/`getNote()` (`src/api/skills.ts`, `src/api/notes.ts`) call the real `GET /api/skills`, `GET /api/skills/{slug}/notes`, `GET /api/notes/{slug}` endpoints. Frontend API function names are kept aligned with backend controller action names (`Get*` prefix, not `fetch*`) — apply that when adding new frontend API functions too. The write side (preview/create/update/delete a skill) is still frontend-mock-only; see the frontend's own `CLAUDE.md` for the data-source mismatch that needs resolving before wiring those up.

## Commands

Build / run (from repo root):
```
dotnet build
dotnet run --project SkillTreeAPI
```
Runs on `http://localhost:5028` (see `SkillTreeAPI/Properties/launchSettings.json`); Swagger UI at `/swagger` in Development.

EF Core migrations — `SkillTreeDbContext` lives in `SkillTreeAPI.Core`, but the startup/config project is `SkillTreeAPI`, so both flags are required:
```
dotnet tool restore
dotnet ef migrations add <Name> --project SkillTreeAPI.Core --startup-project SkillTreeAPI
dotnet ef database update --project SkillTreeAPI.Core --startup-project SkillTreeAPI
```
(`dotnet tool restore` installs `dotnet-ef` from the local manifest in `.config/dotnet-tools.json`.)

There is no test project yet.

## Local DB connection

The real SQL Server connection string is **not** in any `appsettings*.json` — it's stored in .NET User Secrets (`SkillTreeAPI/SkillTreeAPI.csproj` has a `<UserSecretsId>`), scoped to Development only:
```
dotnet user-secrets set "ConnectionStrings:Default" "<connection string>" --project SkillTreeAPI/SkillTreeAPI.csproj
```
`appsettings.json` keeps `ConnectionStrings:Default` as an empty string so it's safe to commit. Non-Development environments (Docker/K8s, once deployed) are expected to supply it via the `ConnectionStrings__Default` environment variable.

## Architecture

**Two projects:**
- `SkillTreeAPI` — the web host: `Program.cs` entry point, `Controllers/`, `appsettings*.json`.
- `SkillTreeAPI.Core` — class library: domain models (`Models/`), EF Core `DbContext` and repositories (`Repositories/`), migrations (`Data/Migrations/`).

  Note: `SkillTreeAPI.Core/Program.cs` and `SkillTreeAPI.Core/Dockerfile` are leftover `dotnet new webapi` scaffolding (unused weather-forecast template) — Core is only ever consumed as a library by `SkillTreeAPI`, never run standalone. Don't treat them as real entry points.

**Data access convention — everything DB-related lives under `SkillTreeAPI.Core/Repositories/`, split by role:**
- `Repositories/DbContexts/SkillTreeDbContext.cs`
- `Repositories/ISkillTreeRepo.cs` + `Repositories/SkillTreeRepo.cs` — interface and implementation as separate files, side by side in the same folder (project convention: extracted interfaces always get their own file, next to the implementation, not in a separate `Interfaces/` folder)
- `Repositories/MockData/SkillsMockData.cs`, `Repositories/MockData/NotesMockData.cs` — hardcoded fixture data used for dev seeding

**A repo maps to one database, not one entity/table.** `SkillTreeRepo` is the repo for the whole `SkillTreeDb` database — it holds methods for every table in that DB (`Skills` and `Notes` both), not a repo-per-entity. When adding a new table that lives in `SkillTreeDb`, add its methods to `ISkillTreeRepo`/`SkillTreeRepo` rather than creating a new repo class; only split out a new repo if the data genuinely lives in a different database.

Controllers depend on `ISkillTreeRepo` (constructor-injected), never touch `SkillTreeDbContext` directly.

**Domain model (`SkillTreeAPI.Core/Models`):**
- `Skill` is the aggregate root — has a private constructor (for EF materialization on query) and a public constructor (for application code), since EF Core needs to bind owned types (`Position`, `Pending`) and an owned collection (`Works`) via field access after construction rather than through the constructor. `Tier` and `Kind` are enums serialized as camelCase strings (`JsonStringEnumConverter` configured in `Program.cs`).
- `Note` — belongs to a `Skill` via `SkillSlug`, a soft string reference (same pattern as `Skill.Parent`; not a real EF FK/navigation). Stores raw `ContentMarkdown`; `contentHtml`, `headings`, `skillName`, `prev`/`next` are all computed at read time (see below), never persisted. The "摘要" field is named `Summary`, deliberately different from `Skill.Blurb` — `Blurb` is a hand-authored pitch for the skill itself, `Summary` is a preview of one specific note's content (matches Atom/RSS `summary` convention), so don't unify the two names.

  **EF Core constructor-binding gotcha:** `Note`'s private (EF) and public (app-code) constructors must NOT end up with the same parameter count, or EF Core throws an ambiguous-constructor error at DbContext creation time (this bit us once — the fix was giving the private ctor a `tags` parameter too instead of defaulting it internally, so the arities diverge). Keep this in mind for any future entity with two constructors.

**Markdown rendering (`SkillTreeAPI.Core/Services`):** `IMarkdownService`/`MarkdownService` converts any markdown string (currently only `Note.ContentMarkdown`, but not entity-specific by design) → sanitized HTML + a heading list (h2/h3 with auto-generated ids), using `Markdig` (with `UseAutoIdentifiers()` so heading ids match what's in the rendered HTML) and `Ganss.Xss` `HtmlSanitizer`. Registered as a singleton (stateless). Heading plain text is extracted by rendering just that heading's inline content through Markdig's `HtmlRenderer` and then stripping all tags with a second `HtmlSanitizer` instance configured with `AllowedTags` cleared — reuses the same sanitizer infra rather than hand-walking the inline AST.

**`Services/` naming convention:** classes here are named after the general capability they provide (`MarkdownService`), not the first entity that happened to need them (it was originally `NoteMarkdownRenderer`, renamed once it was clear nothing about it was Note-specific). Apply the same test before naming a new `Services/` class: if another entity could plausibly reuse the capability, name it after the capability, not the current caller.

**Mock/seed data:** `POST /api/skills/mgmt/mockData` and `POST /api/notes/mgmt/mockData` insert `SkillsMockData.All` / `NotesMockData.All` only if the respective table is empty (`ISkillTreeRepo.SkillsIfEmptyAsync` / `NotesIfEmptyAsync`) — never overwrites existing data, and both 404 outside Development (checked via injected `IHostEnvironment`). There is intentionally no automatic seeding on startup — `Program.cs` only logs a warning if a table is empty, so an unexpectedly empty table doesn't get silently masked.

**`mgmt/` route convention:** any endpoint that mutates the database outside normal CRUD semantics (seeding, future admin/maintenance actions) gets an `mgmt/` route segment — `{resource}/mgmt/{action}` — specifically so it can't be triggered by accident alongside the resource's real endpoints. Apply this to any new seed/admin-style endpoint.

**Naming-collision gotcha in controllers:** a controller action named the same as a `MockData` class it references (e.g. `SkillsMockData()` action vs `SkillsMockData` class) shadows the type — call sites inside that method must fully-qualify the class (`Core.Repositories.MockData.SkillsMockData.All`) rather than relying on the `using`. Seen in both `SkillsController` and `NotesController`; keep it in mind if renaming either.

**Configuration layering:** standard ASP.NET Core layering (`appsettings.json` → `appsettings.{Environment}.json` → User Secrets in Development → env vars). Project convention: environment-specific settings belong in the matching `appsettings.{Environment}.json` file rather than `if (env.IsDevelopment())` branches in code — fall back to a code-level check only when config genuinely can't express it (e.g. Serilog's `WriteTo` array is merged *by index* across layered JSON files, not appended, so overriding it per-environment requires the environment file to redeclare the full sink list rather than just the one being added).

**Logging:** Serilog (`Serilog.AspNetCore` + `Serilog.Sinks.File`), configured via the `Serilog` section in `appsettings*.json`. `Program.cs` uses the two-stage bootstrap-logger pattern (`CreateBootstrapLogger()` + `try/catch/finally` around the whole host, `Log.Fatal` on unhandled startup exceptions, `Log.CloseAndFlush()` on exit) — deliberate, not incidental complexity: it exists so startup crashes are still captured once this is running unattended in Docker/K8s. Console sink is always on; the File sink (`D:\SideProject\Logs\SkillTree\`, daily rolling, 30-day retention) is Development-only, configured in `appsettings.Development.json`, since a container's filesystem is ephemeral and a real deployment should ship logs via stdout to the platform's log collector instead. `UseSerilogRequestLogging()` collapses each HTTP request to a single log line instead of the framework's default multi-line per-request logging.

The top-level `catch` explicitly excludes `Microsoft.Extensions.Hosting.HostAbortedException` (`catch (Exception ex) when (ex is not HostAbortedException)`) — `dotnet ef` design-time tooling deliberately throws that to stop the host after reading `DbContext` config, and without the exclusion every `dotnet ef migrations`/`database update` command falsely logs a scary `Log.Fatal("Application terminated unexpectedly")` even though the command succeeded. Don't remove the exclusion.
