# Business rules extracted from code

These are observed implementation rules, not approved business policy.
Every rule is **Unconfirmed**. Questions identify intent that the code does not explain.

Primary scope: `src/Harbour.Domain`, including dormant legacy code.
Related controller, view and reporting rules are separated below.
The duplication and caller search covers all of `src/`; tests were inspected for relevant callers only.
No application, build or tests were run.

| Area | Prefix | Rules |
|---|---|---:|
| Main pricing | PR | 11 |
| Underwriting | UW | 9 |
| Quote creation | QT | 5 |
| Policy lifecycle | PO | 6 |
| Refunds | RF | 6 |
| Dormant legacy logic | LG | 3 |
| Indicative API pricing | IN | 9 |
| Quote UI | UI | 3 |
| Dormant reporting logic | RP | 2 |
| Total | | 54 |

## Main pricing

Factors multiply, rather than add. The order is base, age, area, claims, points,
no-claims discount, mileage, excess, monthly loading, minimum, rounding.
QuoteService then applies the separate maximum in BR-QT-03.

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-PR-01 | Base premium is `280 + VehicleGroup * 14.5`. | `src/Harbour.Domain/PremiumCalculator.cs:14` | Unconfirmed | What tariff and currency define these amounts? |
| BR-PR-02 | Age factor: below 25 = 1.35; 25-29 = 1.15; 30-69 = 1; 70-74 = 1.2; 75+ = 1.4. The calculator itself does not enforce underwriting age limits. | `src/Harbour.Domain/PremiumCalculator.cs:15`, `src/Harbour.Domain/PremiumCalculator.cs:17` | Unconfirmed | Are these exact age bands and factors current? |
| BR-PR-03 | Area factor: BT = 0.92; G or L = 1.18; M = 1.12; E, N, NW, SE, SW, W, EC or WC = 1.25; all other areas = 1. | `src/Harbour.Domain/PremiumCalculator.cs:9`, `src/Harbour.Domain/PremiumCalculator.cs:22` | Unconfirmed | Is this postcode-area list complete and intentionally different from indicative pricing? |
| BR-PR-04 | Claims in the last five years: more than 2 = factor 1.2; 1-2 = 1.1; zero or negative = 1. | `src/Harbour.Domain/PremiumCalculator.cs:28` | Unconfirmed | Are these loadings correct, and should negative counts be rejected? |
| BR-PR-05 | Conviction points: 6+ = factor 1.3; 3-5 = 1.1; below 3 = 1. | `src/Harbour.Domain/PremiumCalculator.cs:31` | Unconfirmed | Are these the intended loading thresholds? |
| BR-PR-06 | No-claims discounts: 0 years = 0%; 1 = 10%; 2 = 20%; 3 = 30%; 4 = 35%; every other integer, including negatives, = 45%. Multiply by `1 - discount`. | `src/Harbour.Domain/PremiumCalculator.cs:34` | Unconfirmed | Should negative years really receive the maximum discount? |
| BR-PR-07 | Mileage up to 12,000 has no loading. Above 12,000, multiply by `1 + (AnnualMileage - 12000) / 100000`. There is no upper limit here. | `src/Harbour.Domain/PremiumCalculator.cs:46` | Unconfirmed | Is an uncapped linear mileage loading intended? |
| BR-PR-08 | Voluntary excess: 500+ = factor 0.9; 250-499 = 0.95; 100-249 = 0.98; below 100 = 1. | `src/Harbour.Domain/PremiumCalculator.cs:48` | Unconfirmed | Are these excess bands valid, including amounts below zero? |
| BR-PR-09 | Only the exact, case-sensitive value `Monthly` adds a factor of 1.125. The result remains the loaded total, not a single instalment. All other values get no loading. | `src/Harbour.Domain/PremiumCalculator.cs:52` | Unconfirmed | Should unsupported frequencies be rejected, and is this a total payable amount? |
| BR-PR-10 | After monthly loading, raise any premium below 250 to 250. | `src/Harbour.Domain/PremiumCalculator.cs:54` | Unconfirmed | Is the same minimum intended for annual and monthly totals? |
| BR-PR-11 | Round the calculated total to two decimal places. Exact midpoints round to the nearest even digit. There is no explicit intermediate rounding. | `src/Harbour.Domain/PremiumCalculator.cs:55` | Unconfirmed | Is midpoint-to-even the required monetary rounding convention? |

