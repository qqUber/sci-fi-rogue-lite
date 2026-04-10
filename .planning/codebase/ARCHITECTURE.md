# Architecture

**Analysis Date:** 2026-04-09

## Pattern Overview

**Overall:** Unity Component-Based with Singleton Managers

**Key Characteristics:**
- Each system encapsulated as `MonoBehaviour` attached to GameObjects
- Global services use singleton pattern with `DontDestroyOnLoad`
- Event-driven communication via `EventManager` and C# `Action`/`event` delegates
- Input abstraction decouples platform-specific input from combat logic
- Procedural generation via Wave Function Collapse (WFC) algorithm

## Layers

**Core Loop (Combat & Gameplay):**
- Purpose: Player movement, combat, enemy AI, weapon systems
- Location: `Assets/Scripts/Combat/`
- Contains: `PlayerController`, `WeaponSystem`, `EnemyManager`, `HitDetection`
- Depends on: `InputMapper` (input abstraction), `WaveManager` (spawning)
- Used by: `LevelManager`, `EndlessModeManager`

**Generation (Procedural Level Building):**
- Purpose: Generate playable levels using WFC algorithm with connectivity validation
- Location: `Assets/Scripts/Generation/`, `Assets/Scripts/WorldGen/`
- Contains: `WfcGenerator`, `ConnectivityValidator`, `BiomeRoomDatabase`
- Depends on: `BiomeRoomDatabase` (ScriptableObject config)
- Used by: `LevelManager`

**Progression (Meta-Game & Persistence):**
- Purpose: Skill trees, currency, save/load system, run state management
- Location: `Assets/Scripts/Progression/`
- Contains: `SaveManager`, `ProgressionManager`, `SkillTreeData`, `CurrencySystem`
- Depends on: `SteamManager` (cloud saves), file system
- Used by: `GameManager`, UI systems

**Campaign (Level Progression):**
- Purpose: Manage campaign flow, difficulty scaling, boss encounters
- Location: `Assets/Scripts/Campaign/`
- Contains: `LevelManager`, `DifficultyManager`, `BossEncounter`
- Depends on: `WaveManager`, `EnemySpawner`, `BossSpawner`
- Used by: `GameManager`

**Story (Narrative & Events):**
- Purpose: Dialogue system, quest tracking, story flags, events
- Location: `Assets/Scripts/Story/`
- Contains: `DialogueManager`, `EventManager`, `StoryFlags`, `NarrativeGraph`
- Depends on: `StoryFlags` (persistent state)
- Used by: `NPCComponent`, `QuestGiverNPC`

**Platform (Steam Deck Integration):**
- Purpose: Platform-specific optimizations, Steam integration, UI scaling
- Location: `Assets/Scripts/Platform/`, `Assets/Scripts/Steam/`
- Contains: `SteamDeckOptimizer`, `SteamManager`, `DeckUIScaler`
- Depends on: Steamworks.NET SDK
- Used by: Bootstrap, `PerformanceMonitor`

## Data Flow

**Typical Run Flow:**

1. **Game Start** — `GameManager` initializes singleton managers (`SaveManager`, `DialogueManager`, `SteamManager`). `SaveManager.LoadMeta()` restores persistent progression (skill tree, total scrap, run count).

2. **Level Generation** — `LevelManager` requests new level. `WfcGenerator` runs Wave Function Collapse with constraint-adjacency rules from `BiomeRoomDatabase`, validates connectivity via BFS, retries up to 10 times if disconnected.

3. **Wave Initiation** — `WaveManager.StartWaves()` begins 5-wave sequence. `WaveSpawner` spawns enemy groups based on `WaveConfig`, scaled by `DifficultyManager`.

4. **Combat Loop** — `PlayerController` reads input through `IInputSource` (PC or Deck), moves `Rigidbody2D`, fires active `Weapon`. `EnemyManager` drives enemy AI via `NPCBehaviorTree`.

5. **Wave Completion** — When all enemies defeated, `WaveManager` transitions to `GracePeriod`, then next wave. Emergency events (10% chance per wave) increase difficulty.

6. **Progression** — Defeated enemies drop currency tracked by `CurrencySystem`. Between runs, `ProgressionManager` and `SaveManager` persist meta-progression.

7. **Run End** — On death or level completion, `SaveManager` clears checkpoint. `AchievementSystem` and `SecretTracker` update persistent records. `EndlessModeManager` activates for post-campaign content.

## Key Abstractions

**IInputSource (Input Abstraction):**
- Purpose: Decouple player input from PC/Deck hardware
- Location: `Assets/Scripts/Combat/InputMapper.cs`
- Pattern: Interface with `GetMove()`, `GetAim()`, `GetAttack()`, `GetDash()` methods

**WfcGenerator.Slot (WFC Algorithm):**
- Purpose: Inner class representing WFC grid cell with possible tile states
- Location: `Assets/Scripts/Generation/WfcGenerator.cs`
- Pattern: Entropy-based collapse with constraint propagation

**WaveState Enum (State Machine):**
- Purpose: Finite state machine for wave progression
- Location: `Assets/Scripts/Waves/WaveManager.cs`
- Values: `Inactive → Starting → Active → Clearing → GracePeriod → Completed`

**DialogueNode (Graph Node):**
- Purpose: Branch-choice dialogue with options, flag requirements, consequences
- Location: `Assets/Scripts/Story/Dialogue/DialogueNode.cs`
- Pattern: Graph structure with weighted edges

**StoryFlags (Persistent State):**
- Purpose: Singleton key-value store for persistent narrative flags
- Location: `Assets/Scripts/Story/StoryFlags.cs`
- Pattern: Dictionary-backed flag tracking

**MetaSaveData (Data Transfer):**
- Purpose: Serializable DTO for meta-progression
- Location: `Assets/Scripts/Progression/SaveManager.cs`
- Contains: Total runs, scrap, skill tree, last played timestamp

## Entry Points

**RuntimeSceneBootstrapper:**
- Location: `Assets/Scripts/Bootstrap/RuntimeSceneBootstrapper.cs`
- Triggers: On scene load
- Responsibilities: Initialize core singletons, validate dependencies

**SaveManager:**
- Location: `Assets/Scripts/Progression/SaveManager.cs`
- Triggers: Game start, checkpoint, run end
- Responsibilities: JSON serialization to `Application.persistentDataPath`

**WaveManager:**
- Location: `Assets/Scripts/Waves/WaveManager.cs`
- Triggers: Level start, wave completion, endless mode
- Responsibilities: Wave sequencing, spawn coordination, difficulty scaling

## Error Handling

**Strategy:** Try-catch with prefixed log messages

**Patterns:**
- `Debug.LogWarning` for recoverable issues
- `Debug.LogError` for failures with exception details
- `StructuredLogger` for production logging (5 severity levels)
- Defensive null checking: `if (instance != null)`

## Cross-Cutting Concerns

**Logging:** `StructuredLogger` in `Assets/Scripts/Logging/StructuredLogger.cs` with 5 severity levels (Debug, Info, Warning, Error, Critical), ISO 8601 timestamps, optional JSON context

**Performance Monitoring:** `PerformanceMonitor` tracks FPS, frame time, variance every second with color-coded output to `performance_log.txt`

**Steam Integration:** `SteamManager` initializes Steamworks.NET via `SteamAPI.Init()`, calls `SteamAPI.RunCallbacks()` each frame, exposes `OnSteamInitialized` event

**Save System:** `SaveManager` handles meta saves (`save_meta.json`), checkpoint saves (`save_checkpoint.json`), achievement/secret saves via `JsonUtility`

---

*Architecture analysis: 2026-04-09*