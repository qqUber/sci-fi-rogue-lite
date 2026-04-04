# Phase 1: Core Loop Foundation - Context

**Gathered:** 2026-04-04
**Status:** Ready for planning

<domain>
## Phase Boundary

Establish the foundational roguelite loop — procedural levels using WFC+Noise, real-time 2.5D combat with twin-stick controls, meta-progression via skill trees, and stylized pixel art visuals. This phase delivers 30 requirements covering: procedural generation, combat system, progression, visual style, and platform input.

</domain>

<decisions>
## Implementation Decisions

### Procedural Generation
- **D-01:** Algorithm = WFC + Noise hybrid — proven in Enter the Gungeon, Noita
- **D-02:** Biomes = 3 types (space stations, colonies, abandoned ships)
- **D-03:** Difficulty scaling = Linear + zone breakpoints — same pattern as Hades

### Combat System
- **D-04:** Camera = Orthographic true 2.5D — simplifies aiming, Dead Cells pattern
- **D-05:** Control scheme = Twin-stick (WASD move + mouse aim) — standard PC action
- **D-06:** Weapon types = 3 (melee, ranged, explosive)
- **D-07:** Enemy archetypes = 3 (fast/weak, slow/strong, ranged)

### Progression System
- **D-08:** Upgrade structure = Branching skill tree — Hades pattern, good retention
- **D-09:** Currency = Single resource type — clearer economy
- **D-10:** Save structure = Meta + checkpoint — standard roguelite pattern

### Input Mapping (PC)
- **D-11:** Movement = WASD
- **D-12:** Attack = Left click (mouse aim + attack toward cursor)

### Input Mapping (Steam Deck)
- **D-13:** Movement = Left stick
- **D-14:** Attack = Right stick aim + A button (dual-stick maps 1:1 with PC)

### Visual Style
- **D-15:** Art style = Pixel art — readable silhouettes, good animation
- **D-16:** Color palette = Sci-fi high contrast (dark backgrounds + bright neon accents)
- **D-17:** UI density = Minimal HUD (health bar + weapon indicator only)

### Agent Discretion
- Exact room prefab designs and art asset creation
- Specific enemy AI patterns beyond archetypes
- Damage number formatting and hit feedback specific implementation
- Sound design approach (deferred to later phase)
- Music/atmosphere (deferred)

</decisions>

<canonical_refs>
## Canonical References

### Project Context
- `.planning/PROJECT.md` — Core Value, constraints, key decisions
- `.planning/REQUIREMENTS.md` — v1 requirements (LOOP, PROC, COMB, PROG, VIS, DECK-03/04)
- `.planning/research/SUMMARY.md` — Stack recommendations, pitfall warnings
- `.planning/ROADMAP.md` — Phase 1 goal and success criteria

### Research Sources
- Unity 6.3 LTS + URP documentation — engine and rendering
- WFC implementation guides — procedural generation patterns
- Dead Cells visual analysis — combat readability reference
- Hades progression analysis — meta-progression patterns

[No external ADRs or specs — implementation guided by research and roadmap]

</canonical_refs>

<code_context>
## Existing Code Insights

### Project Type
- **Greenfield** — no existing codebase
- Unity 6.3 LTS + URP planned
- Python for AI agents (Phase 2)

### Reusable Patterns (From Research)
- GameManager pattern for state machine
- EntityManager for spawning/pooling
- ProceduralGen pipeline: biome → WFC → validate → prefab
- ProgressionManager: RunData ↔ MetaProgress

### Integration Points
- ProceduralGen feeds into EntityManager for room spawning
- Combat feeds into ProgressionManager for XP/resources
- SaveManager layers: quick checkpoint + meta persistence

</code_context>

<specifics>
## Specific Ideas

- "Dead Cells combat dynamics, Hades meta-depth" — reference builds for visual and progression feel
- Twin-stick maps 1:1 PC ↔ Steam Deck — critical for deck verification
- Linear + zone breakpoints gives clear progression feeling
- Minimal HUD keeps focus on gameplay, matches Dead Cells

[No specific reference docs — build from research patterns]

</specifics>

<deferred>
## Deferred Ideas

- AI-adaptive NPCs (Phase 2 feature)
- Dynamic story events (Phase 2 feature)
- Crafting system (Phase 2 feature)
- Sound design (later phase)
- Music/atmosphere (later phase)
- Steam Deck optimization specifics (Phase 3)
- UI touch targets for Deck handheld (Phase 3)

[All deferred appropriately — Phase 1 scope is core loop foundation]

</deferred>

---

*Phase: 01-core-loop*
*Context gathered: 2026-04-04*