<!-- generated-by: gsd-doc-writer -->
# Testing — Sci-Fi Rogue Lite

## Testing Strategy Overview

Sci-Fi Rogue Lite uses a **three-tier testing approach** appropriate for a Unity game project:

| Tier | Type | Scope | Execution |
|------|------|-------|-----------|
| **Tier 1** | Unit Tests | Pure C# logic (achievements, calculations, data structures) | NUnit via Unity Test Runner |
| **Tier 2** | Integration Tests | Multi-system flows (save/load, wave cycles, campaign progression) | Unity Play Mode tests |
| **Tier 3** | Manual Testing | Gameplay feel, visual polish, Steam Deck performance, balance | Human playtesting |

The priority order reflects risk: **procedural generation correctness > save system integrity > combat balance > Steam Deck performance > narrative content**.

---

## Unity Test Framework Setup

### Framework

- **Test Runner**: Unity Test Runner (built into Unity Editor)
- **Test Framework**: NUnit (bundled with Unity)
- **Test Assemblies**: Tests use custom `.asmdef` files for organization into assemblies like AchievementTests, Tests (EditMode), etc.

### Test Directory Structure

```
Tests/
├── AchievementSystemTests.cs    # 6 unit tests for achievement system
├── AchievementTests.asmdef

Assets/Scripts/Tests/EditMode/
├── TestDifficultyManager.cs     # 12 unit tests for difficulty scaling
├── TestEnemySpawnerDifficulty.cs # 6 unit tests for enemy spawning difficulty
├── TestWeaponData.cs            # 4 unit tests for weapon data
├── TestWeaknessSystem.cs        # 3 unit tests for weakness system
├── TestSynergies.cs             # 4 unit tests for synergies
├── TestEnemyVariants.cs         # 5 unit tests for enemy variants
├── TestBossPhases.cs            # 5 unit tests for boss phases
├── TestBiomeData.cs             # 4 unit tests for biome data
├── Tests.asmdef
```

### Required Unity Packages

The following packages must be installed for testing:

| Package | Purpose |
|---------|---------|
| `com.unity.test-framework` | Unity Test Runner (NUnit integration) |
| `com.unity.testtools.codecoverage` | (Optional) Code coverage reporting |

Install via **Window → Package Manager** if not already present.

---

## Writing New Tests

### Naming Convention

Follow this exact pattern for all test names:
```
SystemName_BehaviorUnderTest_ExpectedResult
```

Good examples:
- `AchievementSystem_TracksUnlockedAchievements`
- `ConnectivityValidator_ReturnsTrue_ForConnectedGrids`
- `WaveManager_TransitionsState_OnAllEnemiesDefeated`

### Test Locations

| Test Type | Location |
|-----------|----------|
| **Edit Mode Unit Tests** | `Tests/` root directory or `Assets/Scripts/Tests/EditMode/`. No Unity scene context required. |
| **Play Mode Tests** | `Assets/Scripts/Tests/` directory. Requires scene context. |

## How to Run Tests

### From Unity Editor

1. Open **Window → General → Test Runner**
2. Select **EditMode** or **PlayMode** tab
3. Click **Run All** to execute the full test suite
4. Click individual test names or folders to run subsets
5. Results appear inline with green (pass) / red (fail) indicators

### From Command Line (CI/CD)

```bash
# Run EditMode tests
unity-editor -batchmode -runTests -testPlatform EditMode -projectPath . -logFile unity_test.log

# Run PlayMode tests
unity-editor -batchmode -runTests -testPlatform PlayMode -projectPath . -logFile unity_test.log

# Run single specific test
unity-editor -batchmode -runTests -testFilter "TestName" -projectPath .

# With code coverage (requires Unity Coverage package)
unity-editor -batchmode -runTests -testPlatform EditMode \
  -coverageOptions "generateAdditionalMetrics;generateHtmlReport;generateBadgeReport" \
  -projectPath . -logFile unity_test.log
```

### Test Results Location

After a command-line run, results are written to:
- `TestResults.xml` — NUnit XML report
- `CoverageReport/` — HTML coverage report (if enabled)

### Filtering Tests

Use the `-testFilter` parameter to run individual tests or test classes:
```bash
# Run all tests for AchievementSystem
unity-editor -batchmode -runTests -testFilter "AchievementSystemTests" -projectPath .
```

