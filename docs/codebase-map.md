# Codebase map

## 1. Summary

Harbour Motor creates insurance quotes, binds accepted quotes into policies, and calculates cancellation refunds. It targets .NET 8, hosts ASP.NET Core MVC and JSON controllers through `Program` + `Startup`, and stores data with EF Core 8.0.0 in SQLite. SDK 10.0.404 built the solution successfully; .NET and ASP.NET Core runtimes 8.0.34 are installed, but actual runtime selection is **unverified** because the application was not run.

| Evidence | Source |
|---|---|
| Quote evaluation, pricing, cap and persistence | `src/Harbour.Domain/QuoteService.cs:15` |
| Policy binding and cancellation | `src/Harbour.Domain/PolicyService.cs:13`, `src/Harbour.Domain/PolicyService.cs:43` |
| Generic Host with Startup; SQLite configuration | `src/Harbour.Web/Program.cs:8`, `src/Harbour.Data/QuoteContext.cs:13` |

## 2. Projects

References below are direct project references. All six projects target `net8.0`.

| Project | Type and purpose | References | Notable packages / settings | Source |
|---|---|---|---|---|
| Harbour.Common | Library: configuration, clock, logging, guards, postcode parsing | None | Configuration.Abstractions 8.0.0 | `src/Harbour.Common/Harbour.Common.csproj:1` |
| Harbour.Data | Library: entities, repository, archive serializer | Common | EF Core SQLite 8.0.0 | `src/Harbour.Data/Harbour.Data.csproj:1` |
| Harbour.Domain | Library: quotes, underwriting, pricing, policies, refunds | Common, Data | No direct packages | `src/Harbour.Domain/Harbour.Domain.csproj:1` |
| Harbour.Reports | Library: monthly net-premium CSV and JSON | Data | Newtonsoft.Json 12.0.1 | `src/Harbour.Reports/Harbour.Reports.csproj:1`, `src/Harbour.Reports/ReportBuilder.cs:11` |
| Harbour.Web | ASP.NET Core MVC executable | Common, Data, Domain, Reports | Unsafe BinaryFormatter enabled | `src/Harbour.Web/Harbour.Web.csproj:1` |
| Harbour.CharacterisationTests | NUnit test library | Common, Data, Domain | Test SDK 17.8.0, NUnit 3.14.0, adapter 4.5.0; unsafe BinaryFormatter enabled | `tests/Harbour.CharacterisationTests/Harbour.CharacterisationTests.csproj:1` |

