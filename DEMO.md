# Demo guide

Five demos, about 27 minutes of the 50-minute session. Everything runs on a Mac.

| Demo | Minutes | Where | Starts from | Fallback |
|---|---|---|---|---|
| 1 Map an unfamiliar codebase | 6 | Present: window **A** on `prerun/demo1`. Live run: terminal **L** | `demo-start` | it is pre-run |
| 2 Rank seams with a skill | 4 | Present: window **A** on `prerun/demo2`. Live run: terminal **L** | `demo-start` | it is pre-run |
| 3 Upgrade .NET 8 to .NET 10 | 8 | Window **A**, branch `demo3-live` | `demo3-start` | window **B** at `solution-3` |
| 4 Replace a capability behind a seam | 5 | Window **A**, branch `demo4-live` | `demo4-start` | window **B** at `solution-4` |
| 5 Turn the pattern into a skill | 4 (optional) | Window **A**, branch `demo5-live` | `demo5-start` | window **B** at `solution-5` |

Deck sections: 01 Understanding the codebase (Demo 1), 02 Finding the seams (Demo 2), 03 Upgrading the platform (Demo 3), 04 Replacing a capability (Demo 4), 05 Scaling the approach (Demo 5).

---

## 1. Folders, windows and terminals

The demo uses one repository and two extra **git worktrees** (extra working folders that share the same repository, each with its own checked-out branch). Nothing is cloned twice.

| Folder | Purpose | Opened in |
|---|---|---|
| `~/repos/harbour-legacy-modernisation-demo` | Main working copy. Present Demo 1 and 2 from the pre-run branches; run Demo 3, 4 and 5 live. | VS Code window **A** |
| `~/repos/harbour-live` | Worktree on branch `live/skills`, reset to `demo-start`. Live runs of the Demo 1 and 2 skills, so they never touch window A. | Terminal **L** (Copilot CLI) |
| `~/repos/harbour-solutions` | Worktree, detached at a `solution-N` tag. Fallbacks, so you never have to switch branches in window A mid-demo. | VS Code window **B** (only if needed) |

| Terminal | Folder | Used for |
|---|---|---|
| **A1** (VS Code window A, integrated terminal 1) | `~/repos/harbour-legacy-modernisation-demo` | `git`, `dotnet test`, `scripts/*.sh` |
| **A2** (VS Code window A, integrated terminal 2) | `~/repos/harbour-legacy-modernisation-demo` | `scripts/run.sh` (the app) |
| **L** (macOS Terminal or iTerm, separate window) | `~/repos/harbour-live` | `copilot` for live skill runs |

Every terminal needs `source scripts/dotnet-env.sh` once after it opens. VS Code window A must be started from a terminal that has run it (`code .`), so its terminals and extensions use the same `dotnet`.

---

## 2. Machine setup (once)

### 2.1 Tools

1. **.NET.** The baseline needs the .NET 8 runtime; the upgrade needs the .NET 10 SDK. In any terminal:
   ```bash
   cd ~/repos/harbour-legacy-modernisation-demo
   scripts/setup-mac.sh            # installs both into ~/.dotnet, no admin rights, Homebrew dotnet untouched
   ```
2. **VS Code** extensions: **GitHub Copilot**, **C# Dev Kit**, **GitHub Copilot upgrade**, **Markdown Preview Mermaid Support** (`bierner.markdown-mermaid`).
3. **GitHub Copilot CLI**, signed in (`copilot`, then `/login` if prompted). Install the upgrade agent plugin from inside `copilot`:
   ```console
   /plugin marketplace add microsoft/upgrade-agent-plugins
   /plugin install upgrade-agent@upgrade-agent-plugins
   ```
4. **Node.js 18 or later** (for the Mermaid validator) and `sqlite3` (preinstalled on macOS).
5. A Copilot licence with the models you plan to use. Use one model for the whole session.

### 2.2 Get the repository

