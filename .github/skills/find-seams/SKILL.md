---
name: find-seams
description: Rank classes as modernisation candidates using git change frequency, coupling and existing tests, and write docs/modernisation-seams.md with a recommended first slice. Use when asked where to start modernising or which seams to create.
disable-model-invocation: true
---
Rank the classes in `src/` as candidates for a seam: a place where behaviour can be swapped without editing the code that uses it.

Gather the evidence yourself:
1. Change frequency: run `git log --since="12 months ago" --name-only --pretty=format: -- src` and count changes per file.
2. Coupling: read project references and `using` directives. Note static state (`AppConfig`, `RequestContext`, `Clock`), and classes that create their own dependencies with `new`.
3. Safety: what `tests/` already pins down.

Write `docs/modernisation-seams.md` containing:
- A table: candidate, changes in 12 months, coupling notes, existing tests, risk (Low/Medium/High).
- Quadrant placement: frequent and complex, frequent and simple, stable and complex, stable and simple. Draw it as a Mermaid `quadrantChart` (x-axis complexity and coupling, y-axis change frequency, one point per candidate, values between 0 and 1). Follow the `mermaid-diagrams` skill and run its validator on the file.
- A recommended first slice: the interface that would form the seam, and why it is the safest valuable step.
- What must be true before the slice is changed (tests that must pass).

Do not change source files. State any assumption you could not verify.

**Readable on a projector:** short sentences and tables. Put citations in a `Source` column or at the end of a line, at most two per row; do not write paragraphs of citations. Do not build, run or test the application unless the skill says so.
Keep the file to about 80 lines.

**Reply in chat with at most five lines**: the file written, the recommended first slice and why, in one sentence each. Do not repeat the file contents in chat.
