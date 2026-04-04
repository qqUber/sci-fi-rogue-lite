# Codebase Structure

**Analysis Date:** 2026-04-04

## Directory Layout

```
sci-fi-rogue-lite/
├── Assets/                   # Unity project assets
│   └── Scripts/              # All C# source code
│       ├── Combat/           # Combat-related systems
│       ├── Generation/       # Procedural level generation
│       └── Progression/      # Player progression and persistence
├── .planning/                # GSD planning documents
│   └── codebase/             # Codebase analysis documents
├ .git/                       # Git version control
└── AGENTS.md                 # Project-specific agent instructions
```

## Directory Purposes

**[Assets/Scripts/Combat]:**
- Purpose: Combat mechanics, player controls, weapon systems, enemy behavior
- Contains: PlayerController, WeaponSystem, EnemyManager, HitDetection, input handling, visual feedback
- Key files: `PlayerController.cs`, `WeaponSystem.cs`, `EnemyManager.cs`, `InputMapper.cs`

**[Assets/Scripts/Generation]:**
- Purpose: Procedural level generation and validation
- Contains: WfcGenerator (Wave Function Collapse), ConnectivityValidator, LevelSeedSystem, NoiseDetailGenerator, BiomeRoomDatabase
- Key files: `WfcGenerator.cs`, `ConnectivityValidator.cs`, `BiomeRoomDatabase.cs`

**[Assets/Scripts/Progression]:**
- Purpose: Player progression, save systems, UI, and run management
- Contains: ProgressionManager, CurrencySystem, SaveManager, SkillTreeData, HUD, HubUI, RunScaler
- Key files: `ProgressionManager.cs`, `SaveManager.cs`, `CurrencySystem.cs`, `HUD.cs`

## Key File Locations

**Entry Points:**
- `Assets/Scripts/Combat/PlayerController.cs`: Main player input and movement handling
- `Assets/Scripts/Generation/WfcGenerator.cs`: Procedural level generation entry point
- `Assets/Scripts/Progression/ProgressionManager.cs`: Manages overall game progression and run state

**Configuration:**
- `Assets/Scripts/Generation/BiomeRoomDatabase.cs`: Defines room types and generation rules
- `Assets/Scripts/Progression/SkillTreeData.cs`: Defines available player upgrades and skills
- Inspector-exposed fields in all MonoBehaviour scripts for tuning parameters

**Core Logic:**
- `Assets/Scripts/Combat/WeaponSystem.cs`: Weapon firing and projectile behavior
- `Assets/Scripts/Combat/HitDetection.cs`: Collision detection and damage application
- `Assets/Scripts/Generation/ConnectivityValidator.cs`: Ensures generated levels are solvable
- `Assets/Scripts/Combat/EnemyManager.cs`: Enemy spawning and AI behavior

**Testing:**
- No formal test directory detected - appears to rely on manual validation and Unity play mode

## Naming Conventions

**Files:**
- PascalCase matching class name: `PlayerController.cs` contains `public class PlayerController`
- Descriptive names indicating responsibility: `ConnectivityValidator.cs`, `CurrencySystem.cs`

**Directories:**
- Feature-based grouping: Combat/, Generation/, Progression/
- PascalCase folder names matching C# namespace conventions

## Where to Add New Code

**New Feature:**
- Primary code: Add to appropriate feature folder (`Assets/Scripts/[Feature]/`)
- Tests: No formal test structure; would add validation methods in relevant managers

**New Component/Module:**
- Implementation: `Assets/Scripts/[Feature]/[NewComponent].cs` following existing patterns
- Example: New weapon type → `Assets/Scripts/Combat/[WeaponName].cs` inheriting from Weapon base

**Utilities:**
- Shared helpers: Consider creating `Assets/Scripts/Utilities/` for cross-cutting concerns
- Current utilities are embedded within feature folders (e.g., input abstraction in Combat/)

## Special Directories

**[Assets/]:**
- Purpose: Unity project container - all game assets, scenes, and scripts
- Generated: Mixed (some assets imported, some generated in-editor)
- Committed: Yes (except Library/ and Temp/ which are gitignored)

**[.planning/codebase/]:**
- Purpose: GSD-generated codebase analysis documents
- Generated: Yes (by GSD map-codebase command)
- Committed: Yes (per project configuration)

---

*Structure analysis: 2026-04-04*