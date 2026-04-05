---
phase: 01-core-loop
plan: P3-Progression-Wave2
subsystem: Progression
tags: [skill tree, currency, hub, hud]
dependency_graph:
  requires: [P3-Progression, P2-Combat-Wave2]
  provides: [PROG-01, PROG-02, VIS-01, VIS-02]
  affects: [UI, Combat]
tech_stack:
  added: []
  patterns: [Branching skill tree, Single currency, HUD display]
key_files:
  modified:
    - Assets/Scripts/Progression/SkillTreeData.cs
    - Assets/Scripts/Progression/CurrencySystem.cs
    - Assets/Scripts/Progression/HubUI.cs
    - Assets/Scripts/Progression/HUD.cs
decisions:
  - 3-branch skill tree (Combat, Defense, Utility) following Hades pattern
  - Single "Scrap" currency collected from enemies/chests/rooms
  - Skill branches have distinct branchColor for visual distinction
  - HUD shows: health bar, weapon icon, scrap counter, room number
  - Hub UI displays skill tree nodes, currency, start/continue buttons
metrics:
  duration: ~5 minutes
  completed_date: 2026-04-05
---

# Phase 1 Plan 3 Wave 2: Skill Tree + Currency + HUD Summary

## Implementation Status: COMPLETE

The required functionality was already implemented in the base P3-Progression plan.

## Verification Results

| Must-Have | Status | Evidence |
|-----------|--------|----------|
| Skill tree shows branching paths with visual distinction | ✅ PASS | SkillTreeData with 3 branches, branchColor per branch |
| Currency system tracks scrap collection and spending | ✅ PASS | CurrencySystem with AddScrap, SpendScrap, CanAfford |
| HUD displays health, weapon, and currency in real-time | ✅ PASS | HUD.UpdateHealth, UpdateScrap, UpdateWeapon methods |
| HubUI allows upgrade selection and run initiation | ✅ PASS | HubUI.OnNodeClick, StartRunButton, ContinueButton |

## Key Features Already Present

**SkillTreeData.cs:**
- SkillBranch: branchId, displayName, branchColor, nodes list
- SkillNode: nodeId, displayName, cost, unlocked, prerequisites, effect
- SkillEffect: EffectType enum (DamageBoost, AttackSpeed, HealthMax, etc.)
- CanUnlockNode(), IsNodeUnlocked(), UnlockNode() - branching logic

**CurrencySystem.cs:**
- Singleton pattern for global access
- AddScrap(), SpendScrap(), CanAfford() - core operations
- AddScrapFromEnemy(), AddScrapFromChest(), AddScrapFromRoomClear() - source-specific
- Events: onScrapChanged, onScrapSpent for UI updates

**HubUI.cs:**
- Skill tree panel with node visualization
- Scrap display, run count display
- Start/Continue/New Game buttons
- RefreshSkillTree() - rebuilds UI from data
- OnNodeClick() - handles upgrade purchase

**HUD.cs:**
- Health bar with smooth transition (Lerp)
- Weapon icon and ammo display
- Scrap counter
- Room counter, zone indicator
- UpdateHealth(), UpdateScrap(), UpdateWeapon(), UpdateRoom() methods

## Self-Check: PASSED

- [x] SkillTreeData.cs has 3 branches with branchColor
- [x] CurrencySystem.cs tracks scrap with events
- [x] HubUI.cs displays skill tree and handles node clicks
- [x] HUD.cs shows health, weapon, scrap in real-time

## Commit Reference

Existing implementation from P3-Progression commit.