On this Mac the repository already exists at `~/repos/harbour-legacy-modernisation-demo` with every branch and tag. Check:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git branch --list                  # main, prerun/demo1, prerun/demo2, solutions
git tag --list                     # demo-start, demo3-start, demo4-start, demo5-start, solution-1 ... solution-5
```

On another machine, after the repository has been pushed to Azure DevOps (see section 7):

```bash
git clone <azure-devops-repo-url> ~/repos/harbour-legacy-modernisation-demo
cd ~/repos/harbour-legacy-modernisation-demo
git fetch origin --tags --force
git branch --track prerun/demo1 origin/prerun/demo1
git branch --track prerun/demo2 origin/prerun/demo2
git branch --track solutions origin/solutions
```

### 2.3 Create the worktrees

Run in any terminal. Safe to re-run: the first two lines remove old worktrees if they exist.

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git worktree remove --force ~/repos/harbour-live 2>/dev/null; git worktree remove --force ~/repos/harbour-solutions 2>/dev/null; git worktree prune
git worktree add -B live/skills ~/repos/harbour-live demo-start
git worktree add --detach ~/repos/harbour-solutions solution-3
git worktree list
```

Expected `git worktree list`:

```
~/repos/harbour-legacy-modernisation-demo   <hash> [main]
~/repos/harbour-live                         <hash> [live/skills]
~/repos/harbour-solutions                    <hash> (detached HEAD)
```

A branch can be checked out in only one worktree at a time. `prerun/demo1`, `prerun/demo2` and the `demoN-live` branches are only ever checked out in the main folder; `live/skills` only in `harbour-live`; `harbour-solutions` uses tags, so it never conflicts.

### 2.4 Warm the Mermaid validator

The first run downloads the Mermaid CLI and a headless browser (about a minute).

```bash
cd ~/repos/harbour-solutions
.github/skills/mermaid-diagrams/scripts/validate.sh docs/flows/quote-flow.md docs/modernisation-seams.md
# OK ... All 2 diagram(s) valid.
```

---

## 3. Pre-flight (day before, and again 30 minutes before)

### 3.1 Main folder: baseline and app

