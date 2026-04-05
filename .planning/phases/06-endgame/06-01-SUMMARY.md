---
phase: 06-endgame
plan: 01
subsystem: Waves
tags: [wave-system, combat-progression, endgame]
dependency_graph:
  requires:
    - EnemyManager
    - DifficultyManager
  provides:
    - WaveManager
    - WaveSpawner
  affects:
    - Enemy spawning
    - HUD display
tech_stack:
  - Unity C#
  - ScriptableObject
  - Coroutines
key_files:
  created:
    - Assets/Scripts/Waves/WaveConfig.cs
    - Assets/Scripts/Waves/WaveManager.cs
    - Assets/Scripts/Waves/WaveSpawner.cs
    - Assets/Scripts/Waves/WaveHUDIndicator.cs
  modified: []
decisions:
  - "WaveConfig uses ScriptableObject for easy editor configuration"
  - "Hybrid wave system: fixed 5 waves for standard progression"
  - "Emergency events: 10% chance per wave with 2x enemies and rewards"
  - "Difficulty scales: 15% per wave + level difficulty from DifficultyManager"
metrics:
  duration: ~5 minutes
  completed_date: 2026-04-05
---

# Phase 6 Plan 1: Progressive Enemy Wave System

## Summary

Implemented complete wave system for endgame content with 5 progressive waves per level, difficulty scaling, elite enemies, and HUD indicator.

## What Was Built

### WaveConfig.cs
- ScriptableObject for wave configuration
- Default 5-wave definitions with enemy counts per wave
- Emergency event settings (10% chance, 2x multiplier)
- Grace period configuration (3 seconds)

### WaveManager.cs
- Singleton state management
- Wave progression through all 5 states
- Integration with DifficultyManager for level scaling
- Emergency event trigger logic
- Events for UI updates

### WaveSpawner.cs
- Coordinates with EnemyManager for spawning
- 0.3-0.8s variable spawn intervals
- Elite enemy marking (1.5x stats, visual scaling)
- Performance cap (30 enemies per wave max)
- Fisher-Yates shuffle for spawn variety

### WaveHUDIndicator.cs
- Real-time wave number display
- Enemies remaining counter
- Progress bar with color coding
- Countdown timer during grace periods
- Emergency event warning with pulsing effect

## Wave Definitions

| Wave | Base Enemies | Elite | Difficulty Bonus |
|------|-------------|-------|-------------------|
| 1 | 3 (2 Fast, 1 Slow) | 0 | +0% |
| 2 | 5 (2 Fast, 2 Slow, 1 Ranged) | 0 | +15% |
| 3 | 4 (2 Fast, 1 Slow, 1 Ranged) | 1 Fast | +30% |
| 4 | 6 (3 Fast, 2 Slow, 1 Ranged) | 1 Slow | +45% |
| 5 | 5 (2 Fast, 2 Slow, 1 Ranged) | 2 (1 Fast, 1 Ranged) | +60% |

## Integration

- **EnemyManager**: Uses `SpawnEnemy()` and `SpawnEnemyRandom()` methods
- **DifficultyManager**: Uses `GetDifficultyForLevel()` for level scaling
- **HUD**: Events trigger UI updates

## Deviations from Plan

None - plan executed exactly as written.

## Verification

- All 4 wave scripts compile successfully
- Wave system integrates with existing EnemyManager and DifficultyManager
- Default WaveConfig auto-created if none assigned

## Commits

- `2345cdc`: feat(06-01): implement progressive enemy wave system

## Threat Flags

| Flag | File | Description |
|------|------|-------------|
| none | - | No new security surface introduced |

## Known Stubs

None.