## Coverage Requirements

No coverage threshold configured.

## CI Integration

No CI/CD pipeline detected.

---

## Test Categories

### Unit Tests

**Purpose**: Verify pure logic in isolation — no Unity scene context required.

**Current tests** (`Tests/` and `Assets/Scripts/Tests/EditMode/` — 49 tests total):

| File | Tests | What It Verifies |
|------|-------|------------------|
| `AchievementSystemTests.cs` | 6 | Achievement unlocking, no duplicates, initialization, definitions, Steam IDs, event triggers |
| `TestDifficultyManager.cs` | 12 | S-Curve difficulty scaling, boss multipliers, level clamping, bounds checking |
| `TestEnemySpawnerDifficulty.cs` | 6 | Enemy spawn difficulty adjustments |
| `TestWeaponData.cs` | 4 | Weapon data validation |
| `TestWeaknessSystem.cs` | 3 | Weakness system logic |
| `TestSynergies.cs` | 4 | Synergy calculations |
| `TestEnemyVariants.cs` | 5 | Enemy variant configurations |
| `TestBossPhases.cs` | 5 | Boss phase transitions |
| `TestBiomeData.cs` | 4 | Biome data structures |

**High-priority unit tests to add**:

| Component | File | What to Test |
|-----------|------|-------------|
| `ConnectivityValidator` | `Generation/ConnectivityValidator.cs` | BFS pathfinding returns true for connected grids, false for disconnected |
| `WfcGenerator` | `Generation/WfcGenerator.cs` | Slot initialization, constraint propagation, entropy collapse |
| `WaveManager` | `Waves/WaveManager.cs` | State transitions (Inactive → Starting → Active → Clearing → GracePeriod → Completed) |
| `LevelManager` | `Campaign/LevelManager.cs` | Level unlocking, hash validation, progress tracking |
| `DialogueManager` | `Story/Dialogue/DialogueManager.cs` | Tree traversal, option selection, flag-gated branches |
| `CraftingManager` | `Crafting/CraftingManager.cs` | Recipe validation, material deduction, item creation |
| `CurrencySystem` | `Progression/CurrencySystem.cs` | Scrap addition, deduction, balance checks |
| `SkillTreeData` | `Progression/SkillTreeData.cs` | Prerequisite validation, cost calculation, effect application |

### Integration Tests

**Purpose**: Verify multi-system interactions — requires Unity Play Mode (scene context).

**Key integration flows to test**:

| Flow | Components | What to Verify |
|------|-----------|----------------|
| **Save/Load cycle** | `SaveManager` ↔ `ProgressionManager` | Meta save persists across simulated restarts; checkpoint restores player state |
| **Wave completion** | `WaveManager` → `WaveSpawner` → `EnemyManager` | All enemies spawn, wave completes when all defeated, grace period triggers |
| **Campaign progression** | `LevelManager` → `BossEncounter` | Completing level N unlocks level N+1; boss spawns at correct milestone |
| **Achievement triggers** | `AchievementSystem` ← `WaveManager` ← `ProgressionManager` | Wave completion unlocks `WAVE_COMPLETE_1`; run completion unlocks `FIRST_WIN` |
| **Endless mode** | `EndlessModeManager` → `WaveManager` → `AchievementSystem` | After campaign, endless waves continue; wave 5 and 10 trigger achievements |
| **Secret discovery** | `SecretTracker` → `AchievementSystem` | Finding all secrets unlocks `SECRETS_ALL` achievement |

### Manual Tests

**Purpose**: Verify gameplay feel, visual quality, audio balance, and platform-specific behavior that cannot be automated.

