# Roadmap Plans (Per-Phase)

This folder contains **planning documents only**. No implementation details should live in `docs/ROADMAP.md` beyond a short status/index.

## Status Legend

- ✅ Done — implemented and validated in the codebase
- 🟡 Partial — partially implemented; doc includes gaps
- ⬜ Planned — not implemented yet; doc describes a testable plan
- 🚫 Not planned — intentionally out of scope

## How To Use

1. Start at `docs/ROADMAP.md` for “what’s next”.
2. Open the linked phase doc(s) in this folder.
3. For real codebase patterns, consult `docs/implementation/` and `docs/design/`.
4. Review scope + acceptance criteria before any coding.
5. If scope changes, update the relevant phase doc **first**, then adjust `docs/ROADMAP.md` status.

## Required Planning Sections (Every Phase Doc)

- Goal / user value
- Current codebase reality (what exists today)
- Scope (in / out)
- Data model (entities, relationships)
- UI/UX (views/partials, key screens)
- Swap.Htmx orchestration (events, targets, handlers/config)
- Endpoints (controllers/actions)
- Services (interfaces + responsibilities)
- DB/migrations
- Tests (unit/integration targets)
- Acceptance criteria (clear, testable)
