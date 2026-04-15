<!-- generated-by: gsd-doc-writer -->
# Configuration Guide

Project-wide configuration reference for Sci-Fi Rogue Lite. Covers ScriptableObject assets, save system, performance targets, Steam integration, and input mappings.

---

## Table of Contents

- [Project Settings](#project-settings)
- [Build Configuration](#build-configuration)
- [ScriptableObject Configurations](#scriptableobject-configurations)
  - [BiomeRoomDatabase](#biomeroomdatabase)
  - [CraftingRecipe](#craftingrecipe)
  - [SkillTreeData](#skilltreedata)
  - [WaveConfig](#waveconfig)
  - [AchievementDefinitions](#achievementdefinitions)
  - [ChallengeConfig](#challengeconfig)
- [Save System](#save-system)
- [Performance Settings](#performance-settings)
- [Steam Integration](#steam-integration)
- [Input Configuration](#input-configuration)
- [Logging & Monitoring](#logging--monitoring)

---

## Project Settings

| Setting | Value | Notes |
|---------|-------|-------|
| **Engine** | Unity 6.5 | Official project version |
| **Render Pipeline** | URP | Universal Render Pipeline for 2.5D |
| **Language** | C# | .NET Standard 2.1 |
| **Primary Namespace** | `SciFiRogueLite.*` | All scripts under this root |
| **Target Platforms** | Windows (PC + Steam Deck) | No mobile support |
| **Input System** | Unity Input System 1.0+ | Abstraction layer with PC/Deck profiles |
| **Physics** | Rigidbody2D | Top-down 2D physics, gravity disabled on player |

### Script Creation Menus

ScriptableObjects are created via Unity's context menus:

| Asset Type | Menu Path |
|------------|-----------|
| Room Database | `Create > Roguelite > Room Database` |
| Skill Tree | `Create > SciFiRogueLite > Skill Tree` |
| Wave Config | `Create > SciFiRogueLite > Wave Configuration` |
| Crafting Recipe | `Create > Crafting > Recipe` |
| Challenge Config | `Create > SciFiRogueLite > Challenge Config` |

---

## Build Configuration

### PC Build

| Setting | Value |
|---------|-------|
| **Platform** | Windows (x86_64) |
| **Target Frame Rate** | 60 FPS (adaptive) |
| **Resolution** | Windowed or Fullscreen (user-selectable) |
| **VSync** | Disabled by default |

### Steam Deck Build

| Setting | Value | Location |
|---------|-------|----------|
| **Platform** | Windows (x86_64) — runs via Proton | — |
| **Native Resolution** | 1280×800 | `SteamDeckOptimizer.Awake()` |
| **Target Frame Rate** | 60 FPS | `FrameRateLimiter.targetFPS` |
| **Minimum Frame Rate** | 30 FPS | `FrameRateLimiter.minFPS` |
| **VSync** | Disabled | `SteamDeckOptimizer.enableVSync` |
| **Resolution Scale** | 0.8 (80%) | `SteamDeckOptimizer.resolutionScale` |
| **Fullscreen Mode** | FullScreenWindow | `SteamDeckOptimizer.Awake()` |
| **UI Scale Factor** | 1.2× | `DeckUIScaler.uiScaleFactor` |
| **Touch Target Size** | 48px minimum | `DeckUIScaler.touchTargetSize` |

The `SteamDeckOptimizer` component auto-detects Deck hardware via `SystemInfo.deviceModel.Contains("Steam Deck")` and applies optimizations at `Awake()`.

### Build Pipeline

1. Configure build target in Unity: **File > Build Settings > Windows**
2. Set architecture to **x86_64**
3. For Deck: ensure resolution is set to 1280×800 in player settings
4. Build and deploy — the `SteamDeckOptimizer` handles runtime adjustments

---

## ScriptableObject Configurations

### BiomeRoomDatabase

**File:** `Assets/Scripts/Generation/BiomeRoomDatabase.cs`

Central database for procedural level generation. Defines biomes, their room templates, and connection rules.

#### Biome Properties

| Property | Type | Description |
|----------|------|-------------|
| `name` | string | Biome identifier (e.g., `"SpaceStation"`, `"Colony"`, `"AbandonedShip"`) |
| `rooms` | RoomTemplate[] | Array of room templates available in this biome |
| `floorMaterial` | Material | Floor rendering material |
| `wallMaterial` | Material | Wall rendering material |
| `ambientColor` | Color | Ambient lighting color for the biome |
| `accentColor` | Color | Accent/highlight color for the biome |
| `difficultyWeight` | int | Relative difficulty (1 = easiest, higher = harder) |

#### RoomTemplate Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `roomId` | string | — | Unique room identifier |
| `prefab` | GameObject | null | Prefab to instantiate |
| `doors` | DoorConnection[] | — | N/S/E/W connection points |
| `validNextBiomes` | int[] | `[0, 1, 2]` | Biome indices that can follow this room |
| `minEnemies` | int | 0 | Minimum enemies to spawn |
| `maxEnemies` | int | 3 | Maximum enemies to spawn |
| `hasChests` | bool | false | Whether room contains loot chests |
| `isStartRoom` | bool | false | Marks the run's starting room |
| `isBossRoom` | bool | false | Marks a boss encounter room |
| `isExitRoom` | bool | false | Marks the level exit room |

#### DoorConnection Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `direction` | DoorDirection | — | North(0), South(1), East(2), West(3) |
| `isOpen` | bool | true | Whether the door is passable |
| `requiresKey` | bool | false | Whether a key item is needed |
| `requiredItemId` | string | null | ID of required key item |
| `position` | Vector2 | (0,0) | Relative position in room |

#### Default Biomes

The database ships with 3 default biomes:

| Biome | Ambient Color | Accent Color | Difficulty Weight |
|-------|--------------|--------------|-------------------|
| SpaceStation | (0.2, 0.3, 0.5) | (0.4, 0.8, 1.0) | 1 |
| Colony | (0.3, 0.2, 0.1) | (1.0, 0.5, 0.2) | 2 |
| AbandonedShip | (0.1, 0.15, 0.1) | (0.3, 0.8, 0.4) | 3 |

---

### CraftingRecipe

**File:** `Assets/Scripts/Crafting/RecipeDatabase.cs`

Defines individual crafting recipes and the database that loads them.

#### Recipe Properties

| Property | Type | Description |
|----------|------|-------------|
| `recipeName` | string | Unique recipe identifier |
| `description` | string | Tooltip description |
| `craftedItemPrefab` | GameObject | Prefab of the crafted item |
| `craftedInventoryItem` | InventoryItem | Inventory representation |
| `requiredMaterials` | List\<MaterialRequirement\> | Materials needed to craft |
| `isDiscovered` | bool | Whether the player has found this recipe |

#### MaterialRequirement

| Property | Type | Description |
|----------|------|-------------|
| `material` | MaterialType | Type of material required |
| `amount` | int | Quantity needed |

#### Available Material Types

Defined in `MaterialSystem.cs`:

- `ScrapMetal`
- `CircuitBoard`
- `PowerCore`
- `OrganicTissue`
- `CrystalShard`
- `NaniteGel`
- `AlloyPlate`
- `EnergyCell`

#### Recipe Loading

Recipes are loaded at runtime from the `Resources/Recipes/` folder via `Resources.LoadAll<CraftingRecipe>("Recipes")`. Place all recipe `.asset` files in this directory.

---

### SkillTreeData

**File:** `Assets/Scripts/Progression/SkillTreeData.cs`

Branching skill tree with 3 branches: Combat, Defense, and Utility.

#### Structure

```
SkillTreeData
├── branches (List<SkillBranch>)
│   ├── branchId: "combat" | "defense" | "utility"
│   ├── displayName: UI label
│   ├── description: Flavor text
│   ├── branchColor: UI color
│   ├── maxUnlocks: 5 (default)
│   └── nodes (List<SkillNode>)
│       ├── nodeId: Unique identifier
│       ├── displayName: UI label
│       ├── description: Tooltip
│       ├── cost: Scrap cost to unlock
│       ├── unlocked: Current state
│       ├── prerequisites: string[] of required node IDs
│       ├── tier: 0 = root, 1 = tier 1, etc.
│       ├── positionInTier: Order within tier
│       └── effect (SkillEffect)
│           ├── type: EffectType enum
│           ├── value: Numeric modifier
│           └── modifierId: Reference to stat
```

#### Effect Types

| Effect Type | Description |
|-------------|-------------|
| `DamageBoost` | Increases player damage output |
| `AttackSpeed` | Increases attack frequency |
| `HealthMax` | Increases maximum health |
| `HealthRegen` | Adds health regeneration |
| `MoveSpeed` | Increases movement speed |
| `DefenseBoost` | Reduces incoming damage |
| `CritChance` | Increases critical hit probability |
| `CritDamage` | Increases critical hit damage |
| `ScrapBonus` | Bonus scrap earned from runs |
| `EnemySpeedSlow` | Reduces enemy movement speed |

#### Rules

- Nodes require all `prerequisites` to be unlocked before they can be purchased
- Each branch has a `maxUnlocks` limit (default: 5)
- `ResetTree()` clears all unlocks for a new game

---

### WaveConfig

**File:** `Assets/Scripts/Waves/WaveConfig.cs`

Defines enemy wave compositions and global wave settings.

#### WaveEntry Properties

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `waveNumber` | int | — | Wave identifier (1-based) |
| `fastWeakCount` | int | 0 | Number of FastWeak enemies |
| `slowStrongCount` | int | 0 | Number of SlowStrong enemies |
| `rangedCount` | int | 0 | Number of Ranged enemies |
| `eliteFastWeakCount` | int | 0 | Elite FastWeak enemies |
| `eliteSlowStrongCount` | int | 0 | Elite SlowStrong enemies |
| `eliteRangedCount` | int | 0 | Elite Ranged enemies |
| `difficultyBonus` | float | 0.0 | Additional difficulty multiplier |
| `gracePeriod` | float | 3.0 | Seconds before next wave |

#### Global Settings

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `baseDifficultyIncrease` | float | 0.15 | Difficulty multiplier increase per wave |
| `emergencyEventChance` | float | 0.1 | Probability of emergency event (0-1) |
| `emergencyEnemyMultiplier` | float | 2.0 | Enemy count multiplier during emergency |
| `emergencyRewardMultiplier` | float | 2.0 | Reward multiplier during emergency |
| `gracePeriod` | float | 3.0 | Default seconds between waves |

#### Default 5-Wave Configuration

| Wave | FastWeak | SlowStrong | Ranged | Elite | Difficulty Bonus |
|------|----------|------------|--------|-------|------------------|
| 1 | 2 | 1 | 0 | — | 0.00 |
| 2 | 2 | 2 | 1 | — | 0.15 |
| 3 | 2 | 1 | 1 | 1 FastWeak | 0.30 |
| 4 | 3 | 2 | 1 | 1 SlowStrong | 0.45 |
| 5 | 2 | 2 | 1 | 1 FastWeak, 1 Ranged | 0.60 |

Out-of-range waves are auto-generated with scaling: `scaleFactor = 1 + (difficultyTier * 0.25)` where `difficultyTier = (waveNumber - 1) / 3`.

---

### AchievementDefinitions

**File:** `Assets/Scripts/Achievements/AchievementDefinitions.cs`

Static definitions for all 11 achievements. Each achievement maps to a Steam achievement ID.

| Internal ID | Name | Description | Steam ID | Category | Trigger |
|-------------|------|-------------|----------|----------|---------|
| `WAVE_COMPLETE_1` | Wave Master | Complete your first wave | `ACH_WAVE_1` | Wave | WaveComplete |
| `WAVE_COMPLETE_5` | Wave Champion | Complete 5 waves in a single run | `ACH_WAVE_5` | Wave | WaveComplete |
| `ENDLESS_5` | Survivor | Reach wave 5 in endless mode | `ACH_ENDLESS_5` | Endless | EndlessWaveReached |
| `ENDLESS_10` | Endurance | Reach wave 10 in endless mode | `ACH_ENDLESS_10` | Endless | EndlessWaveReached |
| `CHALLENGE_COMPLETE` | Challenger | Complete a challenge mode | `ACH_CHALLENGE` | Challenge | ChallengeComplete |
| `SECRETS_ALL` | Explorer | Discover all secrets | `ACH_SECRETS_ALL` | Secret | SecretDiscovered |
| `FIRST_WIN` | First Victory | Complete your first run | `ACH_FIRST_WIN` | Special | RunComplete |
| `BOSS_KILL` | Boss Slayer | Defeat a boss | `ACH_BOSS_KILL` | Special | BossDefeated |
| `NO_DAMAGE` | Perfect | Complete a run taking no damage | `ACH_NO_DAMAGE` | Special | NoDamageRun |
| `SPEED_RUN` | Speed Demon | Complete a level in under 5 minutes | `ACH_SPEED_RUN` | Special | SpeedRun |
| `NO_UPGRADES` | Hardcore | Complete a run without purchasing upgrades | `ACH_NO_UPGRADES` | Special | NoUpgradesRun |
| `RUNS_10` | Veteran | Complete 10 runs | `ACH_RUNS_10` | Special | TotalRuns |

#### Achievement Categories

- `Wave` — Wave completion milestones
- `Endless` — Endless mode milestones
- `Challenge` — Challenge mode completion
- `Secret` — Secret discovery
- `Special` — Run-level achievements (victory, boss, speed, etc.)

---

### ChallengeConfig

**File:** `Assets/Scripts/Data/ChallengeConfig.cs`

Optional challenge modifiers that can be applied to runs for increased difficulty and rewards.

| Property | Type | Default | Description |
|----------|------|---------|-------------|
| `challengeId` | string | — | Unique challenge identifier |
| `displayName` | string | — | UI display name |
| `description` | string | — | Challenge description |
| `icon` | Sprite | null | Challenge icon |
| `difficultyMultiplier` | float | 1.0 | Overall difficulty scaling |
| `enemyHealthMultiplier` | float | 1.0 | Enemy health scaling |
| `enemyDamageMultiplier` | float | 1.0 | Enemy damage scaling |
| `enemySpeedMultiplier` | float | 1.0 | Enemy speed scaling |
| `scrapRewardMultiplier` | float | 1.0 | Scrap reward scaling |
| `disableHealthRegen` | bool | false | Disables health regeneration |
| `disableHealthPickups` | bool | false | Disables health pickups |
| `doubleEnemySpeed` | bool | false | Doubles enemy speed |
| `reducePlayerDamage` | bool | false | Reduces player damage output |
| `damageReductionAmount` | float | 0.5 | Amount of damage reduction |
| `unlockLevelRequirement` | int | 0 | Required level to unlock |
| `isSecret` | bool | false | Hidden challenge |

---

## Save System

**File:** `Assets/Scripts/Progression/SaveManager.cs`

The save system uses JSON serialization via `JsonUtility` and stores files in `Application.persistentDataPath`.

### Save File Locations

| File | Purpose | Persistence |
|------|---------|-------------|
| `save_meta.json` | Meta progression (total runs, scrap, skill tree) | Permanent across all sessions |
| `save_checkpoint.json` | Mid-run state (zone, room, health, position) | Cleared on run completion |
| `save_achievements.json` | Achievement unlock state | Permanent |
| `save_secrets.json` | Secret discovery progress | Permanent |

### Meta Save (`save_meta.json`)

Persisted between runs. Contains:

| Field | Type | Description |
|-------|------|-------------|
| `totalRuns` | int | Total number of runs attempted |
| `totalScrap` | int | Accumulated scrap currency |
| `lastPlayed` | DateTime | Timestamp of last session |
| `skillTree` | SkillTreeData | Branching upgrade tree state |

Saved on: run completion (`CompleteRun()`), manual save.
Loaded on: game start.

### Checkpoint Save (`save_checkpoint.json`)

Mid-run resume data. Contains:

| Field | Type | Description |
|-------|------|-------------|
| `runNumber` | int | Current run number |
| `zoneIndex` | int | Current zone (1-based) |
| `roomIndex` | int | Current room within zone |
| `currentHealth` | float | Player health at checkpoint |
| `maxHealth` | float | Player max health |
| `scrapCollected` | int | Scrap earned this run |
| `enemiesKilled` | int | Enemies killed this run |
| `startTime` | DateTime | Run start time |
| `playerPosition` | Vector3 | Player position for restoration |
| `unlockedSkillNodeIds` | List\<string\> | Skills unlocked during run |

Saved on: player death (if `currentRoom > 0`).
Cleared on: successful run completion.

### Save System Settings

| Setting | Default | Description |
|---------|---------|-------------|
| `autoSaveOnCheckpoint` | true | Auto-save when checkpoint is reached |
| `maxCheckpoints` | 3 | Number of checkpoints to retain |

### Error Handling

All save/load operations are wrapped in try-catch blocks. On failure:
- Save: logs error, does not crash
- Load: falls back to fresh game state (`InitializeNewGame()`)

---

## Performance Settings

### Frame Rate Targets

| Platform | Target FPS | Minimum FPS |
|----------|-----------|-------------|
| PC | 60 | 30 |
| Steam Deck | 60 | 30 |

**File:** `Assets/Scripts/Performance/FrameRateLimiter.cs`

The `FrameRateLimiter` component implements adaptive frame rate control:

| Setting | Default | Description |
|---------|---------|-------------|
| `targetFPS` | 60 | Target frame rate when performance allows |
| `minFPS` | 30 | Performance floor — never drops below this |
| `performanceHeadroomMS` | 5ms | Buffer to prevent frame drops |
| `adaptationSpeed` | 0.1 | How quickly to adapt (lower = faster) |

The system monitors actual FPS and dynamically adjusts `Application.targetFrameRate` between `minFPS` and `targetFPS` based on measured frame times.

### Performance Monitoring

**File:** `Assets/Scripts/Performance/PerformanceMonitor.cs`

Monitors and logs performance metrics at **1-second intervals**:

| Metric | Description |
|--------|-------------|
| Current FPS | Frames rendered in the last second |
| Average Frame Time | Mean frame duration in milliseconds |
| Frame Time Variance | Deviation from average frame time |

#### Performance Log Levels

| FPS Range | Log Color | Meaning |
|-----------|-----------|---------|
| ≥ 30 | Green | Healthy performance |
| 25–29 | Yellow | Approaching threshold |
| < 25 | Red | Below minimum target |

#### Performance Log File

Metrics are also appended to `performance_log.txt` in `Application.persistentDataPath` with timestamps for post-session analysis.

Format: `yyyy-MM-dd HH:mm:ss - FPS: X.X | Frame Time: X.XXms | Variance: X.XXms`

---

## Steam Integration

**File:** `Assets/Scripts/Steam/SteamManager.cs`

### Steamworks.NET Setup

The project uses [Steamworks.NET](https://github.com/rlabrecque/Steamworks.NET) for Steam platform integration.

#### Initialization Flow

1. `SteamManager.Awake()` runs `Packsize.Test()` and `DllCheck.Test()` to verify correct library version
2. Calls `SteamAPI.Init()` to initialize the Steam API
3. `SteamManager.Update()` calls `SteamAPI.RunCallbacks()` every frame
4. `SteamManager.OnDestroy()` calls `SteamAPI.Shutdown()` on exit
5. `OnSteamInitialized` event notifies dependent systems (e.g., AchievementSystem)

#### Requirements

- Steam client must be running for `SteamAPI.Init()` to succeed
- Game must be launched through Steam for achievements to sync
- Native Steamworks DLLs must match the target platform (checked at startup)

### Achievement Sync

**File:** `Assets/Scripts/Achievements/AchievementSystem.cs`

Achievements are tracked locally and synced to Steam when available:

1. On `SteamManager.OnSteamInitialized`, `SyncAllToSteam()` is called
2. Each unlock calls `SteamUserStats.SetAchievement(steamId)` followed by `SteamUserStats.StoreStats()`
3. If Steam is not initialized, achievements are queued and synced later
4. Local state is persisted via `save_achievements.json`

### Steam Achievement IDs

See the [AchievementDefinitions](#achievementdefinitions) section above for the full mapping of internal IDs to Steam achievement IDs (`ACH_*` prefix).

---

## Input Configuration

**File:** `Assets/Scripts/Combat/InputMapper.cs`

The game uses an input abstraction layer (`IInputSource`) with two implementations: `PCInput` and `DeckInput`. The `InputMapper` component auto-detects which to use based on joystick activity.

### PC Controls

| Action | Input | Axis/Button Name |
|--------|-------|------------------|
| Move | WASD / Arrow Keys | `Horizontal` / `Vertical` |
| Aim | Mouse position | Converted to world-space direction |
| Attack | Left Mouse Button | `Fire1` |
| Dash | Left Shift | `KeyCode.LeftShift` |
| Weapon 1 | 1 Key | `KeyCode.Alpha1` |
| Weapon 2 | 2 Key | `KeyCode.Alpha2` |
| Weapon 3 | 3 Key | `KeyCode.Alpha3` |

### Steam Deck Controls

| Action | Input | Axis/Button Name |
|--------|-------|------------------|
| Move | Left Stick | `JoystickX1` / `JoystickY1` (inverted) |
| Aim | Right Stick | `JoystickX2` / `JoystickY2` (inverted) |
| Attack | A Button | `Jump` |
| Dash | B Button | `Fire1` |
| Switch Weapon | X Button | `Fire2` |
| Pause/Menu | Start Button | `Submit` |

### Input Detection

The `InputMapper` auto-switches between PC and Deck input sources:
- If any joystick axis exceeds `0.1` threshold → switches to `DeckInput`
- If no joystick activity → switches to `PCInput`
- Switch events are logged to console for debugging
- Manual override available via `SetInputType(bool useDeck)`

### Dead Zone

Deck input applies a `0.2` dead zone on the movement stick. The aim stick has no dead zone for precision, but falls back to movement direction if no aim input is detected.

---

## Logging & Monitoring

### Structured Logger

**File:** `Assets/Scripts/Logging/StructuredLogger.cs`

Provides structured log output for debugging and diagnostics.

### Health Monitor

**File:** `Assets/Scripts/Monitoring/HealthMonitor.cs`

Monitors application health and reports issues.

### Crash Recovery

**File:** `Assets/Scripts/Reliability/CrashRecovery.cs`

Handles crash recovery and state restoration on unexpected termination.

---

## Platform-Specific Notes

### Steam Deck Detection

```csharp
SteamDeckOptimizer.IsRunningOnSteamDeck()
// Returns true if SystemInfo.deviceModel contains "Steam Deck"
```

### Deck-Specific Optimizations Applied at Runtime

- Resolution forced to 1280×800
- Fullscreen mode set to `FullScreenWindow`
- UI elements scaled by 1.2× for readability
- Touch targets enlarged to minimum 48px
- VSync disabled to reduce input latency

---

## Default Values

All configuration defaults are defined in the respective ScriptableObject classes or constant values. Common default values:

| Setting | Default Value | Source |
|---------|---------------|--------|
| Target Frame Rate | 60 FPS | `FrameRateLimiter.targetFPS` |
| Minimum Frame Rate | 30 FPS | `FrameRateLimiter.minFPS` |
| Input Dead Zone | 0.2 | `InputMapper.deadZone` |
| Max Checkpoints | 3 | `SaveManager.maxCheckpoints` |
| Base Difficulty Increase | 15% per wave | `WaveConfig.baseDifficultyIncrease` |
| Emergency Event Chance | 10% | `WaveConfig.emergencyEventChance` |
| Resolution Scale (Steam Deck) | 0.8 | `SteamDeckOptimizer.resolutionScale` |
| UI Scale Factor (Steam Deck) | 1.2× | `DeckUIScaler.uiScaleFactor` |

---

## Config File Format

This project uses Unity's ScriptableObject system for configuration instead of external config files. ScriptableObjects are serialized assets that can be edited in the Unity Editor and loaded at runtime.

### ScriptableObject Types

| Type | File Location | Format |
|------|---------------|--------|
| `BiomeRoomDatabase` | `Assets/Resources/BiomeData/` | Serialized RoomTemplate[] arrays |
| `CraftingRecipe` | `Assets/Resources/Recipes/` | Serialized material requirements and item data |
| `SkillTreeData` | `Assets/Resources/SkillTrees/` | Serialized branch/node structures |
| `WaveConfig` | `Assets/Resources/WaveConfigs/` | Serialized wave definitions |
| `AchievementDefinitions` | Built-in static class | Static definitions in code |
| `ChallengeConfig` | `Assets/Resources/Challenges/` | Serialized challenge modifiers |

### Loading Configuration

Configurations are loaded using `Resources.LoadAll<T>()` or created via Unity's context menus:

```csharp
// Load all recipes
CraftingRecipe[] recipes = Resources.LoadAll<CraftingRecipe>("Recipes");

// Create via menu
// Create > Roguelite > Room Database
```

## Required vs Optional Settings

### Startup-Failure Settings

The following settings will cause the application to fail on startup if missing or invalid:

| Setting | Location | Failure Condition |
|---------|----------|-------------------|
| `BiomeRoomDatabase.biomes` | `BiomeRoomDatabase.cs` | Null or empty biome array |
| `WaveConfig.waves` | `WaveConfig.cs` | Null or empty wave list |
| `SteamManager` initialization | `SteamManager.cs` | Steamworks.NET DLL missing on target platform |
| `SaveManager.savePath` | `SaveManager.cs` | Invalid persistent data path |

### Optional Settings with Defaults

All other settings have default values and will not prevent startup:

| Setting | Default | Source |
|---------|---------|--------|
| Frame rate limits | 60 FPS target, 30 min | `FrameRateLimiter.cs` |
| Input dead zones | 0.2 | `InputMapper.cs` |
| UI scale factors | 1.0 (PC), 1.2 (Deck) | `DeckUIScaler.cs` |
| Save file names | "save_meta.json", etc. | `SaveManager.cs` |
| Wave difficulty scaling | 0.15 per wave | `WaveConfig.cs` |

## Per-Environment Overrides

### Development vs Production

The project supports different configurations for development and production through:

| Override Method | Description | Example |
|----------------|-------------|---------|
| **Unity Build Profiles** | Different Player Settings per build target | PC build: 1920x1080, Deck build: 1280x800 |
| **ScriptableObject Variants** | Different asset files for different environments | `WaveConfig_Dev.asset`, `WaveConfig_Prod.asset` |
| **Conditional Compilation** | `#if UNITY_EDITOR` blocks for dev features | Debug logging enabled in editor only |
| **Environment Variables** | Runtime platform detection | `SteamDeck=1` enables Deck optimizations |

### Platform-Specific Overrides

| Platform | Override | Implementation |
|----------|----------|----------------|
| **Steam Deck** | Resolution, UI scale, input | `SteamDeckOptimizer.cs`, `DeckUIScaler.cs` |
| **Windows PC** | Full resolution, standard UI | Default settings |
| **Editor** | Debug features, test tools | `#if UNITY_EDITOR` blocks |
| **Build** | Optimized settings, no debug | Build-time defines |

---

## Environment Variables

| Variable | Required | Default | Description |
|----------|----------|---------|-------------|
| `SteamDeck` | Optional | — | Set to "1" when running on Steam Deck hardware (used for platform detection) |

This environment variable is checked at runtime in `SteamInputManager.cs` and `UIDescaler.cs` to enable Steam Deck-specific optimizations.

All other configuration is handled through:

| Configuration Type | Description |
|--------------------|-------------|
| **ScriptableObject assets** | Game data (waves, biomes, skills, recipes, achievements, challenges) |
| **Unity Player Settings** | Build target, graphics pipeline, platform, and runtime settings |
| **In-code constants** | Performance targets, input mappings, save paths, difficulty scaling factors |

No `.env` files are required. Values are compiled into the build or stored as Unity assets.
