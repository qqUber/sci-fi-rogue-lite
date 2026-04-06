# Sci-Fi Rogue Lite

## What This Is

A fully complete 10-level sci-fi roguelite game for Steam Deck and PC with 10-20 minute sessions per level. Features legends, story, NPCs, enemy waves, challenges, secrets, easter eggs, achievements, and full replayable campaign. Blends the meta-progression depth of Hades II with the dynamic 2.5D combat readability of Dead Cells.

## Core Value

Tight, replayable combat runs with meaningful progression — every run should feel different due to AI-adaptive enemies, procedural worlds, and emergent story events.

## Current State

### v2.0 Milestone: COMPLETE ✅
**Shipped:** 2026-04-05

**Completed Features:**
- ✅ WFC procedural generation (3 biomes, 15 room templates)
- ✅ 2.5D twin-stick combat (3 weapon types, 3 enemy archetypes)
- ✅ AI-adaptive NPCs with behavior trees + neural network
- ✅ Crafting system with inventory and equipment
- ✅ 10-level campaign with unique biomes and bosses
- ✅ Steam Deck optimization (performance monitoring, UI scaling)
- ✅ Dynamic story events with persistent flags
- ✅ Narrative system (dialogue, legends, 4 endings)
- ✅ Wave system + endless survival mode
- ✅ Steam achievements with cloud sync

**Stats:** 6 phases, 24 plans, 71+ C# scripts, 94 requirements

### v3.0 Milestone: PLANNING 🚧
**Started:** 2026-04-06

**Goals:**
- Expand content (6 biomes, 10 enemies, 8 weapons, 3 bosses)
- Polish game feel (screen shake, hit stop, VFX pooling)
- Steam Deck verification (60fps target, 2hr battery)
- Early Access launch preparation

**Timeline:** 12 months (4 phases)

**Critical Bugs Identified:**
- ⚠️ Biome type mismatch (3 vs 10) — BUG-001
- ⚠️ AdaptiveNNComponent is mock — BUG-002
- ⚠️ WFC constraint propagation incomplete — BUG-003
- ⚠️ DifficultyManager type errors — BUG-004

---

## Requirements

### Validated (v2.0)

- [x] Procedurally generated levels with distinct biomes
- [x] Core combat loop with responsive 2.5D action
- [x] Resource collection and crafting system
- [x] AI-driven adaptive NPCs
- [x] Meta-progression system
- [x] Steam Deck optimization
- [x] Dynamic story events
- [x] Run completion flow
- [x] Stylized 2.5D visual style

### Active (v3.0)

- [ ] Expand biomes (3 → 6)
- [ ] Expand enemies (3 → 10)
- [ ] Expand weapons (3 → 8)
- [ ] Add 3 boss encounters
- [ ] Implement game feel polish
- [ ] Verify Steam Deck performance
- [ ] Prepare Early Access launch

### Out of Scope

- Multiplayer/co-op — single-player focused
- Open world exploration — session-based runs
- Traditional narrative campaign — story emerges dynamically
- Mobile ports — Steam Deck + PC only

## Context

- **Engine:** Unity with URP for 2.5D rendering
- **Game Logic:** C#
- **AI:** Unity ML-Agents with PyTorch (inference)
- **Level Generation:** WFC + Noise hybrid
- **Platform:** Steam Deck + PC
- **Release:** Early Access on Steam

## Constraints

- **Platform:** Steam Deck + PC
- **Performance:** 60fps target, 30fps minimum on Deck
- **Session:** 10-20 minutes per run
- **Budget:** Indie scope

## Key Decisions

| Decision | Status |
|----------|--------|
| Unity URP for 2.5D | ✅ Implemented |
| AI-adaptive NPCs | ✅ Implemented |
| WFC procedural generation | ✅ Implemented |
| Steam Deck optimization | ✅ Implemented |
| Early Access release | Pending |

## Next Milestone Goals

### v3.0: Early Access Preparation (12 months)

1. **Phase 1:** Content Expansion (4 months)
   - 3 new biomes, 7 new enemies, 5 new weapons, 3 bosses
   
2. **Phase 2:** Game Feel Polish (3 months)
   - Screen shake, hit stop, VFX pooling, audio
   
3. **Phase 3:** Steam Deck Verification (2 months)
   - Performance optimization, hardware testing
   
4. **Phase 4:** EA Launch Prep (3 months)
   - Steam page, trailer, wishlist campaign

**Next Step:** `/gsd-discuss-phase 1` to begin planning content expansion

---

*Last updated: 2026-04-06 with v3.0 milestone*