## Underwriting

Rules return immediately in source order. Referral rows apply only after all
decline checks have passed.

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-UW-01 | Decline drivers below 17 or above 85. Ages 17 and 85 pass this check. | `src/Harbour.Domain/UnderwritingRules.cs:10` | Unconfirmed | Are both endpoint ages eligible? |
| BR-UW-02 | Decline vehicle groups above 45. Group 45 passes; no minimum group is checked. | `src/Harbour.Domain/UnderwritingRules.cs:11` | Unconfirmed | What is the valid minimum vehicle group? |
| BR-UW-03 | Decline at 12 or more conviction points. | `src/Harbour.Domain/UnderwritingRules.cs:12` | Unconfirmed | Is 12 the current decline threshold? |
| BR-UW-04 | Decline more than 3 claims in the last five years. Exactly 3 does not decline on this check. | `src/Harbour.Domain/UnderwritingRules.cs:13` | Unconfirmed | Is the five-year count sufficient regardless of claim type or cost? |
| BR-UW-05 | Refer at 9-11 conviction points or exactly 3 claims, provided no decline rule matched. | `src/Harbour.Domain/UnderwritingRules.cs:14` | Unconfirmed | What approval is required for these referrals? |
| BR-UW-06 | Refer drivers below 21 when vehicle group exceeds 30, provided no earlier rule matched. Age 21 or group 30 does not trigger this referral. | `src/Harbour.Domain/UnderwritingRules.cs:15` | Unconfirmed | Are these exact young-driver boundaries intended? |
| BR-UW-07 | Refer when the extracted postcode area is empty. Extraction trims, uppercases using current culture, and takes initial letters until the first non-letter. Null gives an empty area. A nonempty area is not full postcode validation. | `src/Harbour.Domain/UnderwritingRules.cs:16`, `src/Harbour.Common/PostcodeHelper.cs:5` | Unconfirmed | Should malformed postcodes with initial letters be accepted? |
| BR-UW-08 | Accept when no decline or referral check matches. | `src/Harbour.Domain/UnderwritingRules.cs:17` | Unconfirmed | Are any additional eligibility checks missing? |
| BR-UW-09 | Decline takes precedence over referral. Only one decision is returned; reasons are not collected. | `src/Harbour.Domain/UnderwritingRules.cs:10`, `src/Harbour.Domain/UnderwritingRules.cs:14` | Unconfirmed | Should callers receive all matching reasons as well as a decision? |

## Quote creation

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-QT-01 | Declined requests are not priced or saved. The result has decision Decline, QuoteId 0 and null Premium. | `src/Harbour.Domain/QuoteService.cs:18`, `src/Harbour.Domain/Models/QuoteResult.cs:10` | Unconfirmed | Must declined applications be retained for audit? |
| BR-QT-02 | Both accepted and referred requests are priced and saved. Accept becomes status `Quoted`; Refer becomes `Referred`. Return the saved ID and premium. | `src/Harbour.Domain/QuoteService.cs:26`, `src/Harbour.Domain/QuoteService.cs:46` | Unconfirmed | Should referred quotes expose a premium before approval? |
| BR-QT-03 | Cap the rounded premium at `Harbour:MaxPremium`. Missing or empty configuration defaults to 5000. Parse using current culture. Apply no validation or re-rounding to the cap, and do not reapply the 250 minimum afterward. | `src/Harbour.Domain/QuoteService.cs:26`, `src/Harbour.Common/AppConfig.cs:10` | Unconfirmed | Should excess risk be capped or referred, and must the cap be at least 250 with two decimal places? |
| BR-QT-04 | Save all request risk fields unchanged. Stamp CreatedOn with Clock.Now and CreatedBy with the current agent, falling back to `system` only when the agent is null. | `src/Harbour.Domain/QuoteService.cs:30`, `src/Harbour.Domain/QuoteService.cs:32` | Unconfirmed | Should saved postcodes be normalized, and is the agent header a sufficient audit identity? |
| BR-QT-05 | QuoteService rejects a null request. QuoteRequest declares no range or allowed-value validation; beyond underwriting, negative numeric risk inputs and unknown frequencies have no domain validation gate. | `src/Harbour.Domain/QuoteService.cs:17`, `src/Harbour.Domain/Models/QuoteRequest.cs:3` | Unconfirmed | What ranges and required values must every entry point enforce? |

