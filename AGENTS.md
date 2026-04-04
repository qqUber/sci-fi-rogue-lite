# AGENTS.md — Sci-Fi Rogue Lite

Project-specific instructions for GSD workflow agents.

## Project Context

**Project:** Sci-Fi Rogue Lite
**Type:** 2.5D Roguelite Game (Unity URP)
**Target:** Steam Deck + PC
**Core Value:** Tight, replayable combat runs with meaningful progression — every run should feel different due to AI-adaptive enemies, procedural worlds, and emergent story events.

## Workflow Settings

- **Mode:** YOLO (auto-approve)
- **Granularity:** Coarse (3 phases)
- **Parallelization:** Independent plans run simultaneously
- **Commit docs:** Yes
- **Research:** Before each phase planning
- **Plan Check:** Verify plans achieve goals
- **Verifier:** Confirm deliverables match requirements

## Key Constraints

1. **Platform:** Steam Deck + PC only (no mobile)
2. **Sessions:** 10-20 minute runs
3. **Performance:** 60fps target, 30fps minimum on Deck
4. **AI:** ML inference on Deck, training offline
5. **Scope:** Indie — prioritize core loop over features

## Important Files

| File | Purpose |
|------|---------|
| `.planning/PROJECT.md` | Project context and value |
| `.planning/REQUIREMENTS.md` | v1 requirements (47 items) |
| `.planning/ROADMAP.md` | 3-phase execution plan |
| `.planning/STATE.md` | Current project state |
| `.planning/research/SUMMARY.md` | Research findings |

## Research Key Findings

- **Engine:** Unity 6.3 LTS + URP
- **AI:** Unity ML-Agents + PyTorch (inference on Deck)
- **Procedural:** WFC + Noise hybrid
- **Key pitfalls:** Combat balance (#1 rewrite), WFC connectivity, Steam Deck profiling

## Phase Structure

| Phase | Focus | Requirements |
|-------|-------|-------------|
| 1 | Core Loop Foundation | 30 reqs |
| 2 | AI Differentiators | 12 reqs |
| 3 | Steam Deck Polish | 2 reqs |

## Critical Notes for Agents

- **Combat balance** is the most common roguelite failure — implement scaling curves early
- **WFC** must have connectivity validation — dead ends kill replayability
- **Steam Deck** profiling required weekly on actual hardware
- **AI behavior** must have personality seeds — "too correct" feels robotic
- **Session length** is a feature — target 10-20 min runs

## Next Step

Run `/gsd-discuss-phase 1` to plan the core loop foundation phase.