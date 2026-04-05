---
phase: 01-core-loop
plan: P3-Progression-Wave2
type: auto
wave: 2
depends_on: [P3-Progression, P2-Combat-Wave2]
autonomous: true
files_modified:
  - Assets/Scripts/Progression/SkillTreeData.cs
  - Assets/Scripts/Progression/CurrencySystem.cs
  - Assets/Scripts/Progression/HubUI.cs
  - Assets/Scripts/Progression/HUD.cs
must_haves:
  - "[ ] Skill tree shows branching paths with visual distinction"
  - "[ ] Currency system tracks scrap collection and spending"
  - "[ ] HUD displays health, weapon, and currency in real-time"
  - "[ ] HubUI allows upgrade selection and run initiation"
---

# Plan P3-Progression-Wave2 — Skill Tree + Currency + HUD

## Objective
Implement skill tree, currency system, and HUD elements for progression system.

## Scope
- PROG-01: Skill tree structure (branching unlock paths)
- PROG-02: Currency and economy
- VIS-01: Skill tree UI visualization
- VIS-02: HUD elements (health, weapon, currency)

## Deliverables
1. Enhanced **SkillTreeData** — Branching upgrade structure
2. Enhanced **CurrencySystem** — Single resource type
3. Enhanced **HubUI** — Upgrade node display, currency display, start button
4. Enhanced **HUD** — Health bar, weapon icon, currency counter

## Key Decisions
- Skill tree: 3 branches (Combat, Defense, Utility) — Hades pattern
- Currency: "Scrap" — single type, collected from enemies/chests

---