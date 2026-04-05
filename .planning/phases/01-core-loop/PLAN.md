# Phase 1: Core Loop Foundation — Plan

**Created:** 2026-04-04
**Phase:** 01-core-loop
**Context:** 01-CONTEXT.md
**Status:** Ready for execution

---

## Execution Summary

**Plans:** 3 parallel tracks

| # | Plan | Focus | Requirements |
|---|------|-------|---------------|
| 1 | P1-ProcGen | Procedural level generation with WFC+Noise | PROC-01..PROC-05, LOOP-01..LOOP-06 |
| 2 | P2-Combat | 2.5D twin-stick combat system | COMB-01..COMB-06, LOOP-01..LOOP-06, DECK-03 |
| 3 | P3-Progression | Meta-progression and save system | PROG-01..PROG-05, VIS-01..VIS-04, DECK-04 |

**Execution mode:** 3 waves — P1+P2+P3 run in parallel within each wave

---

## Plan 1: P1-ProcGen — Procedural Level Generation

### Objective

Implement WFC+Noise hybrid procedural generation producing playable levels with valid connectivity across 3 biome types.

### Scope

- PROC-01: WFC algorithm implementation
- PROC-02: Noise-based detail generation
- PROC-03: Biome-aware room templates (space stations, colonies, abandoned ships)
- PROC-04: Connectivity validation (no dead ends)
- PROC-05: Deterministic seed + variance
- LOOP-01: Level start/exit connectivity
- LOOP-02: Resource placement in rooms

### Deliverables

1. **WfcGenerator.cs** — Core WFC algorithm with constraint propagation
2. **BiomeRoomDatabase** — Room templates for 3 biomes with connection points
3. **ConnectivityValidator** — Guarantees all paths lead to exit
4. **NoiseDetailGenerator** — Adds variance (props, decorations) post-WFC
5. **Level seed system** — Seed input → reproducible layout + variance seed

### Dependencies

- None (first plan)

### Key Decisions

- Use slot-based WFC (not wavefunction-collapse library) — full control
- Rooms: 4-6 connection points max — ensures connectivity
- Validation: Floyd-Warshall path check to exit before spawn
- Seeds: `seed = hash(run_id + zone_index)` for reproducibility

### Verification

- [ ] WFC produces valid layout for 100 consecutive seeds
- [ ] All rooms reachable from spawn (path to exit exists)
- [ ] Each biome generates distinct visual character
- [ ] Same seed produces identical macro layout

---

## Plan 2: P2-Combat — 2.5D Combat System

### Objective

Implement twin-stick combat with orthographic camera, 3 weapon types, and 3 enemy archetypes producing responsive, readable combat.

### Scope

- COMB-01: Player controller (movement + aim + attack)
- COMB-02: Weapon system (melee, ranged, explosive)
- COMB-03: Enemy archetypes (fast/weak, slow/strong, ranged)
- COMB-04: Hit detection and damage system
- COMB-05: Visual feedback (damage numbers, hit effects)
- COMB-06: Camera following with dead zone
- LOOP-03: Combat interactions in rooms
- LOOP-04: Enemy spawning per room
- DECK-03: Deck control mapping (left stick + right stick aim + A)

### Deliverables

1. **PlayerController.cs** — WASD movement, mouse aim, left-click attack
2. **WeaponSystem** — Weapon base class + 3 weapon types
3. **EnemyManager** — Spawning and archetype management
4. **HitDetection** — Collision-based damage with iframes
5. **CombatFeedbackFX** — Damage numbers, hit flash, knockback
6. **CameraFollow** — Orthographic follow with dead zone
7. **InputMapper** — PC (WASD+click) and Deck (dual-stick) abstraction

### Dependencies

- P1-ProcGen: Rooms must exist before combat testing

### Key Decisions

