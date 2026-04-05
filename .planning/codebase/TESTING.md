# Testing

**Analysis Date:** 2026-04-05

## Framework

**Not detected.** No test framework is currently configured or in use.

- **Unity Test Runner:** Not configured (no `.asmdef` test assembly definitions found)
- **NUnit:** Unity's default test framework — not set up
- **Mocking:** No mocking framework detected
- **Coverage:** No coverage tooling configured

## Test Directory Structure

```
Tests/
├── Performance/       # Empty — no test files
└── UI/                # Empty — no test files
```

**Total test files found: 0**

The `Tests/` directory exists with `Performance/` and `UI/` subdirectories, but both are empty. No `.test.cs`, `.spec.cs`, or any test files exist anywhere in the codebase.

## What Should Be Tested

Based on the codebase architecture, the following areas are high-priority for test coverage:

### Unit Test Candidates

| Component | File | What to Test |
|-----------|------|-------------|
| `ConnectivityValidator` | `Assets/Scripts/Generation/ConnectivityValidator.cs` | BFS pathfinding, grid validation, isolated group counting |
| `WfcGenerator` | `Assets/Scripts/Generation/WfcGenerator.cs` | Slot initialization, constraint propagation, collapse logic |
| `WaveManager` | `Assets/Scripts/Waves/WaveManager.cs` | Wave state transitions, endless mode scaling, countdown logic |
| `LevelManager` | `Assets/Scripts/Campaign/LevelManager.cs` | Level unlocking, hash validation, progress save/load |
| `DialogueManager` | `Assets/Scripts/Story/Dialogue/DialogueManager.cs` | Dialogue tree traversal, option selection, flag requirements |
| `InputMapper` | `Assets/Scripts/Combat/InputMapper.cs` | Input source switching, PC vs Deck detection |
| `StructuredLogger` | `Assets/Scripts/Logging/StructuredLogger.cs` | Log level routing, timestamp formatting, context serialization |
| `Weapon` classes | `Assets/Scripts/Combat/WeaponSystem.cs` | Cooldown timing, ammo consumption, projectile spawning |
| `HitDetection` | `Assets/Scripts/Combat/HitDetection.cs` | Damage application, invincibility frames, heal logic |

### Integration Test Candidates

| Flow | Components Involved |
|------|-------------------|
| Save/Load cycle | `SaveManager` ↔ `ProgressionManager` ↔ `MetaSaveData` |
| Wave completion | `WaveManager` → `WaveSpawner` → `EnemyManager` → progression |
| Campaign progression | `LevelManager` → `BossEncounter` → level unlock |
| Checkpoint system | `SaveManager.SaveCheckpoint()` → `LoadCheckpoint()` → resume |

## Recommended Test Setup

### Unity Test Runner Configuration

Create test assembly definitions:

```
Tests/
├── Tests.asmdef              # Test assembly definition
├── Unit/
│   ├── Generation/
│   │   └── ConnectivityValidatorTests.cs
│   ├── Combat/
│   │   ├── HitDetectionTests.cs
│   │   └── WeaponSystemTests.cs
│   ├── Waves/
│   │   └── WaveManagerTests.cs
│   └── Campaign/
│       └── LevelManagerTests.cs
├── Integration/
│   ├── SaveLoadTests.cs
│   └── WaveCycleTests.cs
└── Performance/
    └── FrameRateTests.cs
```

### Example Test Structure (Recommended)

