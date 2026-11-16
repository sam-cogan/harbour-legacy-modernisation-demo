---
description: Trace a request end to end through the solution and draw it as a Mermaid sequence diagram
agent: agent
---
Trace this flow through the codebase: ${input:flow:for example "a customer submits the quote form and a quote is stored"}.

Rules:
- Read the code before answering. Do not infer behaviour from names alone.
- Start at the entry point (controller action or API endpoint) and follow every call until data is stored or returned.
- List each step with the file and line number it comes from.
- Note anything that reads global or static state: static classes holding configuration or request data, static clocks, objects created with `new` instead of being passed in.
- Output a Mermaid `sequenceDiagram` and a numbered step list with citations in the form `path/File.cs:line`.
- Save the diagram to `docs/diagrams/${input:diagramName:quote-flow}.mmd`.
- If a step cannot be confirmed from the code, mark it "unverified" rather than guessing.
