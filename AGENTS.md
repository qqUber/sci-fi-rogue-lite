# AGENTS.md — Sci-Fi Rogue Lite
> This is the official guide for AI agents working in this codebase. Follow these conventions **exactly**.

---

## 🔧 PROJECT IDENTITY
- **Game**: Sci-Fi Rogue Lite (Unity URP top-down roguelite)
- **Target Platforms**: Steam Deck + Windows PC
- **Unity Version**: 6.5
- **Architecture**: Component-based, Singleton Managers, Event-driven
- **Core Loop**: 10-20 minute runs with procedural generation, twin-stick combat
- **Active Milestone**: Phase 1-6 Complete

---

## 📋 BUILD, LINT, TEST COMMANDS

### ✅ RUN TESTS
| Command | Purpose |
|---------|---------|
| **Unity Editor** | Window → General → Test Runner → Run All |
| **Edit Mode (CLI)** | `unity-editor -batchmode -runTests -testPlatform EditMode -projectPath .` |
| **Play Mode (CLI)** | `unity-editor -batchmode -runTests -testPlatform PlayMode -projectPath .` |
| **Single Test** | Open Test Runner, right-click test → Run Selected |
| **Coverage** | Add `-coverageOptions "generateHtmlReport"` to CLI commands |

### ✅ BUILD COMMANDS
1. Open Unity Editor
2. File → Build Settings
3. Select Linux x86_64 (Steam Deck) / Windows
4. Use IL2CPP scripting backend, Vulkan graphics API
5. Build output directory: `Builds/`

### ✅ LINT / FORMAT
- No enforced linter. Use default C# formatting from Rider/VS Code.
- Follow existing code indentation: **4 spaces** (no tabs)
- Line length limit: **120 characters** (soft limit)

---

## ✅ CODE STYLE CONVENTIONS

### 📥 IMPORTS ORDER
Always use this exact order at the top of files:
```csharp
// 1. UnityEngine first
using UnityEngine;
// 2. System namespace
using System.Collections.Generic;
// 3. Third party
using Steamworks;
// 4. Project namespaces (internal)
using SciFiRogueLite.Steam;
using SciFiRogueLite.Progression;
using SciFiRogueLite.Story;
```
- No unused imports
- One import per line
- Alphabetical ordering within groups

### 🔤 NAMING CONVENTIONS
| Element | Convention | Example |
|---------|-----------|---------|
| Files | PascalCase | `PlayerController.cs` |
| Classes | PascalCase | `EnemyManager` |
| Interfaces | PascalCase + `I` prefix | `IInputSource` |
| Public fields (serialized) | camelCase | `moveSpeed` |
| Private fields | camelCase + `_` prefix | `_instance` |
| Methods | PascalCase | `TakeDamage()` |
| Properties | PascalCase | `CurrentHealth` |
| Enums | PascalCase | `EnemyArchetype` |
| Enum values | PascalCase | `FastWeak`, `SlowStrong` |
| Constants | UPPER_SNAKE_CASE | `ACTION_HISTORY_LENGTH` |
| Events | PascalCase with `On` prefix | `OnHealthChanged` |

### 📏 FORMATTING
- 4 space indentation
- Opening braces on **new line** (Allman style)
- One empty line between methods, regions, logical blocks
- Maximum one statement per line
- Align variable declarations for readability
- Use regions for logical grouping: `#region Initialization` / `#endregion`

### 🚩 ERROR HANDLING
```csharp
// ✅ Correct pattern
try
{
    SteamUserStats.SetAchievement(id);
}
catch (System.Exception e)
{
    Debug.LogError($"[SystemName] Failed operation: {e.Message}");
}
```
- Always prefix log messages with `[ClassName]`
- Use `Debug.LogWarning` for recoverable issues
- Use `Debug.LogError` for failures
- Never swallow exceptions silently
- Prefer defensive null checking: `if (instance != null)`

### 📝 COMMENTS
- XML doc comments **required** for all public methods
- Use `/// <summary>` for public API
- Inline comments only for non-obvious logic
- Do not comment obvious code
- Keep comments updated when code changes

```csharp
/// <summary>
/// Unlock an achievement by ID.
/// </summary>
public void UnlockAchievement(string achievementId) { ... }
```

---

## 🏗️ PROJECT STRUCTURE

### 📂 DIRECTORY LAYOUT
```
Assets/Scripts/
├── Accessibility/    # AccessibilityManager
├── Achievements/     # AchievementSystem, definitions
├── AI/               # NPCBehaviorTree, AdaptiveNNComponent
├── Audio/            # AudioManager
├── Bosses/           # Boss logic
├── Campaign/         # LevelManager, DifficultyManager
├── Combat/           # PlayerController, WeaponSystem, HitDetection
├── Crafting/         # CraftingManager, RecipeDatabase
├── Data/             # ScriptableObject configs
├── Generation/       # WfcGenerator, ConnectivityValidator
├── Inventory/        # InventoryManager
├── Logging/          # StructuredLogger
├── Platform/         # SteamDeckOptimizer, DeckUIScaler
├── Progression/      # SaveManager, ProgressionManager, SkillTree
├── Steam/            # SteamManager (Steamworks integration)
├── Story/            # Dialogue, Quests, NarrativeGraph
├── UI/               # All UI components
└── Waves/            # WaveManager, WaveSpawner
```

