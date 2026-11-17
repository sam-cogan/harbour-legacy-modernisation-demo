# Modernisation seams

## Evidence and ranking

Assessed 2026-11-17. Counts are commits touching each file in the last 12 months, including the initial import.
Command: `git log --since="12 months ago" --name-only --pretty=format: -- src`, then count non-empty paths.
History spans 2025-11-21 to 2026-09-17. One touch can mean import only, not ongoing maintenance.
Rank balances change frequency, substitution value and safety. Risk means introducing a seam, not rewriting its behaviour.
Shortlist: behavioural classes. DTOs, entities, hosting, trivial helpers and dormant legacy classes are not first slices.

| Rank / candidate | Changes in 12 months | Coupling notes | Existing tests | Risk | Source |
|---|---:|---|---|---|---|
| 1. PremiumCalculator | 8 | Many pricing branches. Static postcode helper and London array. QuoteService constructs it. No I/O. | 39 direct cases, including midpoint rounding and combined risk | Low | `src/Harbour.Domain/PremiumCalculator.cs:9`, `tests/Harbour.CharacterisationTests/PremiumCalculatorCharacterisationTests.cs:29` |
| 2. RefundCalculator | 3 | Date arithmetic only. PolicyService constructs it. | 8 direct cases, including days 14/15 and pre-start cancellation | Low | `src/Harbour.Domain/RefundCalculator.cs:7`, `tests/Harbour.CharacterisationTests/RefundCalculatorCharacterisationTests.cs:17` |
| 3. UnderwritingRules | 3 | Static postcode helper and request model. QuoteService constructs it. | 16 direct decision and boundary cases | Low | `src/Harbour.Domain/UnderwritingRules.cs:8`, `tests/Harbour.CharacterisationTests/UnderwritingRulesCharacterisationTests.cs:25` |
| 4. QuoteService | 4 | Constructs repository, calculator and rules. Reads AppConfig, RequestContext, Clock and Logger. | Calculators/rules only, no orchestration tests | High | `src/Harbour.Domain/QuoteService.cs:11` |
| 5. QuoteRepository | 1 | Each operation constructs QuoteContext and commits independently. EF and ambient connection configuration. | None direct | High | `src/Harbour.Data/QuoteRepository.cs:10`, `src/Harbour.Data/QuoteContext.cs:13` |
| 6. PolicyService | 2 | Constructs repository/refunds. Static clock, logger and serializer. Bind has three separate writes. | Refunds and serializer only, no lifecycle tests | High | `src/Harbour.Domain/PolicyService.cs:10` |
| 7. QuoteApiController | 1 | Inline indicative tariff differs from main pricing. Constructs QuoteService for creation. | None, main calculator tests do not cover indicative prices | High | `src/Harbour.Web/Controllers/QuoteApiController.cs:13` |
| 8. ReportBuilder | 2 | Data entities, Newtonsoft.Json and CSV-to-JSON conversion. Generate constructs repository. | None | Medium | `src/Harbour.Reports/ReportBuilder.cs:11`, `src/Harbour.Reports/ReportBuilder.cs:46` |
| 9. SnapshotSerializer | 1 | Static BinaryFormatter boundary. Archive compatibility constrains replacement. | 1 round-trip case, not a historical archive fixture | High | `src/Harbour.Data/SnapshotSerializer.cs:9`, `tests/Harbour.CharacterisationTests/QuoteSnapshotCharacterisationTests.cs:11` |
| 10. QuoteController | 2 | Constructs QuoteService. MVC validation/views and separate monthly estimate. | None | Medium | `src/Harbour.Web/Controllers/QuoteController.cs:13` |
| 11. PostcodeHelper | 1 | Static, shared by pricing, underwriting and API. Ambient-culture ToUpper. | Indirect postcode cases only | Medium | `src/Harbour.Common/PostcodeHelper.cs:5`, `tests/Harbour.CharacterisationTests/PremiumCalculatorCharacterisationTests.cs:29` |

Project references reinforce these boundaries: Domain -> Common/Data, Data -> Common, Reports -> Data, Web -> all four.
Tests reference Common/Data/Domain, not Web/Reports. Source: `src/Harbour.Web/Harbour.Web.csproj:10`, `tests/Harbour.CharacterisationTests/Harbour.CharacterisationTests.csproj:17`.
AppConfig, RequestContext and Clock each have one change. They remain hidden inputs, not evidence of low impact.
Startup sets global configuration and request user state. Logger reads AppConfig but uses DateTime.Now rather than Clock. Source: `src/Harbour.Web/Startup.cs:16`, `src/Harbour.Common/Logger.cs:7`.

## Quadrant placement

X is a qualitative complexity/coupling score, not a measured metric. Right means more branches or external dependencies.
Y = changes / (changes + 2.5), rounded to three decimals. Three or more touches count as frequent.
Stable means relatively few observed changes, not guaranteed stability. Every shortlisted candidate appears once.

```mermaid
quadrantChart
    title Seam candidates
    x-axis Simple and isolated --> Complex and coupled
    y-axis Stable --> Frequent
    quadrant-1 Frequent and complex
    quadrant-2 Frequent and simple
    quadrant-3 Stable and simple
    quadrant-4 Stable and complex
    PremiumCalculator: [0.70, 0.762]
    RefundCalculator: [0.15, 0.545]
    UnderwritingRules: [0.36, 0.545]
    QuoteService: [0.94, 0.615]
    QuoteRepository: [0.77, 0.286]
    PolicyService: [0.90, 0.444]
    QuoteApiController: [0.94, 0.286]
    ReportBuilder: [0.65, 0.444]
    SnapshotSerializer: [0.55, 0.286]
    QuoteController: [0.32, 0.444]
    PostcodeHelper: [0.16, 0.286]
```

## Recommended first slice

Introduce `IPremiumCalculator` in Domain with `decimal Calculate(QuoteRequest request)`.
Have PremiumCalculator implement it and let QuoteService receive it through a constructor.
Keep existing parameterless callers working by delegating to the current calculator. Do not widen this slice to persistence or hosting.
This isolates the most frequently changed class behind one method. Its 39 cases provide a stronger safety net than the orchestration seams.
Keep the current tariff, multiplication order, floor and to-even rounding. Keep QuoteService's cap outside the calculator.
Do not route indicative pricing through this interface or alter the MVC monthly estimate. Their divergent behaviour needs separate characterisation.

## Gates before changing the slice

All 64 existing characterisation cases must pass: premium 39, underwriting 16, refunds 8 and archive round-trip 1.
Before rewiring QuoteService, add focused tests proving the supplied calculator is called for Accept/Refer, but not Decline.
Pin the resulting premium, cap, status, saved request/audit fields and returned ID using an isolated SQLite database.
Compare parameterless and injected-default paths. Preserve persistence order, archive format and existing expected values.
No application build or tests were run for this assessment. Counts describe inspected cases, not verified passing tests or coverage.
Business intent, production traffic, external consumers and compatibility with historical archive payloads remain unverified.
