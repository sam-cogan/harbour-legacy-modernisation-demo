---
name: trace-flow
description: Trace a request end to end through the solution, cite each step as file:line and save a Mermaid sequence diagram under docs/diagrams. Use when asked how a request or feature flows through the code.
argument-hint: "[flow to trace, e.g. a customer submits the quote form and a quote is stored]"
disable-model-invocation: true
---
Trace the flow described after the command through the codebase. If no flow is given, ask which flow to trace; for example "a customer submits the quote form and a quote is stored".

Rules:
- Read the code before answering. Do not infer behaviour from names alone.
- Start at the entry point (controller action or API endpoint) and follow every call until data is stored or returned.
- List each step with the file and line number it comes from.
- Note anything that reads global or static state: static classes holding configuration or request data, static clocks, objects created with `new` instead of being passed in.
- Output a Mermaid `sequenceDiagram` and a numbered step list with citations in the form `path/File.cs:line`.
- Save the diagram to `docs/diagrams/<name>.mmd`, where `<name>` is a short kebab-case name for the flow (for example `quote-flow`).
- If a step cannot be confirmed from the code, mark it "unverified" rather than guessing.