## Policy lifecycle

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-PO-01 | Binding requires an existing quote with exact status `Quoted`. Missing quotes and every other status throw an InvalidOperationException. There is no quote-age check. | `src/Harbour.Domain/PolicyService.cs:15` | Unconfirmed | When should quotes expire, and how should a referred quote gain approval? |
| BR-PO-02 | Cover starts at midnight tomorrow according to Clock.Now. It ends at `start.AddYears(1)`, not a fixed 365 days later. The default clock uses local DateTime.Now. | `src/Harbour.Domain/PolicyService.cs:18`, `src/Harbour.Common/Clock.cs:7` | Unconfirmed | Which time zone applies, and is EndDate exclusive, including leap-year adjustment? |
| BR-PO-03 | A policy copies the saved quote premium without repricing. | `src/Harbour.Domain/PolicyService.cs:19` | Unconfirmed | Must binding preserve the price regardless of tariff changes or elapsed time? |
| BR-PO-04 | Save the policy, then mark and save the quote `Bound`, then archive its bound snapshot. Snapshot fields are quote ID, postcode, age, group, premium, status and TakenOn. These writes are separate commits; snapshot and archive timestamps use separate clock calls. | `src/Harbour.Domain/PolicyService.cs:26`, `src/Harbour.Data/QuoteRepository.cs:54` | Unconfirmed | Must binding and archiving succeed atomically, and are omitted risk fields required in the archive? |
| BR-PO-05 | Cancellation requires an existing policy. Stamp CancelledOn with the current time, calculate from saved premium, dates and ClaimMade, then save the refund and return it. No quote-status change occurs here. | `src/Harbour.Domain/PolicyService.cs:43` | Unconfirmed | Should cancellation also update the quote or policy lifecycle status? |
| BR-PO-06 | Cancellation has no already-cancelled or policy-end guard. Calling it again overwrites the cancellation time and recalculates the saved refund. | `src/Harbour.Domain/PolicyService.cs:45` | Unconfirmed | Should cancellation be idempotent and reject expired policies? |

## Refunds

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-RF-01 | For calculation only, clamp cancellation before the start to the start. Use whole elapsed days from TimeSpan.Days for both term length and used days. The stored cancellation time is not clamped. | `src/Harbour.Domain/RefundCalculator.cs:9`, `src/Harbour.Domain/PolicyService.cs:48` | Unconfirmed | Should cooling-off use elapsed 24-hour periods, calendar dates or the purchase date? |
| BR-RF-02 | If ClaimMade is true, return zero, including pre-start and cooling-off cancellations. | `src/Harbour.Domain/RefundCalculator.cs:12` | Unconfirmed | Should every claim eliminate every refund, including within cooling-off? |
| BR-RF-03 | With no claim, used days of 14 or fewer receive the full premium, with no fee or rounding. This includes pre-start cancellations and times before 15 complete days have elapsed. | `src/Harbour.Domain/RefundCalculator.cs:11` | Unconfirmed | Is the inclusive whole-day boundary intended, and should used cover be deducted? |
| BR-RF-04 | After cooling-off, calculate `premium * (totalDays - usedDays) / totalDays`, then subtract 25. Term length is the actual whole-day difference, so a yearly term can have 365 or 366 days. | `src/Harbour.Domain/RefundCalculator.cs:10`, `src/Harbour.Domain/RefundCalculator.cs:14` | Unconfirmed | Is 25 the approved fee for every payment frequency? |
| BR-RF-05 | Floor a post-cooling-off refund at zero, including cancellation on or after the end. There is no explicit upper refund cap or validation of a nonpositive term. | `src/Harbour.Domain/RefundCalculator.cs:14` | Unconfirmed | Must invalid date ranges be rejected, and should refunds be capped at the premium? |
| BR-RF-06 | Round only the post-cooling-off refund to two decimal places, using midpoint-to-even. Early full-premium and claim returns bypass rounding. | `src/Harbour.Domain/RefundCalculator.cs:12`, `src/Harbour.Domain/RefundCalculator.cs:17` | Unconfirmed | Should all refund branches use the same rounding policy? |

