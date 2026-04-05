# Roadmap: Sci-Fi Rogue Lite

**Created:** 2026-04-04
**Updated:** 2026-04-05
**Milestone:** v2.0 - Full Complete Game
**Granularity:** Coarse (6 phases)
**Coverage:** 94 total requirements mapped

## Phases

- [x] **Phase 1: Core Loop Foundation** - Foundational roguelite loop with procedural levels, combat, and meta-progression
- [x] **Phase 2: AI Differentiators** - Unique AI NPCs, crafting system, and dynamic story events (completed 2026-04-05)
- [ ] **Phase 3: Steam Deck Polish** - Platform optimization and ship-ready polish
- [ ] **Phase 4: 10-Level Campaign + Bosses** - Full level progression, biomes, and boss encounters
- [ ] **Phase 5: Story, NPCs & Legends** - Narrative, characters, dialogues, and world lore
- [ ] **Phase 6: Waves, Challenges, Secrets & Achievements** - Enemy waves, challenge modes, secrets, easter eggs, achievement system

---

## Phase 1: Core Loop Foundation

**Goal:** Establish the foundational roguelite loop that all subsequent features build upon — playable runs with procedural levels, responsive combat, and persistent progression.

**Depends on:** Nothing (first phase)

**Requirements:** LOOP-01 through LOOP-06, PROC-01 through PROC-05, COMB-01 through COMB-06, PROG-01 through PROG-05, VIS-01 through VIS-04, DECK-03, DECK-04 (30 total)

**Success Criteria** (what must be TRUE):

1. **Player can complete a full run** — Start in generated level → fight enemies → collect resources → reach exit (victory) or lose all health (defeat) → return to hub
2. **Levels generate with valid connectivity** — WFC produces playable rooms with no dead ends; each run produces a different layout
3. **Combat feels responsive with clear feedback** — Player can move/attack in 2.5D, enemies have distinct patterns, hits register visually with damage numbers
4. **Progression persists between runs** — Permanent upgrades apply across sessions; new weapons unlock; difficulty scales with progression
5. **Game is playable with keyboard/mouse and Deck controls** — Input works on PC and Steam Deck hardware

**Plans:** [PLAN.md](phases/01-core-loop/PLAN.md) — 3 plans (ProcGen, Combat, Progression)

---

## Phase 2: AI Differentiators

**Goal:** Add the unique features that differentiate this roguelite — AI-adaptive NPCs that learn player behavior, meaningful crafting, and emergent story events.

**Depends on:** Phase 1

**Requirements:** AI-01 through AI-04, CRAFT-01 through CRAFT-04, STORY-01 through STORY-04 (12 total)

**Success Criteria** (what must be TRUE):

1. **NPCs exhibit adaptive behavior** — Enemies change tactics based on player actions, not just fixed patterns
2. **NPCs have personality/variation** — Different NPCs behave differently, not uniformly
3. **Crafting allows meaningful build customization** — Players collect materials, craft weapons/modules, equip them during runs
4. **Dynamic events trigger and respond to player choices** — Story events fire during runs based on player actions, integrate with NPCs
5. **AI NPCs interact with story events** — Adaptive behavior influences and is influenced by story events

**Plans:** 3/3 plans complete

Plans:
- [x] 02-01-PLAN.md — AI-adaptive NPC system (behavior trees + neural network adaptation)
- [x] 02-02-PLAN.md — Crafting system (materials, recipes, UI)
- [x] 02-03-PLAN.md — Dynamic story event system (triggers, persistent flags, NPC integration)

---

## Phase 3: Steam Deck Polish

**Goal:** Optimize for Steam Deck platform and achieve ship-ready polish — pass Steam Deck verification, ensure performance, polish UI.

**Depends on:** Phase 2

**Requirements:** DECK-01, DECK-02 (2 total)

**Success Criteria** (what must be TRUE):

1. **Runs at 30+ FPS on Steam Deck hardware** — Stable frame rate at 1280x800 during gameplay
2. **UI is readable on handheld screen** — Touch targets appropriate, text legible, controller navigation works
3. **Quick resume/save works reliably** — Save system functions correctly; quick resume returns to correct state
4. **Game passes Steam Deck verification** — Meets all Steam Deck compatibility requirements

**Plans:** 2 plans created, 0/2 executed

Plans:
- [ ] 03-01-PLAN.md — Performance monitoring and frame rate limiting
- [ ] 03-02-PLAN.md — UI scaling and controller navigation enhancement

---

## Progress

| Phase | Plans Complete | Status | Completed |
|-------|----------------|--------|-----------|
| 1. Core Loop Foundation | 3/3 | ◆◆◆ Done | 19 scripts |
| 2. AI Differentiators | 3/3 | Complete    | 2026-04-05 |
| 3. Steam Deck Polish | 0/2 | Pending | - |

---

## Phase 6: Waves, Challenges, Secrets & Achievements

**Goal:** Implement endgame systems including progressive enemy waves, endless survival mode, challenge modifiers, achievements, and secret tracking.

**Depends on:** Phase 5

**Requirements:** WAVE-01 through WAVE-05, ACH-01 through ACH-03, SEC-01 (9 total)

**Success Criteria** (what must be TRUE):

1. **Each level has 5 progressive enemy waves** with increasing difficulty and elite spawns
2. **Endless survival mode activates after wave 5 completion** with exponential difficulty scaling
3. **Challenge modifiers are available** to customize run difficulty and rewards
4. **Achievement system tracks progress** and syncs with Steam
5. **Secret discoveries are tracked** without revealing content before discovery

**Plans:** 3 plans created, 0/3 executed

Plans:
- [ ] 06-01-PLAN.md — Wave system implementation
- [ ] 06-02-PLAN.md — Endless mode & challenge modifiers
- [ ] 06-03-PLAN.md — Achievements & secret tracking

---

*Roadmap created: 2026-04-04*
*Updated: 2026-04-05*
*Next: `/gsd-execute-phase 6` to execute endgame phase*