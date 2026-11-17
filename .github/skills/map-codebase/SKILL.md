---
name: map-codebase
description: Map an unfamiliar solution into docs/codebase-map.md (projects, references, entry points, data stores, static state, duplication, test coverage) and create .github/copilot-instructions.md. Use when asked to describe, map or orient in a codebase.
disable-model-invocation: true
---
Map this solution. Read the solution and project files, then the code. Do not infer behaviour from names alone. Do not change any source file.

Write `docs/codebase-map.md` with these sections, using tables where they help:

1. **Summary**: two or three sentences: what the system does, framework and runtime versions, hosting model, data store.
2. **Projects**: project, type and target framework, purpose, references to other projects, notable packages (flag any with known vulnerabilities from build warnings).
3. **Entry points**: controller actions and API endpoints, with `path/File.cs:line`.
4. **Data stores**: databases, files, serialised data, how they are created.
5. **Static and ambient state**: static classes or fields holding configuration, request data or time; objects created with `new` instead of being passed in. For each: where it is set, where it is read, why it matters.
6. **Duplication and unused code**: logic that appears in more than one place (say whether the copies differ), and code with no callers.
7. **Test coverage**: what `tests/` covers and what it does not.
8. **Diagram**: one Mermaid `flowchart LR` of projects and their references. Follow the `mermaid-diagrams` skill and run its validator on this file.

Then create `.github/copilot-instructions.md`, under 30 lines: project layout, build and test commands (`source scripts/dotnet-env.sh`, `dotnet test`, `scripts/run.sh`), and rules for changes: small changes, do not change behaviour while restructuring, never edit an expected test value to make a test pass, cite rule IDs from `docs/business-rules.md`, do not add new static state.

Cite `path/File.cs:line` for every claim about code. Mark anything you could not confirm as "unverified".

**Reply in chat with at most five lines**: the files written and the three most important findings. Do not repeat the file contents in chat.