Terminal (any), then open window A from it:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
source scripts/dotnet-env.sh       # prints 10.0.x
git status --short                 # must be empty
git switch main
dotnet test                        # Passed: 64 (warning NU1903 Newtonsoft.Json is expected)
code .                             # VS Code window A
```

Terminal **A2** (window A, new terminal):

```bash
source scripts/dotnet-env.sh
scripts/run.sh                     # app on http://localhost:5080
```

Terminal **A1** (window A):

```bash
source scripts/dotnet-env.sh
scripts/smoke.sh
# Indicative premium: 425.00 / Quote: {...} / Policy <n> starts <tomorrow's date> / Refund: £425.00
```

Stop the app in **A2** with Ctrl+C, then in **A1**:

```bash
rm -f src/Harbour.Web/harbour.db*
```

### 3.2 Fallback worktree: every solution state passes

Any terminal:

```bash
cd ~/repos/harbour-solutions
source ~/repos/harbour-legacy-modernisation-demo/scripts/dotnet-env.sh
for t in solution-3 solution-4 solution-5; do git switch -q --detach $t && echo "$t: $(dotnet test | tail -1)"; done
git switch -q --detach solution-3
```

Expected: 65, 145 and 163 passed.

### 3.3 Copilot tooling

- Window A, Copilot Chat (Copilot harness session): typing `/` lists `map-codebase`, `trace-flow`, `extract-rules`, `find-seams`. **Chat: Open Customizations → Skills** lists them under Workspace, plus `mermaid-diagrams`.
- Window A, Copilot Chat: `@upgrade` responds, or the Agent picker lists **Upgrade**.
- Terminal **L** (section 3.4): `/skills` lists the same skills; `/agent` lists `upgrade-agent`.

### 3.4 Live worktree: terminal L

Open a separate macOS Terminal window. This is terminal **L**:

```bash
cd ~/repos/harbour-live
git reset --hard demo-start && git clean -fd
source scripts/dotnet-env.sh
copilot --allow-all-tools          # no tool-approval prompts on stage
```

Leave `copilot` open at its prompt. Run one short request once (for example `What projects are in this solution? One line.`) so sign-in and first-run prompts are done, then `/clear`.

### 3.5 Before you go on stage

- Record Demo 3 once as a fallback video. Upgrade runs are slow and vary.
- Window A on `prerun/demo1`:
  ```bash
  # terminal A1
  cd ~/repos/harbour-legacy-modernisation-demo
  git switch prerun/demo1
  ```
- In window A open `docs/codebase-map.md`, `docs/flows/quote-flow.md` and `docs/business-rules.md` in Markdown preview tabs (Cmd+Shift+V).
- Close everything else. Turn off notifications.

---

## 4. Pre-run branches

The Demo 1 and Demo 2 skills take 1 to 3 minutes each. You present from branches where they have already been run and start the same skill live in terminal **L**, so the audience sees it working.

| Branch | Contents |
|---|---|
| `prerun/demo1` | `demo-start` + `/map-codebase`, `/trace-flow a customer submits the quote form and a quote is stored`, `/extract-rules` (one commit per skill), + one hand edit removing a stale line from `.github/copilot-instructions.md` |
| `prerun/demo2` | `prerun/demo1` + `/find-seams` |

Show what each skill produced:

```bash
# terminal A1
git log --oneline main..prerun/demo2
git show --stat <commit>
```

Measured run times with Copilot CLI: `/map-codebase` 1.5 to 2.5 min, `/trace-flow` about 1 min, `/extract-rules` about 2.5 min, `/find-seams` about 1.5 min.

### Regenerate the pre-runs (only after changing a skill)

Terminal **A1**. Window A must not have uncommitted changes. This rewrites the pre-run branches; the later tags (`demo3-start` onwards) then need rebuilding, so do it only before you freeze the demo.

```bash
cd ~/repos/harbour-legacy-modernisation-demo
source scripts/dotnet-env.sh
git switch -C prerun/demo1 main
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
git switch prerun/demo1
```

---

## 5. Conventions

- Skills in `.github/skills/`: `/map-codebase`, `/trace-flow`, `/extract-rules`, `/find-seams` write Markdown under `docs/` and reply in chat with at most five lines. `mermaid-diagrams` loads automatically whenever a diagram is written; its `scripts/validate.sh` renders each Mermaid block and fails on a parse error.
- Skills work the same in VS Code Copilot Chat and Copilot CLI. Type the value after the command; there is no input pop-up. The four command skills have `disable-model-invocation: true`, so they run only when typed.
- VS Code: use a **Copilot** harness session. The Local harness, which ran the old `.prompt.md` files, is deprecated and removed by February 2027.
- `git switch -C <branch> <tag>` creates the branch, or resets it if it exists from a rehearsal. It discards commits on that branch, not uncommitted changes; run `git status` first.

---

## Demo 1: Map an unfamiliar codebase (6 min)

**Message:** Copilot can orient in an unfamiliar solution in minutes. Every claim carries a file and line, and every claim is a hypothesis until confirmed.

**Set up (before the session starts).** These repeat sections 3.4 and 3.5 so this demo can be prepared on its own. The worktrees must exist (section 2.3).

Terminal **A1** (VS Code window A, `~/repos/harbour-legacy-modernisation-demo`), present from the pre-run branch:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
source scripts/dotnet-env.sh
git status --short                  # must be empty; otherwise git stash -u
git switch prerun/demo1
git log --oneline main..HEAD        # 3 "Pre-run:" commits + 1 hand edit
ls docs docs/flows                  # business-rules.md, codebase-map.md, flows/quote-flow.md
```

In window A open these as Markdown preview tabs (open the file, then Cmd+Shift+V): `docs/codebase-map.md`, `docs/flows/quote-flow.md`, `docs/business-rules.md`. Also open `.github/skills/map-codebase/SKILL.md` as a normal editor tab.

Terminal **L** (separate macOS Terminal window, `~/repos/harbour-live`), live run from the untouched baseline:

```bash
cd ~/repos/harbour-live
git branch --show-current           # live/skills
git reset --hard demo-start && git clean -fd
ls docs 2>/dev/null                 # nothing: no docs folder on demo-start
source scripts/dotnet-env.sh
copilot --allow-all-tools
```

Leave `copilot` at its prompt. Do not run anything in **L** until step 1.

**Starting state:** window A on `prerun/demo1` with the preview tabs open; terminal **L** at the `copilot` prompt in `~/repos/harbour-live` on `live/skills` (= `demo-start`, no `docs/`).

