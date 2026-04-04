# Features Research: Roguelite Game

**Domain:** Roguelite Games (Action/Crafting Focus)
**Researched:** April 2026
**Confidence:** HIGH (multiple sources, established genre patterns)

## Executive Summary

Roguelites are defined by the fusion of roguelike core mechanics (procedural generation, permadeath) with accessible meta-progression systems. This genre has exploded since 2020, with Hades setting the gold standard and Vampire Survivors spawning an entirely new subgenre. For a 10-20 minute session sci-fi roguelite with crafting focus, the table stakes are clear: combat, runs, and progression. The differentiators—AI NPCs, dynamic story, optimized session length—are where competitive advantage lies.

---

## Table Stakes (Must Have)

Missing these features means players will not consider your game a "real" roguelite. These are non-negotiable foundations.

### Core Run Mechanics

#### Procedural Generation
- **What:** Level layouts, enemy placements, item drops, and room sequences randomized each run
- **Why Expected:** The "one more run" hook depends on variation. Players need to feel each run is different
- **Complexity:** HIGH — requires seed-based generation, balance validation, and ensured solvability
- **Dependencies:** None (foundational)

#### Permadeath with Meta-Progression
- **What:** When player dies, they lose run progress but gain persistent unlocks, currency, or upgrades
- **Why Expected:** This is the defining roguelite mechanic. Distinguishes from roguelikes (no progression)
- **Complexity:** MEDIUM — balance is critical; too much progression trivializes runs, too little frustrates
- **Dependencies:** Run structure, unlock system

#### Run Structure (Start → Mid → End)
- **What:** Clear beginning (loadout selection), middle (progressive difficulty through biomes/bosses), and end (final boss/escape)
- **Why Expected:** Players need a sense of completion within each run even when they lose
- **Complexity:** MEDIUM — requires difficulty curves, checkpoint systems, and clear goals
- **Dependencies:** Procedural generation, enemy scaling

### Combat System

#### Player Abilities and Build Synergy
- **What:** Weapons, skills, or abilities that players acquire and upgrade during runs that create powerful combinations
- **Why Expected:** Combat depth through build variety is the primary gameplay loop
- **Complexity:** HIGH — requires ability design, synergy systems, balancing across many combinations
- **Dependencies:** Upgrade system, enemy design

#### Enemy Variety and Scaling
- **What:** Different enemy types with unique behaviors that scale in difficulty through a run
- **Why Expected:** Monotonous enemies kill engagement; scaling creates tension
- **Complexity:** MEDIUM — requires AI behavior patterns and difficulty tuning
- **Dependencies:** Combat system

#### Health/Resource Management
- **What:** HP, healing items, or defensive systems that create risk/reward decisions
- **Why Expected:** Without resource pressure, combat lacks stakes
- **Complexity:** LOW-MEDIUM
- **Dependencies:** Combat system, upgrade system

### Progression Systems

#### Meta-Progression (Between Runs)
- **What:** Persistent upgrades, unlockables, currencies, or meta-currencies earned across runs
- **Why Expected:** This is what distinguishes roguelite from roguelike. Players need to feel time investment accumulates
- **Complexity:** MEDIUM-HIGH — requires meaningful progression that doesn't trivialize runs
- **Examples:** Hades (mirror upgrades), Vampire Survivors (weapons/unlocks), Slay the Spire (card unlocks)
- **Dependencies:** Permadeath system, unlock UI

#### Unlockable Content
- **What:** New characters, weapons, biomes, or gameplay modifiers unlocked through achievements
- **Why Expected:** Provides long-term goals beyond individual runs
- **Complexity:** MEDIUM
- **Dependencies:** Meta-progression

---

## Differentiators (Competitive Edge)

These features are NOT expected but create competitive advantage. They align with your project context.

### AI-Driven NPCs with Adaptive Behavior

**This is a major differentiator for your project.**

- **What:** NPCs that use AI to exhibit non-scripted behaviors, remember player actions, and adapt to playstyle
- **Why Valuable:** Creates emergent narrative, unique interactions per run, and fills the "dynamic story" void in roguelites
- **Complexity:** HIGH — requires behavior trees, memory systems, and AI tuning
- **Examples:** Hades has deep NPC relationships but are scripted; no roguelite currently has AI-driven adaptive NPCs
- **Dependencies:** Dialogue system, story events system, save system for NPC memory

**Strategic Note:** If implemented well, this becomes your #1 marketing differentiator. Players share AI NPC stories organically.

### Dynamic Story Events

**Complements AI NPCs.**

- **What:** Story events that trigger based on player actions, run outcomes, or AI NPC behaviors
- **Why Valuable:** Roguelites typically have static story (same dialogue every run). Dynamic story increases replay value dramatically
- **Complexity:** HIGH — requires narrative architecture, event systems, and integration with AI NPCs
- **Examples:** Hades tells story across runs but events are deterministic; Vampire Survivors has minimal story
- **Dependencies:** AI NPCs (if integrated), run tracking

### Session Length Optimization

**Critical for Steam Deck + short session target.**

- **What:** Game design explicitly built around 10-20 minute completion windows
- **Why Valuable:** Vast majority of roguelites require 30-60 min runs. Mobile/Steam Deck players want quick sessions
- **Examples:** "An Action Roguelite for when you have 20 minutes to spare" (Steam hit), Vampire Survivors (easy to pause/exit)
- **Complexity:** MEDIUM — requires tight pacing, biome count tuning, and clear run endpoints
- **Dependencies:** Run structure, save system

