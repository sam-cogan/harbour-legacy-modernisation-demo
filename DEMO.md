# Demo guide

Five demos, about 25 minutes of the 50-minute session. Everything runs on a Mac in **one folder, one VS Code window and its terminal**. Copilot is used from **Copilot Chat in VS Code**.

## How it works

The repository has a saved state for the end of every demo. One command moves the folder to any of them:

```bash
scripts/goto.sh <N>
```

| N | State |
|---|---|
| 0 | Baseline: .NET 8 app, nothing generated |
| 1 | After Demo 1: `/map-codebase`, `/trace-flow`, `/extract-rules` already run |
| 2 | After Demo 2: `/find-seams` already run |
| 3 | After Demo 3: upgraded to .NET 10 |
| 4 | After Demo 4: pricing behind `IPremiumCalculator` |
| 5 | After Demo 5: refunds behind `IRefundCalculator` |

**Demo N starts at state N-1. If a live run takes too long, run `scripts/goto.sh N` and show the result.**

`goto.sh` discards uncommitted changes and switches to a working branch called `stage`. The saved states (`prerun/demo1`, `prerun/demo2`, tags `solution-3` to `solution-5`) are never changed. The state 1 and 2 files were produced by the skills themselves, one commit per command: `git log --oneline demo-start..prerun/demo2`.

| Demo | Minutes | Start | Live | Shown from a saved state |
|---|---|---|---|---|
| 1 Map an unfamiliar codebase | 6 | `goto.sh 0` | `/trace-flow` (about 1 min) | `goto.sh 1`: codebase map, business rules |
| 2 Rank seams | 4 | (already at 1) | one follow-up question (20 s) | `goto.sh 2`: seams ranking |
| 3 Upgrade .NET 8 to .NET 10 | 8 | `goto.sh 2` | `@upgrade` | `goto.sh 3` if it overruns |
| 4 Replace a capability behind a seam | 5 | `goto.sh 3` | plan, then execute | `goto.sh 4` if it overruns |
| 5 Turn the pattern into a skill (optional) | 4 | `goto.sh 4` | create and apply a skill | `goto.sh 5` if it overruns |

---

## Setup (once per machine)

1. Install the .NET 10 SDK and .NET 8 runtime into `~/.dotnet` (no admin rights, does not touch Homebrew):
   ```bash
   cd ~/repos/harbour-legacy-modernisation-demo
   scripts/setup-mac.sh
   ```
2. VS Code extensions: **GitHub Copilot**, **C# Dev Kit**, **GitHub Copilot upgrade**, **Markdown Preview Mermaid Support** (`bierner.markdown-mermaid`).
3. Node.js 18 or later (used by the Mermaid validator).

