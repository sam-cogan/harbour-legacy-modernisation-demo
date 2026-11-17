# Demo guide

Five demos, about 27 minutes of the 50-minute session. Everything runs on a Mac. Use one clone, one VS Code window and one terminal. Switch state with the tags below.

| Demo | Minutes | Start from | Shows | Fallback |
|---|---|---|---|---|
| 1 Map an unfamiliar codebase | 6 | `demo-start` | Flow trace, rule extraction with citations, findings stored in the repo | `solution-1` |
| 2 Rank seams with a skill | 4 | `demo-start` (continue Demo 1 branch) | Churn × coupling ranking, proposed first slice | `solution-2` |
| 3 Upgrade .NET 8 to .NET 10 | 8 | `demo3-start` | `@upgrade`: assessment, plan, tasks; tests catch the `BinaryFormatter` removal | `solution-3` |
| 4 Replace a capability behind a seam | 5 | `demo4-start` | `IPremiumCalculator`, new implementation, tests on both, setting, parallel run | `solution-4` |
| 5 Turn the pattern into a skill | 4 (optional) | `demo5-start` | Commit → skill → `RefundCalculator` | `solution-5` |

Deck sections: 01 Understanding the codebase (Demo 1), 02 Finding the seams (Demo 2), 03 Upgrading the platform (Demo 3), 04 Replacing a capability (Demo 4), 05 Scaling the approach (Demo 5).

---

## 1. Machine setup (once)

1. **.NET.** The baseline needs the .NET 8 runtime; the upgrade needs the .NET 10 SDK. Install both side by side in `~/.dotnet` (no admin rights, does not touch a Homebrew `dotnet`):
   ```bash
   scripts/setup-mac.sh
   ```
   Then in **every** terminal used for the demo:
   ```bash
   source scripts/dotnet-env.sh     # prints the SDK version, 10.0.x
   ```
   Start VS Code from that terminal (`code .`) so its terminals and extensions use the same `dotnet`.
2. **VS Code** with the **GitHub Copilot**, **C# Dev Kit** and **GitHub Copilot upgrade** extensions (Extensions view, search *GitHub Copilot upgrade*). A Markdown Mermaid preview extension is useful for Demo 1.
3. **GitHub Copilot CLI**, signed in. For the upgrade agent in the CLI:
   ```console
   /plugin marketplace add microsoft/upgrade-agent-plugins
   /plugin install upgrade-agent@upgrade-agent-plugins
   ```
4. `sqlite3` (preinstalled on macOS) to show the archive table in Demo 3.
5. Clone and fetch tags:
   ```bash
   git clone <repo-url> harbour-legacy-modernisation-demo
   cd harbour-legacy-modernisation-demo
   git fetch --all --tags
   ```
6. Copilot licence with the models you plan to use. Use one model for the whole session so results are comparable.

Agent installation steps: Microsoft Learn, *Install GitHub Copilot upgrade*.

## 2. Pre-flight (day before and 30 minutes before)

1. Baseline:
   ```bash
   source scripts/dotnet-env.sh
   git switch main
   dotnet test                  # Passed: 64
   ```
   Expected warning: `NU1903 Newtonsoft.Json 12.0.1 has a known high severity vulnerability`. It is part of the scenario.
2. App smoke test:
   ```bash
   scripts/run.sh               # terminal 1
   scripts/smoke.sh             # terminal 2
   ```
   Expected: `Indicative premium: 425.00`, a quote with id, `Policy 1 starts <tomorrow>`, `Refund: £425.00`. Stop the app with Ctrl+C. Delete `src/Harbour.Web/harbour.db` afterwards.
3. Fallback states:
   ```bash
   for t in solution-3 solution-4 solution-5; do git switch -q --detach $t && dotnet test | tail -1; done
   git switch main
   ```
   Expected: 65, 145 and 163 passed.
4. Copilot tooling:
   - VS Code chat: `@upgrade` responds, or the Agent picker lists **Upgrade**.
   - Copilot CLI: `/agent` lists `upgrade-agent`.
   - VS Code chat (Copilot harness) and Copilot CLI: typing `/` lists `trace-flow`, `extract-rules`, `find-seams`. In VS Code, **Chat: Open Customizations → Skills** shows them under Workspace. A skill whose `name` does not match its folder name is not loaded and shows no error.
5. **Record Demo 3 once** as a fallback. Upgrade runs are slow and vary.
6. Close everything except VS Code and one terminal. Turn off notifications.

## 3. Conventions

