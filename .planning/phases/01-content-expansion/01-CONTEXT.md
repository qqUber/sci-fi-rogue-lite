# Phase 1: Content Expansion - Context

**Gathered:** 2026-04-06
**Status:** Ready for planning

<domain>
## Phase Boundary

Expand game content variety for replayability. This phase delivers:
- 3 new biomes (total 6)
- 7 new enemy types (total 10)
- 5 new weapons (total 8)
- 3 new boss encounters
- Weapon synergy system
- Enemy weakness system

**Scope anchor:** Content expansion only — no engine changes, no new systems beyond content data structures. Game feel polish is Phase 2.

</domain>

<decisions>
## Implementation Decisions

### Biome Expansion
- **D-01:** New biomes: Frozen Station, Toxic Wastes, Void Rift
  - Frozen Station: Ice/cold theme, blue-white palette
  - Toxic Wastes: Poison/green theme, hazardous environment
  - Void Rift: Void/purple theme, otherworldly atmosphere
- **D-02:** Full visual theming per biome: particle effects, lighting, fog, ambient sounds
- **D-03:** Biome-locked enemy spawns: each biome has 2-3 unique enemies

### Enemy Expansion
- **D-04:** Archetype variants approach: expand FastWeak/SlowStrong/Ranged with Elite, Support, Tank, Mini-boss variants
- **D-05:** Visual attack telegraphs: 0.5-1.0s indicators before attacks (glowing, wind-up animations, targeting lines)
- **D-06:** Type weaknesses: each enemy type has 1-2 weaknesses to specific weapon types

### Boss Expansion
- **D-07:** Tier bosses: Early/Mid/Late game bosses, one per difficulty tier
- **D-08:** 3 phases per boss: distinct attack patterns per phase
- **D-09:** Progressive challenge: each tier boss is harder than the last

### Weapon Expansion
- **D-10:** Synergy-focused design: weapons designed to combo together
- **D-11:** Named combos: specific weapon pairs create named synergies (e.g., "Frozen Explosion" = Ice + Grenade)
- **D-12:** Slot-based mod system: weapons have 1-2 mod slots, mods drop as loot

### Content Access
- **D-13:** All new content unlocked by default: players discover organically without progression gates

### the agent's Discretion
- Exact enemy stat distributions (health, damage, speed)
- Specific boss attack patterns and phase transitions
- Individual weapon damage values and fire rates
- Mod drop rates and rarity tiers

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Project Context
- `.planning/PROJECT.md` — Project vision, constraints, platform targets
- `.planning/milestones/v3.0-REQUIREMENTS.md` — Phase 1 requirements (BIO-001 to SYN-002)
- `.planning/STATE.md` — Current milestone status, bug fixes completed

### Codebase Analysis
- `.planning/codebase/CONCERNS.md` — Architecture health, refactoring priorities
- `.planning/codebase/STRUCTURE.md` — Existing file organization
- `.planning/codebase/CONVENTIONS.md` — Coding patterns, naming conventions

### Research
- `.planning/research/SUMMARY.md` — EA market analysis, content recommendations
- `.planning/research/FEATURES.md` — Feature landscape, content targets

### Existing Implementation
- `Assets/Scripts/Core/BiomeType.cs` — Unified biome enum (13 biomes defined)
- `Assets/Scripts/Generation/BiomeRoomDatabase.cs` — Room template database
- `Assets/Scripts/Combat/EnemyManager.cs` — Enemy archetypes and spawning
- `Assets/Scripts/Combat/WeaponSystem.cs` — Weapon base implementation
- `Assets/Scripts/Campaign/BossEncounter.cs` — Boss base class

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- **BiomeType enum**: 13 biomes already defined, including Frozen Station, Toxic Wastes, Void Rift indices
- **BiomeRoomDatabase**: Room template system ready for new biome data
- **EnemyManager**: Archetype system (FastWeak, SlowStrong, Ranged) ready for variants
- **BossEncounter**: Base class with phase support exists
- **WeaponSystem**: Weapon base class with damage, fire rate, projectile support

### Established Patterns
- **Biome theming**: Ambient color, accent color, difficulty weight per biome
- **Enemy configuration**: moveSpeed, maxHealth, damage, attackRange per archetype
- **Boss phases**: Phase transition system in BossEncounter base class
- **WFC generation**: Constraint propagation complete, fallback tiles implemented

### Integration Points
- **BiomeRoomDatabase.GenerateDefaultRooms()**: Add new biome room templates
- **EnemyManager.Initialize()**: Add new archetype configurations
- **BossSpawner**: Spawn tier-appropriate bosses
- **WeaponSystem**: Add new weapon types and mod slots

</code_context>

<specifics>
## Specific Ideas

### Biome Visual Themes
- **Frozen Station**: Ice particles, blue fog, cold ambient sounds, slippery surfaces
- **Toxic Wastes**: Green poison clouds, hazardous fog, dripping sounds, damage-over-time zones
- **Void Rift**: Purple void particles, reality distortion effects, eerie silence + whispers

### Enemy Variants
- **Elite FastWeak**: Faster, more aggressive, glowing trails
- **Support SlowStrong**: Heals nearby enemies, shield aura
- **Tank Ranged**: High health, deploys cover, suppressive fire
- **Mini-boss variants**: 3x health, unique attack patterns, named enemies

### Named Synergies
- "Frozen Explosion": Ice weapon + Grenade = Larger AoE, freeze effect
- "Void Pierce": Void weapon + Railgun = Piercing + life steal
- "Toxic Burn": Toxic weapon + Fire = Damage over time + armor melt
- "Chain Lightning": Electric weapon + Rapid-fire = Bouncing projectiles

### Boss Concepts
- **Early Boss (Tier 1)**: "Cryo Warden" - Frozen Station boss, ice attacks, freeze zones
- **Mid Boss (Tier 2)**: "Toxic Harbinger" - Toxic Wastes boss, poison pools, summon adds
- **Late Boss (Tier 3)**: "Void King" - Void Rift boss, reality tears, teleport attacks

</specifics>

<deferred>
## Deferred Ideas

None — discussion stayed within phase scope.

</deferred>

---

*Phase: 01-content-expansion*
*Context gathered: 2026-04-06*