See the [Manual Testing Checklist](#manual-testing-checklist) and [Steam Deck Verification](#steam-deck-verification-steps) sections below.

---

## Key Areas to Test

### Procedural Generation

- [ ] WFC generates connected layouts — no isolated room groups
- [ ] All 3 biomes produce valid room arrangements
- [ ] `ConnectivityValidator` correctly identifies disconnected grids
- [ ] Generation completes within acceptable time (< 2 seconds on Steam Deck)
- [ ] Same seed produces identical layout (determinism)
- [ ] Door connections align between adjacent rooms
- [ ] Start room and exit room are always placed and reachable

### Combat System

- [ ] All 3 weapon types fire correctly (Melee, Ranged, Explosive)
- [ ] Weapon cooldowns enforce fire rate limits
- [ ] Ammo consumption and depletion work correctly
- [ ] Hit detection applies correct damage values per enemy archetype
- [ ] Invincibility frames prevent damage stacking
- [ ] Knockback direction and magnitude are consistent
- [ ] Player death triggers run-end sequence
- [ ] Input switching between PC and Deck modes works seamlessly

### Wave System

- [ ] 5 waves spawn with correct enemy compositions per `WaveConfig`
- [ ] Emergency events trigger at ~10% rate with doubled enemies
- [ ] Grace period countdown displays correctly
- [ ] Wave completion triggers progression to next wave
- [ ] Endless mode continues after wave 5 with scaling difficulty
- [ ] Wave HUD indicator shows current wave and enemy count

### AI Behavior

- [ ] Enemy state machine transitions correctly (Idle → Chase → Attack)
- [ ] `NPCBehaviorTree` produces varied behavior patterns
- [ ] `AdaptiveNNComponent` adjusts behavior based on player history
- [ ] Boss encounters follow multi-phase patterns
- [ ] Elite variants have correct stat multipliers

### Progression & Saves

- [ ] Meta save persists skill tree, total scrap, and run count
- [ ] Checkpoint save restores player position, health, and room state
- [ ] Achievement unlocks persist across sessions
- [ ] Secret discovery progress is saved
- [ ] Corrupted save files fall back to fresh game state without crashing

### Story & Dialogue

- [ ] Dialogue trees branch correctly based on player choices
- [ ] Flag-gated options appear/disappear as expected
- [ ] Quest givers provide and track quests correctly
- [ ] Merchant NPC buying/selling works with inventory
- [ ] All 4 endings are reachable with correct flag combinations
- [ ] Legend characters appear based on accumulated story state

### Achievements

- [ ] All 12 achievements trigger on correct conditions
- [ ] Achievements do not duplicate on repeated triggers
- [ ] Steam sync works when Steam client is running
- [ ] Achievements queue for sync when Steam is not yet initialized
- [ ] Achievement popup UI displays on unlock

---

## Manual Testing Checklist

### Core Gameplay

- [ ] New game starts correctly from main menu
- [ ] Player moves and aims with expected responsiveness
- [ ] All 3 weapon types are accessible and functional
- [ ] Enemies spawn, chase, and attack as expected
- [ ] Wave 1-5 progression feels balanced
- [ ] Boss encounter triggers at correct milestone
- [ ] Death screen shows run summary (time, enemies killed, scrap earned)
- [ ] Return to hub after death restores meta-progression

### Procedural Generation

- [ ] Each run produces a different layout
- [ ] All rooms are reachable (no dead-end areas)
- [ ] Biome visual themes are distinct and readable
- [ ] Level generation does not cause frame spikes or hangs

### Progression

- [ ] Skill tree unlocks persist between runs
- [ ] Scrap currency accumulates correctly
- [ ] Skill upgrades have visible effect on gameplay
- [ ] Checkpoint resume works after mid-run quit

### Crafting & Inventory

- [ ] Recipes display required materials correctly
- [ ] Crafting deducts materials and creates items
- [ ] Inventory displays items with correct counts
- [ ] Equipment changes apply stat modifiers

### Story & NPCs

- [ ] Dialogue UI displays text and choices correctly
- [ ] Quest objectives update on completion
- [ ] Merchant buy/sell prices are correct
- [ ] Story events trigger at appropriate moments
- [ ] Ending screen reflects accumulated choices

### UI & Polish

- [ ] HUD elements (health, wave, scrap) are always visible
- [ ] Achievement popups appear and dismiss correctly
- [ ] Menus are navigable with keyboard and gamepad
- [ ] No UI elements clip or overlap at any resolution

---

## Steam Deck Verification Steps

### Build & Deploy

1. Build for **Linux (x86_64)** with **IL2CPP** scripting backend
2. Set graphics API to **Vulkan** (primary) with OpenGL ES 3.1 fallback
3. Transfer build to Steam Deck via USB, network (`scp`), or Steam Remote Play
4. Launch in **Desktop Mode** first, then test in **Gaming Mode**

### Performance Targets

- [ ] Game runs at **60 FPS** in standard combat scenarios
- [ ] Frame rate stays above **30 FPS** during heavy combat (20+ enemies)
- [ ] WFC level generation completes in < 2 seconds
- [ ] No audio crackling or stuttering
- [ ] Game suspends and resumes correctly via SteamOS sleep button

### Input & Controls

- [ ] Left stick moves player character
- [ ] Right stick aims in all directions
- [ ] A button fires current weapon
- [ ] B button activates dash
- [ ] X button switches weapons
- [ ] Start button opens pause menu
- [ ] All menus navigable with D-pad and face buttons

### Visual Quality

- [ ] Resolution is native **1280×800**
- [ ] UI elements are readable without squinting
- [ ] Text is legible at default font size
- [ ] Health bars, wave indicators, and achievement popups are visible
- [ ] No UI clipping at screen edges

### Extended Play

- [ ] Battery drain is reasonable (< 15W average) <!-- VERIFY: actual power draw measurement -->
- [ ] No memory leaks after 5+ consecutive runs
- [ ] Save files persist correctly across Deck sleep/wake cycles
- [ ] Endless mode wave 50+ remains playable without performance collapse

---

## Performance Benchmarks

| Scenario | Target FPS | Minimum FPS | Frame Time Target | Notes |
|----------|-----------|-------------|-------------------|-------|
| **Idle (hub/safe zone)** | 60 | 55 | ≤ 18ms | Minimal enemies, no combat |
| **Wave 1-2 (light combat)** | 60 | 50 | ≤ 20ms | 3-5 enemies on screen |
| **Wave 3-4 (medium combat)** | 60 | 40 | ≤ 25ms | 8-12 enemies, projectiles |
| **Wave 5 / Boss (heavy)** | 60 | 30 | ≤ 33ms | Boss + adds, max effects |
| **Emergency event** | 60 | 30 | ≤ 33ms | Double enemy count |
| **WFC generation** | — | — | < 2s total | Run on coroutine; no frame spikes |
| **Endless wave 50+** | 60 | 30 | ≤ 33ms | Stress test — 20+ enemies |
| **Level transition** | — | — | < 1s | Scene load + generation |
| **Endless wave 50+** | 60 | 30 | ≤ 33ms | Stress test — 20+ enemies |

### Monitoring Tools

- **`PerformanceMonitor`** — Real-time FPS, frame time, and variance logged every second (color-coded: green ≥30, yellow 25-29, red <25)
- **`FrameRateLimiter`** — Adaptive frame rate control between 30-60 FPS target
- **Unity Profiler** — CPU, GPU, memory, and rendering breakdowns (**Window → Analysis → Profiler**)
- **`performance_log.txt`** — Persistent log in `Application.persistentDataPath` for post-session analysis

---

## Current Test Status

| Area | Status | Details |
|------|--------|---------|
| **Unit Tests** | 🟡 Growing | 49 tests across 9 test classes |
| **Integration Tests** | 🔴 Not Started | No integration tests written yet |
| **Play Mode Tests** | 🔴 Not Started | `Assets/Scripts/Tests/` directory exists but empty for Play Mode |
| **Performance Tests** | 🔴 Not Started | `Tests/Performance/` directory exists but empty |
| **UI Tests** | 🔴 Not Started | `Tests/UI/` directory exists but empty |
| **Code Coverage** | 🟡 Partial | Unity Coverage package available, no thresholds set |
| **Automated Verification** | 🟢 Passed | All 6 phases verified via automated code review |
| **Manual UAT** | 🟡 Pending | Manual testing checklist defined but not yet executed |
| **Steam Deck Testing** | 🔴 Not Started | No hardware verification completed |

### Test Coverage Summary

```
Total C# scripts:     80+
Scripts with tests:   9
Test methods:         49
Coverage estimate:    ~15%
```

### Next Testing Priorities

1. **WFC connectivity tests** — Highest risk; dead-end levels break the core loop
2. **Save/load integration tests** — Corrupted saves lose player progress
3. **Combat damage unit tests** — Balance issues are the #1 roguelite failure mode
4. **Wave system tests** — Endless mode depends on correct wave progression
5. **Steam Deck performance profiling** — Weekly hardware testing on actual device

---

*Testing document generated: 2026-04-10*