- One throwaway branch per demo, for example `git switch -c demo1-live demo-start`.
- `/trace-flow`, `/extract-rules` and `/find-seams` are skills in `.github/skills/`. They work the same in VS Code Copilot Chat and Copilot CLI. Type the value after the command, for example `/extract-rules src/Harbour.Domain`; there is no input pop-up. Each has `disable-model-invocation: true`, so it runs only when typed.
- VS Code: use a **Copilot** harness session. The Local harness, which ran the old `.prompt.md` files, is deprecated and removed by February 2027.
- Rule IDs (`BR-PR-01`) come from `docs/business-rules.md`, created in Demo 1.
- Reset a demo (destroys uncommitted work on that branch):
  ```bash
  git reset --hard <start-tag> && git clean -fd
  ```

---

## Demo 1: Map an unfamiliar codebase (6 min)

**Start:** `git switch -c demo1-live demo-start`. Open the folder in VS Code. Copilot Chat in **Agent** mode. Do not open any source file first.

**Message:** Copilot can orient in an unfamiliar solution in minutes. Every claim carries a file and line, and every claim is a hypothesis until confirmed.

1. **Orientation (1 min).** Paste:
   > Describe the structure of this solution: each project and what it is for, how the projects reference each other, the entry points, and where data is stored. Read the project files and code. Cite file paths. Do not change any file.

   Expect: six projects, MVC and `api/quotes` entry points, EF Core with a SQLite file, `Program` + `Startup` hosting.

2. **Trace a flow (2 min).** Type:
   ```
   /trace-flow a customer submits the quote form and a quote is stored
   ```

   Expect `docs/diagrams/quote-flow.mmd` and a step list with citations. Open the Mermaid preview. Point out: middleware writes `RequestContext.CurrentUser` (a static field shared by all requests) → `new QuoteService()` → `UnderwritingRules` → `PremiumCalculator` → cap from static `AppConfig` → `QuoteRepository.Save` with `Clock.Now()`.

3. **Extract business rules (2 min).** Type `/extract-rules` (defaults to `src/Harbour.Domain`).

   Expect `docs/business-rules.md` with rule IDs, citations, status `Unconfirmed` and questions. Scroll to:
   - BT postcodes discounted × 0.92. Why?
   - No-claims discount applies even with claims.
   - Banker's rounding: 436.725 becomes 436.72.
   - `QuoteApiController.Indicative` duplicates pricing and differs (BT × 0.90, no London loading, age 75 treated as 70, no mileage or excess). Brokers and comparison sites see different prices from the website.

4. **Verify one claim (30 s).** Click the citation `PremiumCalculator.cs:23`; it lands on the BT line. Ask:
   > Which of these rules are already pinned by a test in tests/? List the rule IDs and the test names.

5. **Persist (30 s).** Paste:
   > Create docs/codebase-map.md from what you found (projects, entry points, data stores, static state, duplication, test coverage). Create .github/copilot-instructions.md with the project layout, commands (source scripts/dotnet-env.sh, dotnet test, scripts/run.sh), and rules for changes: small changes, do not change behaviour while restructuring, cite rule IDs. Keep each file short.

**Checks:** `git status` shows only new files under `docs/` and `.github/`.

**If it goes wrong:** stop after step 3 and use `git checkout solution-1 -- docs .github/copilot-instructions.md`. If a citation is wrong, use it: that is why citations are checked.

**Reset:** `git reset --hard demo-start && git clean -fd`.

---

## Demo 2: Rank seams with a skill (4 min)

**Start:** continue on `demo1-live`, or `git switch -c demo2-live demo-start`.

**Message:** choose where to cut with evidence from git history, coupling and tests.

1. **Raw data (30 s).**
   ```bash
   scripts/churn.sh
   ```
   Top rows: `PremiumCalculator.cs` 8, `QuoteService.cs` 4, `UnderwritingRules.cs` 3, `RefundCalculator.cs` 3.

2. **Run the skill (2 min).** `/find-seams`.

   Expect `docs/modernisation-seams.md`: candidate table, quadrants, first slice `IPremiumCalculator`, "must be true before" list, and `RefundCalculator` as the next candidate.

3. **Challenge it (1 min).**
   > Why not start with QuoteService? It has the most problems.

   Expect: no tests, four hidden dependencies (`AppConfig`, `RequestContext`, `Clock`, `new QuoteRepository()`), so it needs tests and seams before it can be changed safely.

**If it goes wrong:** a different ranking is fine if it is justified by churn and tests. Fallback: `git checkout solution-2 -- docs/modernisation-seams.md`.

**Reset:** `git reset --hard demo-start && git clean -fd`.

---

## Demo 3: Upgrade .NET 8 to .NET 10 (8 min)

**Start:** `git switch -c demo3-live demo3-start`, then `dotnet test` (64 passed on .NET 8).

