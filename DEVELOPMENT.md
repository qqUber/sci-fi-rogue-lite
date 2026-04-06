<!-- generated-by: gsd-doc-writer -->
# DEVELOPMENT.md — Sci-Fi Rogue Lite

Developer guide for contributing to this Unity URP roguelite game targeting Steam Deck + PC.

## 1. Development Setup

### Prerequisites

| Tool | Version | Notes |
|------|---------|-------|
| Unity Editor | 2022.3 LTS or later | URP must be installed via Unity Hub |
| IDE | Rider, VS Code, or Visual Studio | Rider recommended for Unity C# |
| Git | 2.30+ | With Git LFS support |
| .NET SDK | 6.0+ | For external test execution |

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
2. Locate the main scene (typically in `Assets/Scenes/`)
3. Press **Play** to start the game in the Unity Editor
4. Verify the player controller responds to WASD + mouse input

## 2. Code Organization

All game scripts live under `Assets/Scripts/`, organized by domain:

```
Assets/Scripts/
├── Accessibility/    # AccessibilityManager
├── Achievements/     # AchievementSystem, AchievementDefinitions
├── AI/               # AdaptiveNNComponent, NPCBehaviorTree, NPCManager
├── Audio/            # AudioManager
├── Bosses/           # Boss-specific logic
├── Campaign/         # BiomeSelector, DifficultyManager, LevelManager
├── Challenges/       # ChallengeManager
├── Combat/           # PlayerController, WeaponSystem, EnemyManager, HitDetection, InputMapper
├── Crafting/         # CraftingManager, RecipeDatabase, MaterialSystem
├── Data/             # ChallengeConfig (ScriptableObject configs)
├── Editor/           # AssetBundleBuilder (editor-only tools)
├── Gameplay/         # ChallengeMode, EndlessModeManager
├── Generation/       # WfcGenerator, BiomeRoomDatabase, ConnectivityValidator, LevelSeedSystem
├── Inventory/        # InventoryManager, InventoryItem
├── Logging/          # StructuredLogger
├── Modding/          # ModManager
├── Monitoring/       # HealthMonitor
├── Networking/       # NetworkManager
├── Performance/      # PerformanceMonitor, FrameRateLimiter
├── Platform/         # SteamDeckOptimizer, DeckUIScaler
├── Progression/      # ProgressionManager, SaveManager, SkillTreeData, CurrencySystem, RunScaler
├── Reliability/      # CrashRecovery
├── Secrets/          # SecretTracker
├── SRE/              # Site reliability engineering scripts
├── Steam/            # SteamManager (Steamworks integration)
├── Story/            # EventManager, StoryEvent, StoryFlags, NarrativeGraph, DialogueManager, Quest
├── Tests/            # Unity Test Runner tests
├── UI/               # DialogueUI, EndlessModeUI, AchievementPopup, ControllerNavigationHelper
└── Waves/            # WaveManager, WaveSpawner, WaveConfig, WaveHUDIndicator
```

### Namespace Convention

All code uses the `SciFiRogueLite` root namespace, with sub-namespaces matching the directory structure:

```csharp
namespace SciFiRogueLite.Combat { ... }
namespace SciFiRogueLite.Generation { ... }
namespace SciFiRogueLite.Story { ... }
```

## 3. Coding Conventions

### File Organization

- **One class per file** — each `.cs` file contains exactly one public class
- **File name matches class name** — `PlayerController.cs` contains `PlayerController`
- **Multiple related types in one file** — small supporting types (enums, data classes) may share a file with their primary class (e.g., `WeaponSystem.cs` contains `Weapon`, `MeleeWeapon`, `RangedWeapon`, `ExplosiveWeapon`, `Projectile`, `TimedExplosive`)

### Naming

| Element | Convention | Example |
|---------|-----------|---------|
| Files | PascalCase | `PlayerController.cs` |
| Classes | PascalCase | `EnemyManager` |
| Interfaces | PascalCase with `I` prefix | `IInputSource` |
| Public fields | camelCase (serialized) | `moveSpeed` |
| Private fields | camelCase with `_` prefix | `_instance` |
| Methods | PascalCase | `TakeDamage()` |
| Properties | PascalCase | `CurrentHealth` |
| Enums | PascalCase | `EnemyArchetype` |
| Enum values | PascalCase | `FastWeak`, `SlowStrong` |
| Constants | UPPER_SNAKE_CASE | `ACTION_HISTORY_LENGTH` |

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

