# AgencyCardPro — LLM Context (Start Here)

This is the single “handoff” document to give an LLM global context + where to look next. It is intentionally short and does **not** duplicate the Swap.Htmx API/reference.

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

## Working Style (When You Modify The App)

1. Start at [ROADMAP.md](./ROADMAP.md) and confirm scope.
2. Find the owning module under `src/Modules/<Feature>/` (or shared areas in `src/` if truly cross-cutting).
3. Prefer server-driven HTMX + Swap.Htmx patterns (see [swap.htmx.llms.txt](./swap.htmx.llms.txt)).
4. Keep changes small and consistent with existing patterns.
5. If you change behavior/user-facing flows, update [ROADMAP.md](./ROADMAP.md) (and any relevant business doc).
