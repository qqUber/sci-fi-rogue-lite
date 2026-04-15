<!-- generated-by: gsd-doc-writer -->
# DEVELOPMENT.md — Sci-Fi Rogue Lite

Developer guide for contributing to this Unity URP roguelite game targeting Steam Deck + PC.

---

## 1. Local setup

### Prerequisites

| Tool | Version | Notes |
|------|---------|-------|
| Unity Editor | **6.5** | URP must be installed via Unity Hub. **Do NOT use 2022.3 LTS** |
| IDE | Rider, VS Code, or Visual Studio | Rider recommended for Unity C# |
| Git | 2.30+ | With Git LFS support |
| .NET SDK | 8.0+ | For external test execution |

### Clone & Open

1. Clone the repository:
   ```bash
   git clone <repository-url> sci-fi-rogue-lite
   cd sci-fi-rogue-lite
   ```

2. Ensure Git LFS is installed (for binary assets):
   ```bash
   git lfs install
   git lfs pull
   ```

3. Open the project in Unity Hub:
   - Click **Add** → select the project root directory
   - Unity will import assets and generate the `.csproj` files on first open

4. Open the generated solution in your IDE:
   - Unity menu: **Assets** → **Open C# Project**
   - This creates `Assembly-CSharp.csproj` for full IntelliSense support

### First Run

1. Open the project in Unity Editor
2. Locate the main scene: `Assets/Scenes/Main.unity`
3. Press **Play** to start the game in the Unity Editor
4. Verify the player controller responds to WASD + mouse input

---

## 2. Build Commands

All build and test commands are documented in AGENTS.md. Use these official commands:

| Command | Purpose |
|---------|---------|
| **Run All Tests** | Unity Editor: `Window → General → Test Runner → Run All` |
| Edit Mode CLI | `unity-editor -batchmode -runTests -testPlatform EditMode -projectPath .` |
| Play Mode CLI | `unity-editor -batchmode -runTests -testPlatform PlayMode -projectPath .` |
| Coverage | Add `-coverageOptions "generateHtmlReport"` to CLI commands |

### Official Build Procedure

1. Open Unity Editor
2. File → Build Settings
3. Select Target Platform:
   - Linux x86_64 (Steam Deck)
   - Windows x86_64
4. Use **IL2CPP** scripting backend, **Vulkan** graphics API
5. Output directory: `Builds/`

---

## 3. Code style

No automated linting or formatting tools are configured for this Unity project. Code style is enforced through manual review and must follow the C# coding conventions documented in the Coding Conventions section below.

---

## 4. Code Organization

All game scripts live under `Assets/Scripts/`, organized by domain:

```
Assets/Scripts/
├── Accessibility/    # AccessibilityManager
├── Achievements/     # AchievementSystem, AchievementDefinitions
├── AI/               # AdaptiveNNComponent, NPCBehaviorTree, NPCManager
├── Audio/            # AudioManager
├── Bootstrap/        # RuntimeSceneBootstrapper
├── Bosses/           # Boss-specific logic
├── Campaign/         # BiomeSelector, DifficultyManager, LevelManager
├── Challenges/       # ChallengeManager
├── Combat/           # PlayerController, WeaponSystem, EnemyManager, HitDetection, InputMapper
├── Core/             # Core game types and interfaces
├── Crafting/         # CraftingManager, RecipeDatabase, MaterialSystem
├── Data/             # ChallengeConfig (ScriptableObject configs)
├── Editor/           # AssetBundleBuilder (editor-only tools)
├── Gameplay/         # ChallengeMode, EndlessModeManager
├── Generation/       # WfcGenerator, BiomeRoomDatabase, ConnectivityValidator, LevelSeedSystem
├── Input/            # ControllerNavigator
├── Inventory/        # InventoryManager, InventoryItem
├── LOD/              # LODController
├── Logging/          # StructuredLogger
├── Modding/          # ModManager
├── Monitoring/       # HealthMonitor
├── Networking/       # NetworkManager
├── Performance/      # PerformanceMonitor, FrameRateLimiter
├── Platform/         # SteamDeckOptimizer, DeckUIScaler
├── Player/           # PlayerCharacter, AimAssist
├── Progression/      # ProgressionManager, SaveManager, SkillTreeData, CurrencySystem, RunScaler
├── Reliability/      # CrashRecovery
├── Secrets/          # SecretTracker
├── SRE/              # Site reliability engineering scripts
├── Steam/            # SteamManager (Steamworks integration)
├── Steamworks.NET/   # Third-party Steam integration
├── Story/            # EventManager, StoryEvent, StoryFlags, NarrativeGraph, DialogueManager, Quest
├── Tests/            # Unity Test Runner tests
├── Tutorial/         # TutorialSystem, TutorialData
├── UI/               # DialogueUI, EndlessModeUI, AchievementPopup, ControllerNavigationHelper
├── VFX/              # ParticleBudgetManager, VFXPool
├── Waves/            # WaveManager, WaveSpawner, WaveConfig, WaveHUDIndicator
└── WorldGen/         # WFCLevelGenerator, SecretRoomPlacer
```

