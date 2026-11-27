# Harbour Motor: legacy modernisation demo

Demo repository for learning how to understand legacy code and modernize it incrementally with GitHub Copilot.
A small motor-insurance quote and policy system on **.NET 8**, which went out of support on 10 November 2026. It is built the way many inherited codebases are: ASP.NET Core MVC with `Program` + `Startup` hosting, EF Core with SQLite, static configuration and request state, `new`-ed dependencies, duplicated pricing logic, `BinaryFormatter`, a vulnerable package and a thin set of characterisation tests. All data is synthetic.

Runs entirely on macOS (also Linux and Windows) with VS Code and Copilot CLI against any Git host, including Azure DevOps. No database server, MCP servers or GitHub cloud features are required.

**Start with [DEMO.md](DEMO.md).** It contains setup, the five demos step by step, expected results, fallbacks and reset commands.

## Layout

| Path | Purpose |
|---|---|
| `src/Harbour.Common` | Guard, Clock, Logger, postcode helper, static `AppConfig` and `RequestContext` |
| `src/Harbour.Data` | EF Core `QuoteContext` (SQLite), entities, `QuoteRepository`, quote snapshot serializer (`BinaryFormatter`) |
| `src/Harbour.Domain` | Pricing, underwriting, refunds, quote and policy services |
| `src/Harbour.Reports` | Monthly premium report (CSV and JSON, Newtonsoft.Json 12.0.1) |
| `src/Harbour.Web` | ASP.NET Core MVC application and `api/quotes` endpoints |
| `tests/Harbour.CharacterisationTests` | NUnit tests pinning current behaviour (64 at `main`) |
| `.github/skills/` | `/map-codebase`, `/trace-flow`, `/extract-rules`, `/find-seams` (write Markdown under `docs/`), `mermaid-diagrams` (rules plus a validator) |
| `scripts/` | `goto.sh` (switch demo state), `setup-mac.sh`, `dotnet-env.sh`, `run.sh`, `smoke.sh`, `churn.sh` |

`main` contains no generated documentation and no `.github/copilot-instructions.md`. The demos create them.

## Quick start (macOS)

```bash
scripts/setup-mac.sh            # once: .NET 10 SDK + .NET 8 runtime into ~/.dotnet
source scripts/dotnet-env.sh    # every terminal
dotnet test                     # 64 passed
scripts/run.sh                  # http://localhost:5080
scripts/smoke.sh                # in a second terminal: quote, bind, cancel
```

## Demo states

Use `scripts/goto.sh <0-5>` to move between them (see DEMO.md).


| Ref | State |
|---|---|
| `main` / `demo-start` (tag) | .NET 8 baseline. Demo 1 and Demo 2 start here. |
| `prerun/demo1` (branch) | Baseline + output of `/map-codebase`, `/trace-flow`, `/extract-rules`, produced by the skills. Review Demo 1 results from here. |
| `prerun/demo2` (branch) | `prerun/demo1` + output of `/find-seams`. Review Demo 2 results from here. |
| `demo3-start` (tag) | Same as `prerun/demo2`. Start Demo 3 here. |
| `demo4-start` (tag) | Upgraded to .NET 10. Start Demo 4 here. |
| `demo5-start` (tag) | `IPremiumCalculator` seam in place. Start Demo 5 here. |
| `solutions` (branch) | One commit per demo showing a finished outcome. |
| `solution-1` … `solution-5` (tags) | Finished state of each demo (1 and 2 equal the pre-run branches). Fallback if a Copilot run misbehaves. |

## Verification status

Checked on macOS (Apple silicon) with .NET SDK 10.0.404 and the .NET 8.0.34 runtime:

- `main` builds and 64 tests pass on .NET 8. The app runs; quote, bind (writes a `BinaryFormatter` archive) and cancel work.
- Retargeting `main` to `net10.0` without code changes fails one test: `BinaryFormatter serialization and deserialization have been removed`.
- `solution-3` (.NET 10): 65 tests pass, no warnings, the app runs end to end and archives JSON.
- `solution-4`: 145 tests pass. The new pricing implementation matches the legacy one on 2,000,000 random inputs.
- `solution-5`: 163 tests pass.

Not checked: any run of the Copilot upgrade agent. Its output varies between runs.
