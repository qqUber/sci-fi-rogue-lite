# Research Summary: v3.0 Early Access Preparation

**Project:** Sci-Fi Rogue Lite
**Domain:** 2.5D Sci-Fi Roguelite (Unity URP)
**Researched:** 2026-04-06
**Confidence:** HIGH (verified market patterns, confirmed codebase state)

## Executive Summary

v2.0 delivered a complete roguelite foundation: 3 biomes, 3 enemy archetypes, 3 weapon types, bosses, NPCs, crafting, story, wave mode, achievements. v3.0 must transform this prototype into an Early Access product that attracts wishlists, retains players, and funds continued development.

The transition from "complete game" to "EA-ready game" requires focused effort on: (1) **content expansion** to justify purchase, (2) **game feel polish** that separates memorable games from forgettable ones, (3) **Steam Deck verification** for the primary platform, and (4) **EA marketing assets** that convert browsers to wishlists.

**Key insight from market analysis:** Successful roguelite EAs don't launch with maximum content—they launch with *compelling, polished core* and demonstrate *content roadmap velocity*. Players buy roguelites on EA for the *promise* of content expansion, not just existing content.

## Key Findings

### Current State Assessment

| System | Status | v3.0 Priority |
|--------|--------|---------------|
| WFC Generation | 3 biomes, 5 rooms each | Expand to 6-8 biomes, 8+ rooms |
| Combat | 3 weapon types, 3 enemy archetypes | Add 2-3 weapons, 5+ enemy types |
| Bosses | Base class with phases | Add 3-4 unique boss encounters |
| AI NPCs | Mock neural network | Replace with functional behavior trees |
| Crafting | Basic system | Expand recipes, add recipe discovery |
| UI/UX | Functional | Add screen shake, hit stop, juice |
| Steam Deck | Basic optimizer | Full verification, performance fixes |

### EA Market Reality

Successful roguelite EAs (Hades, Vampire Survivors, Dead Cells) launched with:
- **Minimum 3-5 hours of unique runs** (not 20-minute prototype)
- **Clear visual identity** (every successful roguelite has distinctive art)
- **Game feel that sells combat** (screen shake, hit stop, particle feedback)
- **At least one "that's cool" moment per run** (satisfying ability synergy)

**Anti-patterns that kill roguelite EAs:**
- Too much content but unpolished (players bounce)
- No build synergy (combat feels same on every run)
- Repetitive visual/audio feedback (no juice)
- Missing Steam Deck optimization (platform audience ignored)

## Implications for Roadmap

### Recommended Phase Structure (12-month MVP)

```
Phase 1: Content Expansion (Months 1-4)
  └─ 2-3 biomes, 5+ enemies, 3+ bosses, new weapons
  
Phase 2: Game Feel & Polish (Months 5-7)
  └─ Combat feedback, UI polish, audio, visual effects
  
Phase 3: Steam Deck Verification (Months 8-9)
  └─ Performance optimization, hardware testing, controls
  
Phase 4: EA Launch Preparation (Months 10-12)
  └─ Steam page, trailer, marketing, soft launch
```

### Phase Ordering Rationale

1. **Content first** — Players need variety before they need polish. Polish without content = polished prototype.
2. **Game feel second** — Combat satisfaction is the core hook. Polish it once content is stable.
3. **Platform third** — Steam Deck verification requires stable build to measure accurately.
4. **Marketing last** — Cannot market what isn't ready. EA page needs functional game.

### Research Flags for Phases

| Phase | Likely Pitfall | Mitigation |
|-------|---------------|------------|
| Content | Scope creep | Fixed biome/enemy counts per sprint |
| Polish | Over-polish early content | Content locked before polish begins |
| Steam Deck | "Good enough" testing | Minimum 3 hardware iterations required |
| EA Prep | Bad trailer/page | Playtest before capture; A/B test page |

## Confidence Assessment

| Area | Confidence | Notes |
|------|------------|-------|
| Stack | HIGH | Unity 6.x LTS, existing codebase foundations solid |
| Content Scope | HIGH | Industry benchmarks well-documented |
| Game Feel | MEDIUM | Requires playtesting to validate polish decisions |
| Steam Deck | HIGH | Clear optimization patterns exist |
| Marketing | MEDIUM | EA page/trailer best practices known, execution TBD |

## Gaps to Address

- **Playtesting feedback** — No external testers yet. Critical for polish phase.
- **Art direction validation** — Distinctive visual identity not confirmed. Could affect marketing.
- **AI NPC depth** — Current mock implementation needs functional replacement.
- **Balance tuning** — Cannot evaluate meta-progression until full content exists.

---

*Research completed: 2026-04-06*
*Ready for roadmap: yes*