If the repository is not on this machine yet, see [Push to and clone from Azure DevOps](#push-to-and-clone-from-azure-devops).

## Before you present (about 10 minutes)

Open Terminal and run:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
source scripts/dotnet-env.sh       # prints 10.0.x
scripts/goto.sh 0
dotnet test | tail -1              # Passed: 64
code .
```

Starting VS Code from this terminal gives its terminal and extensions the right `dotnet`. In the VS Code terminal, run `source scripts/dotnet-env.sh` once.

Check in VS Code:

- Copilot Chat in a **Copilot** harness session: typing `/` lists `map-codebase`, `trace-flow`, `extract-rules`, `find-seams`.
- Copilot Chat: `@upgrade` responds, or the Agent picker lists **Upgrade**.
- Warm the Mermaid validator (first run downloads a headless browser, about a minute):
  ```bash
  scripts/goto.sh 1
  .github/skills/mermaid-diagrams/scripts/validate.sh docs/flows/quote-flow.md
  scripts/goto.sh 0
  ```

Record Demo 3 once as a backup video. Then leave the folder at state 0, close other apps and turn off notifications.

---

## Demo 1: Map an unfamiliar codebase (6 min)

**Message:** Copilot can orient in an unfamiliar solution in minutes. Every claim carries a file and line, and every claim is a hypothesis until confirmed.

**Start:** state 0 (`scripts/goto.sh 0`). The `docs` folder does not exist yet.

1. **Run one skill live (1.5 min).** Copilot Chat:
   ```
   /trace-flow a customer submits the quote form and a quote is stored
   ```
   While it runs, open `.github/skills/trace-flow/SKILL.md` and explain: the instructions, the output file, the five-line reply rule, and that it must use the `mermaid-diagrams` skill and its validator.

2. **Show the result (1 min).** Open `docs/flows/quote-flow.md`, Cmd+Shift+V for the preview: the sequence diagram, numbered steps with file and line, the static-state table. Point at `RequestContext.CurrentUser`, a static field shared by all requests.

3. **Jump to the other results (15 s).** "`/map-codebase` and `/extract-rules` take two to three minutes each, so I ran them earlier." In the terminal:
   ```bash
   scripts/goto.sh 1
   ```

4. **Codebase map (1 min).** Preview `docs/codebase-map.md`: projects table and reference diagram, static state, duplicated pricing in `QuoteApiController`. Open `.github/copilot-instructions.md`: the skill wrote it, and every later Copilot session reads it.

5. **Business rules (1.5 min).** Open `docs/business-rules.md`. Scroll to:
   - BT postcodes discounted × 0.92. Why?
   - No-claims discount applies even with claims.
   - Banker's rounding: 436.725 becomes 436.72.
   - Indicative (API) pricing differs from the main calculator: brokers and comparison sites see different prices from the website.
   - The monthly estimate adds the 12.5% loading again on a premium that already includes it. Nobody planted that; it is a real defect in the sample.

6. **Verify one claim (30 s).** Cmd+P, type `PremiumCalculator.cs:23`, Enter. It lands on the BT line.

---

## Demo 2: Rank seams (4 min)

**Message:** choose where to cut with evidence from git history, coupling and tests.

**Start:** state 1, where Demo 1 ended.

1. **Raw evidence (30 s).**
   ```bash
   scripts/churn.sh | head -5
   ```
   `PremiumCalculator.cs` changed 8 times in 12 months, `QuoteService.cs` 4.

2. **Jump to the ranking (15 s).** "`/find-seams` takes about 90 seconds, so I ran it earlier."
   ```bash
   scripts/goto.sh 2
   ```

3. **The ranking (2 min).** Preview `docs/modernisation-seams.md`: candidate table, quadrant chart, recommended first slice `IPremiumCalculator`, the "must be true before" list. The change counts match `churn.sh`.

4. **Challenge it live (1 min).** Copilot Chat (about 20 seconds):
   > Why not start with QuoteService? It has the most problems. Answer in three lines.

   Expect: no tests and hidden dependencies (`AppConfig`, `RequestContext`, `Clock`, `new QuoteRepository()`), so it needs tests and seams first.

---

## Demo 3: Upgrade .NET 8 to .NET 10 (8 min)

**Message:** the upgrade agent works plan-first and writes its assessment, plan and task list into the repository for review. Tests catch what a plain retarget would break.

**Start:** state 2, where Demo 2 ended. Start a new Copilot Chat session.

1. **Start the agent (1 min).** Copilot Chat: `@upgrade` (or **Upgrade** in the Agent picker), then:
   > Assess the HarbourMotor solution for an upgrade from .NET 8 to .NET 10. Follow your full upgrade workflow: open the Upgrade Dashboard, write the assessment to `.github/upgrades/`, then stop and wait for my review before planning. Do not edit any project or source files until I approve the plan. Constraints for later: keep the Program and Startup hosting model, do not modernise anything not required for the upgrade, do not change behaviour, and all characterisation tests must pass on .NET 10.

   Check the chat header shows **upgrade**, not plain Agent mode. A plain "upgrade X" request lets it skip the assessment and edit `.csproj` files straight away; if that happens, stop it, run `scripts/goto.sh 2` and start again.

   The agent should open the **Upgrade Dashboard** (titled **Code Upgrade**) in your browser: Assessment, Plan and Progress tabs, updated live. Keep it on the second screen and switch to it at each stage. If it doesn't open, say "show the upgrade dashboard". The same content is in `.github/upgrades/<scenarioId>/` as Markdown if the dashboard fails.

   When it asks:
   - Target: **.NET 10 (LTS)**. (.NET 11 exists but is a short-term release.)
   - Git: **current branch**, **commit per task**.
   - Mode: **guided**.

2. **Assessment (1.5 min).** Open `.github/upgrades/<scenarioId>/assessment.md`. Point out:
   - `BinaryFormatter` in `Harbour.Data/SnapshotSerializer.cs`, removed in .NET 9: the judgement call.
   - `Newtonsoft.Json 12.0.1`: known vulnerability.
   - Package updates: mechanical.

   Tell the agent to proceed to planning. Options: **bottom-up**, **in-place**, keep `Startup`.

3. **Plan (1.5 min).** Tell it to proceed to planning. Open `plan.md`: project order, the `BinaryFormatter` replacement, package versions.

4. **Execution (3 min).** Tell it to proceed. Keep `tasks.md` open as tasks tick off. If it retargets before replacing `BinaryFormatter`, the snapshot test fails with `BinaryFormatter serialization and deserialization have been removed`: the test caught the break, not a code review.

5. **Verify (1 min).**
   ```bash
   dotnet test | tail -1             # 64 or more passed, on net10.0
   git log --oneline demo3-start..   # a commit per task
   ```

**If it overruns:** stop the agent, then `scripts/goto.sh 3` and show the result:

```bash
git diff --stat demo3-start
git diff demo3-start -- src/Harbour.Data/SnapshotSerializer.cs
dotnet test | tail -1             # Passed: 65
```

Or play the recording.

**Talking points:** mechanical (target framework, packages) versus judgement (the serializer, and data already archived in the old format, which `solution-3` rejects with a clear error rather than misreading). The `.github/upgrades/` files are reviewed like code. Never edit an expected test value to make a test pass.

---

## Demo 4: Replace a capability behind a seam (5 min)

**Message:** put a seam in, build the new implementation behind it, and let the existing tests decide. Cut over with a setting and a parallel run.

**Start:**
```bash
scripts/goto.sh 3
dotnet test | tail -1             # Passed: 65
```
Start a new Copilot Chat session.

1. **Plan first (1 min).** Copilot Chat in **Plan** mode:
   > Put PremiumCalculator behind an IPremiumCalculator interface in Harbour.Domain/Pricing, renaming the existing class to LegacyPremiumCalculator without changing its code. Add a table-driven RatingTablePremiumCalculator with identical behaviour, using docs/business-rules.md as the specification. Select the implementation with the setting Harbour:PremiumCalculator in appsettings.json: Legacy (default), Parallel, New. Add a ParallelRunPremiumCalculator that runs both, logs differences and returns the legacy result. Turn the pricing characterisation tests into an abstract contract class that runs against every implementation. Commit per step, each under about 200 changed lines.

   Read the plan aloud and approve it.

2. **Execute (2.5 min).** Switch to **Agent** mode and let it run: interface and rename, contract tests, new implementation, parallel run.

3. **Let the tests decide (1 min).**
   ```bash
   dotnet test | tail -1             # 145 passed in the reference solution
   git log --oneline demo4-start..
   ```
   If a case fails, that is the demo. The usual one is `Rounding midpoint goes to even` (BR-PR-11). Ask: *"A characterisation test fails for the new implementation. Check docs/business-rules.md and the legacy code. Fix the new implementation, not the test."*

4. **The switch (30 s).** Open `src/Harbour.Web/appsettings.json`: `"PremiumCalculator": "Legacy"`. Explain: production moves to `Parallel` (both run, differences logged, legacy answer returned), then to `New`.

**If it overruns:** `scripts/goto.sh 4`, then walk the result:

1. `git diff --stat demo4-start`: the new files are `IPremiumCalculator`, `LegacyPremiumCalculator` (renamed, code untouched), `RatingTablePremiumCalculator`, `ParallelRunPremiumCalculator` and `PremiumCalculatorFactory`. `QuoteService` now asks the factory instead of creating `PremiumCalculator` itself. That one change is the seam.
2. `dotnet test | tail -1`: 145 passed. Why 145, not 65: the 39 pricing cases became a contract run against each implementation.

   | Tests | Count |
   |---|---|
   | Pricing contract on `Legacy` | 39 |
   | Pricing contract on `RatingTable` (new) | 39 |
   | Parallel run: same 39 cases, plus one proving a mismatch is logged | 40 |
   | Factory defaults to `Legacy` | 1 |
   | Unchanged: underwriting 16, refunds 8, archive 2 | 26 |

   Point: no new expectations were written for the new code. It has to give the same answers as the old code for every recorded case.
3. Open `src/Harbour.Web/appsettings.json`: `"PremiumCalculator": "Legacy"`. The setting is read by `PremiumCalculatorFactory`:
   - `Legacy` (default): the old code only. Shipping the new code changes nothing.
   - `Parallel`: both run on every quote, differences are logged as `Premium mismatch: primary X, candidate Y`, and the customer gets the legacy price. Run this in production until the mismatch log stays empty.
   - `New`: the new code only. Rolling back is setting it back to `Legacy`; no redeploy.
4. Optional, live (1 min): run it in `Parallel` without editing the file, using an environment variable:
   ```bash
   Harbour__PremiumCalculator=Parallel scripts/run.sh     # terminal 1, wait for "Now listening"
   scripts/smoke.sh                                       # terminal 2
   ```
   Terminal 1 shows `Premium calculator: ParallelRunPremiumCalculator`, then `Premium match: primary 425.00, candidate 425.00` before `Quote 1 Quoted 425.00`. `match` is the result: the new calculator agreed. A difference would log `Premium mismatch` and the customer would still get the primary (legacy) price. Ctrl+C to stop.

---

## Demo 5: Turn the pattern into a skill (4 min, optional)

**Message:** the reviewed change from Demo 4 becomes a repeatable instruction that works on the next capability.

**Start:**
```bash
scripts/goto.sh 4
```
Start a new Copilot Chat session.

1. **Create the skill (1.5 min).** Copilot Chat, Agent mode:
   > Look at the commit that put PremiumCalculator behind IPremiumCalculator (git log demo4-start..demo5-start). Write a skill at .github/skills/introduce-seam-with-parallel-run/SKILL.md that captures the steps, conventions and checks so another Domain calculation can be changed the same way. Give it a clear name and description in the frontmatter.

   Point out the `description`: it decides when Copilot uses the skill.

2. **Apply it (2 min).** New Copilot Chat session:
   > Create a seam for RefundCalculator.

   Expect `IRefundCalculator`, `LegacyRefundCalculator`, a new implementation from BR-RF-01 to BR-RF-04, a parallel run and contract tests.

3. **Verify (30 s).** `dotnet test | tail -1` (about 163 passed).

**If it overruns:** `scripts/goto.sh 5`, then open `.github/skills/introduce-seam-with-parallel-run/SKILL.md` and `git diff --stat demo5-start`.

---

## After a rehearsal

```bash
scripts/goto.sh 0
```

That is all. It discards everything done during the rehearsal, including commits the agents made on `stage`.

---

## Regenerate the pre-runs (only after changing a skill)

This rewrites `prerun/demo1` and `prerun/demo2` using Copilot CLI (about 8 minutes). The tags for states 3 to 5 then need rebuilding on top, so only do it before you freeze the demo.

```bash
cd ~/repos/harbour-legacy-modernisation-demo
source scripts/dotnet-env.sh
git status --short                                    # must be empty
git switch -C prerun/demo1 demo-start
copilot -p "/map-codebase" --allow-all-tools --no-ask-user -s
git add -A && git commit -m "Pre-run: /map-codebase"
copilot -p "/trace-flow a customer submits the quote form and a quote is stored" --allow-all-tools --no-ask-user -s
git add -A && git commit -m "Pre-run: /trace-flow a customer submits the quote form and a quote is stored"
copilot -p "/extract-rules" --allow-all-tools --no-ask-user -s
git add -A && git commit -m "Pre-run: /extract-rules"
git switch -C prerun/demo2
copilot -p "/find-seams" --allow-all-tools --no-ask-user -s
git add -A && git commit -m "Pre-run: /find-seams"
.github/skills/mermaid-diagrams/scripts/validate.sh docs/codebase-map.md docs/flows/*.md docs/modernisation-seams.md
scripts/goto.sh 0
```

---

## Push to and clone from Azure DevOps

Push (once a remote exists: `git remote add origin <azure-devops-repo-url>`):

```bash
git push origin main prerun/demo1 prerun/demo2 solutions
git push origin --tags --force        # tags moved during preparation
```

Do not push `stage`.

Clone on another machine:

```bash
git clone <azure-devops-repo-url> ~/repos/harbour-legacy-modernisation-demo
cd ~/repos/harbour-legacy-modernisation-demo
git fetch origin --tags --force
git branch --track prerun/demo1 origin/prerun/demo1
git branch --track prerun/demo2 origin/prerun/demo2
```

---

## Known quirks in the sample (do not fix; they are the content)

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

## Troubleshooting

| Symptom | Fix |
|---|---|
| `You must install or update .NET to run this application` | `scripts/setup-mac.sh`, then `source scripts/dotnet-env.sh` in that terminal. |
| `dotnet --version` shows the Homebrew SDK | Run `source scripts/dotnet-env.sh` in this terminal, or restart VS Code from a terminal that ran it. |
| `NU1903 Newtonsoft.Json` warning | Expected on .NET 8. The upgrade removes it. |
| A skill is missing from the `/` menu | Use a Copilot harness session. Check `.github/skills/<name>/SKILL.md` exists and `name` matches the folder. Start a new session. |
| Diagram does not render in Markdown preview | Install `bierner.markdown-mermaid`. Run `.github/skills/mermaid-diagrams/scripts/validate.sh <file>`; it prints the failing line. |
| `@upgrade` not recognised | Install the **GitHub Copilot upgrade** extension and restart VS Code. |
| `goto.sh` says a file is in use, or VS Code shows stale files | Close the editor tabs from the previous state and run it again. |