## Dormant legacy logic

These rules exist in the domain folder but have no callers in the searched source or tests.
They are not part of the observed live quote path.

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-LG-01 | OldCalculate uses `300 + VehicleGroup * 12`, then multiplies by 1.5 below age 25. It has no other factors, limits or explicit rounding. | `src/Harbour.Domain/QuoteService.cs:55` | Unconfirmed | Is this obsolete tariff safe to remove? |
| BR-LG-02 | Exact code `SPRING10` multiplies premium by 0.9; `WELCOME5` multiplies by 0.95. Other codes, including null, leave it unchanged. No explicit rounding or floor applies. | `src/Harbour.Domain/Legacy/DiscountEngine.cs:5` | Unconfirmed | Are these promotions retired, or should they apply somewhere? |
| BR-LG-03 | Group lookup returns 210 for group 1, 220 for 2, 235 for 3, 250 for 4 and 270 for 5. Every other group returns 300. | `src/Harbour.Domain/Legacy/LegacyRateTable.cs:7`, `src/Harbour.Domain/Legacy/LegacyRateTable.cs:12` | Unconfirmed | Is this rate table obsolete or intended for a separate product? |

## Related rules outside the domain folder

### Indicative API pricing

These rules belong to POST `/api/quotes/indicative`, not the main quote service.
POST `/api/quotes` delegates to QuoteService instead.

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-IN-01 | Use the same base `280 + VehicleGroup * 14.5` and multiply risk factors without explicit intermediate rounding. | `src/Harbour.Web/Controllers/QuoteApiController.cs:16` | Unconfirmed | Must the indicative tariff stay synchronized with the main tariff? |
| BR-IN-02 | Age factor: below 25 = 1.35; 25-29 = 1.15; 30-69 = 1; 70+ = 1.2. There is no additional 75+ loading. | `src/Harbour.Web/Controllers/QuoteApiController.cs:17` | Unconfirmed | Why is the oldest-driver band different? |
| BR-IN-03 | Extract area with PostcodeHelper. Area factor: BT = 0.9; G or L = 1.18; M = 1.12; every other area, including London areas, = 1. | `src/Harbour.Web/Controllers/QuoteApiController.cs:21` | Unconfirmed | Are the BT discount and missing London loading intentional? |
| BR-IN-04 | Any positive claim count multiplies by 1.15. Zero or negative claims have no loading. | `src/Harbour.Web/Controllers/QuoteApiController.cs:25` | Unconfirmed | Why does this differ from the main 1.1 and 1.2 tiers? |
| BR-IN-05 | No-claims years 5+ give factor 0.55; 1-4 give `1 - years * 0.1`; zero or negative give 1. Thus four years gives 40% off, not the main 35%. | `src/Harbour.Web/Controllers/QuoteApiController.cs:26` | Unconfirmed | Which four-year discount and negative-input behavior are correct? |
| BR-IN-06 | Do not apply underwriting, conviction-point loading, mileage loading, excess discount, the configured maximum or persistence. Return only a price, even for risks the main path would decline. | `src/Harbour.Web/Controllers/QuoteApiController.cs:14` | Unconfirmed | May the broker/comparison feed price risks that cannot be accepted? |
| BR-IN-07 | Exact frequency `Monthly` multiplies the total by 1.125; other values do not. | `src/Harbour.Web/Controllers/QuoteApiController.cs:29` | Unconfirmed | Is the feed expecting a loaded total or an instalment? |
| BR-IN-08 | Apply a 250 minimum after monthly loading. | `src/Harbour.Web/Controllers/QuoteApiController.cs:30` | Unconfirmed | Must this minimum match the bindable quote minimum? |
| BR-IN-09 | Round to two decimal places, with exact midpoints away from zero rather than to-even. | `src/Harbour.Web/Controllers/QuoteApiController.cs:31` | Unconfirmed | Is the rounding difference contractually required? |

