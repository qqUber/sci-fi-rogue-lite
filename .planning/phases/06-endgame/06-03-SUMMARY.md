---
phase: 06-endgame
plan: 03
subsystem: Achievements, Secrets, UI
tags: [achievements, steam, secrets, persistence, ui]
dependency_graph:
  requires: [06-01, 06-02]
  provides: [ACH-01, ACH-02, ACH-03, SEC-01]
  affects: [SaveManager, SteamManager, WaveManager, EventManager]
tech_stack:
  added: [AchievementSystem, AchievementDefinitions, SecretTracker, AchievementPopup]
  patterns: [Singleton, Event Subscription, Queue-based UI]
key_files:
  created:
    - Assets/Scripts/Achievements/AchievementDefinitions.cs
    - Assets/Scripts/Secrets/SecretTracker.cs
    - Assets/Scripts/UI/AchievementPopup.cs
    - Tests/AchievementSystemTests.cs
  modified:
    - Assets/Scripts/Achievements/AchievementSystem.cs
    - Assets/Scripts/Progression/SaveManager.cs
    - Assets/Scripts/Waves/WaveManager.cs
decisions:
  - D-06-03-01: Used event-driven achievement triggers instead of polling
  - D-06-03-02: Secrets hidden until discovered using partial data masking
  - D-06-03-03: Popup queue with max 3 visible prevents UI flooding
---

# Phase 6 Plan 3: Achievement System & Secret Tracking Summary

**Objective:** Implement achievement system, Steam integration, and secret tracking for metagame rewards and discovery incentives.

## Implementation

### Task 1: Achievement System (TDD)
**Status:** Complete

Created AchievementSystem singleton with:
- 12 base achievements covering wave completion, endless milestones, challenges, secrets, and special achievements
- Event subscriptions to WaveManager, ProgressionManager, and SecretTracker
- Steam API integration hooks via SteamManager
- Persistent state via SaveManager

**Key achievements implemented:**
| ID | Name | Trigger |
|----|------|---------|
| WAVE_COMPLETE_1 | Wave Master | Wave complete |
| WAVE_COMPLETE_5 | Wave Champion | Complete 5 waves |
| ENDLESS_5 | Survivor | Endless wave 5 |
| ENDLESS_10 | Endurance | Endless wave 10 |
| CHALLENGE_COMPLETE | Challenger | Challenge mode |
| SECRETS_ALL | Explorer | All secrets found |
| FIRST_WIN | First Victory | Run complete |
| BOSS_KILL | Boss Slayer | Boss defeated |
| NO_DAMAGE | Perfect | No damage run |
| SPEED_RUN | Speed Demon | Under 5 min |
| NO_UPGRADES | Hardcore | No upgrades used |
| RUNS_10 | Veteran | 10 total runs |

### Task 2: Secret Tracking System
**Status:** Complete

Created SecretTracker with:
- 5 initial secrets with hidden names/descriptions until discovered
- Discovery triggers: biome visits, enemy defeats, item usage, location discovery
- Partial progress hints for undiscovered secrets
- Persistence via SaveManager

**Secrets defined:**
| ID | Trigger | Hint |
|----|---------|------|
| SECRET_BIOME | VISIT_ALL_BIOMES | Visit all biome types |
| SECRET_ENEMY | DEFEAT_ENEMY_TYPE | Defeat special enemy |
| SECRET_ITEM | USE_ITEM | Craft specific combination |
| SECRET_LOCATION | ENTER_LOCATION | Find hidden room |
| SECRET_COMBO | UPGRADE_COMBO | Discover upgrade combo |

### Task 3: Achievement Popup UI
**Status:** Complete

Created AchievementPopup with:
- Slide-in animation from top-right corner
- Auto-dismiss after 4 seconds
- Queue system for multiple simultaneous unlocks
- Max 3 visible popups to prevent UI flooding
- Shows icon, name, and description

## Verification

**Automated checks:**
- All 12 achievements defined with unique IDs and Steam IDs
- Secret tracker masks undiscovered content
- WaveManager fires OnWaveComplete event for achievement triggers
- SaveManager persists achievement and secret data

**Manual verification steps:**
1. Complete a wave → Achievement "Wave Master" should unlock
2. Discover a secret → Name/description shown only after discovery
3. Multiple achievements → Popups queue correctly

## Metrics

| Metric | Value |
|--------|-------|
| Tasks | 3/3 |
| Files created | 4 |
| Files modified | 3 |
| Commits | 1 |
| Duration | ~15 min |

## Deviations from Plan

None - plan executed as written.

## Known Issues

- Steam API calls are stubbed (requires Steamworks.NET integration)
- UI uses legacy Unity UI (Text/Image) - upgrade to TextMeshPro in future

---

*Plan 06-03 executed: 2026-04-05*
*Commit: c8a9dd5*