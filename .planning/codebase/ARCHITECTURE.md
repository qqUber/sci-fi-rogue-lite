# Architecture

## Pattern

- **Primary:** Unity Component-Based (MonoBehaviour)
- **Secondary:** Event-Driven (central EventManager)

## Layers

| Layer | Responsibility | Key Modules |
|-------|---------------|-------------|
| Core | Game loop, entry point | PlayerController, GameManager |
| Combat | Damage, weapons, enemies | WeaponSystem, EnemyManager, HitDetection |
| Progression | Saves, skills, currency | SaveManager, ProgressionManager, SkillTree |
| Generation | Procedural levels | WfcGenerator, BiomeSelector, ConnectivityValidator |
| Story | Narrative, events, dialogue | EventManager, DialogueManager, Quest |
| UI | HUD, menus | HUD, HubUI, DialogueUI |

## Data Flow

1. **Game Start** → LevelManager.LoadLevel() → WfcGenerator.Generate() → Player spawns
2. **Combat Loop** → Input → PlayerController → WeaponSystem → Enemy hits → XP/scrap
3. **Progression** → Collect scrap → SaveManager → Skill tree updates
4. **Story Events** → EventTriggerSystem → Random/conditional events → Narrative display

## Key Abstractions

### IInputSource
- **Purpose:** Abstract input between PC and Steam Deck
- **Interface:** `Assets/Scripts/Combat/InputMapper.cs`
- **Implementations:** PCInput, DeckInput

### IWeapon
- **Purpose:** Pluggable weapon system
- **Interface:** `Weapon` class
- **Implementations:** Various weapon types via WeaponSystem

### Save Data
- **Purpose:** Serialization abstraction
- **Classes:** MetaSaveData, CheckpointSaveData
- **Location:** `Assets/Scripts/Progression/SaveManager.cs`

## Entry Points

- `Assets/Scenes/` — Unity scene files
- `Assets/Scripts/Combat/PlayerController.cs` — Core player loop
- `Assets/Scripts/Campaign/LevelManager.cs` — Level transitions

## System Communication

- **EventManager** — Central event bus for decoupled communication
- **Direct references** — Some managers use singleton pattern (Instance)

## Cross-Cutting Concerns

- **Logging:** `Assets/Scripts/Logging/StructuredLogger.cs`
- **Error Handling:** Try-catch in async operations, error UI feedback
- **Performance:** `Assets/Scripts/Performance/PerformanceMonitor.cs`, FrameRateLimiter
