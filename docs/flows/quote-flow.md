# Quote form to stored quote

## Summary

The customer posts `/Quote/Create`, MVC binds a `QuoteRequest`, and the controller checks ModelState before calling `QuoteService`. Declined requests are not stored; accepted and referred requests are priced, capped and saved to SQLite before the result page is rendered. This is a source trace, with runtime behaviour unverified.

## Diagram

```mermaid
sequenceDiagram
    actor U as Customer
    participant W as Routing and middleware
    participant C as QuoteController
    participant Q as QuoteService
    participant R as UnderwritingRules
    participant P as PremiumCalculator
    participant D as Repository and SQLite
    U->>W: POST /Quote/Create
    W->>W: Set shared CurrentUser from X-Agent
    W->>C: Bind QuoteRequest and dispatch
    alt Invalid ModelState
        C-->>U: Redisplay form, no save
    else Valid ModelState
        C->>Q: CreateQuote
        Q->>R: Evaluate
        R-->>Q: Accept, Refer or Decline
        alt Decline
            Q->>Q: Log decline, skip save
        else Accept or Refer
            Q->>P: Calculate
            P-->>Q: Rounded premium
            Q->>Q: Apply cap and stamp audit fields
            Q->>D: Save Quoted or Referred quote
            D->>D: New context, Add and SaveChanges
            D-->>Q: Quote has generated ID
        end
        Q-->>C: QuoteResult
        C->>C: Estimate monthly if priced
        C-->>U: Render result and optional buy form
    end
```

## Steps

1. Host selects `Startup`, which publishes configuration, registers MVC and creates the database with `EnsureCreated`. Sources: `src/Harbour.Web/Program.cs:15`, `src/Harbour.Web/Startup.cs:13`.
2. The initial form uses Annual payment and excess 100 defaults; its POST includes all nine request fields. Sources: `src/Harbour.Web/Controllers/QuoteController.cs:8`, `src/Harbour.Web/Views/Quote/Create.cshtml:3`.
3. Routing runs, middleware assigns `X-Agent` (empty becomes null) to shared `CurrentUser`, then the conventional route dispatches the request. Source: `src/Harbour.Web/Startup.cs:35`.
4. MVC binds `QuoteRequest`; the POST action returns the form on invalid ModelState without creating a service or saving. The DTO has no explicit validation attributes. Sources: `src/Harbour.Web/Controllers/QuoteController.cs:13`, `src/Harbour.Domain/Models/QuoteRequest.cs:3`.
5. The controller constructs `QuoteService`, whose field initializers construct a repository, calculator and underwriting rules; the service guards against null. Sources: `src/Harbour.Web/Controllers/QuoteController.cs:17`, `src/Harbour.Domain/QuoteService.cs:11`.
6. Underwriting declines ages outside 17-85, group above 45, points at least 12 or claims above 3; otherwise it refers points at least 9, three claims, young drivers with high groups or empty postcode areas. Sources: `src/Harbour.Domain/UnderwritingRules.cs:8`, `src/Harbour.Common/PostcodeHelper.cs:5`.
7. Decline logs and returns a result with no premium and default ID 0, bypassing calculation and persistence. Sources: `src/Harbour.Domain/QuoteService.cs:19`, `src/Harbour.Domain/Models/QuoteResult.cs:10`.
8. Otherwise, calculate base 280 + group x 14.5, apply age/area/claims/points/NCD/mileage/excess factors, then Monthly x 1.125, floor 250 and two-place to-even rounding. Source: `src/Harbour.Domain/PremiumCalculator.cs:11`.
9. Parse MaxPremium (fallback 5000) and cap the rounded premium; copy all request fields, stamp `CreatedBy` (agent or system) and `Clock.Now()`, and choose Referred or Quoted. Source: `src/Harbour.Domain/QuoteService.cs:26`.
10. `Save` opens a fresh `QuoteContext` using the configured SQLite connection (fallback `Data Source=harbour.db`), adds the new ID-0 quote, calls `SaveChanges` and disposes the context. Sources: `src/Harbour.Data/QuoteRepository.cs:10`, `src/Harbour.Data/QuoteContext.cs:13`.
11. The service copies the generated ID and premium into the result, logs success and returns; the controller estimates monthly as rounded premium x 1.125 / 12. Sources: `src/Harbour.Domain/QuoteService.cs:48`, `src/Harbour.Web/Controllers/QuoteController.cs:18`.
12. Result always shows the decision; only a priced result shows ID, GBP-formatted amounts and the separate policy-bind form. No policy or archive is created here. Source: `src/Harbour.Web/Views/Quote/Result.cshtml:3`.