### 📐 ARCHITECTURE PATTERNS

#### ✅ Singleton Managers
All global services use this **exact** pattern:
```csharp
public static SaveManager Instance { get; private set; }

private void Awake()
{
    if (Instance != null && Instance != this)
    {
        Destroy(gameObject);
        return;
    }
    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```
Existing singletons: `SaveManager`, `DialogueManager`, `WaveManager`, `PerformanceMonitor`, `StoryFlags`, `AchievementSystem`

#### ✅ Event Communication
Always use events for cross-system communication. **Never** call methods directly across domains:
```csharp
// Define event
public event System.Action<int, bool> OnWaveComplete;

// Fire event safely
OnWaveComplete?.Invoke(waveNumber, isEndless);

// Subscribe
waveManager.OnWaveComplete += HandleWaveComplete;
```

#### ✅ Input Abstraction
Use `IInputSource` interface for all player input. Never call Unity `Input` class directly from game logic.

#### ✅ MonoBehaviour Rules
- One public class per file
- File name **must** match class name exactly
- Use `[SerializeField]` for private fields exposed in Inspector
- Always implement `Awake()`, `Start()`, `Update()`, `FixedUpdate()`
- Use `[Header()]` and `[Tooltip()]` attributes for configurable fields

#### ✅ ScriptableObjects
All game configuration data uses ScriptableObjects:
```csharp
[CreateAssetMenu(fileName = "RoomDatabase", menuName = "Roguelite/Room Database")]
public class BiomeRoomDatabase : ScriptableObject { ... }
```

---

## 🔑 COMMON CODE PATTERNS

### ✅ Unity Lifecycle Order
Always follow this order in MonoBehaviour classes:
1. `Awake()` → initialization, singleton setup
2. `Start()` → event subscriptions, dependencies
3. `OnEnable()` → register handlers
4. `Update()` → per frame logic
5. `FixedUpdate()` → physics logic
6. `OnDisable()` → unregister handlers
7. `OnDestroy()` → cleanup

### ✅ State Machines
Use simple enums for state management:
```csharp
public enum WaveState { Inactive, Starting, Active, Clearing, GracePeriod, Completed }
```

### ✅ Null Checking
```csharp
// ✅ Correct pattern
var manager = FindObjectOfType<WaveManager>();
if (manager != null)
{
    manager.OnWaveComplete += HandleWaveComplete;
}
```

### ✅ Logging
Use `StructuredLogger` for production logging. Keep `Debug.Log` only for development:
```csharp
// Always include system name prefix
Debug.Log($"[AchievementSystem] Unlocked: {achievement.name}");
```
# Unity Project Rules for GSD

## Code conventions
- All managers use singleton pattern with `Instance` and `DontDestroyOnLoad`
- Use `StructuredLogger` instead of `Debug.Log`
- ScriptableObject configs are in `Assets/Resources/` or `Assets/Data/`

## What GSD should NOT do
- Never edit `.prefab` or `.unity` files directly (YAML is fragile)
- Instead, create Editor scripts that modify assets via `AssetDatabase`

## Testing
- Use Unity Test Runner with NUnit
- Test files are in `Tests/` and `Assets/Scripts/Tests/`
---

## ⚠️ THINGS YOU MUST NEVER DO
1. ❌ **Never modify existing singleton patterns**
2. ❌ **Never introduce new singleton managers without architectural review**
3. ❌ **Never call Unity `Input` directly from combat logic**
4. ❌ **Never use `FindObjectOfType` in `Update()` loops**
5. ❌ **Never allocate objects in `Update()` / `FixedUpdate()`**
6. ❌ **Never break existing event signatures**
7. ❌ **Never change namespace structure**
8. ❌ **Never ignore null checks**
9. ❌ **Never commit `.csproj`, `.sln` or Unity generated files**
10. ❌ **Never add third party dependencies without approval**

---

## ✅ THINGS YOU MUST ALWAYS DO
1. ✅ Always use existing namespace conventions: `SciFiRogueLite.<Domain>`
2. ✅ Always put files in correct domain directory
3. ✅ Always implement proper null checking
4. ✅ Always use events for cross-system communication
5. ✅ Always follow existing naming conventions **exactly**
6. ✅ Always prefix log messages with class name
7. ✅ Always unsubscribe from events in `OnDestroy()`
8. ✅ Always test code in Play Mode before committing
9. ✅ Always use `[SerializeField]` instead of public fields
10. ✅ Always keep one class per file

---

## 🧪 TESTING GUIDELINES
- **Pure logic**: Write NUnit unit tests in `/Tests/`
- **Unity dependent code**: Write Play Mode tests in `/Assets/Scripts/Tests/`
- **Test naming**: `SystemName_BehaviorUnderTest_ExpectedResult`
- **Always test**: WFC connectivity, save/load, wave progression, damage calculation
- Run all existing tests before opening PRs

---

## 📝 COMMIT CONVENTIONS
Use conventional commit format:
```
feat: add laser weapon type
fix: prevent WFC dead-end generation
refactor: input abstraction layer
perf: optimize frame rate for Steam Deck
docs: update development guide
test: add achievement system unit tests
```

---

> **FINAL NOTE**: When in doubt, **copy existing patterns**. The codebase already has established conventions for every common scenario. Look at working implementations first before writing new code.
>
> This document is authoritative. All changes **must** follow the conventions documented here.