### Namespace Convention

All code uses the `SciFiRogueLite` root namespace, with sub-namespaces matching the directory structure:

```csharp
namespace SciFiRogueLite.Combat { ... }
namespace SciFiRogueLite.Generation { ... }
namespace SciFiRogueLite.Story { ... }
```

---

## 5. Coding Conventions

> **⚠️ These are ENFORCED rules. All changes must follow these conventions exactly.**

### Imports Order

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
```
- No unused imports, one import per line, alphabetical within groups

### Naming

| Element | Convention | Example |
|---------|-----------|---------|
| Files / Classes | PascalCase | `PlayerController.cs` |
| Interfaces | PascalCase + `I` prefix | `IInputSource` |
| Serialized public fields | camelCase | `moveSpeed` |
| Private fields | camelCase + `_` prefix | `_instance` |
| Methods / Properties | PascalCase | `TakeDamage()` |
| Enums | PascalCase | `EnemyArchetype` |
| Constants | UPPER_SNAKE_CASE | `ACTION_HISTORY_LENGTH` |
| Events | PascalCase with `On` prefix | `OnHealthChanged` |

### Formatting Rules

- **4 spaces** indentation (no tabs)
- Line length limit: **120 characters** (soft limit)
- Opening braces on **new line** (Allman style)
- One empty line between methods, regions, logical blocks
- Maximum one statement per line
- Use `#region` for logical grouping

### Error Handling

```csharp
try
{
    SteamUserStats.SetAchievement(id);
}
catch (System.Exception e)
{
    Debug.LogError($"[ClassName] Failed operation: {e.Message}");
}
```
- Always prefix logs with `[ClassName]`
- Never swallow exceptions silently
- Always use defensive null checking

### File Organization

- **One class per file** — each `.cs` file contains exactly one public class
- **File name matches class name** — `PlayerController.cs` contains `PlayerController`
- Small supporting types (enums, data classes) may share a file with their primary class

### MonoBehaviour Inheritance

Game objects that need Unity lifecycle methods (`Awake`, `Update`, `Start`) inherit from `MonoBehaviour`:

```csharp
[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    // Unity lifecycle methods
    private void Awake() { ... }
    private void Start() { ... }
    private void Update() { ... }
    private void FixedUpdate() { ... }
}
```

### ScriptableObjects for Data

Data-driven configurations use `ScriptableObject` with the `[CreateAssetMenu]` attribute:

```csharp
[CreateAssetMenu(fileName = "RoomDatabase", menuName = "Roguelite/Room Database")]
public class BiomeRoomDatabase : ScriptableObject
{
    [SerializeField]
    private Biome[] biomes;
}
```

Create instances via Unity Editor: **Assets** → **Create** → **Roguelite** → **Room Database**.

### Serialization

Use `[SerializeField]` on private fields to expose them in the Unity Inspector while keeping them encapsulated:

```csharp
[SerializeField]
private int gridWidth = 10;

[Header("WFC Settings")]
[Tooltip("Grid width in tiles")]
[SerializeField]
private int gridWidth = 10;
```

### Events for Decoupled Communication

Use C# events for cross-system communication to avoid tight coupling:

```csharp
public event System.Action<float, float> OnHealthChanged;
public event System.Action OnDeath;

// Fire event safely
OnHealthChanged?.Invoke(currentHealth, maxHealth);
```

---

## 6. Architecture Patterns

### Singleton Managers

All global services use this **exact** pattern:
```csharp
public static SaveManager Instance { get; private set; }

private void Awake()
{
    if (Instance != null && Instance != this) { Destroy(gameObject); return; }
    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```

Existing singletons: `SaveManager`, `DialogueManager`, `WaveManager`, `PerformanceMonitor`, `AchievementSystem`, `StoryFlags`, and `ProgressionManager` (referenced by `SaveManager`).

### Component-Based Design

The project follows Unity's component-based architecture. Each system is a `MonoBehaviour` attached to specific GameObjects in the scene hierarchy. Key components:

| Component | Responsibility |
|-----------|---------------|
| `PlayerController` | Movement, input handling, weapon switching |
| `WeaponSystem` | Weapon base class with Melee/Ranged/Explosive variants |
| `EnemyManager` | Enemy spawning, archetype management |
| `HitDetection` | Health, damage, knockback, invincibility frames |
| `WfcGenerator` | Procedural level generation via Wave Function Collapse |
| `ProgressionManager` | Meta-progression tracking, run state |
| `SaveManager` | JSON-based save/load (meta + checkpoint) |