## Static and hidden state

| Dependency or state | Set / constructed | Read / effect | Source |
|---|---|---|---|
| `AppConfig.Configuration` / `Get` | Startup assigns host configuration | Service reads cap, context reads connection, logger reads level; defaults apply to missing/empty values | `src/Harbour.Web/Startup.cs:16`, `src/Harbour.Common/AppConfig.cs:10` |
| `RequestContext.CurrentUser` | Middleware overwrites static field on every request | Service reads audit agent, falling back to system | `src/Harbour.Web/Startup.cs:38`, `src/Harbour.Domain/QuoteService.cs:30` |
| `Clock.Now` | Mutable static delegate defaults to local `DateTime.Now` | Supplies quote creation time | `src/Harbour.Common/Clock.cs:7`, `src/Harbour.Domain/QuoteService.cs:35` |
| `Logger`, `Console`, system clock | Static helper reads config on each call | Decline/success output uses `DateTime.Now`, not `Clock.Now` | `src/Harbour.Common/Logger.cs:7`, `src/Harbour.Domain/QuoteService.cs:51` |
| `Guard` | Stateless static helper | Service and calculator reject null | `src/Harbour.Domain/QuoteService.cs:17`, `src/Harbour.Domain/PremiumCalculator.cs:13` |
| `PostcodeHelper`, ambient culture | Stateless helper, culture supplied by runtime | Rules and calculator extract leading letters after trim and culture-sensitive uppercase | `src/Harbour.Common/PostcodeHelper.cs:5`, `src/Harbour.Domain/PremiumCalculator.cs:22` |
| `PremiumCalculator.london`, `Array` | Static mutable array initialized to eight areas | Static `Array.IndexOf` selects London loading | `src/Harbour.Domain/PremiumCalculator.cs:9`, `src/Harbour.Domain/PremiumCalculator.cs:26` |
| `Math`, decimal parsing, ambient culture | Framework helpers, runtime culture | To-even rounding for premium/estimate; cap parse is culture-sensitive | `src/Harbour.Domain/PremiumCalculator.cs:55`, `src/Harbour.Domain/QuoteService.cs:27` |
| Concrete `QuoteService`, repository, calculator, rules | Controller and service use `new`, not dependency injection | Orchestrate underwriting, pricing and persistence | `src/Harbour.Web/Controllers/QuoteController.cs:17`, `src/Harbour.Domain/QuoteService.cs:11` |
| Concrete `QuoteContext`, relative database path | New at startup and for each save | EF configures SQLite from AppConfig; run script makes Web the working directory | `src/Harbour.Data/QuoteContext.cs:15`, `scripts/run.sh:4` |
| `CultureInfo("en-GB")` | Result view constructs one per displayed amount | Currency formatting independent of ambient culture | `src/Harbour.Web/Views/Quote/Result.cshtml:7` |

## Observations

- Audit identity is request-header controlled and stored in a process-wide field, so concurrent requests can overwrite another request's agent. Sources: `src/Harbour.Web/Startup.cs:38`, `src/Harbour.Domain/QuoteService.cs:30`.
- Monthly requests already receive a 1.125 pricing loading, but the display estimate applies it again and labels the stored amount Annual premium. Sources: `src/Harbour.Domain/PremiumCalculator.cs:53`, `src/Harbour.Web/Controllers/QuoteController.cs:24`.
- Cap is applied after rounding/flooring with no validation or re-rounding; referral still persists a priced quote. Source: `src/Harbour.Domain/QuoteService.cs:26`.
- There is no local catch around parsing, saving or rendering; errors propagate. Saving precedes success logging and response rendering, and there is no redirect or deduplication, so retrying a submission can store another quote. Sources: `src/Harbour.Domain/QuoteService.cs:48`, `src/Harbour.Web/Controllers/QuoteController.cs:17`.
