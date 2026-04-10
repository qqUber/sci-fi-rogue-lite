# Prototype Setup Guide — Sci-Fi Rogue Lite

This document describes the current state of prototype creation and remaining steps.

## What Was Created

### Planning Files
- `.planning/PROJECT.md` — Project context and goals
- `.planning/REQUIREMENTS.md` — Scoped requirements (24 items)
- `.planning/ROADMAP.md` — 6-phase implementation plan
- `.planning/config.json` — Workflow preferences

### Editor Tools Created
1. **PlaceholderGenerator.cs** (`Assets/Editor/`)
   - Menu: `GSD Tools > Generate Placeholders`
   - Creates placeholder sprites in `Assets/Art/Sprites/`
   - Creates DefaultLit material in `Assets/Materials/`

2. **PrototypeConfigCreator.cs** (`Assets/Editor/`)
   - Menu: `GSD Tools > Create Prototype Configs`
   - Creates: WaveConfig, BiomeRoomDatabase, SkillTreeData, AchievementDefinitions
   - Output: `Assets/Data/`

3. **PrototypeSceneSetup.cs** (`Assets/Editor/`)
   - Menu: `GSD Tools > Setup Prototype Scene`
   - Creates GlobalManagers object with singleton managers
   - Loads and assigns configs to managers

### Scene Created
- `Assets/Scenes/Prototype_Main.unity`
  - Directional Light (URP)
  - Main Camera with basic CameraFollow
  - Empty structure ready for managers

## What Remains (Manual Steps)

### Step 1: Generate Assets
In Unity Editor:
1. Open project
2. Go to `GSD Tools > Generate Placeholders`
3. Verify sprites appear in `Assets/Art/Sprites/`

### Step 2: Create Configs
1. `GSD Tools > Create Prototype Configs`
2. Verify configs in `Assets/Data/`

### Step 3: Setup Scene
1. Open `Assets/Scenes/Prototype_Main.unity`
2. `GSD Tools > Setup Prototype Scene`
3. GlobalManagers object created with all managers

### Step 4: Create Prefabs

**Player Prefab:**
- Create empty GameObject "Player"
- Add: Rigidbody2D (gravityScale=0, freezeRotation=true)
- Add: CircleCollider2D
- Add: PlayerController (script)
- Add: WeaponSystem with weapon references
- Add: HitDetection (script)
- Tag as "Player"
- Save to `Assets/Prefabs/Player.prefab`

**Enemy Prefabs (3 variants):**
- Create empty GameObject "Enemy_FastWeak"
- Add: Rigidbody2D (gravityScale=0, freezeRotation=true)
- Add: CircleCollider2D
- Add: EnemyAI (script from EnemyManager.cs)
- Add: HitDetection
- Configure stats in Inspector
- Save to `Assets/Prefabs/Enemy_FastWeak.prefab`
- Repeat for SlowStrong, Ranged variants

**Projectile Prefab:**
- Create empty GameObject "Projectile"
- Add: Rigidbody2D (gravityScale=0)
- Add: CircleCollider2D (isTrigger=true)
- Add: Projectile script
- Save to `Assets/Prefabs/Projectile.prefab`

**ScrapMetal Prefab:**
- Create empty GameObject "ScrapMetal"
- Add: CircleCollider2D (isTrigger=true)
- Add: Collectible script (or implement CurrencySystem integration)
- Save to `Assets/Prefabs/ScrapMetal.prefab`

### Step 5: Assign Prefabs to Managers

In Unity Inspector for GlobalManagers:

**EnemyManager:**
- `fastWeakPrefab` → drag Enemy_FastWeak.prefab
- `slowStrongPrefab` → drag Enemy_SlowStrong.prefab
- `rangedPrefab` → drag Enemy_Ranged.prefab

**WaveManager:**
- `waveConfig` → drag WaveConfig_Prototype.asset

**WfcGenerator:**
- `biomeRoomDatabase` → drag BiomeRoomDatabase_Prototype.asset

**ProgressionManager:**
- `skillTreeData` → drag SkillTreeData_Prototype.asset

**SaveManager:**
- Configure to use PlayerPrefs (find in Inspector)

### Step 6: Disable Steam

Find SteamManager in scene and uncheck its enabled checkbox.

## Script References

| Class | File | Notes |
|-------|------|-------|
| PlayerController | `Assets/Scripts/Combat/PlayerController.cs` | Requires IInputSource (PCInput) |
| Weapon (abstract) | `Assets/Scripts/Combat/WeaponSystem.cs` | Base class for weapons |
| EnemyManager | `Assets/Scripts/Combat/EnemyManager.cs` | Has prefab fields at top |
| EnemyAI | `Assets/Scripts/Combat/EnemyManager.cs` | Inner class at line 184 |
| HitDetection | `Assets/Scripts/Combat/HitDetection.cs` | Health/damage system |
| WaveManager | `Assets/Scripts/Waves/WaveManager.cs` | Has waveConfig field |
| WaveSpawner | `Assets/Scripts/Waves/WaveSpawner.cs` | Spawns enemies from waves |
| WfcGenerator | `Assets/Scripts/Generation/WfcGenerator.cs` | Level generation |
| SaveManager | `Assets/Scripts/Progression/SaveManager.cs` | Save/load system |
| ProgressionManager | `Assets/Scripts/Progression/ProgressionManager.cs` | Meta-progression |
| CurrencySystem | `Assets/Scripts/Progression/CurrencySystem.cs` | Scrap management |

## Success Criteria

After completing all steps:
- [ ] Scene opens without errors
- [ ] Player moves (WASD)
- [ ] Player shoots (left-click)
- [ ] Enemies spawn and chase
- [ ] Enemies drop scrap on death
- [ ] Wave 5 completes level
- [ ] FPS ≥ 30 in Editor