---
phase: 01-core-loop
plan: P3-Progression-Wave3
type: auto
wave: 3
depends_on: [P3-Progression-Wave2]
autonomous: true
files_modified:
  - Assets/Scripts/Progression/RunScaler.cs
  - Assets/Scripts/Progression/SaveManager.cs
  - Assets/Scripts/Progression/HubUI.cs
must_haves:
  - "[ ] RunScaler provides appropriate difficulty progression"
  - "[ ] SaveManager correctly saves and loads meta and checkpoint data"
  - "[ ] HubUI displays upgrade options and allows run initiation"
---

# Plan P3-Progression-Wave3 — Run Scaling + Checkpoint + Hub UI

## Objective
Implement run progression scaling, checkpoint save system, and hub UI for meta-progression.

## Scope
- PROG-03: Run progression (power scaling with runs)
- PROG-04: Meta save (permanent upgrades)
- PROG-05: Checkpoint save (mid-run resume)
- LOOP-05: Post-run hub (upgrade + next run)
- LOOP-06: Victory/defeat flow

## Deliverables
1. Enhanced **RunScaler** — Difficulty/currency scaling based on run count
2. Enhanced **SaveManager** — Meta save (JSON) + checkpoint save
3. Enhanced **HubUI** — Upgrade node display, currency display, start button

## Key Decisions
- Run scaling: Linear + zone breakpoints (difficulty spike zones 3, 6, 9)
- Checkpoint: Save on room entry, resume on death mid-run
- Hub UI: Clear upgrade paths with cost display and start button

---