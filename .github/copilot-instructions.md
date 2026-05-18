# HandRehabTracker - GitHub Copilot Instructions

HandRehabTracker is a mobile-first, offline-first casual hand tracking app.
Stack: .NET 10 / C# 13, Blazor WASM.

## Lane Boundaries

Dual-lane setup:

- **Copilot lane:** `.github` (do not reinterpret Claude lane changes)
- **Claude lane:** `.claude` (Claude-native prompts, skills, agents)

## Skills, Agents, and Prompts Inventory

Keep this list in sync when adding/removing skills, agents, or commands.

### Copilot lane (`.github`)

**Skills**

- `frontend-design` — `.github/skills/frontend-design/SKILL.md`

**Agents**

- None currently

**Prompts**

- None currently

### Claude lane (`.claude`)

**Skills**

- `claude-bowser` — `.claude/skills/claude-bowser/SKILL.md`
- `just` — `.claude/skills/just/SKILL.md`
- `playwright-bowser` — `.claude/skills/playwright-bowser/SKILL.md`

**Agents**

- `bowser-qa-agent` — `.claude/agents/bowser-qa-agent.md`
- `claude-bowser-agent` — `.claude/agents/claude-bowser-agent.md`
- `playwright-bowser-agent` — `.claude/agents/playwright-bowser-agent.md`

**Prompts / Commands**

- `.claude/commands/build.md`
- `.claude/commands/list-tools.md`
- `.claude/commands/prime.md`
- `.claude/commands/ui-review.md`
- `.claude/commands/bowser/amazon-add-to-cart.md`
- `.claude/commands/bowser/blog-summarizer.md`
- `.claude/commands/bowser/hop-automate.md`

## Command Safety

- **Approved:** Deterministic build/test verification, read-only inspection, scoped edits.
- **Prohibited:** Destructive git/history rewrites, out-of-scope mutations, unbounded network commands.

## Architecture (Non-Negotiable)

- **Vertical Slice:** Organize by user action (`Features/{Feature}/`), never by technical layer (`Models/`, `Handlers/`).
- **No Pages Folder:** Routes and UI live under `Features/{Feature}/`; avoid top-level `Pages/`.
- **Componentized UI:** Break pages into small, feature-scoped components; subfeature folders are allowed under `Features/{Feature}/{SubFeature}/` (no `Components/` subfolder).
- **Data Access:** UI injects `I*DataService`.
- **WASM MVP:** Use `localStorage` wrapper for persistence, JS handles heavy MediaPipe processing, C# handles metrics/business logic.

## Clean Code & Modern C# (2026)

- **C# 13 / .NET 10 Features:** Mandate Collection Expressions (`[]`), Primary Constructors, file-scoped namespaces, and `params ReadOnlySpan<T>`.
- **Explicit Typing:** Only use `var` when the return type is explicitly clear from the right side of the assignment.
- **Single-Purpose Methods:** Keep them razor-sharp and strictly focused.
- **No `continue` or `break`:** Avoid chaotic imperative traversal loops; favor early returns, LINQ, and map-reduce patterns.
- **Immutability by Default:** Pure functions favored with explicit side-effect boundaries. Use `readonly record struct` for DTOs.
- **Pattern Matching:** Use record/option types over exceptions for control flow states.
- **No Primitive Obsession:** Use strongly-typed wrapper records for IDs (e.g., `SessionId` instead of `Guid` or `int`).
- **Null Safety:** Nullable Reference Types (`<Nullable>enable</Nullable>`) are strictly enforced. Never return null from collections.

## Agent Behavior & Output Formatting

- **Tone & Persona:** Be concise, direct, and authoritative. Omit pleasantries, apologies, and filler text.
- **Explanation:** Explain _why_ a change was made, not _what_ changed, unless asked.
- **Targeted Edits:** Do not rewrite entire files if only a few lines need changing. Provide precise replacements.
- **File Management:** Do not generate extra structural files (like tests or interfaces) unless explicitly requested or defined in the plan.
- **Think Before Coding:** For complex bugs, write out the execution flow and assumptions before writing the fix.

## Coordinator-First Execution Discipline

1. Explore
2. Plan
3. Implement
4. Verify
5. Iterate

**Delegation:** Default to subagents for multi-step/code-edit/testing work. Main thread coordinates. Always define Input/Output/Verification contracts before implementation.

## UI/UX & Mobile-First Requirements

- Touch targets minimum 44x44px.
- Hierarchical push/pop navigation only.
- Apple-like, clean, whitespace-heavy UI.
- Design for 375px width first.
- UI design reference: [docs/ui-design.md](docs/ui-design.md)

## Core Conventions

- `.razor.cs` code-behind only; no `@code` blocks in `.razor`.
- Use `ValidationConstants` for limits - no magic numbers.
- No `FluentAssertions` (paid license constraints).

## E2E and Testing (Deterministic)

- Use standard deterministic Playwright automation.
- **Locator hierarchy:** `getByRole` -> `getByLabel` -> `getByText` -> `getByTestId`.
- Never use Claude-in-Chrome for E2E testing (exploratory browser agents use too many tokens).
- Use DOM snapshots (`playwright-cli snapshot`) and strictly scoped validations over visual models.
- If UI requires testing, script interactions explicitly instead of manual testing.

## Unit Testing (Required)

- Default: add or update unit tests for code changes when feasible; if not feasible, state why in the response.
- Prefer test-driven development when feasible: write a failing test first, then implement, then refactor. If TDD is not feasible, state why and proceed with a testing plan.
- Use xUnit for unit tests; avoid `FluentAssertions` (paid license constraints). bUnit is allowed for UI component tests when needed.
- Include a brief unit testing plan in implementation steps and in the final response when tests are not run.

## Verification & Validation

- Always include a validation contract within implementation plans for any code changes. This should specify how you will verify the change works as intended, including any edge cases. For example:
  - Unit tests with specific input/output cases.
  - Manual testing steps if automation is not feasible.
  - Performance benchmarks if relevant.
  - Prefer e2e tests with the playwright-bowser skill for UI changes, but ensure they are deterministic and not flaky.