1. **Start the skill live (30 s).** Terminal **L**, type:
   ```
   /map-codebase
   ```
   While it starts, show `.github/skills/map-codebase/SKILL.md` in window A: the instructions, the output files, the five-line reply rule. Leave **L** running.

2. **Codebase map (1.5 min).** Window A, preview of `docs/codebase-map.md`. Point out:
   - the projects table and the project reference diagram,
   - static state: `RequestContext.CurrentUser` is a static field shared by all requests,
   - duplicated pricing in `QuoteApiController`,
   - `.github/copilot-instructions.md`, which the skill also wrote. Every later session starts with it.

3. **Trace a flow (1.5 min).** Say the command that produced it: `/trace-flow a customer submits the quote form and a quote is stored`. Window A, preview of `docs/flows/quote-flow.md`: the sequence diagram, the numbered steps with citations, the static-state table. The diagram passed the `mermaid-diagrams` validator before the skill finished.

4. **Business rules (1.5 min).** Say the command: `/extract-rules`. Window A, `docs/business-rules.md`. Scroll to:
   - BT postcodes discounted × 0.92. Why?
   - No-claims discount applies even with claims.
   - Banker's rounding: 436.725 becomes 436.72.
   - Indicative (API) pricing differs from the main calculator: brokers and comparison sites see different prices from the website.
   - The monthly estimate adds the 12.5% loading again on a premium that already includes it. Nobody planted that; it is a real defect in the sample.

5. **Verify one claim (30 s).** Window A: Cmd+P, `PremiumCalculator.cs:23`. It lands on the BT line.

6. **Back to the live run (30 s).** Terminal **L**: `/map-codebase` has finished or is close. Compare its five-line reply with the pre-run. Wording differs between runs; the findings should not. Optional, in a new tab of terminal **L** (Cmd+T), leaving `copilot` running for Demo 2:
   ```bash
   cd ~/repos/harbour-live && git status --short    # docs/codebase-map.md, .github/copilot-instructions.md
   ```

**If it goes wrong:** the pre-run branch is the demo. The live run is optional.

---

## Demo 2: Rank seams with a skill (4 min)

**Message:** choose where to cut with evidence from git history, coupling and tests.

**Starting state:** continues from Demo 1. Window A on `prerun/demo1`; terminal **L** at the `copilot` prompt in `~/repos/harbour-live`, with Demo 1's `/map-codebase` finished. Running `/find-seams` in the same `harbour-live` folder is fine: it writes a different file. If you prepare Demo 2 on its own, run the terminal **L** block from Demo 1's set-up first.

1. **Start the skill live (15 s).** Terminal **L**, at the `copilot` prompt:
   ```
   /find-seams
   ```

2. **Switch window A (15 s).** Terminal **A1**:
   ```bash
   git switch prerun/demo2
   ```
   Expect `Switched to branch 'prerun/demo2'`. The Demo 1 preview tabs stay open (their files are unchanged on this branch). Open `docs/modernisation-seams.md` and press Cmd+Shift+V for the preview.

3. **Raw data (30 s).** Terminal **A1**:
   ```bash
   scripts/churn.sh | head -5
   ```
   Top rows: `PremiumCalculator.cs` 8, `QuoteService.cs` 4, `UnderwritingRules.cs` 3, `RefundCalculator.cs` 3.

4. **The ranking (1.5 min).** Preview of `docs/modernisation-seams.md`: candidate table, quadrant chart, first slice `IPremiumCalculator`, the "must be true before" list. Check the change counts against the `churn.sh` output.

5. **Challenge it (1 min).** Window A, Copilot Chat (answers in about 20 seconds):
   > Why not start with QuoteService? It has the most problems. Answer in three lines.

   Expect: no tests and hidden dependencies (`AppConfig`, `RequestContext`, `Clock`, `new QuoteRepository()`), so it needs tests and seams before it can be changed safely.

6. **Back to the live run (30 s).** Terminal **L**: compare the `/find-seams` reply with the pre-run.

---

## Demo 3: Upgrade .NET 8 to .NET 10 (8 min)

**Message:** the upgrade agent works plan-first and writes its assessment, plan and task list into the repository for review. Tests catch what a plain retarget would break.