```csharp
// Tests/Unit/Generation/ConnectivityValidatorTests.cs
using NUnit.Framework;
using UnityEngine;
using SciFiRogueLite.Generation;

namespace SciFiRogueLite.Tests.Unit.Generation
{
    public class ConnectivityValidatorTests
    {
        private ConnectivityValidator validator;
        private GameObject testObject;

        [SetUp]
        public void SetUp()
        {
            testObject = new GameObject("TestValidator");
            validator = testObject.AddComponent<ConnectivityValidator>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(testObject);
        }

        [Test]
        public void ValidateConnectivity_ReturnsTrue_WhenPathExists()
        {
            // Arrange
            int[,] grid = new int[,] {
                { 0, 0, -1 },
                { 0, 0, 0 },
                { -1, 0, 0 }
            };
            Vector2Int exitPos = new Vector2Int(2, 2);

            // Act
            bool result = validator.ValidateConnectivity(grid, exitPos);

            // Assert
            Assert.IsTrue(result);
        }

        [Test]
        public void ValidateConnectivity_ReturnsFalse_WhenNoPathExists()
        {
            // Arrange
            int[,] grid = new int[,] {
                { 0, -1, -1 },
                { -1, -1, -1 },
                { -1, -1, 0 }
            };
            Vector2Int exitPos = new Vector2Int(2, 2);

            // Act
            bool result = validator.ValidateConnectivity(grid, exitPos);

            // Assert
            Assert.IsFalse(result);
        }
    }
}
```

## Running Tests

**Currently:** No test commands available.

**After setup:**
```bash
# Unity Test Runner (from Unity Editor)
# Edit → Test Runner → Run All

# Unity Test Runner (command line)
unity -batchmode -runTests -testPlatform EditMode -projectPath .

# With coverage (requires Unity Coverage package)
unity -batchmode -runTests -testPlatform EditMode -coverageOptions "generateAdditionalMetrics;generateHtmlReport"
```

## Coverage

- **Current coverage:** 0% (no tests exist)
- **Target coverage:** Not defined
- **Excluded files:** Not defined

## Test Quality Guidelines (Recommended)

- [ ] Tests are isolated — each test creates its own test objects and cleans up in `[TearDown]`
- [ ] Tests are deterministic — no reliance on `Random` without seeded values
- [ ] Tests cover edge cases — null inputs, empty grids, boundary conditions
- [ ] Tests use meaningful assertions — `Assert.IsTrue(result)` not `Assert.IsNotNull(result)`
- [ ] Tests avoid `FindObjectOfType` — use direct references or dependency injection
- [ ] MonoBehaviour tests use `GameObject.AddComponent<T>()` pattern
- [ ] Coroutines tested with `UnityTest` attribute and `yield return`

## Mocking Strategy (Recommended)

For Unity MonoBehaviour testing, use these approaches:

```csharp
// Interface-based mocking (for IInputSource)
public class MockInputSource : IInputSource
{
    public Vector2 MoveInput { get; set; }
    public Vector2 AimInput { get; set; }
    public bool AttackPressed { get; set; }
    public bool DashPressed { get; set; }

    public Vector2 GetMove() => MoveInput;
    public Vector2 GetAim() => AimInput;
    public bool GetAttack() => AttackPressed;
    public bool GetDash() => DashPressed;
}
```

```csharp
// Event-based verification
[Test]
public void OnWaveStarted_Invoked_WhenWaveBegins()
{
    bool eventFired = false;
    int receivedWaveNumber = -1;

    waveManager.OnWaveStarted += (num) => {
        eventFired = true;
        receivedWaveNumber = num;
    };

    // Trigger wave start...
    Assert.IsTrue(eventFired);
    Assert.AreEqual(1, receivedWaveNumber);
}
```

## Critical Testing Gaps

| Gap | Risk | Priority |
|-----|------|----------|
| No WFC connectivity tests | Dead-end levels could ship | **High** |
| No save/load tests | Corrupted saves could lose player progress | **High** |
| No combat damage tests | Balance issues undetectable | **High** |
| No wave system tests | Endless mode could break | **Medium** |
| No dialogue tree tests | Broken quest lines | **Medium** |
| No input abstraction tests | Deck controls could regress | **Medium** |
| No performance regression tests | Steam Deck 60fps target could slip | **Medium** |
| No AI behavior tests | Adaptive difficulty unverified | **Low** |

---

*Testing analysis: 2026-04-05*