**Message:** the upgrade agent works plan-first and writes its assessment, plan and task list into the repository for review. Tests catch what a plain retarget would break.

1. **Start the agent (1 min).** VS Code Copilot Chat: `@upgrade` (or **Upgrade** in the Agent picker). Paste:
   > Upgrade the HarbourMotor solution from .NET 8 to .NET 10. Keep the Program and Startup hosting model and do not modernise anything that is not required for the upgrade. Do not change behaviour. All characterisation tests must pass on .NET 10.

   Pre-initialisation choices:
   - Target: **.NET 10 (LTS)**. (.NET 11 exists but is a short-term release.)
   - Git: new branch, **commit per task**.
   - Mode: **guided**.

2. **Assessment (1.5 min).** Open `.github/upgrades/<scenarioId>/assessment.md`. Point out:
   - `BinaryFormatter` in `Harbour.Data/SnapshotSerializer.cs`: removed in .NET 9. This is the judgement call.
   - `Newtonsoft.Json 12.0.1`: known vulnerability.
   - EF Core and `Microsoft.Extensions.*` package updates: mechanical.
   - `EnableUnsafeBinaryFormatterSerialization` in two project files.

   Add one line to the assessment: `Existing archived quotes hold BinaryFormatter payloads; do not read them on .NET 10 silently.` Proceed.

   Options (`upgrade-options.md`): strategy **bottom-up**, approach **in-place**, keep `Startup`, no Central Package Management.

3. **Plan (1.5 min).** Proceed to planning. Open `plan.md`: order Common → Data → Domain → Reports → Web → tests; the `BinaryFormatter` replacement; package versions. Do not remove a project from the plan.

4. **Execution (3 min).** Proceed to execution. Keep `tasks.md` visible. Watch for:
   - `net8.0` → `net10.0` in each project; package bumps;
   - `SnapshotSerializer` rewritten with `System.Text.Json`;
   - the snapshot characterisation test. If the agent retargets before replacing `BinaryFormatter`, the test fails with `BinaryFormatter serialization and deserialization have been removed`. Point at it: the test caught the break, not a code review.

   If execution is still running at the 7-minute mark, show `solution-3` or the recording.

5. **Verify (1 min).**
   ```bash
   dotnet test                  # 64 or more passed on net10.0
   scripts/run.sh               # terminal 1
   scripts/smoke.sh             # terminal 2
   sqlite3 src/Harbour.Web/harbour.db "select cast(Payload as text) from ArchivedQuotes;"
   ```
   The archive now holds JSON. `git log --oneline` shows a commit per task.

**Talking points**
- Mechanical: target framework, package versions. Judgement: the serializer replacement and what happens to rows already archived with `BinaryFormatter` (they must be converted on .NET 8 before cut-over; `solution-3` rejects them with a clear error instead of failing silently).
- The `.github/upgrades/` files are reviewed like code and committed with the work.
- Never edit an expected value to make a test pass.

**If it goes wrong**
- The agent modernises hosting to minimal APIs or touches unrelated code: stop and restate the scope. That is also a point worth making.
- `@upgrade` not found: Copilot CLI `@upgrade`, or check the extension.
- Fallback: `git switch -c demo3-fallback solution-3` and `git diff demo3-start solution-3 --stat`.

**Reset:** `git reset --hard demo3-start && git clean -fd`.

---

## Demo 4: Replace a capability behind a seam (5 min)

**Start:** `git switch -c demo4-live demo4-start`, then `dotnet test` (65 passed on .NET 10).

**Message:** put a seam in, build the new implementation behind it, and let the existing tests be the oracle. Cut over with a setting and a parallel run.

1. **Plan first (1 min).** Plan mode (VS Code: Plan agent; Copilot CLI: Shift+Tab). Paste:
   > Put PremiumCalculator behind an IPremiumCalculator interface in Harbour.Domain/Pricing, renaming the existing class to LegacyPremiumCalculator without changing its code. Add a table-driven RatingTablePremiumCalculator with identical behaviour, using docs/business-rules.md as the specification. Select the implementation with the setting Harbour:PremiumCalculator in appsettings.json: Legacy (default), Parallel, New. Add a ParallelRunPremiumCalculator that runs both, logs differences and returns the legacy result. Turn the pricing characterisation tests into an abstract contract class that runs against every implementation. Commit per step, each under about 200 changed lines.

   Read the plan aloud and approve it.

2. **Execute (2 min).** Agent mode. Expect, in order: interface, rename and factory; contract base class plus `LegacyPremiumCalculatorTests`; `RatingTablePremiumCalculator` and its tests; the parallel run and its tests.

