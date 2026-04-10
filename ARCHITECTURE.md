<!-- generated-by: gsd-doc-writer -->
# Architecture — Sci-Fi Rogue Lite

## System Overview

Sci-Fi Rogue Lite is a 2.5D top-down roguelite game built in Unity 6.5 with the Universal Render Pipeline (URP). The architecture follows a **Unity component-based** design where each system is encapsulated as `MonoBehaviour` scripts organized into domain-specific namespaces. Inter-system communication is handled through a **central event-driven pattern** (`EventManager` in `Assets/Scripts/Story/`) combined with **singleton managers** for global services (SaveManager, AudioManager, DialogueManager, WaveManager, etc.). The target platforms are Steam Deck and PC, with a core loop of 10–20 minute runs featuring procedural generation, twin-stick combat, and AI-adaptive enemies.

## Component Diagram

```mermaid
graph TD
    subgraph Entry
        GM[GameManager]
    end

    subgraph Core Loop
        Wfc[WfcGenerator]
        WM[WaveManager]
        PC[PlayerController]
        WS[WeaponSystem]
        EM[EnemyManager]
        BT[NPCBehaviorTree]
        NN[AdaptiveNNComponent]
    end

    subgraph Progression
        PM[ProgressionManager]
        SM[SaveManager]
        ST[SkillTreeData]
        CS[CurrencySystem]
    end

    subgraph Campaign
        LM[LevelManager]
        DM[DifficultyManager]
        BS[BossEncounter]
        B[Boss]
    end

    subgraph Story
        DlgM[DialogueManager]
        DlgUI[DialogueUI]
        NG[NarrativeGraph]
        QG[QuestGiverNPC]
        EMgr[EventManager]
        SF[StoryFlags]
    end

    subgraph Crafting & Inventory
        CM[CraftingManager]
        IM[InventoryManager]
        RD[RecipeDatabase]
        MS[MaterialSystem]
    end

    subgraph Endgame
        ENM[EndlessModeManager]
        WS2[WaveSpawner]
        AS[AchievementSystem]
        Sec[SecretTracker]
    end

    subgraph Platform
        SD[SteamDeckOptimizer]
        PMon[PerformanceMonitor]
        FL[FrameRateLimiter]
        UIS[DeckUIScaler]
        StM[SteamManager]
    end

    subgraph Cross-Cutting
        Log[StructuredLogger]
        Aud[AudioManager]
    end

    GM --> Wfc
    GM --> WM
    GM --> LM

    Wfc --> LM
    LM --> WM
    WM --> WS2
    WS2 --> EM
    EM --> BT
    BT --> NN

    PC --> WS
    PC --> IM
    PC --> CS

    PM --> SM
    PM --> ST
    PM --> CS

    LM --> BS
    BS --> B
    LM --> DM

    QG --> DlgM
    DlgM --> DlgUI
    DlgM --> NG
    DlgM --> SF
    EMgr --> SF

    CM --> RD
    CM --> IM
    CM --> MS

    ENM --> WS2
    ENM --> AS
    ENM --> Sec

    SD --> PMon
    PMon --> FL
    SD --> UIS
    StM --> AS
```

## Data Flow — A Typical Run

1. **Game Start** — `GameManager` initializes singleton managers (`SaveManager`, `DialogueManager`, `SteamManager`). `SaveManager.LoadMeta()` restores persistent progression (skill tree, total scrap, run count).
2. **Level Generation** — `LevelManager` requests a new level. `WfcGenerator` runs the Wave Function Collapse algorithm with constraint-adjacency rules from `BiomeRoomDatabase`, validates connectivity via BFS, and retries up to 10 times if the layout is disconnected.
3. **Wave Initiation** — `WaveManager.StartWaves()` begins the 5-wave sequence for the level. `WaveSpawner` spawns enemy groups based on `WaveConfig`, scaled by the current difficulty multiplier from `DifficultyManager`.
4. **Combat Loop** — `PlayerController` reads input through the `IInputSource` abstraction (PC or Deck), moves the `Rigidbody2D`, and fires the active `Weapon`. `EnemyManager` drives enemy AI via `NPCBehaviorTree` with optional `AdaptiveNNComponent` neural network adjustments.
5. **Wave Completion** — When all enemies are defeated, `WaveManager` transitions to `GracePeriod`, then the next wave. Emergency events (10% chance per wave) increase enemy counts and difficulty.
6. **Progression** — Defeated enemies drop currency tracked by `CurrencySystem`. Between runs, `ProgressionManager` and `SaveManager` persist meta-progression (skill tree upgrades, total scrap).
7. **Run End** — On death or level completion, `SaveManager` clears the checkpoint. `AchievementSystem` and `SecretTracker` update persistent records. `EndlessModeManager` activates for post-campaign content.

## Key Abstractions

