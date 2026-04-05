---
phase: 01-core-loop
plan: P3-Progression
type: auto
wave: 1
depends_on: [P2-Combat]
autonomous: true
files_modified:
  - Assets/Scripts/Progression/ProgressionManager.cs
  - Assets/Scripts/Progression/SkillTreeData.cs
  - Assets/Scripts/Progression/CurrencySystem.cs
  - Assets/Scripts/Progression/SaveManager.cs
  - Assets/Scripts/Progression/HubUI.cs
  - Assets/Scripts/Progression/HUD.cs
  - Assets/Scripts/Progression/RunScaler.cs
must_haves:
  - "[ ] Upgrades persist after game restart"
  - "[ ] Checkpoint loads correct room/state"
  - "[ ] Skill tree branches are visually distinct"
  - "[ ] Currency displays in HUD update in real-time"
  - "[ ] Run 10 is noticeably harder than run 1"
---

# Plan P3-Progression — Meta-Progression and Save

## Objective
Implement persistent progression with branching skill tree, single currency, and meta+checkpoint save system.

## Scope
- PROG-01: Skill tree structure (branching unlock paths)
- PROG-02: Currency and economy
- PROG-03: Run progression (power scaling with runs)
- PROG-04: Meta save (permanent upgrades)
- PROG-05: Checkpoint save (mid-run resume)
- VIS-01: Skill tree UI visualization
- VIS-02: HUD elements (health, weapon, currency)
- VIS-03: Damage number styling
- VIS-04: Pixel art aesthetic guidelines
- DECK-04: Deck UI scaling
- LOOP-05: Post-run hub (upgrade + next run)
- LOOP-06: Victory/defeat flow

## Deliverables
1. **ProgressionManager** — Tracks meta + run progress
2. **SkillTreeData** — Branching upgrade structure
3. **CurrencySystem** — Single resource type
4. **SaveManager** — Meta save (JSON) + checkpoint save
5. **HubUI** — Upgrade node display, currency display, start button
6. **HUD** — Health bar, weapon icon, currency counter
7. **RunScaler** — Difficulty/currency scaling based on run count

## Key Decisions
- Skill tree: 3 branches (Combat, Defense, Utility) — Hades pattern
- Currency: "Scrap" — single type, collected from enemies/chests
- Save format: JSON — human-readable for debugging
- Run scaling: Linear + zone breakpoints (difficulty spike zones 3, 6, 9)
- Checkpoint: Save on room entry, resume on death mid-run

## Verification
- [ ] Upgrades persist after game restart
- [ ] Checkpoint loads correct room/state
- [ ] Skill tree branches are visually distinct
- [ ] Currency displays in HUD update in real-time
- [ ] Run 10 is noticeably harder than run 1

---