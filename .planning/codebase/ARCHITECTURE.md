# Architecture

**Analysis Date:** 2026-04-04

## Pattern Overview

**Overall:** Modular, feature-based architecture with clear separation of concerns

**Key Characteristics:**
- Feature-based organization (Combat, Generation, Progression)
- Interface abstraction for platform-specific implementations (IInputSource)
- Manager pattern for systemic game systems
- Data-oriented design for progression and configuration
- Event-driven communication through Unity's messaging system

## Layers

**[Presentation Layer]:**
- Purpose: Handles visual representation and user input
- Location: `Assets/Scripts/Combat/` (PlayerController, CameraFollow, CombatFeedbackFX), `Assets/Scripts/Progression/` (HUD, HubUI)
- Contains: MonoBehaviours attached to GameObjects for rendering and input handling
- Depends on: Domain layer for game logic, Unity Engine
- Used by: Player interaction systems

**[Domain Layer]:**
- Purpose: Contains core game logic and rules
- Location: `Assets/Scripts/Combat/` (WeaponSystem, HitDetection, EnemyManager), `Assets/Scripts/Generation/` (WfcGenerator, ConnectivityValidator, LevelSeedSystem), `Assets/Scripts/Progression/` (ProgressionManager, CurrencySystem, SaveManager, SkillTreeData)
- Contains: Game mechanics, procedural generation algorithms, progression systems
- Depends on: Utility interfaces, data models
- Used by: Presentation layer for behavior

**[Data Layer]:**
- Purpose: Manages persistent data and configuration
- Location: `Assets/Scripts/Progression/` (SaveManager, CurrencySystem, SkillTreeData), `Assets/Scripts/Generation/` (BiomeRoomDatabase)
- Contains: Save data structures, progression data, procedural generation rules
- Depends on: Unity serialization system
- Used by: Domain layer for state persistence

## Data Flow

**[Player Input Flow]:**

1. InputMapper reads platform-specific input (PC/Deck)
2. InputMapper sends normalized input to PlayerController via IInputSource interface
3. PlayerController processes movement and attack inputs
4. PlayerController directs WeaponSystem to fire
5. WeaponSystem creates Projectile objects with appropriate behavior
6. HitDetection monitors collisions and applies damage
7. CombatFeedbackFX generates visual/audio effects
8. EnemyManager processes enemy AI and behavior

**[Level Generation Flow]:**

1. WfcGenerator initializes with BiomeRoomDatabase and room rules
2. WfcGenerator creates level grid using Wave Function Collapse algorithm
3. ConnectivityValidator validates generated level for spawn-to-exit path
4. If validation fails, WfcGenerator regenerates with new seed
5. Valid level is instantiated in the game world
6. NoiseDetailGenerator adds procedural detail to generated tiles

**[Progression Flow]:**

1. RunScaler adjusts difficulty based on player progress
2. CurrencySystem manages resource acquisition and spending
3. SaveManager persists player progress between sessions
4. HubUI displays progression options between runs
5. SkillTreeData defines available upgrades and their effects

## Key Abstractions

**[IInputSource]:**
- Purpose: Abstracts platform-specific input handling
- Examples: `Assets/Scripts/Combat/InputMapper.cs`
- Pattern: Strategy pattern - PCInput and SteamDeckInput implementations

**[Weapon System]:**
- Purpose: Encapsulates weapon behavior and properties
- Examples: `Assets/Scripts/Combat/WeaponSystem.cs` and derived classes
- Pattern: Component-based design - weapons as modular attachments

**[Manager Pattern]:**
- Purpose: Provides centralized access to systemic game functionality
- Examples: EnemyManager, ProgressionManager, SaveManager
- Pattern: Singleton-like access through FindObjectOfType or scene references

**[Data Containers]:**
- Purpose: Hold configuration and progression data
- Examples: SkillTreeData, BiomeRoomDatabase
- Pattern: ScriptableObject-derived classes for editor-friendly data

## Entry Points

**[Game Initialization]:**
- Location: Various MonoBehaviour Awake/Start methods
- Triggers: Unity engine instantiation of GameObjects
- Responsibilities: Initialize systems, set up references, begin gameplay

**[Player Controller]:**
- Location: `Assets/Scripts/Combat/PlayerController.cs`
- Triggers: Attached to player GameObject, Awake() method
- Responsibilities: Set up input abstraction, initialize weapons, handle input loop

**[Level Generator]:**
- Location: `Assets/Scripts/Generation/WfcGenerator.cs`
- Triggers: Attached to level manager GameObject, Start() method
- Responsibilities: Generate procedural level, validate connectivity

**[Progression Manager]:**
- Location: `Assets/Scripts/Progression/ProgressionManager.cs`
- Triggers: Attached to persistence GameObject, Awake() method
- Responsibilities: Load saved state, manage run progression

## Error Handling

**Strategy:** Defensive null checking with graceful degradation

**Patterns:**
- Null checks before accessing arrays/components (PlayerController lines 45, 77, 88)
- Default fallback implementations (PlayerController lines 39-40 for input source)
- Warning logs for invalid states (WfcGenerator line 273)
- Early return patterns to prevent invalid operations

## Cross-Cutting Concerns

**Logging:** Debug.Log and Debug.LogWarning for development diagnostics
**Validation:** ConnectivityValidator provides reusable level validation
**Authentication:** Not applicable (single-player local game)
**Configuration:** Inspector-exposed fields in MonoBehaviour scripts for tuning

---

*Architecture analysis: 2026-04-04*