One `dotnet build` completed with zero errors. NU1903 flags **Newtonsoft.Json 12.0.1**, high severity: [GHSA-5crp-9r3c-p9vr](https://github.com/advisories/GHSA-5crp-9r3c-p9vr). The same warning appeared during restore and build, not two distinct vulnerabilities. Tests and the application were not run.

## 3. Entry points

Startup creates the database, copies `X-Agent` into static request state, and maps `{controller=Home}/{action=Index}/{id?}`. The API uses attribute routes. Source: `src/Harbour.Web/Startup.cs:26`, `src/Harbour.Web/Controllers/QuoteApiController.cs:9`.

| HTTP path | Action and result | Source |
|---|---|---|
| `/`, `/Home/Index` | `Index`: home view; no verb restriction declared | `src/Harbour.Web/Controllers/HomeController.cs:7` |
| `/Quote/Create` | Parameterless `Create`: form with Annual / excess 100 defaults; no verb attribute | `src/Harbour.Web/Controllers/QuoteController.cs:8` |
| POST `/Quote/Create` | `Create(model)`: checks ModelState, calls QuoteService, renders result and monthly estimate | `src/Harbour.Web/Controllers/QuoteController.cs:13` |
| POST `/Policy/Bind` | `Bind(quoteId)`: creates policy and archive, renders policy | `src/Harbour.Web/Controllers/PolicyController.cs:8` |
| POST `/Policy/Cancel` | `Cancel(policyId)`: persists cancellation and refund, renders refund | `src/Harbour.Web/Controllers/PolicyController.cs:15` |
| POST `/api/quotes/indicative` | `Indicative`: inline price only; no underwriting, cap or persistence | `src/Harbour.Web/Controllers/QuoteApiController.cs:13` |
| POST `/api/quotes` | `Create`: QuoteService result as JSON | `src/Harbour.Web/Controllers/QuoteApiController.cs:34` |

## 4. Data stores

| Store | Creation and use | Source |
|---|---|---|
| SQLite `harbour.db` | Connection comes from AppConfig, default `Data Source=harbour.db`; Startup calls `EnsureCreated`, not migrations. `scripts/run.sh` changes to Web, so its default file is `src/Harbour.Web/harbour.db`. | `src/Harbour.Data/QuoteContext.cs:13`, `src/Harbour.Web/Startup.cs:28` |
| Quotes, Policies, ArchivedQuotes | DbSets persisted through a fresh context and SaveChanges for each repository operation | `src/Harbour.Data/QuoteContext.cs:9`, `src/Harbour.Data/QuoteRepository.cs:10` |
| Archive byte payload | Bind serializes a bound quote snapshot with BinaryFormatter into ArchivedQuotes.Payload. Deserialization is called only by a test in this checkout. | `src/Harbour.Domain/PolicyService.cs:29`, `src/Harbour.Data/SnapshotSerializer.cs:9` |
| Configuration JSON | Host loads configuration; Startup exposes it globally. appsettings.json specifies SQLite, MaxPremium 5000 and LogLevel Info. | `src/Harbour.Web/Program.cs:15`, `src/Harbour.Web/Startup.cs:13` |
| CSV / JSON reports | Returned as strings, not written to files. CSV groups by policy start month and subtracts recorded refunds; JSON parses the CSV. | `src/Harbour.Reports/ReportBuilder.cs:11`, `src/Harbour.Reports/ReportBuilder.cs:34` |

Bind saves policy, quote status and archive separately. There is no encompassing transaction, so a later failure can leave earlier writes committed. Source: `src/Harbour.Domain/PolicyService.cs:26`, `src/Harbour.Data/QuoteRepository.cs:28`.

## 5. Static and ambient state

| State / dependency | Set or constructed | Read / impact | Source |
|---|---|---|---|
| AppConfig.Configuration | Startup assigns host configuration | AppConfig.Get reads it; database connection, quote cap and logging become hidden global inputs | `src/Harbour.Web/Startup.cs:16`, `src/Harbour.Common/AppConfig.cs:8` |
| RequestContext.CurrentUser | Middleware assigns X-Agent, or null, each request | QuoteService stamps CreatedBy, defaulting to system. Shared field is not request-isolated and concurrent requests can overwrite it. | `src/Harbour.Web/Startup.cs:38`, `src/Harbour.Domain/QuoteService.cs:30` |
| Clock.Now | Public mutable delegate initialized to DateTime.Now; no other assignment found | QuoteService timestamps creation; PolicyService sets dates, archive time and cancellation. Tests do not replace the clock. | `src/Harbour.Common/Clock.cs:7`, `src/Harbour.Domain/PolicyService.cs:18` |
| Logger | No held request state; static method reads config and DateTime.Now | Writes console timestamps independently of Clock.Now; called for quotes and binding | `src/Harbour.Common/Logger.cs:7`, `src/Harbour.Domain/QuoteService.cs:22` |
| PremiumCalculator.london | Static array initialized with eight postcode areas | Calculate reads it for 1.25 loading; mutable shared storage, no later writes found | `src/Harbour.Domain/PremiumCalculator.cs:9`, `src/Harbour.Domain/PremiumCalculator.cs:26` |
| LegacyRateTable.groups | Static dictionary initialized with five rates | Lookup reads it; no callers found and no later writes found | `src/Harbour.Domain/Legacy/LegacyRateTable.cs:7`, `src/Harbour.Domain/Legacy/LegacyRateTable.cs:12` |
| QuoteService dependencies | Field initializers new repository, calculator and underwriting rules | CreateQuote uses concrete dependencies; cannot substitute them through constructor injection | `src/Harbour.Domain/QuoteService.cs:11` |
| PolicyService dependencies | Field initializers new repository and refund calculator | Bind / Cancel couple orchestration to concrete persistence and calculation | `src/Harbour.Domain/PolicyService.cs:10` |
| Controller services | Quote MVC/API actions new QuoteService; Policy actions new PolicyService | Service lifetime and dependency graph are outside DI; Startup registers only MVC | `src/Harbour.Web/Controllers/QuoteController.cs:17`, `src/Harbour.Web/Controllers/PolicyController.cs:11` |
| Database contexts / report repository | Startup and every repository operation new QuoteContext; Generate news QuoteRepository | Connection is ambient; operations use separate contexts and commits | `src/Harbour.Data/QuoteRepository.cs:10`, `src/Harbour.Reports/ReportBuilder.cs:46` |
| Serialization helpers | Each call news MemoryStream and BinaryFormatter | Local disposable buffers, not shared state; binary archive format is a runtime dependency | `src/Harbour.Data/SnapshotSerializer.cs:9` |

Guard, PostcodeHelper and SnapshotSerializer are static helpers without stored mutable fields. PostcodeHelper uses ambient culture through parameterless `ToUpper`; quote cap parsing also uses ambient culture. Source: `src/Harbour.Common/PostcodeHelper.cs:8`, `src/Harbour.Domain/QuoteService.cs:27`.

## 6. Duplication and unused code

| Finding | Difference / reachability | Source |
|---|---|---|
| Indicative versus main pricing | Both use base 280 + group × 14.5, age/area/NCD factors, monthly loading and a 250 floor. API uses BT 0.90 versus 0.92, claims 1.15 versus tiered 1.10/1.20, four-year NCD 40% versus 35%, and lacks age-75, London, points, mileage and excess rules. API rounds away from zero; main uses to-even. | `src/Harbour.Web/Controllers/QuoteApiController.cs:16`, `src/Harbour.Domain/PremiumCalculator.cs:14` |
| Monthly loading | MVC estimate repeats 1.125 / 12; calculator already applies 1.125 for Monthly. MVC estimates from the returned premium regardless of frequency, so Monthly input gets another loading in the estimate. | `src/Harbour.Web/Controllers/QuoteController.cs:18`, `src/Harbour.Domain/PremiumCalculator.cs:53` |
| Save overloads | Quote and Policy persistence repeat add-or-update and SaveChanges with different DbSets | `src/Harbour.Data/QuoteRepository.cs:10`, `src/Harbour.Data/QuoteRepository.cs:28` |
| OldCalculate | Private method has no callers; different base 300 + group × 12 and young-driver factor 1.5 | `src/Harbour.Domain/QuoteService.cs:55` |
| Legacy classes | DiscountEngine.Apply and LegacyRateTable.Lookup have no callers in source or tests | `src/Harbour.Domain/Legacy/DiscountEngine.cs:5`, `src/Harbour.Domain/Legacy/LegacyRateTable.cs:12` |
| Reports | No caller constructs ReportBuilder. Generate and MonthlyPremiumJson have no callers; MonthlyPremiumCsv has internal callers only. Web references Reports but exposes no reporting action. | `src/Harbour.Reports/ReportBuilder.cs:34`, `src/Harbour.Reports/ReportBuilder.cs:46` |

Caller findings are scoped to this checkout. External consumers or reflection-based calls are **unverified**.

## 7. Test coverage

Static inspection finds 64 cases, not a measured coverage percentage. Execution results are **unverified**; tests were not run.

| Fixture | Cases and coverage | Source |
|---|---|---|
| PremiumCalculator | 39: age/area, claims/points, NCD, mileage, excess, frequency, floor, rounding and one combined risk | `tests/Harbour.CharacterisationTests/PremiumCalculatorCharacterisationTests.cs:33` |
| UnderwritingRules | 16: accept/refer/decline thresholds and missing postcode | `tests/Harbour.CharacterisationTests/UnderwritingRulesCharacterisationTests.cs:29` |
| RefundCalculator | 8: claims, cooling-off boundary, mid-term, floor, pre-start and same-day cancellation | `tests/Harbour.CharacterisationTests/RefundCalculatorCharacterisationTests.cs:21` |
| QuoteSnapshot | 1: serializer round-trip checks every snapshot field; no database archive test | `tests/Harbour.CharacterisationTests/QuoteSnapshotCharacterisationTests.cs:11` |
| Not covered by tests/ | QuoteService cap/status/audit, policy orchestration, SQLite repository/schema, MVC/API routes, indicative divergence, monthly display, reports, concurrent request state and error/partial-write paths | `tests/Harbour.CharacterisationTests/Harbour.CharacterisationTests.csproj:16`, `src/Harbour.Domain/QuoteService.cs:15` |

`scripts/smoke.sh` separately exercises indicative/create/bind/cancel over HTTP. It was inspected, not run; it is not part of the NUnit suite.

## 8. Diagram

Arrows are direct project references, not runtime calls. Evidence: project files in section 2.

```mermaid
flowchart LR
    Web["Harbour.Web"] --> Common["Harbour.Common"]
    Web --> Data["Harbour.Data"]
    Web --> Domain["Harbour.Domain"]
    Web --> Reports["Harbour.Reports"]
    Data --> Common
    Domain --> Common
    Domain --> Data
    Reports --> Data
    Tests["Harbour.CharacterisationTests"] --> Common
    Tests --> Data
    Tests --> Domain
```

## Changes since this map was written

- **Demo 3:** all projects upgraded from .NET 8 to .NET 10. `SnapshotSerializer` uses System.Text.Json instead of BinaryFormatter and rejects old binary payloads with a clear error. Newtonsoft.Json 13.0.4, EF Core 10. `EnableUnsafeBinaryFormatterSerialization` removed. 65 tests.
- **Demo 4:** `PremiumCalculator` is now `Pricing/LegacyPremiumCalculator` behind `IPremiumCalculator`, with `RatingTablePremiumCalculator` and `ParallelRunPremiumCalculator`, selected by `Harbour:PremiumCalculator` (`Legacy`, `Parallel`, `New`). `QuoteService` takes the interface. 145 tests.
- **Demo 5:** `RefundCalculator` moved behind `IRefundCalculator` with the same pattern (`Refunds/`, `Harbour:RefundCalculator`), using the `introduce-seam-with-parallel-run` skill. 163 tests.