**Set up (before the demo starts, or while introducing section 03).** Terminal **A1**:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git status --short                  # must be empty
git switch -C demo3-live demo3-start
dotnet test | tail -1               # Passed: 64 (on .NET 8)
```

1. **Start the agent (1 min).** Window A, Copilot Chat: `@upgrade` (or **Upgrade** in the Agent picker). Paste:
   > Upgrade the HarbourMotor solution from .NET 8 to .NET 10. Keep the Program and Startup hosting model and do not modernise anything that is not required for the upgrade. Do not change behaviour. All characterisation tests must pass on .NET 10.

   Pre-initialisation choices:
   - Target: **.NET 10 (LTS)**. (.NET 11 exists but is a short-term release.)
   - Git: **work on the current branch** (`demo3-live`) if offered, with a **commit per task**. If it insists on a new branch, accept and note its name for the reset.
   - Mode: **guided**.

2. **Assessment (1.5 min).** Window A, open `.github/upgrades/<scenarioId>/assessment.md`. Point out:
   - `BinaryFormatter` in `Harbour.Data/SnapshotSerializer.cs`: removed in .NET 9. This is the judgement call.
   - `Newtonsoft.Json 12.0.1`: known vulnerability.
   - EF Core and `Microsoft.Extensions.*` package updates: mechanical.
   - `EnableUnsafeBinaryFormatterSerialization` in two project files.

   Add one line to the assessment: `Existing archived quotes hold BinaryFormatter payloads; do not read them on .NET 10 silently.` Tell the agent to proceed.

   Options (`upgrade-options.md`): strategy **bottom-up**, approach **in-place**, keep `Startup`, no Central Package Management.

3. **Plan (1.5 min).** Tell the agent to proceed to planning. Open `plan.md`: order Common → Data → Domain → Reports → Web → tests; the `BinaryFormatter` replacement; package versions. Do not remove a project from the plan.

4. **Execution (3 min).** Tell the agent to proceed to execution. Keep `tasks.md` visible. Watch for:
   - `net8.0` → `net10.0` in each project, package bumps,
   - `SnapshotSerializer` rewritten with `System.Text.Json`,
   - the snapshot characterisation test. If the agent retargets before replacing `BinaryFormatter`, the test fails with `BinaryFormatter serialization and deserialization have been removed`. Point at it: the test caught the break, not a code review.

   At the 7-minute mark, if it is still running, go to the fallback below.

5. **Verify (1 min).** Terminal **A1**:
   ```bash
   dotnet test | tail -1                              # 64 or more passed on net10.0
   git log --oneline demo3-start..HEAD                # a commit per task
   ```
   Terminal **A2**:
   ```bash
   scripts/run.sh
   ```
   Terminal **A1**:
   ```bash
   scripts/smoke.sh
   sqlite3 src/Harbour.Web/harbour.db "select cast(Payload as text) from ArchivedQuotes;"   # JSON, not binary
   ```
   Stop the app in **A2** with Ctrl+C.

**Talking points**
- Mechanical: target framework, package versions. Judgement: the serializer replacement and what happens to rows already archived with `BinaryFormatter` (they must be converted on .NET 8 before cut-over; `solution-3` rejects them with a clear error instead of failing silently).
- The `.github/upgrades/` files are reviewed like code and committed with the work.
- Never edit an expected value to make a test pass.

**Fallback.** Leave window A as it is. Open window B on the finished state. Any terminal:

```bash
git -C ~/repos/harbour-solutions switch --detach solution-3
code ~/repos/harbour-solutions                      # VS Code window B
```

Show the changes:

```bash
cd ~/repos/harbour-solutions
git diff --stat demo3-start solution-3
git diff demo3-start solution-3 -- src/Harbour.Data/SnapshotSerializer.cs
```

Or play the recording.

**Reset after a rehearsal.** Terminal **A1** (stop the app in **A2** first):

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git reset --hard && git clean -fd
git switch -C demo3-live demo3-start
for b in $(git branch --format='%(refname:short)' --list 'upgrade*'); do git branch -D "$b"; done
rm -f src/Harbour.Web/harbour.db*
```

---

