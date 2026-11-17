# Repository guidance

- `HarbourMotor.sln` contains six projects targeting .NET 8.
- `src/Harbour.Web`: ASP.NET Core MVC/API, Program + Startup hosting, Razor views.
- `src/Harbour.Domain`: pricing, underwriting, quotes, policies and refunds.
- `src/Harbour.Data`: EF Core SQLite, entities, repository and binary quote archives.
- `src/Harbour.Common`: configuration, clock, request state and shared helpers.
- `src/Harbour.Reports`: monthly CSV/JSON reporting.
- `tests/Harbour.CharacterisationTests`: NUnit behaviour-pinning tests.
- Read `docs/codebase-map.md` for dependencies, entry points and known gaps.

## Commands

- Initialize each shell: `source scripts/dotnet-env.sh`.
- Build from repository root: `dotnet build`.
- Run tests from repository root: `dotnet test`.
- Start the application: `scripts/run.sh` (http://localhost:5080).
- With the app running, `scripts/smoke.sh` exercises quote/bind/cancel.

## Change rules

- Make small, focused changes.
- Preserve behaviour while restructuring, including rounding and divergent pricing paths.
- Never edit an expected test value just to make a test pass.
- Cite applicable rule IDs from `docs/business-rules.md` when changing business logic.
- That rules document is not present yet; do not invent rule IDs.
- Do not add new static state.
- Do not silently replace the archive format or persistence semantics during refactoring.
