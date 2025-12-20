# AgencyCardPro — LLM Context (Start Here)

This is the single “handoff” document to give an LLM global context + where to look next. It is intentionally short and does **not** duplicate the Swap.Htmx API/reference.

If you only read one file: read this, then go to **ROADMAP**.

## Product Snapshot

- **What:** B2B rate management + booking workflow for DMCs/ground handlers (replacing Excel rate cards) with professional PDF outputs.
- **Target user:** Small/medium DMCs (2–15 staff) selling offline to tour operators.
- **Stack:** ASP.NET Core 9 (MVC) + HTMX + Swap.Htmx + SQLite (EF Core) + QuestPDF.
- **Icons:** Emoji only (📊 📅 🏨 ⚡ ⚙️). No icon library.

## Mental Model (How UI Works)

```
User Action → Controller returns Swap response → (optional) Events run handlers → One HTTP response → HTMX swaps DOM
```

Controllers should not “know all UI targets”. Prefer event-driven, distributed updates.

## Non‑Negotiable Conventions

1. **Server-driven UI**: return HTML (views/partials). Avoid client-side state and DOM mutation.
2. **JavaScript is last resort**: only for things that can’t round-trip (focus/scroll, localStorage, 3rd-party widgets).
3. **No magic strings**: prefer generated constants for views/elements/events.
4. **Actions return Swap responses**: use `SwapView()` for views and `SwapResponse()` for multi-target updates.
5. **Keep modules self-contained**: changes should live inside the owning feature under `src/Modules/<Feature>/` when possible.

For the concrete Swap.Htmx patterns and APIs, use: **[swap.htmx.llms.txt](./swap.htmx.llms.txt)**.

## Where To Look Next (Pick The Right Doc)

- [PRODUCT.md](./PRODUCT.md) — what the app is and why it exists (value props, positioning).
- [ROADMAP.md](./ROADMAP.md) — what to build next / what’s in progress.
- [PROJECT_STRUCTURE.md](./PROJECT_STRUCTURE.md) — generic architecture overview of the `src/` app.
- [implementation/README.md](./implementation/README.md) — how the current codebase is actually built (patterns, conventions).
- [design/README.md](./design/README.md) — UI/UX patterns and user workflows supported today.
- [swap.htmx.llms.txt](./swap.htmx.llms.txt) — Swap.Htmx “golden path” (controllers, SwapResponse, handlers, SwapState).

Business/ops docs (deploy/runbooks) live under `docs/business/`.

## What To Do Next (So You Don’t Guess)

### If the user says “what should we build next?”

1. Open **[ROADMAP.md](./ROADMAP.md)** (it is an index).
2. Pick a **single** planned phase/subphase document in `docs/roadmap/`.
3. Read that doc end-to-end and propose the smallest, testable increment (one controller/service/UI slice) that satisfies the acceptance criteria.

If multiple phases are possible and the user didn’t choose, ask one clarifying question: “Which phase should I implement next (e.g., Clients B2B, Payments, Invoicing)?”

### If the user says “implement Phase X”

Follow this sequence:

1. Read the phase doc under `docs/roadmap/` for scope + acceptance criteria.
2. Read the relevant “how it’s built” doc(s): **[implementation/README.md](./implementation/README.md)**.
3. Verify “codebase reality” claims by searching the repo (don’t trust docs blindly).
4. Implement in the owning module under `src/Modules/<Feature>/`.
5. Add/extend tests under `tests/` following the existing style.
6. Update the phase doc + flip status to ✅ when complete.

### If the user says “planning only / no coding”

Do not change code.

- Refine the phase doc(s) in `docs/roadmap/`.
- Keep **[ROADMAP.md](./ROADMAP.md)** short (index/status only).

## Working Style (When You Modify The App)

1. Start at [ROADMAP.md](./ROADMAP.md) and confirm scope.
2. Find the owning module under `src/Modules/<Feature>/` (or shared areas in `src/` if truly cross-cutting).
3. Prefer server-driven HTMX + Swap.Htmx patterns (see [swap.htmx.llms.txt](./swap.htmx.llms.txt)).
4. Keep changes small and consistent with existing patterns.
5. If you change behavior/user-facing flows, update [ROADMAP.md](./ROADMAP.md) (and any relevant business doc).

## Reality Check Entry Points (When Orienting in Code)

When you need to confirm “how it’s wired,” start here:

- App bootstrap + module wiring: `src/Program.cs`
- MVC + Swap event config registration patterns: `src/Infrastructure/MvcExtensions.cs`
- Module view discovery conventions: `src/Infrastructure/ModuleViewLocationExpander.cs`
- Middleware/pipeline + migrations: `src/Infrastructure/ApplicationBuilderExtensions.cs`
- Security headers/cookie recovery: `src/Infrastructure/SecurityMiddleware.cs`

(The implementation docs link to these with more detail.)
