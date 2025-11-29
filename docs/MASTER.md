# AgencyCardPro — LLM Context

> **What:** Travel agency rate management system. Replaces Excel with structured rate cards and generates professional PDF quotes.

> **Stack:** ASP.NET Core 9.0 + HTMX + Swap.Htmx + SQLite + PuppeteerSharp (PDF)

> **Icons:** Emoji icons (📊, 📅, 🏨, ⚡, ⚙️) - no icon library

---

## Rules

1. **Check [ROADMAP.md](ROADMAP.md)** for current status and what to build next.

2. **Follow [PROJECT_STRUCTURE.md](PROJECT_STRUCTURE.md)** for where files go. No exceptions.

3. **Server-driven architecture.** All UI updates flow through the server returning HTML partials. JavaScript is sprinkled in ONLY where absolutely unavoidable (e.g., syncing checkbox state before HTMX request).

4. **Use Swap.Htmx patterns exclusively** for UI orchestration. See [swap.htmx.llms.txt](swap.htmx.llms.txt) for the full API. Key patterns:
   - `SwapController` base class for all controllers
   - `SwapView()` for full page/boosted navigation
   - `SwapResponse().WithView().WithTrigger().Build()` for partial updates with events
   - `AppEvents` for event triggers (source-generated constants)
   - `SwapState` for complex form state management

5. **HTMX drives all interactivity.** See [htmx.llms.txt](htmx.llms.txt) for attribute reference. Key principles:
   - `hx-get`/`hx-post` on elements, not JavaScript fetch calls
   - `hx-target` + `hx-swap` for partial updates
   - `hx-trigger` with events from server (`HX-Trigger` header)
   - `hx-include` for sending state with requests
   - No client-side state management libraries

---

## Development Process

1. **LLM implements** using these strict guidelines
2. **LLM reports** what changed and what to test, builds solution to confirm (does NOT run it)
3. **Dev tests** and confirms (back and forth as needed)
4. **Update ROADMAP.md** and done

---

## Quick Reference

```
Architecture  → Modular monolith (Modules/ folder)
Controllers   → Modules/[Feature]/Controllers/ (inherit SwapController)
Views         → Modules/[Feature]/Views/ (partials prefixed with _)
Entities      → Modules/[Feature]/Entities/
Services      → Modules/[Feature]/Services/
Events        → Modules/[Feature]/Events/ ([Feature]Events.cs + [Feature]EventConfig.cs)
Shared        → Views/Shared/, Services/, Infrastructure/
CSS           → wwwroot/css/ (base, layout, components, forms)
```

### Module Structure
Each module is self-contained:
```
Modules/[Feature]/
├── Entities/           # EF Core entities
├── Services/           # DTOs, services, SwapState
├── Events/             # [Feature]Events.cs, [Feature]EventConfig.cs
├── Controllers/        # Module controller(s)
├── Views/              # Views, ViewSources.cs, ElementSources.cs
├── [Feature]Module.cs  # DI registration
└── [Feature]ViewLocationExpander.cs
```