3. **Let the tests decide (1 min).**
   ```bash
   dotnet test
   ```
   If a case fails, that is the demo. The usual one is `Rounding midpoint goes to even` (436.72, BR-PR-11) when the new code rounds away from zero. Ask:
   > A characterisation test fails for the new implementation. Check docs/business-rules.md and the legacy code. Fix the new implementation, not the test.

4. **Flip the setting (30 s).** In `src/Harbour.Web/appsettings.json` set `"PremiumCalculator": "Parallel"`, run `scripts/run.sh` and `scripts/smoke.sh`. No mismatch lines in the app output. Explain: production runs `Parallel`, the team watches for mismatches, then switches to `New`.

**Checks:** 145 passed when finished. Several small commits. Legacy tests not edited.

**Fallback:** `git switch -c demo4-fallback solution-4` and `git diff demo4-start solution-4 --stat`.

**Reset:** `git reset --hard demo4-start && git clean -fd`.

---

## Demo 5: Turn the pattern into a skill (4 min, optional)

**Start:** `git switch -c demo5-live demo5-start`. `RefundCalculator` is still a single class created with `new` in `PolicyService`.

**Message:** the reviewed change from Demo 4 becomes a repeatable instruction that works on the next capability.

1. **Find the source commit (30 s).**
   ```bash
   git log --oneline demo4-start..demo5-start
   ```

2. **Create the skill (1.5 min).** Agent mode:
   > Look at the commit that put PremiumCalculator behind IPremiumCalculator. Write a skill at .github/skills/introduce-seam-with-parallel-run/SKILL.md that captures the steps, conventions and checks so another Domain calculation can be changed the same way: preconditions, interface and Legacy rename, callers, contract tests, new implementation from the rule IDs, parallel run and setting, verification and commits. Give it a clear name and description in the frontmatter.

   Point out the `description`: it decides when the skill is used.

3. **Apply it (1.5 min).** New chat:
   > Create a seam for RefundCalculator.

   Expect the agent to load the skill and produce `IRefundCalculator`, `LegacyRefundCalculator`, a new implementation from BR-RF-01 to BR-RF-04, a parallel run, `Harbour:RefundCalculator`, and contract tests.

4. **Verify (30 s).** `dotnet test`: 163 passed in the reference solution (counts vary with the tests the agent adds).

**If it goes wrong:** if the skill is not picked up, check the path is `.github/skills/<name>/SKILL.md`, the `name` matches the folder, and the session uses the Copilot harness. Otherwise invoke it directly: `/introduce-seam-with-parallel-run RefundCalculator`. Fallback: `git switch -c demo5-fallback solution-5`.

**Reset:** `git reset --hard demo5-start && git clean -fd`.

---

## 4. Known quirks in the sample (do not fix; they are the content)

| Quirk | Where | Rule |
|---|---|---|
| BT postcodes discounted × 0.92 | `PremiumCalculator` | BR-PR-03 |
| No-claims discount applies with claims | same | BR-PR-06 |
| Banker's rounding (436.725 → 436.72) | same | BR-PR-11 |
| Unknown payment frequency treated as annual | same | BR-PR-09 |
| `QuoteApiController.Indicative` duplicates pricing and differs | `Harbour.Web` | see `docs/business-rules.md` |
| `RequestContext.CurrentUser` is a static field shared by concurrent requests | `Harbour.Common`, set in `Startup` | |
| Static `AppConfig` read from Domain and Data | `Harbour.Common` | |
| `BinaryFormatter` quote archive | `Harbour.Data/SnapshotSerializer.cs` | BR-PO-03 |
| Newtonsoft.Json 12.0.1 with a known vulnerability | `Harbour.Reports` | |
| Unused code | `OldCalculate`, `Legacy/*` | |

## 5. Troubleshooting

| Symptom | Fix |
|---|---|
| `You must install or update .NET to run this application` (Microsoft.NETCore.App 8.0) | Run `scripts/setup-mac.sh`, then `source scripts/dotnet-env.sh` in that terminal. |
| `dotnet --version` shows the Homebrew SDK | `source scripts/dotnet-env.sh` was not run in this terminal, or VS Code was not started from it. |
| `NU1903 Newtonsoft.Json` warning | Expected on .NET 8. Removed by the upgrade. |
| Port 5080 in use | `lsof -ti tcp:5080` then `kill <pid>`. |
| `/trace-flow` or another skill missing from the `/` menu | Check `.github/skills/<name>/SKILL.md` exists, `name` matches the folder, and VS Code is in a Copilot harness session. Start a new session after adding skills. |
| `@upgrade` not recognised | Install the **GitHub Copilot upgrade** extension or the CLI plugin; restart the editor. |
| Old quotes after a demo | Delete `src/Harbour.Web/harbour.db`. |
