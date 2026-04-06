# Phase 1: Content Expansion - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-04-06
**Phase:** 01-content-expansion
**Areas discussed:** Biomes, Enemies, Bosses, Weapons, Synergies, Visuals, Access

---

## Biome Selection

| Option | Description | Selected |
|--------|-------------|----------|
| Frozen Station, Toxic Wastes, Void Rift | Distinct visual themes: ice/cold, poison/green, void/purple. Good contrast with existing biomes. | ✓ |
| Industrial Deck, Hydroponics, Reactor Core | Use names from LevelManager enum. More 'station' themed. | |
| Alien Nest, Engine Room, Command Bridge | Late-game biomes from enum. Higher difficulty. | |

**User's choice:** Frozen Station, Toxic Wastes, Void Rift (Recommended)
**Notes:** Matches research recommendations, maximum visual variety

---

## Enemy Design

| Option | Description | Selected |
|--------|-------------|----------|
| Archetype variants | Expand existing FastWeak/SlowStrong/Ranged with Elite, Support, Tank, Mini-boss variants. Reuses AI. | ✓ |
| New archetypes | Create entirely new behaviors: Summoner, Healer, Trapper, Shield-bearer. | |
| Biome-specific only | Each biome gets 2-3 unique enemies. 6 biomes × 2 = 12 enemies total. | |

**User's choice:** Archetype variants (Recommended)
**Notes:** Reuses existing AI system, easier to balance

---

## Boss Structure

| Option | Description | Selected |
|--------|-------------|----------|
| Tier bosses | Early/Mid/Late game bosses. One per difficulty tier. Progressive challenge. | ✓ |
| Biome bosses | One boss per new biome. 3 new biomes = 3 bosses. | |
| Special encounter bosses | Hidden/optional bosses found via secrets. | |

**User's choice:** Tier bosses (Recommended)
**Notes:** Clear progression feel, predictable difficulty curve

---

## Weapon Design

| Option | Description | Selected |
|--------|-------------|----------|
| Synergy-focused | Weapons designed to combo: Grenade launcher, Railgun, Shield generator. | ✓ |
| Archetype expansion | Add more of each type: 2 new ranged, 2 new melee, 1 new special. | |
| Player choice-driven | Poll playtesters for desired weapon types. | |

**User's choice:** Synergy-focused (Recommended)
**Notes:** Supports SYN-001 requirement, creates "that's cool" moments

---

## Enemy Spawns

| Option | Description | Selected |
|--------|-------------|----------|
| Biome-locked | Each biome has 2-3 unique enemies that only spawn there. | ✓ |
| Weighted pools | All enemies can spawn anywhere, biome affects spawn weights. | |
| Difficulty-tiered | Early biomes have easier enemies, late biomes have harder ones. | |

**User's choice:** Biome-locked (Recommended)
**Notes:** Maximum variety, players must adapt tactics per biome

---

## Boss Phases

| Option | Description | Selected |
|--------|-------------|----------|
| 3 phases each | Each boss has 3 phases with distinct attack patterns. | ✓ |
| Progressive phases | Early boss: 2 phases, Mid boss: 3 phases, Late boss: 4 phases. | |
| Dynamic phases | Boss gains phases based on player performance. | |

**User's choice:** 3 phases each (Recommended)
**Notes:** Standard roguelite boss design, predictable difficulty curve

---

## Weapon Synergies

| Option | Description | Selected |
|--------|-------------|----------|
| Named combos | Specific weapon pairs create named combos: 'Frozen Explosion', 'Void Pierce'. | ✓ |
| Elemental reactions | Elements interact: Fire + Ice = Steam, Electric + Water = Chain. | |
| Tag-based bonuses | Weapons have tags that boost each other: All 'Heavy' weapons deal +20% damage. | |

**User's choice:** Named combos (Recommended)
**Notes:** Clear feedback, marketable feature

---

## Enemy Weaknesses

| Option | Description | Selected |
|--------|-------------|----------|
| Type weaknesses | Each enemy type has 1-2 weaknesses to specific weapon types. | ✓ |
| Armor/shield system | Enemies have armor/shield types that certain weapons bypass. | |
| No weaknesses | All weapons equally effective. | |

**User's choice:** Type weaknesses (Recommended)
**Notes:** Encourages weapon variety, clear tactical decisions

---

## Visual Theming

| Option | Description | Selected |
|--------|-------------|----------|
| Full theming | Each biome has unique particle effects, lighting, fog, ambient sounds. | ✓ |
| Color-only theming | Same base visuals, different color palettes. | |
| Priority theming | Focus on 2-3 key biomes for full theming, others get minimal. | |

**User's choice:** Full theming (Recommended)
**Notes:** Maximum immersion, distinct biome feel

---

## Attack Telegraphs

| Option | Description | Selected |
|--------|-------------|----------|
| Visual telegraphs | Visual indicators 0.5-1.0s before attacks: glowing, wind-up animations. | ✓ |
| Audio-focused | Audio cues + subtle visual hints. | |
| No telegraphs | Players learn patterns through repetition. | |

**User's choice:** Visual telegraphs (Recommended)
**Notes:** Standard action game pattern, accessible to new players

---

## Weapon Mods

| Option | Description | Selected |
|--------|-------------|----------|
| Slot-based | Weapons have 1-2 mod slots. Mods drop as loot. | ✓ |
| Crafting-based | Craft weapons + mods together. | |
| Defer mods | No mod system for v3.0. | |

**User's choice:** Slot-based (Recommended)
**Notes:** Simple system, clear progression

---

## Content Access

| Option | Description | Selected |
|--------|-------------|----------|
| Unlocked by default | All new content available from start. | ✓ |
| Progression-locked | New biomes/enemies unlock via progression. | |
| Separate mode | New content in separate 'v3.0 mode'. | |

**User's choice:** Unlocked by default (Recommended)
**Notes:** More freedom, players discover organically

---

## the agent's Discretion

- Exact enemy stat distributions (health, damage, speed)
- Specific boss attack patterns and phase transitions
- Individual weapon damage values and fire rates
- Mod drop rates and rarity tiers

---

*Phase: 01-content-expansion*
*Discussion completed: 2026-04-06*