| Abstraction | File | Purpose |
|---|---|---|
| `IInputSource` | `Assets/Scripts/Combat/InputMapper.cs` | Input abstraction layer — decouples player input from PC/Deck hardware. `PlayerController` calls `GetMove()`, `GetAim()`, `GetAttack()`. |
| `WfcGenerator.Slot` | `Assets/Scripts/Generation/WfcGenerator.cs` | Inner class representing a WFC grid cell with possible tile states, collapse tracking, and constraint propagation. |
| `WaveState` enum | `Assets/Scripts/Waves/WaveManager.cs` | Finite state machine for wave progression: `Inactive → Starting → Active → Clearing → GracePeriod → Completed`. |
| `DialogueNode` | `Assets/Scripts/Story/Dialogue/DialogueNode.cs` | Graph node for branch-choice dialogue with options, flag requirements, and consequences. |
| `StoryFlags` | `Assets/Scripts/Story/StoryFlags.cs` | Singleton key-value store for persistent narrative flags that gate dialogue options and story events. |
| `MetaSaveData` | `Assets/Scripts/Progression/SaveManager.cs` | Serializable DTO for meta-progression: total runs, scrap, skill tree, last played timestamp. |
| `WaveEntry` | `Assets/Scripts/Waves/WaveConfig.cs` | Data structure defining enemy composition per wave (fast/weak, slow/strong, ranged, elite variants). |
| `BiomeRoomDatabase` | `Assets/Scripts/Generation/BiomeRoomDatabase.cs` | ScriptableObject database of room tiles with door-side connectivity rules used by WFC. |
| `StructuredLogger` | `Assets/Scripts/Logging/StructuredLogger.cs` | Static structured logger with timestamped, JSON-contextualized output at 5 severity levels. Replaces ad-hoc `Debug.Log`. |
| `PerformanceMonitor` | `Assets/Scripts/Performance/PerformanceMonitor.cs` | Singleton tracking FPS, frame time, and variance. Logs to console (color-coded) and `performance_log.txt`. |

## Directory Structure

```
Assets/Scripts/
├── AI/                    # Behavior trees and neural network adaptation
│   ├── NPCBehaviorTree.cs
│   ├── AdaptiveNNComponent.cs
│   └── NPCManager.cs
├── Achievements/          # Achievement definitions and tracking
│   ├── AchievementSystem.cs
│   └── AchievementDefinitions.cs
├── Accessibility/         # Accessibility features
│   └── AccessibilityManager.cs
├── Audio/                 # Audio playback management
│   └── AudioManager.cs
├── Bosses/                # Boss enemy behavior
│   └── Boss.cs
├── Campaign/              # Level progression, difficulty, boss encounters
│   ├── LevelManager.cs
│   ├── DifficultyManager.cs
│   ├── BossEncounter.cs
│   └── BiomeSelector.cs
├── Challenges/            # Challenge mode configuration
│   └── ChallengeManager.cs
├── Combat/                # Player controller, weapons, enemies, camera
│   ├── PlayerController.cs
│   ├── PlayerStats.cs
│   ├── WeaponSystem.cs
│   ├── EnemyManager.cs
│   ├── EnemySpawner.cs
│   ├── BossSpawner.cs
│   ├── HitDetection.cs
│   ├── CombatFeedbackFX.cs
│   ├── CameraFollow.cs
│   └── InputMapper.cs
├── Crafting/              # Crafting logic and recipe management
│   ├── CraftingManager.cs
│   ├── RecipeDatabase.cs
│   └── MaterialSystem.cs
├── Data/                  # Shared configuration data
│   └── ChallengeConfig.cs
├── Editor/                # Editor-only utilities
│   └── AssetBundleBuilder.cs
├── Gameplay/              # Challenge and endless mode logic
│   ├── ChallengeMode.cs
│   └── EndlessModeManager.cs
├── Generation/            # Procedural level generation (WFC + Noise)
│   ├── WfcGenerator.cs
│   ├── ConnectivityValidator.cs
│   ├── LevelSeedSystem.cs
│   ├── NoiseDetailGenerator.cs
│   └── BiomeRoomDatabase.cs
├── Inventory/             # Inventory management
│   ├── InventoryManager.cs
│   └── InventoryItem.cs
├── Logging/               # Structured logging
│   └── StructuredLogger.cs
├── Modding/               # Mod loading support
│   └── ModManager.cs
├── Monitoring/            # Health and reliability monitoring
│   ├── HealthMonitor.cs
│   └── CrashRecovery.cs
├── Networking/            # Network management (future use)
│   └── NetworkManager.cs
├── Performance/           # Performance monitoring and frame pacing
│   ├── PerformanceMonitor.cs
│   └── FrameRateLimiter.cs
├── Platform/              # Steam Deck-specific optimizations
│   ├── SteamDeckOptimizer.cs
│   └── DeckUIScaler.cs
├── Progression/           # Meta-progression, saves, skill tree, currency
│   ├── SaveManager.cs
│   ├── ProgressionManager.cs
│   ├── SkillTreeData.cs
│   ├── CurrencySystem.cs
│   ├── RunScaler.cs
│   ├── HUD.cs
│   └── HubUI.cs
├── Secrets/               # Secret discovery tracking
│   └── SecretTracker.cs
├── Steam/                 # Steamworks integration
│   └── SteamManager.cs
├── Story/                 # Dialogue, narrative, quests, NPCs
│   ├── Dialogue/
│   │   ├── DialogueManager.cs
│   │   └── DialogueNode.cs
│   ├── NPC/
│   │   ├── NPCComponent.cs
│   │   ├── QuestGiverNPC.cs
│   │   └── MerchantNPC.cs
│   ├── DialogueUI.cs
│   ├── NarrativeGraph.cs
│   ├── LegendCharacter.cs
│   ├── Quest.cs
│   ├── EndingManager.cs
│   ├── EnvironmentalStorytelling.cs
│   ├── EventManager.cs
│   ├── EventTriggerSystem.cs
│   ├── StoryEvent.cs
│   └── StoryFlags.cs
├── UI/                    # UI components and Steam Deck adaptations
│   ├── EndlessModeUI.cs
│   ├── AchievementPopup.cs
│   ├── WaveHUDIndicator.cs
│   ├── UIDescaler.cs
│   ├── FontScaler.cs
│   ├── ControllerNavigationHelper.cs
│   └── TouchTargetEnhancer.cs
├── Waves/                 # Wave spawning and progression
│   ├── WaveManager.cs
│   ├── WaveSpawner.cs
│   ├── WaveConfig.cs
│   └── WaveHUDIndicator.cs
└── UIDescaler.cs          # (legacy — see UI/UIDescaler.cs)
```

