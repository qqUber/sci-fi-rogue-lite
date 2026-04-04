# Pitfalls Research: Roguelite Game Development

**Project Context:** Unity URP 2.5D roguelite with AI-adaptive NPCs, procedural WFC generation, Steam Deck + PC target, short 10-20 min sessions, meta-progression, indie scope

---

## Combat Balance

**Warning Signs:**
- Early testers consistently die at the same progression point (e.g., zone 3, first boss)
- Player feedback shows "unfair" deaths more than "I made a mistake" deaths
- Damage output vs. enemy health scaling feels linear but game difficulty ramps exponentially
- One weapon/ability dominates all others in player choice data
- Combat encounters feel either trivial or impossible with no middle ground

**Prevention:**
- Implement enemy health/damage curves with explicit breakpoints at each act/zone
- Log every death with context: zone, player build, items held, time alive
- Create "reference builds" representing optimal play to test pacing against
- Introduce additive damage types rather than multiplicative scaling
- Add 2-3 difficulty tiers early in development, not as post-launch feature
- Playtest with players who have never played roguelites (your assumptions are wrong)

**Phase to Address:** Alpha - Combat balance requires iterative data from full runs, not individual encounters

---

## Procedural Generation (WFC-Specific)

**Warning Signs:**
- Generated layouts frequently have unreachable areas or impossible room sequences
- Same "seed types" appear repeatedly (every 5th run feels identical)
- Players memorize optimal paths rather than adapting to each run
- WFC collapse failures requiring restart (dead-end states)
- Room variety drops noticeably in later zones (algorithm favors early patterns)
- Key rooms (shop, boss, treasure) always spawn in same relative positions

**Prevention:**
- Implement "mandatory connectivity" pass after WFC collapse to verify all paths
- Track room distribution metrics per zone and implement bias correction
- Create weighted constraint tables that ensure minimum spacing between room types
- Build a "no dead ends" validation layer that backtracks when needed
- Separate WFC for room layout from deterministic placement for special rooms
- Test with automated "10,000 runs" to catch edge cases invisible in manual playtesting

**Phase to Address:** Alpha - WFC is foundational; early problems cascade into every run

---

## AI Behavior (LangChain/NPC Adaptive)

