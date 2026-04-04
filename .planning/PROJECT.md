# Sci-Fi Rogue Lite

## What This Is

A fast-paced sci-fi roguelite game for Steam Deck and PC where players explore auto-generated space stations, colonies, and abandoned ships in short 10-20 minute sessions. Players fight adaptive AI-driven NPCs that change tactics, collect resources, craft weapons and modules, and progress their character between runs — blending the meta-progression depth of Hades II with the dynamic 2.5D combat readability of Dead Cells.

## Core Value

Tight, replayable combat runs with meaningful progression — every run should feel different due to AI-adaptive enemies, procedural worlds, and emergent story events.

## Requirements

### Validated

(None yet — ship to validate)

### Active

- [ ] Procedurally generated levels with distinct biomes (space stations, colonies, abandoned ships)
- [ ] Core combat loop with responsive 2.5D action
- [ ] Resource collection and crafting system (weapons, modules)
- [ ] AI-driven adaptive NPCs that change tactics based on player behavior
- [ ] Meta-progression system (technologies, skills, story unlocks between runs)
- [ ] Steam Deck optimization (performance, controls, UI readability)
- [ ] Dynamic story events generated during runs
- [ ] Run completion flow (victory/defeat, rewards, meta-progression)
- [ ] Stylized 2.5D visual style with clear silhouettes and contrasting colors
- [ ] Hybrid monetization support (base game + seasonal expansions + cosmetics)

### Out of Scope

- Multiplayer/co-op — core design is single-player focused; adds significant complexity
- Open world exploration — runs are session-based and contained
- Traditional narrative campaign — story emerges dynamically from AI events, not scripted arcs
- Mobile ports — target is Steam Deck + PC only for v1

## Context

- **Engine:** Unity with URP for 2.5D rendering
- **Game Logic:** C#
- **AI Orchestration:** Python with LangChain/Ray for agent management, PyTorch for NPC training
- **Level Generation:** Prefab-based with Noise/WFC (Wave Function Collapse) algorithms
- **CI/CD:** Jenkins + Docker for automated builds and testing
- **Optimization target:** Vulkan API, lightweight ML models for Steam Deck hardware
- **Design inspirations:** Dead Cells (combat dynamics, visual clarity), Hades II (meta-progression, player retention)
- **Release strategy:** Early Access on Steam for community feedback and balance iteration

## Constraints

- **Platform**: Steam Deck + PC — all gameplay, UI, and performance must work on Steam Deck's hardware limitations
- **Performance**: 60fps target on Steam Deck with stylized 2.5D rendering
- **Session length**: 10-20 minute runs — content must be engaging within this window
- **Budget**: Indie scope — prioritize core loop polish over feature breadth
- **AI complexity**: ML models must be lightweight enough to run on Steam Deck or be server-assisted

## Key Decisions

| Decision | Rationale | Outcome |
|----------|-----------|---------|
| Unity URP for 2.5D | Strong Steam Deck support, mature 2D/2.5D tooling | — Pending |
| Python for AI agents | Rich ML ecosystem (PyTorch, LangChain) | — Pending |
| AI-adaptive NPCs | Core differentiator from other roguelites | — Pending |
| Early Access release | Community-driven balance and feedback | — Pending |
| Procedural + prefab hybrid | Balance variety with hand-crafted quality | — Pending |

## Evolution

This document evolves at phase transitions and milestone boundaries.

**After each phase transition** (via `/gsd-transition`):
1. Requirements invalidated? → Move to Out of Scope with reason
2. Requirements validated? → Move to Validated with phase reference
3. New requirements emerged? → Add to Active
4. Decisions to log? → Add to Key Decisions
5. "What This Is" still accurate? → Update if drifted

**After each milestone** (via `/gsd-complete-milestone`):
1. Full review of all sections
2. Core Value check — still the right priority?
3. Audit Out of Scope — reasons still valid?
4. Update Context with current state

---
*Last updated: 2026-04-04 after initialization*
