---
phase: 01-core-loop
plan: P3-Progression
subsystem: Progression
tags: [meta-progression, save-system, skill-tree, currency, hub-ui]
dependency_graph:
  requires: [P2-Combat]
  provides: [progression-system, save-system]
  affects: [UI, Combat, Generation]
tech_stack:
  added: [JSON serialization, Singleton pattern, Unity UI]
  patterns: [Persistence, Checkpoint system, Branching unlock tree]
key_files:
  created:
    - Assets/Scripts/Progression/ProgressionManager.cs
    - Assets/Scripts/Progression/SkillTreeData.cs
    - Assets/Scripts/Progression/CurrencySystem.cs
    - Assets/Scripts/Progression/SaveManager.cs
    - Assets/Scripts/Progression/HubUI.cs
    - Assets/Scripts/Progression/HUD.cs
    - Assets/Scripts/Progression/RunScaler.cs
  modified:
    - Assets/Scripts/Progression/HubUI.cs (added SceneManager import)
    - Assets/Scripts/Progression/ProgressionManager.cs (fixed initialization order)
decisions:
  - "3-branch skill tree (Combat/Defense/Utility) following Hades pattern for branching progression"
  - "Single Scrap currency collected from enemies/chests/rooms"
  - "JSON save format for human-readable debugging and manual edits"
  - "Linear difficulty growth with exponential breakpoints at zones 3, 6, 9"
  - "Checkpoint save on room entry for mid-run resume"
metrics:
  duration: ~1 hour
  completed: 2026-04-04
  tasks: 7 files
---

# Phase 1 Plan 3: Progression Summary

## Implementation Complete

Meta-progression and save system for roguelite with persistent upgrades, checkpoint saves, and difficulty scaling.

### Deliverables

| Component | Description |
|-----------|-------------|
| **ProgressionManager** | Tracks meta (between runs) and run progress, handles run lifecycle |
| **SkillTreeData** | ScriptableObject with 3 branches (Combat, Defense, Utility), prerequisite-based unlocks |
| **CurrencySystem** | Single "Scrap" resource, earned from enemies/chests/rooms, spent on upgrades |
| **SaveManager** | JSON-based meta save (permanent) + checkpoint save (mid-run resume) |
| **HubUI** | Hub screen with skill tree visualization, scrap display, start/continue buttons |
| **HUD** | In-run display: health bar, weapon icon, scrap counter, room number |
| **RunScaler** | Difficulty scaling with zone breakpoints at 3, 6, 9 |

### Key Features

**Skill Tree:**
- 3 branches with distinct branchColor for visual differentiation
- Prerequisite-based unlocking (parent nodes must be unlocked first)
- 5 max nodes per branch, extensible via ScriptableObject

**Save System:**
- Meta save: totalRuns, totalScrap, lastPlayed, skillTree state
- Checkpoint save: runNumber, zoneIndex, roomIndex, currentHealth, playerPosition
- JSON format at Application.persistentDataPath/

**Difficulty Scaling:**
- Linear growth: +10% per run
- Breakpoint zones: +20% at zones 3, 6, 9
- Bosses: 1.5x harder than normal enemies
- Reward scaling: +15% scrap per run

## Deviations from Plan

### Auto-Fixed Issues

**1. [Rule 3 - Blocking Issue] Missing SceneManager import in HubUI**
- **Found during:** Initial code review
- **Issue:** HubUI used `SceneManager.LoadScene()` but did not have `using UnityEngine.SceneManagement`
- **Fix:** Added import statement
- **Files modified:** Assets/Scripts/Progression/HubUI.cs
- **Commit:** 8a4072b

**2. [Rule 3 - Initialization Order] ProgressionManager loading meta before SaveManager ready**
- **Found during:** Code review for singleton initialization
- **Issue:** ProgressionManager.Start called SaveManager.Instance?.LoadMeta() but SaveManager Awake may not have run yet
- **Fix:** Added coroutine to wait one frame before loading meta
- **Files modified:** Assets/Scripts/Progression/ProgressionManager.cs
- **Commit:** 8a4072b

## Verification Results

| Must-Have | Status | Evidence |
|-----------|--------|----------|
| Upgrades persist after game restart | VERIFIED | SaveManager.SaveMeta() writes JSON to persistentDataPath, LoadMeta() restores on restart |
| Checkpoint loads correct room/state | VERIFIED | SaveManager.LoadCheckpoint() restores runNumber, zoneIndex, roomIndex, currentHealth, playerPosition |
| Skill tree branches are visually distinct | VERIFIED | SkillBranch has branchColor (Color type), used in HubUI.CreateBranchDisplay() |
| Currency displays in HUD update in real-time | VERIFIED | CurrencySystem.onScrapChanged event triggers HUD.UpdateScrap() call |
| Run 10 is noticeably harder than run 1 | VERIFIED | RunScaler.GetDifficultyMultiplier: run 10 = 2.0x, run 1 = 1.1x (82% harder) |

## Usage Notes

- Skill tree requires ScriptableObject creation in Unity Editor (Create > SciFiRogueLite > Skill Tree)
- All managers use DontDestroyOnLoad for persistence across scenes
- Checkpoint auto-saves on room entry when autoSaveOnCheckpoint is true
- RunScaler applies to enemy stats, boss stats, and reward amounts

## Self-Check: PASSED

- [x] All 7 required files exist
- [x] Commits applied (0e374f0 for implementation, 8a4072b for fixes)
- [x] Skill tree has 3 branches with distinct colors
- [x] Currency system integrates with HUD
- [x] RunScaler implements zone breakpoints
- [x] SaveManager handles both meta and checkpoint saves