### Quote UI

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-UI-01 | The initial MVC form defaults to Annual and excess 100. Its payment selector offers Annual and Monthly; these are UI choices, not domain validation. | `src/Harbour.Web/Controllers/QuoteController.cs:10`, `src/Harbour.Web/Views/Quote/Create.cshtml:12` | Unconfirmed | Are these the approved defaults and only supported frequencies? |
| BR-UI-02 | When a premium exists, monthly estimate is `Round(returnedPremium * 1.125 / 12, 2)` using midpoint-to-even, regardless of selected frequency. A Monthly quote therefore receives a second loading in this estimate. Without a premium, the controller sets the estimate to zero. | `src/Harbour.Web/Controllers/QuoteController.cs:18`, `src/Harbour.Web/Controllers/QuoteController.cs:22` | Unconfirmed | Should already-loaded Monthly totals instead be divided by 12 without another loading? |
| BR-UI-03 | Any non-null premium is labelled Annual premium and enables Buy policy, including for Referred results. Bind still rejects Referred status. Monetary quote display uses en-GB currency formatting. | `src/Harbour.Web/Views/Quote/Result.cshtml:4`, `src/Harbour.Domain/PolicyService.cs:17` | Unconfirmed | Should referred quotes hide purchase, and should the displayed label depend on frequency? |

### Dormant reporting logic

No application caller for ReportBuilder was found. These are implemented,
not evidence that reports are currently produced.

| ID | Rule | Source | Status | Question for the domain owner |
|---|---|---|---|---|
| BR-RP-01 | Group policies by start month as YYYY-MM, sorted by that key. Count every policy, including cancellations. Add its premium, subtracting Refund only when both CancelledOn and Refund are non-null. Attribute that net amount to the start month, not the cancellation month. | `src/Harbour.Reports/ReportBuilder.cs:13` | Unconfirmed | Should refunds reduce inception-month totals or the month of cancellation? |
| BR-RP-02 | CSV columns are Month, Policies, Premium; premium is formatted to two decimal places using invariant culture. JSON is derived from those formatted CSV amounts, so it shares their precision. Generate reads all policies with no date filter. | `src/Harbour.Reports/ReportBuilder.cs:25`, `src/Harbour.Reports/ReportBuilder.cs:34` | Unconfirmed | Is this net-premium definition and all-history reporting scope approved? |

## Logic repeated across the source tree

References below point to existing rules rather than define additional rules.

