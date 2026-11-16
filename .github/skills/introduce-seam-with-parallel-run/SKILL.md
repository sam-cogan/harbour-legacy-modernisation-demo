---
name: introduce-seam-with-parallel-run
description: Put an existing Harbour.Domain calculation behind an interface, add a second implementation with identical behaviour, select it with a setting (Legacy, Parallel, New) and run the characterisation tests against both. Use when asked to create a seam for, replace, rewrite or modernise a calculator or rules class.
---

# Introduce a seam with a parallel run

Derived from the `IPremiumCalculator` change (Demo 4 commit). Apply to one class per change.

## Before changing anything

1. `dotnet test` passes. Stop and report if it does not.
2. Find the rule IDs for the class in `docs/business-rules.md`. They are the specification for the new implementation.
3. Check that characterisation tests cover the class. If they do not, add them first: record the current output of the existing code, do not compute expected values by hand.

## Steps (commit after each)

1. **Seam.** Create `I<Name>` in `src/Harbour.Domain/<Area>/` with the existing public method signature. Move the existing class to the same folder as `Legacy<Name> : I<Name>`. Do not change its code.
2. **Callers.** Change callers to depend on the interface. Keep a parameterless constructor that uses the factory, and add a constructor that takes the interface.
3. **Contract tests.** Turn the existing characterisation test class into an abstract `<Name>Contract` with `protected abstract I<Name> Create<Name>()`. Add `Legacy<Name>Tests` deriving from it. The test count must not drop.
4. **New implementation.** Add the new implementation and `<New><Name>Tests` deriving from the contract. Implement from the rule IDs, not by copying the legacy code. Keep quirks the tests record (rounding, boundaries).
5. **Switch.** Add `ParallelRun<Name>` (runs both, logs differences, counts mismatches, returns the legacy result) and `<Name>Factory` reading `Harbour:<Name>` with values `Legacy` (default), `Parallel`, `New`. Add the setting to `src/Harbour.Web/appsettings.json` as `Legacy`. Test the parallel run on every contract case and with two fixed fakes that disagree.

## Rules

- Never edit an expected value to make a test pass. A failing contract test means the new implementation is wrong or a rule is unclear; report which.
- Do not change the legacy implementation.
- No new static state other than the factory.

## Finish

- `dotnet test` passes; report the before and after test counts.
- Update `docs/codebase-map.md` and the rules list in `.github/copilot-instructions.md`.
