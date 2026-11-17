---
name: mermaid-diagrams
description: Rules for writing Mermaid diagrams (sequence, flowchart, class, state) that parse and render in VS Code, GitHub and Azure DevOps, and stay readable. Use whenever creating or editing a Mermaid diagram, a .mmd file or a ```mermaid block in Markdown.
---

# Mermaid diagrams that render

A diagram is only done when it passes `scripts/validate.sh`. Most failures come from a few characters in label text, and most unreadable diagrams come from putting every call on one picture.

## Where diagrams go

- Put diagrams inside Markdown as a fenced ```` ```mermaid ```` block, next to the text that explains them. Do not create standalone `.mmd` files unless asked.
- One diagram per fenced block. The first line inside the block is the diagram type (`sequenceDiagram`, `flowchart LR`, `classDiagram`, `stateDiagram-v2`). Nothing before it.

## Keep it readable

- Show the shape of the flow, not every call. Readers should take it in at a glance.
- Sequence diagrams: at most 8 participants and about 20 messages. Group helpers and static utilities into the participant that uses them, or into one participant such as `Static state`.
- Flowcharts: at most about 15 nodes.
- If the flow is bigger, draw an overview diagram plus one detail diagram per interesting part.
- Put file and line citations in the numbered list beside the diagram, not in the diagram.
- Labels: a few words each. Use `Note over A,B: ...` sparingly, for things the reader must notice (for example static state).
- At most one level of nested `alt` / `opt` / `loop` blocks.

## Syntax rules (these cause parse errors)

1. **No semicolons in any text.** `;` ends a statement in Mermaid. `Form HTML; no quote stored` breaks the parser. Use a comma or a full stop.
2. **No `#` in text.** It starts an entity code. Write `number`, or `#35;` if a literal hash is required.
3. **No `<` or `>` in text except `<br/>`.** Write `less than` or use `#lt;` and `#gt;`. Generic types: `List of Quote`, not `List<Quote>`.
4. **No arrow sequences in label text**: `->`, `-->`, `->>`, `--x`. (Arrows are fine where they are syntax, such as messages or quadrant axes.)
5. **Participant and node IDs:** letters and digits only, start with a letter, no spaces. Never use `end` (any case) as an ID or as a whole label. Put display names in an alias: `participant QS as QuoteService`.
6. **Flowchart labels with any of `( ) [ ] { } / \ : , . " '` must be in double quotes:** `A["QuoteService.CreateQuote()"]`. Inside a quoted label use `#quot;` for a double quote.
7. **Line breaks:** `<br/>` only. No literal newlines inside a label.
8. **Every `alt`, `opt`, `loop`, `par`, `critical`, `rect` and `subgraph` has a matching `end`.** `else` only inside `alt`, `and` only inside `par`.
9. **Notes** need a participant: `Note over QS: text` or `Note right of QS: text`.
10. **No Markdown inside labels** (backticks, `**bold**`, links). Use plain text.
11. **No `%%{init}%%` or theme directives** unless asked. Renderers differ.
12. **Quadrant charts:** axes are `x-axis Low label --> High label`, quadrants are `quadrant-1` (top right) to `quadrant-4` (bottom right, counter-clockwise), points are `Name: [x, y]` with both values between 0 and 1. Point names: letters, digits and spaces only, no dots. Keep point names unique.

## Validate

Run the validator on every file you created or changed. It renders each Mermaid block with the official Mermaid CLI and fails on any parse error.

```bash
.github/skills/mermaid-diagrams/scripts/validate.sh docs/flows/quote-flow.md
```

- If it fails, read the line number in the error, fix the label text using the rules above, and run it again. Repeat until it passes.
- The first run downloads the Mermaid CLI and a headless browser, which takes a minute.
- If the validator cannot run (no Node.js or no network), check each rule above line by line and say in your reply that the diagram was not machine-validated.

## Example

```mermaid
sequenceDiagram
    actor U as Customer
    participant C as QuoteController
    participant Q as QuoteService
    participant P as PremiumCalculator
    participant S as Static state
    participant D as Database
    U->>C: POST /Quote/Create
    C->>Q: CreateQuote(request)
    Q->>P: Calculate(request)
    P-->>Q: premium
    Q->>S: read MaxPremium, CurrentUser, Clock
    Note over Q,S: Hidden inputs, not passed as parameters
    Q->>D: Save quote
    Q-->>C: QuoteResult
    C-->>U: Result page
```
