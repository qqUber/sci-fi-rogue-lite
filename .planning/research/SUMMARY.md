# Research Summary: Sci-Fi Rogue Lite

**Project:** Sci-Fi Rogue Lite
**Domain:** 2.5D Action Roguelite (Unity URP)
**Researched:** 2026-04-04
**Confidence:** HIGH (established genre patterns, multiple verified sources)

## Executive Summary

This is a 2.5D sci-fi roguelite targeting Steam Deck + PC with 10-20 minute session optimization and AI-adaptive NPCs as the core differentiator. The genre is well-established with proven patterns (Hades, Vampire Survivors, Dead Cells), but the AI NPC angle is genuinely novel—no current roguelite has truly adaptive NPCs that learn player behavior. The recommended stack uses Unity 6.3 LTS with URP for performance, Python ML-Agents for AI backend (inference only on Steam Deck), and Jenkins + Docker for CI/CD. Key risks are combat balance (most common rewrite cause), WFC connectivity (dead ends kill replayability), and Steam Deck performance profiling (requires weekly hardware testing). The research strongly suggests three-phase approach: core loop first, AI/differentiators second, polish last.

## Key Findings

### Recommended Stack

Unity 6.3 LTS + URP is the engine choice with native Steam Deck support and excellent 2D/2.5D tooling. The AI system uses a hybrid approach: Unity ML-Agents with PyTorch backend for training, but inference runs via ONNX in Unity (critical—no real-time training on Steam Deck). Python (3.11+) handles LangChain agent orchestration and Ray distributed training; C# handles all game logic. Jenkins + Docker handles CI/CD with Unity batch mode builds.

**Core technologies:**
- **Unity 6.3 LTS + URP** — current stable LTS, native Steam Deck support, 2.5D sprite layering, RenderGraph optimizations (15-40% CPU reduction)
- **Python 3.11+ + ML-Agents + PyTorch** — RL training infrastructure for adaptive NPC behavior
- **LangChain 0.3+** — agent orchestration for NPC decision-making
- **WFC + Perlin Noise** — procedural generation (well-established in roguelites: Enter the Gungeon, Noita)
- **Jenkins + Docker** — industry-standard game CI/CD

### Expected Features

**Table stakes (must have for launch):**
- Procedural generation (WFC + Noise) — core hook, seed-based for replay
- Permadeath with meta-progression — defines roguelite vs roguelike
- Combat with build synergy — primary gameplay loop, ability combos
- Run structure (10-20 min) — start/mid/end with 3-5 biomes, clear endpoints
- Enemy variety + scaling — at least 3 enemy types with difficulty progression
- Unlockable content — characters, weapons, modes

**Differentiators (competitive edge):**
- AI-adaptive NPCs — core marketing hook, no current roguelite has this
- Dynamic story events — triggered by player actions, AI NPC behaviors
- Session length optimization — underserved market (most roguelites need 30-60 min)
- Craft system — in-run crafting adds strategic depth beyond combat
- Stylized 2.5D visuals — market positioning, distinctive aesthetic

**Defer to v2+:**
- Advanced meta-progression tracks (seasonal content, challenge unlocks)
- Additional characters/biomes beyond MVP set
- Complex multi-path narrative branches

### Architecture Approach

Layered architecture with clear component boundaries. `GameManager` coordinates state machine (menu/run/paused). `EntityManager` handles spawning/pooling via MonoBehaviour pattern. `ProceduralGen` pipeline: biome selection → WFC collapse → post-process validation → prefab placement. `AIBehavior` uses behavior trees with Python bridge to LangChain for adaptive responses. `ProgressionManager` tracks run + meta data separately. `EventManager` rules-based triggers for dynamic story. `SaveManager` layered persistence (quick checkpoint/meta).

**Major components:**
1. **ProceduralGen** — WFC grid, biome selection, room validation (critical: must prevent dead ends)
2. **AIBehavior** — BehaviorTree engine + AdaptiveModule + PythonBridge (LangChain RPC)
3. **ProgressionManager** — RunData (per session) ↔ MetaProgress (persistent) with versioning
4. **EventManager** — Rule engine, story state, weighted triggers for encounters

### Critical Pitfalls

1. **Combat Balance** — Early testers die at consistent progression points; linear damage curves with exponential difficulty. Prevention: explicit health/damage breakpoints per zone, reference builds for testing, death telemetry logging.
2. **WFC Connectivity** — Dead ends kill replayability, same "seed types" appear repeatedly. Prevention: mandatory connectivity pass after collapse, weighted constraint tables, automated "10,000 runs" testing.
3. **Steam Deck Performance** — Frame drops with particles/enemies, memory pressure in later zones. Prevention: weekly profiling on actual hardware (not emulator), 30fps cap option, object pooling mandatory, target <2GB build size.
4. **Run Diversity** — First 10 minutes feel identical, players "get bad rolls" not interesting choices. Prevention: run-specific constraints, varied starting resources, mutators per run, build diversity metrics.
5. **Scope Creep** — "#1 indie killer." Prevention: explicit scope freeze dates, time-boxing, feature voting, track features-started vs features-finished ratio.

