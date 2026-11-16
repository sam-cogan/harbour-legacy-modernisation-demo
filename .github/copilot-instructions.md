# Repository guidance

- `HarbourMotor.sln` contains six projects targeting .NET 10 (upgraded from .NET 8).
- `src/Harbour.Web`: ASP.NET Core MVC/API, Program + Startup hosting, Razor views.
- `src/Harbour.Domain`: pricing, underwriting, quotes, policies and refunds.
- `src/Harbour.Data`: EF Core SQLite, entities, repository and JSON quote archives (BinaryFormatter removed).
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
- Do not add new static state.
- Do not silently replace the archive format or persistence semantics during refactoring.
- Pricing changes go through `IPremiumCalculator` (`src/Harbour.Domain/Pricing`). Run `PremiumCalculatorContract` against every implementation before changing `Harbour:PremiumCalculator`.
- New seams for Domain calculations: follow `.github/skills/introduce-seam-with-parallel-run/SKILL.md`.