## Demo 4: Replace a capability behind a seam (5 min)

**Message:** put a seam in, build the new implementation behind it, and let the existing tests be the oracle. Cut over with a setting and a parallel run.

**Set up.** Terminal **A1**:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git status --short                  # must be empty; if Demo 3 left changes: git stash -u
git switch -C demo4-live demo4-start
dotnet test | tail -1               # Passed: 65 (on .NET 10)
```

Start a new Copilot Chat session in window A so Demo 3's context does not carry over.

1. **Plan first (1 min).** Window A, Copilot Chat in **Plan** mode. Paste:
   > Put PremiumCalculator behind an IPremiumCalculator interface in Harbour.Domain/Pricing, renaming the existing class to LegacyPremiumCalculator without changing its code. Add a table-driven RatingTablePremiumCalculator with identical behaviour, using docs/business-rules.md as the specification. Select the implementation with the setting Harbour:PremiumCalculator in appsettings.json: Legacy (default), Parallel, New. Add a ParallelRunPremiumCalculator that runs both, logs differences and returns the legacy result. Turn the pricing characterisation tests into an abstract contract class that runs against every implementation. Commit per step, each under about 200 changed lines.

   Read the plan aloud and approve it.

2. **Execute (2 min).** Switch to **Agent** mode and let it run. Expect, in order: interface, rename and factory; contract base class plus `LegacyPremiumCalculatorTests`; `RatingTablePremiumCalculator` and its tests; the parallel run and its tests.

3. **Let the tests decide (1 min).** Terminal **A1**:
   ```bash
   dotnet test | tail -1
   git log --oneline demo4-start..HEAD
   ```
   If a case fails, that is the demo. The usual one is `Rounding midpoint goes to even` (436.72, BR-PR-11) when the new code rounds away from zero. Ask in Copilot Chat:
   > A characterisation test fails for the new implementation. Check docs/business-rules.md and the legacy code. Fix the new implementation, not the test.

4. **Flip the setting (30 s).** In `src/Harbour.Web/appsettings.json` set `"PremiumCalculator": "Parallel"`. Terminal **A2**: `scripts/run.sh`. Terminal **A1**: `scripts/smoke.sh`. No `Premium mismatch` lines in **A2**. Stop the app with Ctrl+C. Explain: production runs `Parallel`, the team watches for mismatches, then switches to `New`.

**Checks:** 145 passed when finished, several small commits, legacy tests not edited.

**Fallback.** Any terminal:

```bash
git -C ~/repos/harbour-solutions switch --detach solution-4
code ~/repos/harbour-solutions
cd ~/repos/harbour-solutions && git diff --stat demo4-start solution-4
```

**Reset after a rehearsal.** Terminal **A1**:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git reset --hard && git clean -fd
git switch -C demo4-live demo4-start
rm -f src/Harbour.Web/harbour.db*
```

---

## Demo 5: Turn the pattern into a skill (4 min, optional)

**Message:** the reviewed change from Demo 4 becomes a repeatable instruction that works on the next capability.

**Set up.** Terminal **A1**:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git status --short                  # must be empty; otherwise git stash -u
git switch -C demo5-live demo5-start
dotnet test | tail -1               # Passed: 145
```

`RefundCalculator` is still a single class created with `new` in `PolicyService`. Start a new Copilot Chat session.

1. **Find the source commit (30 s).** Terminal **A1**:
   ```bash
   git log --oneline demo4-start..demo5-start
   ```

2. **Create the skill (1.5 min).** Window A, Copilot Chat, Agent mode:
   > Look at the commit that put PremiumCalculator behind IPremiumCalculator (git log demo4-start..demo5-start). Write a skill at .github/skills/introduce-seam-with-parallel-run/SKILL.md that captures the steps, conventions and checks so another Domain calculation can be changed the same way: preconditions, interface and Legacy rename, callers, contract tests, new implementation from the rule IDs, parallel run and setting, verification and commits. Give it a clear name and description in the frontmatter.

   Point out the `description`: it decides when the skill is used.

3. **Apply it (1.5 min).** New Copilot Chat session:
   > Create a seam for RefundCalculator.

   Expect the agent to load the skill and produce `IRefundCalculator`, `LegacyRefundCalculator`, a new implementation from BR-RF-01 to BR-RF-04, a parallel run, `Harbour:RefundCalculator`, and contract tests.

4. **Verify (30 s).** Terminal **A1**:
   ```bash
   dotnet test | tail -1             # about 163 passed (varies with the tests the agent adds)
   ```

**If it goes wrong:** if the skill is not picked up, check the path is `.github/skills/<name>/SKILL.md`, the `name` matches the folder, and the session uses the Copilot harness. Otherwise invoke it directly: `/introduce-seam-with-parallel-run RefundCalculator`.

**Fallback.** Any terminal:

```bash
git -C ~/repos/harbour-solutions switch --detach solution-5
code ~/repos/harbour-solutions
```

**Reset after a rehearsal.** Terminal **A1**:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git reset --hard && git clean -fd
git switch -C demo5-live demo5-start
```