- Orthographic camera — true 2.5D, simplifies aim to 2D
- Hitboxes: Melee = arc sector, Ranged = projectile, Explosive = circle
- Enemy AI: Simple state machine (chase → attack pattern)
- Damage numbers: Floating text, color-coded by damage type
- Input abstraction: IInputSource interface for PC/Deck swap

### Verification

- [ ] Player can move and attack simultaneously (no input lock)
- [ ] All 3 weapon types functional and distinct
- [ ] All 3 enemy archetypes spawn with correct behavior
- [ ] Hits register with visual/audio feedback
- [ ] Deck controls work: left stick move, right stick aim, A attack

---

## Plan 3: P3-Progression — Meta-Progression and Save

### Objective

Implement persistent progression with branching skill tree, single currency, and meta+checkpoint save system.

### Scope

- PROG-01: Skill tree structure (branching unlock paths)
- PROG-02: Currency and economy
- PROG-03: Run progression (power scaling with runs)
- PROG-04: Meta save (permanent upgrades)
- PROG-05: Checkpoint save (mid-run resume)
- VIS-01: Skill tree UI visualization
- VIS-02: HUD elements (health, weapon, currency)
- VIS-03: Damage number styling
- VIS-04: Pixel art aesthetic guidelines
- DECK-04: Deck UI scaling
- LOOP-05: Post-run hub (upgrade + next run)
- LOOP-06: Victory/defeat flow

### Deliverables

1. **ProgressionManager** — Tracks meta + run progress
2. **SkillTreeData** — Branching upgrade structure
3. **CurrencySystem** — Single resource type
4. **SaveManager** — Meta save (JSON) + checkpoint save
5. **HubUI** — Upgrade node display, currency display, start button
6. **HUD** — Health bar, weapon icon, currency counter
7. **RunScaler** — Difficulty/currency scaling based on run count

### Dependencies

- P2-Combat: Combat drops currency before progression can track it

### Key Decisions

- Skill tree: 3 branches (Combat, Defense, Utility) — Hades pattern
- Currency: "Scrap" — single type, collected from enemies/chests
- Save format: JSON — human-readable for debugging
- Run scaling: Linear + zone breakpoints (difficulty spike zones 3, 6, 9)
- Checkpoint: Save on room entry, resume on death mid-run

### Verification

- [ ] Upgrades persist after game restart
- [ ] Checkpoint loads correct room/state
- [ ] Skill tree branches are visually distinct
- [ ] Currency displays in HUD update in real-time
- [ ] Run 10 is noticeably harder than run 1

---

## Cross-Plan Integration

### Data Flow

```
P1-ProcGen → Room Layout → P2-Combat (spawn points) → P3-Progression (enemy drops)
```

### Shared Systems

- **GameManager** — Main state machine (Hub ↔ Room ↔ Victory/Defeat)
- **EntityManager** — Spawns players, enemies, pickups uniformly

### Integration Tests

- [ ] Player enters room → enemies spawn → combat works
- [ ] Enemy dies → currency drops → player collects
- [ ] Player reaches exit → next room (P1) or victory (P3)
- [ ] Player dies → checkpoint resume works
- [ ] Full run: Start → 5+ rooms → Victory → Hub with upgrades

---

## Execution Order

**Wave 1:** Foundation
- P1: WFC algorithm + room database skeleton
- P2: Player controller + basic movement
- P3: Save system skeleton + ProgressionManager

**Wave 2:** Content
- P1: Biome rooms + connectivity validation
- P2: Weapons + enemies + combat feedback
- P3: Skill tree + currency + HUD

**Wave 3:** Integration
- P1: Seed system + detail noise
- P2: Full combat tuning + input mapping
- P3: Run scaling + checkpoint + hub UI

---

## Notes

- P1 and P2 both depend on rooms existing — start in parallel
- P3 depends on combat for currency testing — starts Wave 2
- Pixel art assets: Placeholder primitives (squares/circles) for Wave 1
- Art pipeline: Define sprite specs now, assets in later phase

---

*Plan created: 2026-04-04*
*Next: `/gsd-execute-phase 1` to run implementation*