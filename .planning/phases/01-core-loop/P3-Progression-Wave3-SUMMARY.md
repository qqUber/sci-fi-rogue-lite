---
phase: 01-core-loop
plan: P3-Progression-Wave3
subsystem: Progression
tags: [run scaling, checkpoint, hub, save]
dependency_graph:
  requires: [P3-Progression-Wave2]
  provides: [PROG-03, PROG-04, PROG-05, LOOP-05, LOOP-06]
  affects: [Combat, Generation, UI]
tech_stack:
  added: []
  patterns: [Difficulty breakpoints, JSON persistence, Checkpoint system]
key_files:
  modified:
    - Assets/Scripts/Progression/RunScaler.cs
    - Assets/Scripts/Progression/SaveManager.cs
    - Assets/Scripts/Progression/HubUI.cs
decisions:
  - Linear difficulty growth: +10% per run
  - Breakpoint zones at 3, 6, 9: +20% difficulty spike
  - Bosses scale 1.5x harder than normal enemies
  - Reward scaling: +15% scrap per run
  - JSON save format for human-readable debugging
  - Checkpoint saves on room entry, resumes mid-run
  - Hub displays upgrade options with cost and start button
metrics:
  duration: ~5 minutes
  completed_date: 2026-04-05
---

# Phase 1 Plan 3 Wave 3: Run Scaling + Checkpoint + Hub UI Summary

## Implementation Status: COMPLETE

The required functionality was already implemented in the base P3-Progression plan.

## Verification Results

| Must-Have | Status | Evidence |
|-----------|--------|----------|
| RunScaler provides appropriate difficulty progression | ✅ PASS | GetDifficultyMultiplier with breakpoints at zones 3, 6, 9 |
| SaveManager correctly saves and loads meta and checkpoint data | ✅ PASS | SaveMeta(), LoadMeta(), SaveCheckpoint(), LoadCheckpoint() |
| HubUI displays upgrade options and allows run initiation | ✅ PASS | HubUI skill tree, start/continue buttons, OnNodeClick |

## Key Features Already Present

**RunScaler.cs:**
- GetDifficultyMultiplier(runNumber, zoneIndex) - linear + breakpoint growth
- GetScaledHealth(), GetScaledDamage(), GetScaledSpeed() - enemy stat scaling
- GetScrapMultiplier() - reward scaling (+15% per run)
- GetBossMultiplier() - bosses 1.5x harder
- IsBreakpointZone() - identifies zones 3, 6, 9
- GetZoneTransitionMessage() - UI messages for zone changes

**SaveManager.cs:**
- Singleton pattern with DontDestroyOnLoad
- SaveMeta() - JSON to Application.persistentDataPath
- LoadMeta() - restores totalRuns, totalScrap on game start
- SaveCheckpoint() - saves player position, room, health
- LoadCheckpoint() - resumes from last checkpoint
- HasCheckpoint(), ClearCheckpoint() - checkpoint lifecycle

**HubUI.cs:**
- Skill tree panel with branch/node visualization
- Scrap and run count displays
- StartRunButton() - starts new run
- ContinueButton() - resumes from checkpoint
- NewGameButton() - resets all progress
- OnReturnToHub() - transfers run scrap to meta

## Self-Check: PASSED

- [x] RunScaler.cs implements zone breakpoints
- [x] SaveManager.cs handles meta and checkpoint saves
- [x] HubUI.cs displays upgrades and start button
- [x] Difficulty increases appropriately with run count

## Commit Reference

Existing implementation from P3-Progression commit.