## Implications for Roadmap

Based on research, three-phase structure strongly recommended:

### Phase 1: Core Loop
**Rationale:** Foundational—everything depends on procedural generation, combat, and progression working. WFC is non-negotiable core; dead ends here break every run.
**Delivers:** Playable procedural dungeon, basic combat with 2-3 weapons, enemy scaling through biomes, permadeath + meta-progression, run structure with clear endpoints.
**Implements:** ProceduralGen pipeline, Entity system with pooling, Combat system, ProgressionManager.
**Avoids:** WFC connectivity failures (mandatory validation pass), scope creep (no AI features until core works).

### Phase 2: Differentiators
**Rationale:** AI NPCs and dynamic story are the competitive edge—but require core loop to exist first. Craft system adds strategic depth. Session optimization critical for Steam Deck market positioning.
**Delivers:** AI-adaptive NPCs with behavior trees + LangChain integration, dynamic story events triggered by player actions, in-run crafting system, session length features (quick save, clear endpoints).
**Implements:** PythonBridge to LangChain, EventManager, AI BehaviorTree with AdaptiveModule, Craft system.
**Avoids:** AI personality feeling generic (minimum viable personality before adaptive layers), events feeling random而非meaningful.

### Phase 3: Polish & Expansion
**Rationale:** Core loop and differentiators ship; this phase is optimization, testing, and content expansion. Steam Deck verified badge requires performance work. Meta-progression tuning needs full gameplay loops to evaluate.
**Delivers:** Steam Deck optimization (60fps at 1280x800, <2GB), UI polish (touch targets, controller focus), advanced meta-progression (challenge unlocks, cosmetic tracks), additional biomes/characters.
**Implements:** Performance profiling, URP optimization (render scale, post-processing), expanded content pipeline.
**Avoids:** Memory leaks in later zones, frame drops from particles, ship before playtesting validates retention.

### Phase Ordering Rationale

- **Dependencies drive order:** Procedural generation must exist before AI NPCs can interact with rooms. Combat must exist before crafting makes sense. Progression must exist before balancing can be measured.
- **Architecture grouping:** EntityManager precedes ProceduralGen precedes AIBehavior—each layer needs the previous to test against.
- **Pitfall avoidance:** WFC and combat balance are Alpha priorities (cannot ship broken). Steam Deck performance is ongoing (profile weekly). Scope creep is process discipline (started in pre-production).

### Research Flags

Phases needing deeper research during planning:
- **Phase 2 (AI NPCs):** LangChain integration patterns for game dialogue—niche use case, sparse documentation. Behavior tree fallback if ML becomes blocker.
- **Phase 3 (Steam Deck):** Actual hardware performance at 1280x800—emulator doesn't match. Shader compilation stutters on cold boot need testing.

Phases with standard patterns (skip detailed research):
- **Phase 1 (Core Loop):** WFC, permadeath, combat systems are well-documented in roguelite development.
- **Phase 3 (Polish):** Unity URP optimization is standard; many Steam Deck titles to reference.

## Confidence Assessment

| Area | Confidence | Notes |
|------|------------|-------|
| Stack | HIGH | Unity 6.3 LTS is current stable, ML-Agents is well-documented, Steam Deck Unity optimization has multiple guides |
| Features | HIGH | Genre patterns established (Hades, Vampire Survivors), AI NPCs is novel but technically sound |
| Architecture | HIGH | Standard MonoBehaviour patterns, behavior trees well-documented, save systems follow known patterns |
| Pitfalls | HIGH | All identified pitfalls have documented prevention strategies from GDC talks, postmortems |

**Overall confidence:** HIGH

### Gaps to Address

- **AI NPC specific integration:** LangChain for game dialogue is niche. Will need iteration during Phase 2 to find right complexity/simplicity balance.
- **Steam Deck performance at scale:** Only actual testing reveals real bottlenecks. Budget significant time for weekly profiling.
- **Meta-progression tuning:** Cannot evaluate until full gameplay loops exist. Build telemetry early to inform Beta adjustments.

## Sources

### Primary (HIGH confidence)
- Unity 6.3 LTS release notes — engine version, URP optimizations
- Unity ML-Agents documentation — RL training infrastructure
- Unity URP performance guides — Steam Deck optimization
- GDC talks on roguelite balance — combat and meta-progression patterns

### Secondary (MEDIUM confidence)
- Godot 4.5 analysis — alternative engine consideration, Slay the Spire 2 verification
- WFC implementation guides — procedural generation patterns
- Steam Community feedback — session length expectations

### Tertiary (LOW confidence)
- LangChain game integration patterns — novel use case, needs validation during implementation

---
*Research completed: 2026-04-04*
*Ready for roadmap: yes*