**Warning Signs:**
- NPCs repeat identical dialogue within single session
- AI responses feel "too correct" - no personality quirks or memorable moments
- Player can exploit AI behavior by repeating same actions
- AI doesn't adapt to player skill level (same difficulty for all)
- Conversation trees branch but don't persist across runs
- NPCs feel isolated from game systems (don't react to player progress)

**Prevention:**
- Implement "personality seeds" that persist across sessions for NPCs
- Add randomness weighting to AI outputs so same input ≠ same output
- Connect AI to game state: NPC comments on player failures, celebrates wins
- Build fallback responses for when AI generates nothing useful
- Create "memory" systems so NPCs reference previous encounters
- Test with adversarial prompts - players trying to break AI responses
- Design minimum viable personality before adding adaptive layers

**Phase to Address:** Alpha/Prototype - AI personality is core identity; retrofitting is harder than building from scratch

---

## Meta-Progression

**Warning Signs:**
- Players optimize for "speed run meta" ignoring most unlocks
- Post-unlock game feels identical to pre-unlock (unlocks are quantity not quality)
- Progression gates feel like busywork rather than meaningful challenge
- Long-term players have nothing left to chase within 20 hours
- New player experience is worse than experienced player (no catch-up)
- Meta-progression makes game "too easy" for veterans

**Prevention:**
- Design at least 3 meta-progression tracks: mechanical (new abilities), narrative (lore/characters), cosmetic (visual variety)
- Implement "challenge unlocks" that gate powerful options behind difficulty
- Create seasonal/content-driven meta goals, not permanent walls
- Build catch-up mechanics: new players get accelerated early progression
- Test with players who don't engage with meta - game should still be fun
- Track unlock engagement rates; if <50% of unlocks are used, cull the rest
- Separate "power" progression from "variety" progression

**Phase to Address:** Beta - Requires full gameplay loops to evaluate; too early and you guess, too late and you can't change

---

## Steam Deck Performance

**Warning Signs:**
- Frame drops during particle effects or many enemies on screen
- Battery dies in under 60 minutes of play
- UI elements too small for handheld screen distances
- Touch controls feel clunky vs. native controller support
- Shader compilation stutters on game start
- Memory pressure causes crashes in later zones (asset leaks)
- No verified badge compatibility with current Steam Deck specs

**Prevention:**
- Profile on actual Steam Deck hardware weekly, not just emulator
- Set frame rate cap at 30fps with option for 60 (handheld vs. docked)
- Implement dynamic resolution scaling for GPU-bound scenarios
- Bake lighting into lightmaps; avoid real-time lighting on mobile GPU
- Design UI with minimum 44pt touch targets at 1280x800
- Test shader compilation on cold boot (first load is slowest)
- Use object pooling for projectiles/enemies to reduce GC pressure
- Target 2GB total build size including assets

**Phase to Address:** Alpha - Performance affects everything; retrofitting is expensive

---

## Run Diversity

**Warning Signs:**
- "First 10 minutes of every run feel identical"
- Player can reach same power level regardless of initial spawn/loot
- Strategic options don't change based on starting class/weapon
- Enemy composition in runs follows predictable patterns
- No emergent moments - runs play out the same way
- Players say "I got a bad roll" more than "I made an interesting choice"

**Prevention:**
- Implement run-specific "constraints" that force different playstyles
- Vary starting resources, not just items (energy, health, keys)
- Design at least one weapon/path that rewards risky play vs. safe play
- Randomize enemy elites and boss variants, not just standard enemies
- Add "mutators" that change rules per run (double damage, no healing, etc.)
- Track build diversity metrics - if >70% runs converge to same builds, problem exists

**Phase to Address:** Alpha - Diversity is the genre's promise; broken promise = broken game

---

## Scope Creep

**Warning Signs:**
- "One more feature" becomes the dominant development pattern
- Original milestone dates slip by 2+ months repeatedly
- Team morale drops as "quick fixes" expand into projects
- Scope document grows faster than feature completion rate
- Leadership can't articulate "what we are NOT building"
- Vertical slice is 30%+ of total scope but only 5% of features

**Prevention:**
- Define explicit "scope freeze" dates with hard deadlines
- Use time-boxing: "we have 2 weeks, what's the smallest thing we can ship?"
- Implement "feature voting" where everything new competes with existing work
- Say no to features that don't serve the core loop explicitly
- Track "features started vs. features finished" ratio - should be >0.7
- Budget 30% of timeline for polish, bugs, and the unexpected

**Phase to Address:** Pre-production - Scope is set before code is written; retrofitting discipline is harder

---

## Early Playtesting

**Warning Signs:**
- Playtesters are friends/family (bias toward positive feedback)
- Feedback is "I like it" without actionable specifics
- No structured feedback collection - just "what did you think?"
- Testing only happens after major milestones, not continuously
- Player behavior shows confusion about core mechanics but no one reports it
- Playtest metrics (time to first kill, deaths per run) are not tracked

**Prevention:**
- Recruit playtesters from target audience (roguelite players, not your network)
- Use structured feedback: "Rate difficulty 1-10" + "What would you change?"
- Playtest every 2 weeks minimum, not just milestone gates
- Observe players without helping - watch where they get stuck
- Collect telemetry: death locations, item pickups, run completion rates
- Test with "naive" players who don't know game design jargon
- Run closed beta with incentive (your game + survey compensation)

**Phase to Address:** Alpha - Playtesting is a process, not an event; start early, iterate often

---

## Phase Mapping Summary

| Pitfall | Detection Complexity | Prevention Difficulty | Impact if Ignored |
|---------|---------------------|----------------------|------------------|
| Combat Balance | Medium | High | Rewrites required |
| WFC Generation | High | High | Core loop broken |
| AI Behavior | Low | Medium | Brand identity fails |
| Meta-Progression | Medium | Medium | Player retention fails |
| Steam Deck Perf | Low | Medium | Platform invalid |
| Run Diversity | Low | High | Genre promise broken |
| Scope Creep | Low | Low | Project never ships |
| Playtesting | Low | Low | Wrong game shipped |

### Priority Order for Limited Team

1. **Alpha Priority:** Combat Balance + WFC + Run Diversity (core loop is everything)
2. **Ongoing:** Scope Creep + Playtesting (process discipline)
3. **Beta Priority:** Meta-Progression + Steam Deck Performance (ship criteria)
4. **Post-MVP:** AI Behavior polish (can ship minimal, improve later)

---

## Sources

- Reddit r/gamedesign discussions on roguelite balance and diversity
- GDC talks on procedural generation failures
- Unity documentation on URP performance optimization
- Steam Community discussions on meta-progression fatigue
- Indie dev postmortems on scope creep (various 2024-2025)