---

## 6. After a rehearsal: put everything back

Stop the app in **A2** (Ctrl+C) and `copilot` in **L** (`/exit`). Then in any terminal:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git reset --hard && git clean -fd
git switch prerun/demo1
git branch -D demo3-live demo4-live demo5-live 2>/dev/null
for b in $(git branch --format='%(refname:short)' --list 'upgrade*'); do git branch -D "$b"; done
rm -f src/Harbour.Web/harbour.db*

git -C ~/repos/harbour-live reset --hard demo-start
git -C ~/repos/harbour-live clean -fd
git -C ~/repos/harbour-solutions switch --detach solution-3

git worktree list
git status --short                  # empty
```

`git reset --hard` and `git clean -fd` delete uncommitted work in that folder. The pre-run branches, `solutions` and the tags are never modified by the demos.

To remove the worktrees completely:

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git worktree remove --force ~/repos/harbour-live
git worktree remove --force ~/repos/harbour-solutions
git branch -D live/skills
git worktree prune
```

---

## 7. Push to Azure DevOps (optional)

From the main folder, with the remote added once (`git remote add origin <azure-devops-repo-url>`):

```bash
cd ~/repos/harbour-legacy-modernisation-demo
git push origin main prerun/demo1 prerun/demo2 solutions
git push origin --tags --force      # tags were moved during preparation
```

Do not push `live/skills` or the `demoN-live` branches.

---

## 8. Known quirks in the sample (do not fix; they are the content)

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

## 9. Troubleshooting

| Symptom | Fix |
|---|---|
| `You must install or update .NET to run this application` (Microsoft.NETCore.App 8.0) | Run `scripts/setup-mac.sh`, then `source scripts/dotnet-env.sh` in that terminal. |
| `dotnet --version` shows the Homebrew SDK | `source scripts/dotnet-env.sh` was not run in this terminal, or VS Code was not started from it. |
| `NU1903 Newtonsoft.Json` warning | Expected on .NET 8. Removed by the upgrade. |
| Port 5080 in use | `lsof -ti tcp:5080` then `kill <pid>`. |
| Diagram does not render in Markdown preview | Install `bierner.markdown-mermaid`. Run `.github/skills/mermaid-diagrams/scripts/validate.sh <file>`; it prints the failing line. |
| `/trace-flow` or another skill missing from the `/` menu | Check `.github/skills/<name>/SKILL.md` exists, `name` matches the folder, and VS Code is in a Copilot harness session. Start a new session after adding skills. |
| `@upgrade` not recognised | Install the **GitHub Copilot upgrade** extension or the CLI plugin; restart the editor. |
| Old quotes after a demo | `rm -f src/Harbour.Web/harbour.db*` in the folder where the app ran. |
| `fatal: 'prerun/demo1' is already checked out at ...` | That branch is checked out in another worktree. `git worktree list` shows where. Only the main folder should use `prerun/*` and `demoN-live`. |
| `git worktree add` fails: `already exists` | Run the removal lines at the top of section 2.3, then add again. |
| `git switch` refuses: `Your local changes would be overwritten` | `git status --short` to see them. Keep: `git stash -u`. Discard: `git reset --hard && git clean -fd`. |
| Copilot CLI asks for tool approval on stage | Start it with `copilot --allow-all-tools` in `~/repos/harbour-live` only. |