## Design Patterns

### Singleton Managers
Global services use the singleton pattern with `DontDestroyOnLoad` to persist across scene transitions. Each singleton performs duplicate-instance destruction in `Awake()`:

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

Singletons identified in the codebase: `SaveManager`, `DialogueManager`, `WaveManager`, `PerformanceMonitor`, `AchievementSystem`, `StoryFlags`, and `ProgressionManager` (referenced by `SaveManager`).

### Event-Driven Communication
Systems communicate through C# `Action`/`event` delegates rather than direct references. Key event patterns:

- **Wave events**: `OnWaveStateChanged`, `OnWaveCompleted`, `OnEnemiesRemainingChanged` on `WaveManager`
- **Dialogue events**: `OnDialogueStarted`, `OnDialogueNodeChanged`, `OnDialogueEnded` on `DialogueManager`
- **Steam events**: `OnSteamInitialized` on `SteamManager`
- **Central EventManager**: `Assets/Scripts/Story/EventManager.cs` provides a decoupled pub-sub bus for story-related events

### Input Abstraction
`PlayerController` depends on `IInputSource` rather than Unity's input system directly. This allows swapping between `PCInput` (WASD + mouse) and a Deck-specific input source without modifying combat logic.

### Strategy: WFC Constraint Propagation
`WfcGenerator` implements the Wave Function Collapse algorithm with:
1. **Slot initialization** — each grid cell starts with all possible room tiles
2. **Constraint propagation** — door-side matching rules eliminate incompatible tiles from neighbors
3. **Entropy-based collapse** — cells with fewest possibilities collapse first
4. **Connectivity validation** — BFS flood-fill ensures all rooms form a connected graph; retries with new seeds if disconnected

## Cross-Cutting Concerns

### Logging
All production logging uses `StructuredLogger` (static class, `SciFiRogueLite.Logging` namespace) with five severity levels: `Debug`, `Info`, `Warning`, `Error`, `Critical`. Each log entry includes an ISO 8601 timestamp and optional JSON-serialized context. Ad-hoc `Debug.Log` calls remain in some managers during development but should migrate to `StructuredLogger`.

### Performance Monitoring
`PerformanceMonitor` tracks FPS, average frame time, and frame time variance every second. Output is color-coded (green ≥30fps, yellow ≥25fps, red <25fps) and appended to `performance_log.txt` in `Application.persistentDataPath`. `FrameRateLimiter` enforces target frame rates for Steam Deck compatibility.

### Steam Integration
`SteamManager` initializes Steamworks.NET via `SteamAPI.Init()` and calls `SteamAPI.RunCallbacks()` each frame. It exposes an `OnSteamInitialized` event for systems that depend on Steam being ready (achievements, cloud saves). <!-- VERIFY: Steam App ID configuration -->

### Save System
`SaveManager` handles three categories of persistence, all using `JsonUtility` serialization to `Application.persistentDataPath`:
- **Meta saves** (`save_meta.json`) — permanent progression across runs (skill tree, total scrap, run count)
- **Checkpoint saves** (`save_checkpoint.json`) — mid-run resume state (player position, room index, zone index)
- **Achievement/Secret saves** (`save_achievements.json`, `save_secrets.json`) — persistent unlock tracking

### Reliability
`CrashRecovery` (`Assets/Scripts/Reliability/`) and `HealthMonitor` (`Assets/Scripts/Monitoring/`) provide runtime stability monitoring. `ModManager` (`Assets/Scripts/Modding/`) enables community content loading. `NetworkManager` (`Assets/Scripts/Networking/`) is scaffolded for future multiplayer support.