**Strategic Note:** This is underserved in the market. Most "short session" claims are marketing, not design.

### Craft System with Progression Focus

**Aligns with your project emphasis.**

- **What:** In-run crafting (gather materials → craft items/upgrades) AND/OR between-run crafting (meta-crafting)
- **Why Valuable:** Crafting adds strategic depth and player agency beyond pure combat
- **Examples:** Dead Cells (in-run crafting), Cogmind (complex inventory crafting), various survivor games
- **Complexity:** MEDIUM-HIGH — requires material systems, recipe design, crafting UI
- **Dependencies:** Progression system, inventory UI

### Stylized 2.5D Visual Direction

**Not a gameplay differentiator but a market positioning one.**

- **What:** Visual style that stands out (2.5D perspective, unique art direction)
- **Why Valuable:** Roguelites rely on visual clarity and memorable aesthetic. Hades, Dead Cells, Vampire Survivors all have distinctive looks
- **Complexity:** MEDIUM (depends on team capability)
- **Dependencies:** None

---

## Anti-Features (Avoid)

Features to explicitly NOT build unless research proves they're essential.

### Heavy Story Mode Before Runs

- **Why Avoid:** Vampire Survivors creator noted "30 hours of story mode was actually the tutorial" as criticism of traditional RPGs. Players want gameplay faster.
- **Instead:** Integrate story into runs (Hades approach) or make story skippable

### Unskippable Tutorials

- **Why Avoid:** Roguelite players want to start playing. Long tutorials cause immediate churn
- **Instead:** Teach through gameplay (progressive difficulty), allow skip options

### Per-Run Progression That Resets Between Sessions

- **Why Avoid:** Players expect their time to persist. Losing progress on app close is unacceptable
- **Instead:** Auto-save, cloud sync, allow exit anytime

### Complex Control Schemes

- **Why Avoid:** Steam Deck and short sessions require accessible controls. Complex inputs frustrate
- **Instead:** Simple input, intuitive combos, avoid button-heavy schemes

### Pay-to-Win Meta Progression

- **Why Avoid:** Kills player trust, causes review bombing, legally problematic in some regions
- **Instead:** Cosmetic-only purchases if monetizing beyond base game

### Excessive Grind Walls

- **Why Avoid:** Players leave when progression stalls. "Just one more run" must stay achievable
- **Instead:** Skill-based progression alongside time-based; ensure each run feels rewarding

---

## Feature Complexity Matrix

| Feature | Complexity | Dependencies | Priority |
|---------|------------|--------------|----------|
| Procedural Generation | HIGH | None | MUST HAVE |
| Permadeath + Meta-Progression | MEDIUM | None | MUST HAVE |
| Run Structure (Start→End) | MEDIUM | None | MUST HAVE |
| Combat System (Abilities/Builds) | HIGH | None | MUST HAVE |
| Enemy Design + Scaling | MEDIUM | Combat | MUST HAVE |
| Unlockable Content | MEDIUM | Meta-Progression | MUST HAVE |
| AI-Driven NPCs | HIGH | Story Events, Save System | DIFFERENTIATOR |
| Dynamic Story Events | HIGH | Run Tracking, AI NPCs | DIFFERENTIATOR |
| Session Length Optimization | MEDIUM | Run Structure | DIFFERENTIATOR |
| Craft System | MEDIUM-HIGH | Progression, Inventory | DIFFERENTIATOR |
| Stylized Visuals | MEDIUM | None | DIFFERENTIATOR |

---

## Feature Dependencies Diagram

```
FOUNDATIONAL (Required)
├── Procedural Generation
├── Run Structure
├── Combat System
│   ├── Abilities/Builds
│   └── Enemy Scaling
└── Resource Management
    │
    ▼
META-PROGRESSION (Between Runs)
├── Unlock System
├── Persistent Currency
└── Unlockable Content (New Characters/Modes)
    │
    ▼
DIFFERENTIATORS (Unique to Project)
├── AI NPCs ←──────┐
│                  │
├── Story Events ←─┤
│                  │
├── Craft System ──┤
│                  │
└── Session Optimization
```

---

## MVP Recommendation

### Must Have for Launch (Phase 1)
1. **Procedural Generation** — core hook
2. **Combat System with Builds** — primary gameplay
3. **Permadeath + Meta-Progression** — roguelite definition
4. **Run Structure** — 3-5 biomes, clear endpoints
5. **Enemy Variety** — at least 3 enemy types with scaling

### Phase 2 (Post-MVP)
1. **AI NPCs** — major differentiator
2. **Dynamic Story Events** — complements AI NPCs
3. **Craft System** — aligns with project emphasis

### Phase 3 (Expansion)
1. **Unlockable Characters/Modes**
2. **Advanced Visual Polish**
3. **Session Optimization Features** (save/load, quick exit)

---

## Sources

- Game Rant: "Roguelites With Progression Systems That Actually Respect Your Free Time" (2025)
- Game Wisdom: "Studying the Success of Vampire Survivors" (2022)
- GamesRadar+: Vampire Survivors creator interview (2025)
- Rock Paper Shotgun: "How Enter the Gungeon brought bullet hell to the dungeon-crawler" (2016)
- Hardcore Gamer: "What Makes A Good Roguelike" (2024)
- Steam: "An Action Roguelite for when you have 20 minutes to spare" (community feedback)
- GameSpot: "27 Best Roguelike Games To Play And Replay In 2026"
- DeepWiki: Hades Progression Systems documentation