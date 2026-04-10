# Testing Patterns

**Analysis Date:** 2026-04-09

## Test Framework

**Runner:**
- Unity Test Runner (built into Unity Editor)
- Framework: NUnit (bundled with Unity)
- Config: Default `Tests` assembly; no custom `.asmdef` files configured

**Assertion Library:**
- NUnit.Framework (built-in)

**Run Commands:**
```bash
# Edit Mode tests (via Unity Editor)
Window → General → Test Runner → Run All

# Edit Mode (CLI)
unity-editor -batchmode -runTests -testPlatform EditMode -projectPath .

# Play Mode (CLI)
unity-editor -batchmode -runTests -testPlatform PlayMode -projectPath .

# With code coverage
unity-editor -batchmode -runTests -testPlatform EditMode -coverageOptions "generateHtmlReport" -projectPath .
```

## Test File Organization

**Location:**
- Unit tests: `Tests/` — Pure C# logic, no Unity dependencies
- Play mode tests: `Assets/Scripts/Tests/` — Require scene context

**Naming:**
- Pattern: `SystemName_BehaviorUnderTest_ExpectedResult`
- Example: `AchievementSystem_TracksUnlockedAchievements`

**Structure:**
```
Tests/
├── AchievementSystemTests.cs    # 6 unit tests
├── Performance/                  # (empty — reserved)
└── UI/                          # (empty — reserved)

Assets/Scripts/Tests/            # (empty — play mode tests)
```

## Test Structure

**Suite Organization:**
```csharp
using NUnit.Framework;
using SciFiRogueLite.Achievements;
using System.Collections.Generic;

namespace Tests.Systems
{
    public class AchievementSystemTests
    {
        [Test]
        public void AchievementSystem_TracksUnlockedAchievements()
        {
            var system = new AchievementSystem();
            system.UnlockAchievement("FIRST_WIN");
            Assert.IsTrue(system.IsAchievementUnlocked("FIRST_WIN"));
        }

        [Test]
        public void AchievementSystem_DoesNotDuplicateUnlocks()
        {
            var system = new AchievementSystem();
            int unlockCount = 0;
            system.OnAchievementUnlocked += (id) => unlockCount++;

            system.UnlockAchievement("FIRST_WIN");
            system.UnlockAchievement("FIRST_WIN");
            
            Assert.AreEqual(1, unlockCount);
        }
    }
}
```

**Patterns:**
- Setup: Create instance directly (for pure C#) or use `[SetUp]` for Play Mode
- Teardown: Implement `[TearDown]` for cleanup in Play Mode
- Assertion: Use `Assert.IsTrue`, `Assert.AreEqual`, `Assert.IsNotNull`, `Assert.GreaterOrEqual`

## Mocking

**Framework:** NUnit (no dedicated mocking library)

**Patterns:**
- Use minimal stub classes within test namespace for isolation
- Mock external dependencies (Steam API, file system) in unit tests
- Example from existing test: Stub `AchievementSystem` and `AchievementDefinitions` in test namespace

**What to Mock:**
- Steam API calls
- File system I/O (save/load)
- Unity scene dependencies

**What NOT to Mock:**
- Pure logic classes (achievements, calculations, data structures)
- Classes under test that are already isolated

## Fixtures and Factories

**Test Data:**
- Inline fixture creation for simple tests
- Static helper methods in test class for complex setup

**Location:**
- Inline in test methods for simple data
- Test class static methods for reusable fixtures

**Example:**
```csharp
var definitions = AchievementDefinitions.GetAllAchievements();
Assert.GreaterOrEqual(definitions.Count, 12);
```

## Coverage

**Requirements:** None currently enforced

**View Coverage:**
```bash
unity-editor -batchmode -runTests -testPlatform EditMode -coverageOptions "generateHtmlReport" -projectPath .
```
- Results: `TestResults.xml` (NUnit XML)
- Report: `CoverageReport/` (HTML, if enabled)

**Current Status:**
- Total C# scripts: 80+
- Scripts with tests: 1 (AchievementSystem)
- Test methods: 6
- Coverage estimate: <5%

## Test Types

**Unit Tests:**
- Scope: Pure C# logic — achievements, progression calculations, inventory math
- Location: `Tests/` directory
- Example: `AchievementSystemTests.cs` — 6 tests covering unlock tracking, deduplication, initialization, definitions

**Integration Tests:**
- Scope: Multi-system flows — save/load, wave cycles, campaign progression
- Location: `Assets/Scripts/Tests/` (empty, not yet implemented)
- Key flows to test:
  - SaveManager ↔ ProgressionManager: Meta save persists across restarts
  - WaveManager → WaveSpawner → EnemyManager: Wave completion cycle
  - LevelManager → BossEncounter: Campaign progression

**E2E Tests:**
- Not used; manual testing via Steam Deck hardware verification

## Common Patterns

**Async Testing:**
- Not applicable (no async code in current test suite)

**Error Testing:**
- Verify event firing with null checks
- Test duplicate prevention with repeated calls

## Key Test Areas

| Area | Status | Tests |
|------|--------|-------|
| **AchievementSystem** | 🟢 Complete | 6 tests |
| **WFC Connectivity** | 🔴 Not Started | 0 tests |
| **Save/Load** | 🔴 Not Started | 0 tests |
| **WaveManager** | 🔴 Not Started | 0 tests |
| **Combat/Damage** | 🔴 Not Started | 0 tests |

## Test Guidelines

From `AGENTS.md`:
- **Pure logic**: Write NUnit unit tests in `/Tests/`
- **Unity dependent code**: Write Play Mode tests in `/Assets/Scripts/Tests/`
- **Test naming**: `SystemName_BehaviorUnderTest_ExpectedResult`
- **Always test**: WFC connectivity, save/load, wave progression, damage calculation
- Run all existing tests before opening PRs

## Testing Priorities

1. **WFC connectivity tests** — Highest risk; dead-end levels break core loop
2. **Save/load integration tests** — Corrupted saves lose player progress
3. **Combat damage unit tests** — Balance issues are roguelite failure mode
4. **Wave system tests** — Endless mode depends on correct wave progression
5. **Steam Deck performance profiling** — Weekly hardware testing

---

*Testing analysis: 2026-04-09*