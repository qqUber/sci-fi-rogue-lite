# Phase 2: Game Feel Polish - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-04-06
**Phase:** 02-game-feel-polish
**Areas discussed:** Screen shake, Hit stop, Damage numbers, VFX pools, Audio variance, Aim assist, Tutorial, Meta-progression, Haptics, UI sounds

---

## Screen Shake Intensity

| Option | Description | Selected |
|--------|-------------|----------|
| Subtle | 0.1-0.2 for hits, 0.3-0.5 for boss attacks. Good for Deck performance | ✓ |
| Pronounced | 0.2-0.4 for hits, 0.5-0.8 for boss attacks. Stronger feedback | |
| Configurable per weapon | Per-event configuration in ScriptableObjects. Maximum flexibility | |

**User's choice:** Subtle (Recommended)
**Notes:** CameraFollow exists but has no shake support — needs extension

---

## Hit Stop Duration

| Option | Description | Selected |
|--------|-------------|----------|
| Standard | 2 frames regular, 4 criticals, 6 boss kills. Good rhythm | ✓ |
| Minimal | 1 frame regular, 2 criticals, 3 boss kills. Faster combat | |
| Dramatic | 4 frames regular, 6 criticals, 8 boss kills. Very dramatic | |

**User's choice:** Standard (Recommended)
**Notes:** Affects combat rhythm significantly, standard provides good feel without sluggishness

---

## Damage Number Style

| Option | Description | Selected |
|--------|-------------|----------|
| Color-coded | White normal, yellow crits, red weakness. Size scales with damage | ✓ |
| Uniform white | All white, size scales with damage. Simpler visual | |
| Animated with combos | Color-coded + pop-in animation + combo counter. Higher Deck cost | |

**User's choice:** Color-coded (Recommended)
**Notes:** Provides information density without excessive visual complexity

---

## VFX Pool Sizing

| Option | Description | Selected |
|--------|-------------|----------|
| Fixed pool sizes | Pre-warm 20 hit, 10 explosion, 10 status. Predictable memory | ✓ |
| Per-biome scaling | Pool sizes scale with biome particle budget (40-50 max) | |
| Dynamic growth | Start small, grow as needed up to max. Unpredictable allocations | |

**User's choice:** Fixed pool sizes (Recommended)
**Notes:** Steam Deck performance critical — predictable memory usage preferred

---

## Audio Variance

| Option | Description | Selected |
|--------|-------------|----------|
| Subtle variance | Pitch ±5%, volume ±10% per hit. Subtle variation | ✓ |
| Pronounced variance | Pitch ±10%, volume ±20%. More dynamic | |
| No variance | Same sound every time. Consistent but repetitive | |

**User's choice:** Subtle variance (Recommended)
**Notes:** AudioManager exists, needs variance extension

---

## Aim Assist

| Option | Description | Selected |
|--------|-------------|----------|
| Soft magnetism | 30° cone, magnetism to nearest enemy. Toggleable | ✓ |
| Strong snap | Stronger snap, auto-rotates toward enemy. More accessible | |
| None | Pure skill-based aiming | |

**User's choice:** Soft magnetism (Recommended)
**Notes:** Balance between accessibility and skill expression

---

## Tutorial System

| Option | Description | Selected |
|--------|-------------|----------|
| First-time only | Hints appear once per mechanic, stored in prefs | ✓ |
| Per-run reminders | Hints appear every run until dismissed | |
| No tutorial | Rely on external documentation | |

**User's choice:** First-time-only (Recommended)
**Notes:** Non-intrusive onboarding, respects player intelligence

---

## Meta-Progression

| Option | Description | Selected |
|--------|-------------|----------|
| Discovery-based | Unlock permanently after first pickup. No grind | ✓ |
| Currency-based | Collect currency across runs to unlock | |
| Challenge-based | Complete challenges to unlock. Skill-based | |

**User's choice:** Discovery-based (Recommended)
**Notes:** Aligns with Phase 1 decision D-13 (all content unlocked by default)

---

## Haptic Feedback

| Option | Description | Selected |
|--------|-------------|----------|
| Combat-only | Light hits, medium criticals, heavy boss. Subtle | ✓ |
| Full integration | Combat + UI navigation + inventory. Full Deck | |
| None | Visual/audio only | |

**User's choice:** Combat-only (Recommended)
**Notes:** Steam Deck specific, use Steam Input API

---

## UI Sounds

| Option | Description | Selected |
|--------|-------------|----------|
| Minimal | Subtle clicks for navigation, confirm for actions | ✓ |
| Full suite | Distinct sounds for every UI element and state | |
| None | Silent menus | |

**User's choice:** Minimal (Recommended)
**Notes:** Non-intrusive but satisfying feedback

---

## the agent's Discretion

- Exact shake curves and falloff
- Damage number font and animation details
- Specific pool warming timing
- Tutorial hint content and triggers
- Save file format for unlocks

## Deferred Ideas

None — discussion stayed within phase scope.