### Input Abstraction

The `IInputSource` interface (`Assets/Scripts/Combat/InputMapper.cs`) abstracts platform-specific input:

```csharp
public interface IInputSource
{
    Vector2 GetMove();
    Vector2 GetAim();
    bool GetAttack();
    bool GetDash();
}
```

Two implementations exist:
- **`PCInput`** — WASD movement + mouse aim + left-click attack
- **`DeckInput`** — Dual-stick (left move, right aim) + A button attack

### State Machine AI

Enemies use a simple state machine (`EnemyState` enum):

```
Idle → Chase → Attack → (back to Chase or Idle)
```

### Procedural Generation Pipeline

Level generation follows this pipeline:

```
LevelSeedSystem → WfcGenerator → BiomeRoomDatabase → Room Prefabs
      ↓                ↓                ↓
Seed selection   Constraint       Room templates
                 propagation      with door connections
                 + connectivity   (N/S/E/W)
                 validation
```

The `WfcGenerator` uses entropy-based collapse with BFS connectivity validation to ensure all rooms are reachable.

---

## 7. How to Add New Features

1. **Identify the domain** — Determine which `Assets/Scripts/` subdirectory the feature belongs to
2. **Create the script** — Add a new `.cs` file with the class name matching the file name
3. **Use the correct namespace** — `SciFiRogueLite.<Domain>`
4. **Inherit from MonoBehaviour** if it needs Unity lifecycle methods, or use a plain C# class for pure logic
5. **Register with existing managers** — If the feature interacts with existing systems, hook into the appropriate manager or event
6. **Add to the scene** — Attach the component to the relevant GameObject in the Unity Editor, or instantiate it programmatically
7. **Test in Play mode** — Verify behavior with Unity's Play mode before committing

---

## 8. Git Workflow

### Branch Naming

Use descriptive branch names prefixed by the type of change:

```
feat/combat-dash-mechanic
fix/wfc-connectivity-validation
refactor/input-abstraction-layer
docs/development-guide
perf/steamdeck-frame-stability
```

### Commit Messages

Use **conventional commit format** exactly:
```
feat: add laser weapon type
fix: prevent WFC dead-end generation
refactor: input abstraction layer
perf: optimize frame rate for Steam Deck
docs: update development guide
test: add achievement system unit tests
```

### Pull Requests

1. Push your feature branch to the remote
2. Create a Pull Request targeting the main branch
3. Include:
   - Description of the change
   - Screenshots/GIFs for visual changes
   - Testing steps performed
   - Any known limitations

---

## 9. Performance Profiling for Steam Deck

### Target Metrics

| Metric | Target | Minimum |
|--------|--------|---------|
| Frame rate | 60 FPS | 30 FPS |
| Frame time | ≤ 16.67ms | ≤ 33.33ms |
| Resolution | 1280×800 native | — |
| Memory | < 2 GB | < 3 GB |

### SteamDeckOptimizer

The `SteamDeckOptimizer` component (`Assets/Scripts/Platform/SteamDeckOptimizer.cs`) applies platform-specific settings:

```csharp
// Sets native Steam Deck resolution
Screen.SetResolution(1280, 800, FullScreenMode.FullScreenWindow);

// Target frame rate
Application.targetFrameRate = 60;

// Detect Deck hardware
bool isDeck = SteamDeckOptimizer.IsRunningOnSteamDeck();
```

### PerformanceMonitor

The `PerformanceMonitor` component tracks real-time metrics:

- **FPS** — Frames per second (updated every second)
- **Frame Time** — Average frame duration in milliseconds
- **Frame Time Variance** — Jitter measurement for frame pacing

Metrics are logged to `Debug.Log` with color coding:
- 🟢 Green: FPS ≥ 30
- 🟡 Yellow: FPS 25–29
- 🔴 Red: FPS < 25

### Optimization Guidelines

- **Object pooling** — Reuse projectiles, enemies, and effects instead of Instantiate/Destroy
- **Limit physics queries** — Use `OverlapCircleAll` sparingly; prefer trigger-based detection
- **Reduce draw calls** — Use sprite atlases, batch similar materials
- **Avoid per-frame allocations** — Cache `GetComponent` results, reuse collections
- **WFC generation** — Run on a coroutine or background thread to avoid frame spikes
- **AI updates** — Use fixed intervals instead of per-frame updates for non-critical AI

---

## 10. References

- **Authoritative conventions**: See `AGENTS.md` in project root
- **Testing guidelines**: See `TESTING.md`
- **Architecture overview**: See `ARCHITECTURE.md`
- **Getting started**: See `GETTING-STARTED.md`</content>
<parameter name="filePath">DEVELOPMENT.md