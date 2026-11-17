---
name: extract-rules
description: Extract business rules from C# code into docs/business-rules.md with rule IDs, plain-English rules, file:line citations and questions for the domain owner. Use when asked to document, extract or list business rules.
argument-hint: "[folder to analyse, default src/Harbour.Domain]"
disable-model-invocation: true
---
Extract the business rules implemented in the folder given after the command. If no folder is given, use `src/Harbour.Domain`.

For every rule produce:
- A rule ID in the form `BR-<AREA>-<NN>` (for example `BR-PR-01` for pricing).
- The rule in plain English, including the exact thresholds and factors used.
- The source as `path/File.cs:line`.
- A status: `Unconfirmed` for every rule. Do not mark anything confirmed.
- A "Question for the domain owner" when the intent is not visible from the code (magic numbers, unexplained branches, boundary behaviour).

Also list code that is never called, and logic that appears in more than one place with any differences between the copies (search the whole `src/` folder, including controllers).

Write the result to `docs/business-rules.md`. Do not change any source file.

**Readable on a projector:** short sentences and tables. Put citations in a `Source` column or at the end of a line, at most two per row; do not write paragraphs of citations. Do not build, run or test the application unless the skill says so.

**Reply in chat with at most five lines**: the file written, the number of rules per area, and the three most important questions for the domain owner. Do not repeat the file contents in chat.
