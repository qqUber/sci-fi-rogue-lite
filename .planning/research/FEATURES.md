# Features Research: v3.0 Early Access

**Domain:** Roguelite Early Access Preparation
**Researched:** April 2026
**Confidence:** HIGH (verified market patterns, confirmed codebase state)

---

## Current State Assessment (v2.0 Complete)

| Category | Implemented | v3.0 Target | Gap |
|----------|-------------|-------------|-----|
| Biomes | 3 | 6-8 | Content expansion |
| Enemy Types | 3 archetypes | 8-10 | Content expansion |
| Weapons | 3 types | 8 | Content + synergy |
| Bosses | Base class | 5 concrete | Content + polish |
| AI NPCs | Mock NN | Functional | Replace mock |
| Crafting | Basic | Expanded | Polish |
| UI | Functional | Polished | Game feel |
| Steam Deck | Basic optimizer | Verified | Full optimization |

---

## EA Market Reality

Successful roguelite EAs (Hades, Vampire Survivors, Dead Cells) launched with:
- **Minimum 3-5 hours of unique runs** (not 20-minute prototype)
- **Clear visual identity** (distinctive art)
- **Game feel that sells combat** (screen shake, hit stop)
- **At least one "that's cool" moment per run** (build synergy)

**Critical insight:** Players buy roguelites on EA for the *promise* of content expansion, not just existing content. Ship with compelling core + clear roadmap.

---

## Table Stakes (Must Have for EA)

These features are expected by roguelite players. Missing = automatic negative reviews.

| Feature | Why Expected | Current State | v3.0 Action |
|---------|--------------|---------------|-------------|
| Build Synergy | Core hook | Basic weapons | Add modifiers, combos |
| Enemy Variety | Engagement | 3 archetypes | Add 5+ variants |
| Visual Feedback | "Juice" | Minimal | Screen shake, particles |
| Audio Design | Immersion | Placeholder | Dynamic SFX |
| Clear Run Structure | Sessions | 10 levels | Refine pacing |
| Meta-Progression | Long-term | Basic | Expand tracks |
| Controller Support | Deck core | Basic | Full Steam Input |

### Build Synergy (Critical Gap)

**Current:** Weapons exist but don't synergize meaningfully.

**EA Requirement:** Players feel "this run is different" through:
- Weapon + upgrade combinations
- Passive item interactions
- Enemy drop synergies

```
Example synergies to implement:
- Rapid fire + pierce = spray pattern
- Explosive + slow = area denial
- Melee + lifesteal = sustain build
- Ranged + crit = burst window
```

---

## Content Floor (Minimum for EA)

Based on successful roguelite launches:

| Category | Minimum | Comfortable | Current |
|----------|---------|-------------|---------|
| Biomes | 4 | 6 | 3 |
| Enemy types | 6 | 10 | 3 |
| Weapons | 5 | 8 | 3 |
| Bosses | 3 | 5 | 0 concrete |
| Rooms/biome | 5 | 8 | 5 |
| Hours of content | 5 | 10 | ~3 est. |

### v3.0 Content Targets

**Biomes (6 total):**
1. Space Station (existing) — Clean, technological
2. Colony (existing) — Industrial, warm tones
3. Abandoned Ship (existing) — Dark, organic
4. **Asteroid Mining** — Low gravity, minerals
5. **Derelict Station** — Gravity anomalies
6. **Ship Graveyard** — Environmental hazards

**Enemy Types (8-10):**
- 3 existing archetypes × 2-3 variants
- 2-3 new archetype introductions

**Weapons (8):**
- 3 existing × upgrade paths
- 3-4 new weapon types
- 1-2 signature weapons per biome

**Bosses (5):**
- 1 per biome (or biome pair)
- Clear phase patterns
- Unique mechanics

---

## Differentiators (Competitive Edge)

| Feature | Value | Complexity | Notes |
|---------|-------|-----------|-------|
| AI-Adaptive NPCs | Unique replayability | High | Replace mock |
| Procedural Story | Emergent narrative | Med | Tie to player |
| Session Optimization | Pick-up feel | Low | Quick save |
| Distinctive Art | Marketing appeal | Med | Visual identity |
| Speedrun Support | Community | Low | Timer, splits |

### AI NPCs: Current vs. EA

**Current (Mock):**
- `AdaptiveNNComponent.cs` uses random weights
- Basic behavior tree framework
- No visible adaptation

**EA Target:**
- Functional behavior based on player patterns
- Distinct NPC personalities
- Visible reactions to player builds

```
Implementation path:
1. Replace mock NN with rule-based adaptation
2. Add personality parameters to NPC components
3. Connect adaptation to visible behavior
4. Validate "feels different" through playtesting
```

---

## Anti-Features (Explicitly Avoid)

| Anti-Feature | Why | Instead |
|--------------|-----|---------|
| Excessive grinding | EA players bounce | 10-15 min runs |
| Locked content for money | Trust violation | All earnable |
| Tutorial walls | Friction | Tooltips on demand |
| Mobile-style monetization | Wrong platform | Complete game |
| Fake AI at launch | Trust damage | Either implement or remove |

---

## Feature Dependencies

```
Content Expansion → Game Feel → Platform → Marketing

Biomes + Enemies + Weapons
        ↓
Build Synergy System
        ↓
Visual/Audio Polish
        ↓
Steam Deck Profiling
        ↓
Playtesting + Balance
        ↓
EA Launch
```

---

## MVP Recommendation (v3.0)

**Phase 1 (Content):**
1. 2-3 new biomes with distinct visuals
2. 3-5 enemy variants with biome behaviors
3. 3-5 new weapons with upgrade system
4. 3-4 concrete boss encounters

**Phase 2 (Polish):**
1. Screen shake, hit stop, particles
2. Dynamic audio (weapons, impacts, ambient)
3. UI polish (controller nav, accessibility)
4. Meta-progression expansion

**Phase 3 (Platform):**
1. Steam Deck performance optimization
2. Full Steam Input integration
3. Steamworks validation
4. Hardware testing iteration

---

## Sources

- Hades, Dead Cells, Vampire Survivors analysis (HIGH)
- Steam roguelite category review (MEDIUM)
- Game feel articles and GDC talks (HIGH)
- Existing codebase review (HIGH)