| Logic | Copies and differences | Source |
|---|---|---|
| Base and age pricing | Main and indicative use 280 + group * 14.5. Main has age 75+ factor 1.4; indicative keeps 1.2. Dormant OldCalculate instead uses 300 + group * 12 and a 1.5 young-driver factor; see BR-LG-01. | `src/Harbour.Domain/PremiumCalculator.cs:14`, `src/Harbour.Web/Controllers/QuoteApiController.cs:16` |
| Area factors | Main BT factor 0.92 versus indicative 0.9. Only main applies the eight London-area factors. G/L and M factors match. | `src/Harbour.Domain/PremiumCalculator.cs:22`, `src/Harbour.Web/Controllers/QuoteApiController.cs:21` |
| Claims loading | Main uses 1.1 for 1-2 and 1.2 for 3+; indicative uses 1.15 for all positive counts. | `src/Harbour.Domain/PremiumCalculator.cs:28`, `src/Harbour.Web/Controllers/QuoteApiController.cs:25` |
| No-claims discount | Four years: main 35%, indicative 40%. Negative years: main 45%, indicative 0%. Other nonnegative bands match. | `src/Harbour.Domain/PremiumCalculator.cs:34`, `src/Harbour.Web/Controllers/QuoteApiController.cs:26` |
| Missing price inputs | Main applies points, mileage and excess. Indicative accepts these fields but does not use them; it also skips underwriting and QuoteService's maximum. | `src/Harbour.Domain/PremiumCalculator.cs:31`, `src/Harbour.Web/Controllers/QuoteApiController.cs:14` |
| Monthly total and floor | Main and indicative both multiply by 1.125 for exact Monthly, then apply a 250 floor. | `src/Harbour.Domain/PremiumCalculator.cs:53`, `src/Harbour.Web/Controllers/QuoteApiController.cs:29` |
| Monthly UI loading | The MVC estimate repeats 1.125 and divides by 12 even when the main calculator already applied 1.125. | `src/Harbour.Domain/PremiumCalculator.cs:53`, `src/Harbour.Web/Controllers/QuoteController.cs:24` |
| Price rounding | Main rounds to-even; indicative rounds away from zero. Both round to two decimal places after the floor. | `src/Harbour.Domain/PremiumCalculator.cs:55`, `src/Harbour.Web/Controllers/QuoteApiController.cs:31` |
| Other money rounding | Refund and MVC estimate also use two-decimal to-even rounding, on different amounts. Full-premium refund returns bypass rounding. | `src/Harbour.Domain/RefundCalculator.cs:12`, `src/Harbour.Web/Controllers/QuoteController.cs:24` |
| Quote/Policy save orchestration | Both repository overloads create a context, add when ID is zero or update otherwise, and commit. They differ only in entity/DbSet; this is persistence duplication, not a tariff rule. | `src/Harbour.Data/QuoteRepository.cs:10`, `src/Harbour.Data/QuoteRepository.cs:28` |

## Code with no observed application caller

Static search cannot prove that public methods have no external or reflective users.
MVC actions and host callbacks are framework entry points, not dead code.

| Code | Caller evidence and reachability | Source |
|---|---|---|
| QuoteService.OldCalculate | Private method; no callers found in source or tests. Dormant alternate tariff, BR-LG-01. | `src/Harbour.Domain/QuoteService.cs:55` |
| DiscountEngine.Apply | No construction or call found in source or tests. Dormant promotions, BR-LG-02. | `src/Harbour.Domain/Legacy/DiscountEngine.cs:5` |
| LegacyRateTable.Lookup | No construction or call found in source or tests. Dormant table, BR-LG-03. | `src/Harbour.Domain/Legacy/LegacyRateTable.cs:12` |
| ReportBuilder.Generate / MonthlyPremiumJson | No callers or ReportBuilder construction found in source or tests. No reporting controller was found. | `src/Harbour.Reports/ReportBuilder.cs:34`, `src/Harbour.Reports/ReportBuilder.cs:46` |
| ReportBuilder.MonthlyPremiumCsv | Called only by the two uncalled ReportBuilder methods above; no application root found. | `src/Harbour.Reports/ReportBuilder.cs:11`, `src/Harbour.Reports/ReportBuilder.cs:37` |
| QuoteRepository.AllPolicies | Called only by the uncalled ReportBuilder.Generate path. | `src/Harbour.Data/QuoteRepository.cs:46`, `src/Harbour.Reports/ReportBuilder.cs:48` |
| SnapshotSerializer.Deserialize | No production caller found. The snapshot round-trip test does call it, so it is not wholly uncalled. | `src/Harbour.Data/SnapshotSerializer.cs:18`, `tests/Harbour.CharacterisationTests/QuoteSnapshotCharacterisationTests.cs:24` |

## Highest-priority domain questions

1. Are indicative and bindable prices intentionally different in risk factors, eligibility, caps and rounding, or which tariff is authoritative?
2. Should the monthly UI apply 1.125 again to an already-loaded Monthly total, and call that total an annual premium?
3. Are the refund terms approved: zero after any claim, full refund through 14 whole used days, then pro-rata less 25, with repeat cancellations able to change the result?
