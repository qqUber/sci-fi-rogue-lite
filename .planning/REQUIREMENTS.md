# Requirements: Sci-Fi Rogue Lite

**Defined:** 2026-04-04
**Core Value:** Tight, replayable combat runs with meaningful progression — every run should feel different due to AI-adaptive enemies, procedural worlds, and emergent story events.

## v1 Requirements

Requirements for initial release. Each maps to roadmap phases.

### Core Loop

- [ ] **LOOP-01**: Player can start a new run in an auto-generated level
- [ ] **LOOP-02**: Player can engage in real-time 2.5D combat
- [ ] **LOOP-03**: Player can collect resources during runs
- [ ] **LOOP-04**: Run ends in victory (reach exit) or defeat (lose all health)
- [ ] **LOOP-05**: Player is returned to hub after run completes
- [ ] **LOOP-06**: Session completes within 10-20 minutes

### Procedural Generation

- [ ] **PROC-01**: Levels generate from prefabs using WFC algorithm
- [ ] **PROC-02**: Multiple biomes exist (space stations, colonies, abandoned ships)
- [ ] **PROC-03**: Generated levels have valid connectivity (no dead ends)
- [ ] **PROC-04**: Level difficulty scales with player progression
- [ ] **PROC-05**: Each run produces a different layout

### Combat System

- [ ] **COMB-01**: Player can move and attack in 2.5D perspective
- [ ] **COMB-02**: Player has at least 3 weapon types
- [ ] **COMB-03**: Enemies have distinct attack patterns
- [ ] **COMB-04**: Combat has visual feedback (hits, damage numbers)
- [ ] **COMB-05**: Player can dodge/avoid damage
- [ ] **COMB-06**: Health system with death condition

### AI NPCs

- [ ] **AI-01**: NPCs exhibit adaptive behavior based on player actions
- [ ] **AI-02**: NPCs have personality/variation (not uniform behavior)
- [ ] **AI-03**: NPC difficulty adjusts to player skill level
- [ ] **AI-04**: NPCs interact with world events meaningfully

### Crafting

- [ ] **CRAFT-01**: Player can collect crafting materials
- [ ] **CRAFT-02**: Player can craft weapons/modules from materials
- [ ] **CRAFT-03**: Crafted items can be equipped during runs
- [ ] **CRAFT-04**: Crafting recipes are discoverable in-game

### Progression

- [ ] **PROG-01**: Player gains permanent upgrades between runs
- [ ] **PROG-02**: New weapons unlock through progression
- [ ] **PROG-03**: Difficulty increases alongside progression
- [ ] **PROG-04**: Progression persists across sessions (save system)
- [ ] **PROG-05**: Multiple upgrade paths available

### Story Events

- [ ] **STORY-01**: Dynamic events trigger during runs
- [ ] **STORY-02**: Events respond to player choices
- [ ] **STORY-03**: Events integrate with NPC interactions
- [ ] **STORY-04**: Events unlock narrative content over time

### Visual Style

- [ ] **VIS-01**: 2.5D stylized visual aesthetic
- [ ] **VIS-02**: Clear character silhouettes for readability
- [ ] **VIS-03**: Contrasting colors for gameplay elements
- [ ] **VIS-04**: Dynamic combat animations

### Platform (Steam Deck)

- [ ] **DECK-01**: Game runs at 30+ FPS on Steam Deck
- [ ] **DECK-02**: UI scales appropriately for handheld
- [ ] **DECK-03**: Controls are functional on Deck hardware
- [ ] **DECK-04**: Quick resume/save functionality

## v2 Requirements

Deferred to future release. Tracked but not in current roadmap.

### Multiplayer

- **MULT-01**: Co-op mode for runs
- **MULT-02**: Leaderboards
- **MULT-03**: Shared progression

### Additional Content

- **CONT-01**: Additional biomes
- **CONT-02**: New enemy types
- **CONT-03**: Expanded story arcs
- **CONT-04**: Additional weapon types

### Cosmetics

- **COSM-01**: Character skins
- **COSM-02**: Weapon visual effects
- **COSM-03**: UI themes

## Out of Scope

Explicitly excluded. Documented to prevent scope creep.

| Feature | Reason |
|---------|--------|
| Multiplayer/co-op | Adds significant complexity; core design is single-player focused |
| Open world | Runs are session-based and contained, not continuous exploration |
| Scripted campaign | Story emerges dynamically from AI events, not traditional narrative |
| Mobile ports | Target is Steam Deck + PC only for v1; limited resources |
| PvP | Not core to roguelite genre; adds balance development overhead |
| In-app purchases during runs | Pay-to-win concerns; any monetization post-launch |

## Traceability

Which phases cover which requirements. Updated during roadmap creation.

| Requirement | Phase | Status |
|-------------|-------|--------|
| LOOP-01 | Phase 1 | Pending |
| LOOP-02 | Phase 1 | Pending |
| LOOP-03 | Phase 1 | Pending |
| LOOP-04 | Phase 1 | Pending |
| LOOP-05 | Phase 1 | Pending |
| LOOP-06 | Phase 1 | Pending |
| PROC-01 | Phase 1 | Pending |
| PROC-02 | Phase 1 | Pending |
| PROC-03 | Phase 1 | Pending |
| PROC-04 | Phase 1 | Pending |
| PROC-05 | Phase 1 | Pending |
| COMB-01 | Phase 1 | Pending |
| COMB-02 | Phase 1 | Pending |
| COMB-03 | Phase 1 | Pending |
| COMB-04 | Phase 1 | Pending |
| COMB-05 | Phase 1 | Pending |
| COMB-06 | Phase 1 | Pending |
| AI-01 | Phase 2 | Pending |
| AI-02 | Phase 2 | Pending |
| AI-03 | Phase 2 | Pending |
| AI-04 | Phase 2 | Pending |
| CRAFT-01 | Phase 2 | Pending |
| CRAFT-02 | Phase 2 | Pending |
| CRAFT-03 | Phase 2 | Pending |
| CRAFT-04 | Phase 2 | Pending |
| PROG-01 | Phase 1 | Pending |
| PROG-02 | Phase 1 | Pending |
| PROG-03 | Phase 1 | Pending |
| PROG-04 | Phase 1 | Pending |
| PROG-05 | Phase 1 | Pending |
| STORY-01 | Phase 2 | Pending |
| STORY-02 | Phase 2 | Pending |
| STORY-03 | Phase 2 | Pending |
| STORY-04 | Phase 2 | Pending |
| VIS-01 | Phase 1 | Pending |
| VIS-02 | Phase 1 | Pending |
| VIS-03 | Phase 1 | Pending |
| VIS-04 | Phase 1 | Pending |
| DECK-01 | Phase 3 | Pending |
| DECK-02 | Phase 3 | Pending |
| DECK-03 | Phase 1 | Pending |
| DECK-04 | Phase 1 | Pending |

**Coverage:**
- v1 requirements: 47 total
- Mapped to phases: 47
- Unmapped: 0 ✓

---
*Requirements defined: 2026-04-04*
*Last updated: 2026-04-04 after initial definition*