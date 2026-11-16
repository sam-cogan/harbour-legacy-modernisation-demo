---
description: Extract business rules from code into plain English with citations and a confirmation status
agent: agent
---
Extract the business rules implemented in ${input:target:src/Harbour.Domain}.

For every rule produce:
- A rule ID in the form `BR-<AREA>-<NN>` (for example `BR-PR-01` for pricing).
- The rule in plain English, including the exact thresholds and factors used.
- The source as `path/File.cs:line`.
- A status: `Unconfirmed` for every rule. Do not mark anything confirmed.
- A "Question for the domain owner" when the intent is not visible from the code (magic numbers, unexplained branches, boundary behaviour).

Also list code that is never called, and logic that appears in more than one place with any differences between the copies (search the whole `src/` folder, including controllers).

Write the result to `docs/business-rules.md`. Do not change any source file.