### C# Properties

Use expression-bodied properties for read-only access to serialized fields:

```csharp
public string Name => name;
public RoomTemplate[] Rooms => rooms;
```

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

// Fire event
OnHealthChanged?.Invoke(currentHealth, maxHealth);
```

The `EventManager` in `Assets/Scripts/Story/EventManager.cs` provides a centralized story event registry pattern:

```csharp
public void RegisterEvent(StoryEvent storyEvent)
{
    if (!activeEvents.Contains(storyEvent))
    {
        activeEvents.Add(storyEvent);
        storyEvent.OnEventTriggered += HandleEventTriggered;
    }
}
```

## 4. Architecture Patterns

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

The `InputMapper` component auto-detects which input source to use based on joystick activity:

```csharp
private void DetectInputType()
{
    bool hasJoystickInput = 
        Mathf.Abs(Input.GetAxis("JoystickX1")) > 0.1f ||
        Mathf.Abs(Input.GetAxis("JoystickY1")) > 0.1f;
    
    currentInput = hasJoystickInput ? deckInput : pcInput;
}
```

### Singleton Pattern

Persistent managers use the singleton pattern with `DontDestroyOnLoad`:

```csharp
public class SaveManager : MonoBehaviour
{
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
}
```

Singletons used: `SaveManager`, `ProgressionManager`, `PerformanceMonitor`.

### State Machine AI

Enemies use a simple state machine (`EnemyState` enum):

```
Idle → Chase → Attack → (back to Chase or Idle)
```

Each state has its own `Update*` method that checks transition conditions and executes behavior.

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

## 5. How to Add New Features

1. **Identify the domain** — Determine which `Assets/Scripts/` subdirectory the feature belongs to
2. **Create the script** — Add a new `.cs` file with the class name matching the file name
3. **Use the correct namespace** — `SciFiRogueLite.<Domain>`
4. **Inherit from MonoBehaviour** if it needs Unity lifecycle methods, or use a plain C# class for pure logic
5. **Register with existing managers** — If the feature interacts with existing systems, hook into the appropriate manager or event
6. **Add to the scene** — Attach the component to the relevant GameObject in the Unity Editor, or instantiate it programmatically
7. **Test in Play mode** — Verify behavior with Unity's Play mode before committing

## 6. How to Add New Biomes/Rooms

Biomes and rooms are defined in `BiomeRoomDatabase` (a `ScriptableObject`):

### Adding a New Biome

1. Open or create a `BiomeRoomDatabase` asset in the Unity Editor
2. Add a new `Biome` entry to the `biomes` array with:
   - `name` — Unique biome identifier (e.g., `"DerelictStation"`)
   - `rooms` — Array of `RoomTemplate` entries
   - `ambientColor` / `accentColor` — Visual theme colors
   - `difficultyWeight` — Relative difficulty (higher = harder)
   - `floorMaterial` / `wallMaterial` — Optional material references

### Adding a New Room Template

Each `RoomTemplate` defines:

```csharp
RoomTemplate room = new RoomTemplate
{
    roomId = "StationArmory",           // Unique identifier
    prefab = myRoomPrefab,              // Reference to the room prefab
    doors = new[] {                     // Door connections (N/S/E/W)
        new DoorConnection { direction = DoorDirection.North, isOpen = true },
        new DoorConnection { direction = DoorDirection.South, isOpen = true },
    },
    validNextBiomes = new[] { 0, 1 },   // Which biomes can follow this room
    minEnemies = 2,                     // Minimum enemies to spawn
    maxEnemies = 4,                     // Maximum enemies to spawn
    hasChests = true,                   // Does this room contain loot?
    isStartRoom = false,                // Is this a valid spawn room?
    isBossRoom = false,                 // Is this a boss encounter room?
    isExitRoom = false,                 // Is this the level exit?
};
```

### Creating Room Prefabs

1. Create a new Prefab in `Assets/Prefabs/Rooms/`
2. Design the room layout with walls, floors, and door spawn points
3. Ensure door positions align with the `DoorConnection` directions
4. Assign the prefab reference in the `RoomTemplate`

### WFC Constraint Rules

The `WfcGenerator` reads constraint rules from a JSON `TextAsset` (`roomRules` field). Each rule defines which tiles can be adjacent to which:

```json
{
  "tiles": [
    { "id": 0, "name": "Corridor", "connections": { "N": true, "S": true, "E": false, "W": false } },
    { "id": 1, "name": "T-Junction", "connections": { "N": true, "S": true, "E": true, "W": false } }
  ]
}
```

The generator validates connectivity via BFS after collapse — if no connected layout is found, it retries with a different seed (up to `maxRetries`).

## 7. How to Add New Weapons/Enemies

### Adding a New Weapon

All weapons inherit from the abstract `Weapon` base class in `WeaponSystem.cs`:

1. Create a new class inheriting from `Weapon`:
   ```csharp
   public class LaserWeapon : Weapon
   {
       [Header("Laser Stats")]
       public float beamLength = 10f;
       public LineRenderer beamRenderer;

       public override void Fire(Transform origin, Vector2 direction)
       {
           if (!CanFire()) return;
           ConsumeAmmo();
           // Implement laser beam logic
       }
   }
   ```

2. Configure weapon stats in the Unity Inspector:
   - `cooldown` — Time between shots
   - `damage` — Base damage per hit
   - `maxAmmo` — Ammo capacity (0 = infinite)
   - `fireOffset` — Spawn point offset

3. Assign the weapon component to the player's weapon array in the Inspector

### Adding a New Enemy Archetype

1. Add a new value to the `EnemyArchetype` enum in `EnemyManager.cs`:
   ```csharp
   public enum EnemyArchetype
   {
       FastWeak,
       SlowStrong,
       Ranged,
       Stealthy  // New archetype
   }
   ```

2. Add a prefab reference field in `EnemyManager`:
   ```csharp
   [Tooltip("Stealthy enemy - invisible until close")]
   public GameObject stealthyPrefab;
   ```

3. Update `GetPrefabForArchetype()` to return the new prefab

4. Update `EnemyAI.Initialize()` to configure stats for the new archetype:
   ```csharp
   case EnemyArchetype.Stealthy:
       moveSpeed = 4f;
       maxHealth = 35f;
       damage = 15f;
       attackRange = 1f;
       break;
   ```

5. Create the enemy Prefab with:
   - `Rigidbody2D` (gravityScale = 0, freezeRotation = true)
   - `Collider2D` (set as trigger if needed)
   - `SpriteRenderer` for visual
   - `EnemyAI` component

### Enemy AI Customization

The `EnemyAI` class uses a state machine pattern. To add custom behavior:

- Override state transitions in `UpdateIdle`, `UpdateChase`, `UpdateAttack`
- Add new states to the `EnemyState` enum
- For advanced behavior, attach `NPCBehaviorTree` or `AdaptiveNNComponent` for AI-adaptive behavior

## 8. How to Add New Story Content

The story system uses a flag-based event architecture:

### Story Flags

`StoryFlags` tracks persistent story state:

```csharp
// Check if content is unlocked
if (storyFlags.IsUnlocked("met_merchant")) { ... }

