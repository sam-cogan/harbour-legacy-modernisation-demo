---
name: trace-flow
description: Trace a request end to end through the solution and write docs/flows/<name>.md with a Mermaid sequence diagram, a step list with file:line citations and the static state it touches. Use when asked how a request or feature flows through the code.
argument-hint: "[flow to trace, e.g. a customer submits the quote form and a quote is stored]"
disable-model-invocation: true
---
Trace the flow described after the command through the codebase. If no flow is given, ask which flow to trace, for example "a customer submits the quote form and a quote is stored".

Rules:
- Read the code before writing. Do not infer behaviour from names alone.
- Start at the entry point (controller action or API endpoint, including middleware that runs first) and follow every call until data is stored or returned.
- If a step cannot be confirmed from the code, mark it "unverified" rather than guessing.
- Do not change any source file.

Write `docs/flows/<name>.md`, where `<name>` is a short kebab-case name for the flow (for example `quote-flow`), with these sections:

1. **Summary**: two or three sentences describing the flow.
2. **Diagram**: one Mermaid `sequenceDiagram` showing the main path and the main branches. Follow the `mermaid-diagrams` skill: at most 8 participants and about 20 messages, helpers folded into their callers, citations kept out of the diagram. If more detail matters, add a second diagram for that part.
3. **Steps**: a numbered list, one line per step, each with `path/File.cs:line`.
4. **Static and hidden state**: a table of every static class, static field, clock or `new`-ed dependency the flow touches: what it is, where it is set, where it is read.
5. **Observations**: anything surprising, for example duplicated logic, magic numbers or error handling gaps.

Run `.github/skills/mermaid-diagrams/scripts/validate.sh docs/flows/<name>.md` and fix the diagram until it passes.

**Readable on a projector:** short sentences and tables. Put citations in a `Source` column or at the end of a line, at most two per row; do not write paragraphs of citations. Do not build, run or test the application unless the skill says so.
Keep the file to about 80 lines.

**Reply in chat with at most five lines**: the file written, whether the diagram validated, and the two most important observations. Do not repeat the file contents in chat.
