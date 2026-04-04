# State: Sci-Fi Rogue Lite

**Initialized:** 2026-04-04

## Project Reference

See: .planning/PROJECT.md (updated 2026-04-04)

**Core value:** Tight, replayable combat runs with meaningful progression — every run should feel different due to AI-adaptive enemies, procedural worlds, and emergent story events.

## Current Phase

**Phase 1: Core Loop Foundation** — Complete

Context: `.planning/phases/01-core-loop/01-CONTEXT.md`
Decisions: 17 captured across 5 areas (Procedural Gen, Combat, Progression, Input, Visual)

### Execution

**Plan P1-ProcGen:** Complete (5/5 scripts created)
- WfcGenerator.cs: Core WFC algorithm with constraint propagation
- BiomeRoomDatabase.cs: Room templates for 3 biomes with door connections
- ConnectivityValidator.cs: BFS path validation
- NoiseDetailGenerator.cs: Perlin noise detail placement
- LevelSeedSystem.cs: Deterministic seed management

**Plan P2-Combat:** Complete (7/7 scripts created)
- PlayerController.cs: WASD movement, mouse aim, left-click attack
- WeaponSystem.cs: Weapon base class + 3 weapon types (melee, ranged, explosive)
- EnemyManager.cs: Spawning and archetype management
- HitDetection.cs: Collision-based damage with iframes
- CombatFeedbackFX.cs: Damage numbers, hit flash, knockback
- CameraFollow.cs: Orthographic follow with dead zone
- InputMapper.cs: PC (WASD+click) and Deck (dual-stick) abstraction

**Plan P3-Progression:** Complete (7/7 scripts created)
- ProgressionManager.cs: Tracks meta + run progress
- SkillTreeData.cs: Branching skill tree (Combat/Defense/Utility)
- CurrencySystem.cs: Single Scrap resource system
- SaveManager.cs: JSON meta + checkpoint saves
- HubUI.cs: Upgrade interface, run start
- HUD.cs: In-run health, weapon, scrap display
- RunScaler.cs: Difficulty scaling with zone breakpoints

### Completed Tasks

| Task | Status | Commit |
|------|--------|--------|
| P1-ProcGen scripts | Done | 93e866e |
| P2-Combat scripts | Done | d9476c2 |
| P3-Progression scripts | Done | 0e374f0 |

## Roadmap

| Phase | Name | Status | Requirements |
|-------|------|--------|--------------|
| 1 | Core Loop Foundation | ◆◆◆ Done | 30 reqs |
| 2 | AI Differentiators | Pending | 12 reqs |
| 3 | Steam Deck Polish | Pending | 2 reqs |

## Notes

- Coarse granularity (3 phases)
- All v1 requirements mapped ✓
- Config: YOLO mode, parallel execution
- Phase 1 context: 17 decisions captured, dual-stick controls, WFC+Noise generation, skill tree progression
- All three plans in Phase 1 have been implemented and committed

### Phase Mapping

**Phase 1 (30 reqs):** LOOP-01 through LOOP-06, PROC-01 through PROC-05, COMB-01 through COMB-06, PROG-01 through PROG-05, VIS-01 through VIS-04, DECK-03, DECK-04

**Phase 2 (12 reqs):** AI-01 through AI-04, CRAFT-01 through CRAFT-04, STORY-01 through STORY-04

**Phase 3 (2 reqs):** DECK-01, DECK-02

---

*State updated: 2026-04-04*
*Next: `/gsd-plan-phase 2` to plan the AI differentiators phase*
