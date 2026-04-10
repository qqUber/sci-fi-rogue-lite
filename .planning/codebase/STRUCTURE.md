# Codebase Structure

**Analysis Date:** 2026-04-09

## Directory Layout

```
sci-fi-rogue-lite/
├── Assets/
│   ├── Scripts/
│   │   ├── [44 domain directories]
│   │   └── Tests/
│   ├── Scenes/
│   ├── Prefabs/
│   └── Data/ (ScriptableObjects)
├── Builds/
├── Tests/
└── .planning/codebase/
```

## Directory Purposes

**Core Game Systems (Top-Level Domains):**

| Directory | Files | Purpose |
|-----------|-------|---------|
| `Combat/` | 24 | Player controller, weapons, enemies, hit detection, camera, input |
| `Progression/` | 11 | Save/load, skill trees, currency, unlocks, HUD |
| `Story/` | 20 | Dialogue, events, narrative, NPCs, quests, endings |
| `Generation/` | 5 | WFC generation, connectivity validation, room databases |
| `Waves/` | 4 | Wave management, spawning, configuration |
| `Campaign/` | 11 | Level management, difficulty, boss encounters |

**Supporting Systems:**

| Directory | Files | Purpose |
|-----------|-------|---------|
| `Platform/` | 8 | Steam Deck optimizations, gyro aiming, haptics, UI scaling |
| `Steam/` | 1 | Steamworks.NET integration |
| `Audio/` | 3 | Audio playback, UI audio events |
| `UI/` | 15+ | User interface components |
| `Crafting/` | 3 | Crafting, recipes, materials |
| `Inventory/` | 2 | Item management |
| `Performance/` | 7 | FPS monitoring, frame limiting, thermal management |
| `Achievements/` | 2 | Achievement definitions and tracking |
| `Bosses/` | 1 | Boss-specific logic |

**Testing & Infrastructure:**

| Directory | Files | Purpose |
|-----------|-------|---------|
| `Tests/` | 14 | Root-level NUnit tests |
| `Logging/` | 1 | Structured logging system |
| `Reliability/` | 1 | Crash recovery |
| `Monitoring/` | 1 | Health monitoring |
| `Modding/` | 1 | Mod loading support |
| `Networking/` | 1 | Network manager (scaffolded) |

## Key File Locations

**Entry Points:**
- `Assets/Scripts/Bootstrap/RuntimeSceneBootstrapper.cs` — Scene initialization

**Configuration:**
- `Assets/Scripts/Data/` — ScriptableObject databases (biomes, enemies, weapons)
- `Assets/Scripts/Generation/BiomeRoomDatabase.cs` — WFC room constraints

**Core Logic:**
- `Assets/Scripts/Combat/PlayerController.cs` — Player movement and combat
- `Assets/Scripts/Combat/WeaponSystem.cs` — Weapon base class with variants
- `Assets/Scripts/Progression/SaveManager.cs` — Persistence layer
- `Assets/Scripts/Waves/WaveManager.cs` — Wave sequencing

**Testing:**
- `Tests/EditMode/` — NUnit unit tests (pure C# logic)
- `Assets/Scripts/Combat/Tests/` — Play mode tests
- `Assets/Scripts/Audio/Tests/` — Audio system tests

## Naming Conventions

**Files:**
- PascalCase: `PlayerController.cs`, `SaveManager.cs`, `WfcGenerator.cs`
- One class per file (small supporting types may share files)

**Directories:**
- PascalCase: `Combat/`, `Progression/`, `Generation/`
- Plural for collections: `Waves/`, `Tests/`

**Namespaces:**
- Root: `SciFiRogueLite`
- Sub-namespaces match directory structure: `SciFiRogueLite.Combat`, `SciFiRogueLite.Story`

## Where to Add New Code

**New Feature (Gameplay):**
- Primary code: `Assets/Scripts/<Domain>/`
- Tests: `Assets/Scripts/<Domain>/Tests/`

**New Component/Module:**
- Implementation: Matching domain directory
- Data config: `Assets/Scripts/Data/`

**Utilities:**
- Shared helpers: Domain-specific directory
- Cross-cutting: Consider existing directories (`Logging/`, `Performance/`)

## Special Directories

**WorldGen/:**
- Purpose: Legacy/secondary WFC generation code
- Contains: `WFCLevelGenerator`, `SecretRoomPlacer`
- Note: `Generation/` is primary location for WFC logic

**Data/:**
- Purpose: ScriptableObject configuration assets
- Contains: 60+ `.asset` files (biomes, weapons, enemies, bosses, synergies)
- Generated: Yes (Unity creates .meta files)
- Committed: Yes (essential game configuration)

**Tests/EditMode/:**
- Purpose: Pure NUnit tests for system logic
- Contains: 14 test files covering biome, boss, difficulty, synergy, weakness, weapon systems

---

*Structure analysis: 2026-04-09*