// Unlock content
storyFlags.UnlockFlag("met_merchant");
```

### Story Events

Create new story events by extending `StoryEvent`:

```csharp
public class FirstContactEvent : StoryEvent
{
    public override bool CanTrigger()
    {
        return storyFlags.IsUnlocked("entered_zone_2") 
            && !storyFlags.IsUnlocked("first_contact_done");
    }

    protected override void ExecuteEvent()
    {
        // Trigger dialogue, spawn NPC, grant item, etc.
        DialogueManager.Instance.ShowDialogue("stranger", "You shouldn't be here...");
        storyFlags.UnlockFlag("first_contact_done");
    }

    public override object GetEventData()
    {
        return new { npc = "stranger", dialogue = "first_contact" };
    }
}
```

### Registering Events

Register events with the `EventManager`:

```csharp
eventManager.RegisterEvent(myStoryEvent);
```

One-shot events (`isOneShot = true`) are automatically moved to `completedEvents` after triggering.

### Dialogue

Dialogue is managed by `DialogueManager` in `Assets/Scripts/Story/Dialogue/`. Dialogue nodes are defined in `DialogueNode` and displayed through `DialogueUI`.

### NPCs

NPCs use the `NPCComponent` base class with specialized implementations:
- `QuestGiverNPC` — Provides quests to the player
- `MerchantNPC` — Sells items and buys materials

### Endings

The `EndingManager` tracks narrative outcomes. The game supports 4 distinct endings based on accumulated story flags and player choices.

## 9. Testing Approach

### Unity Test Runner

Tests use **NUnit** via Unity's Test Runner framework. Test files are located in:
- `Tests/` — Root-level tests (NUnit play mode tests)
- `Assets/Scripts/Tests/` — Unity Test Runner tests (edit mode and play mode)

### Running Tests

1. **Unity Test Runner window**: **Window** → **General** → **Test Runner**
2. Click **Run All** to execute the full test suite
3. Click individual tests or groups to run subsets

### Writing Tests

Tests follow the standard NUnit pattern:

```csharp
using NUnit.Framework;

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

### Test Organization

| Directory | Purpose |
|-----------|---------|
| `Tests/` | System-level NUnit tests (pure C# logic) |
| `Tests/Performance/` | Performance benchmark tests |
| `Tests/UI/` | UI component tests |
| `Assets/Scripts/Tests/` | Unity play mode tests (require scene context) |

### Testing Guidelines

- Test pure logic systems (achievements, progression calculations, inventory math) as NUnit tests
- Use Unity Play Mode tests for MonoBehaviour-dependent code (combat, generation, UI)
- Mock external dependencies (Steam API, file system) in unit tests
- Test WFC generation connectivity with multiple seeds to validate the algorithm

## 10. Git Workflow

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

Write clear, descriptive commit messages:

```
feat: add laser weapon type with beam renderer

- Implement LaserWeapon class extending Weapon base
- Add LineRenderer-based visual feedback
- Configure cooldown, damage, and ammo settings

fix: prevent WFC dead-end generation with BFS validation

- Add ValidateConnectivity() using breadth-first search
- Retry generation with new seed if layout is disconnected
- Log warning after maxRetries attempts
```

### GSD Planning Commits

When using the GSD workflow, commits may include planning artifacts:

```
plan: phase 4 — wave system and endless mode

UAT:
- Waves spawn enemies in escalating difficulty
- Endless mode continues after campaign completion
- UI shows current wave number and enemy count
```

### Pull Requests

1. Push your feature branch to the remote
2. Create a Pull Request targeting the main branch
3. Include:
   - Description of the change
   - Screenshots/GIFs for visual changes
   - Testing steps performed
   - Any known limitations

### .gitignore

Ensure Unity-generated files are excluded. The project uses Unity's standard `.gitignore` covering:
- `Library/`, `Temp/`, `Obj/`, `Build/`, `Builds/`
- `*.csproj`, `*.sln`, `*.userprefs`
- OS-specific files (`.DS_Store`, `Thumbs.db`)

## 11. Performance Profiling for Steam Deck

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

A persistent log file is written to `Application.persistentDataPath/performance_log.txt` for post-session analysis.

### Profiling Workflow

1. **Enable the profiler**: Unity menu **Window** → **Analysis** → **Profiler**
2. **Connect to Steam Deck build**: Use Unity Remote or build a development player
3. **Monitor key areas**:
   - **CPU Usage** — Scripting, Physics, Rendering
   - **Memory** — GC allocations, texture memory
   - **Rendering** — Draw calls, batches, triangles
4. **Check the PerformanceMonitor log** for frame pacing issues

### Optimization Guidelines

- **Object pooling** — Reuse projectiles, enemies, and effects instead of Instantiate/Destroy
- **Limit physics queries** — Use `OverlapCircleAll` sparingly; prefer trigger-based detection
- **Reduce draw calls** — Use sprite atlases, batch similar materials
- **Avoid per-frame allocations** — Cache `GetComponent` results, reuse collections
- **WFC generation** — Run on a coroutine or background thread to avoid frame spikes
- **AI updates** — Use fixed intervals instead of per-frame updates for non-critical AI

### FrameRateLimiter

The `FrameRateLimiter` component caps the frame rate to prevent GPU overwork:

```csharp
Application.targetFrameRate = 60;  // Target
QualitySettings.vSyncCount = 0;    // Disable VSync for consistent timing
```

### UI Scaling for Steam Deck

The `UIDescaler` and `DeckUIScaler` components adjust UI element sizes for the Steam Deck's smaller screen. Test all UI on actual Deck hardware or at 1280×800 resolution.

### Weekly Deck Testing

Profile on actual Steam Deck hardware weekly to catch regressions early. Key test scenarios:
- Maximum enemies on screen (20+)
- Complex room with many interactive elements
- Rapid weapon switching and firing
- WFC level generation time
- Endless mode wave 50+ (stress test)