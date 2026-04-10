# Requirements — Sci-Fi Rogue Lite Prototype

## Asset Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| ASSET-001 | Create player sprite (32×32 white square) | High |
| ASSET-002 | Create enemy sprites (FastWeak red, SlowStrong orange, Ranged purple circles) | High |
| ASSET-003 | Create projectile sprite (yellow rectangle) | High |
| ASSET-004 | Create hit effect sprite (cross) | Medium |
| ASSET-005 | Create scrap metal icon | Medium |
| ASSET-006 | Create URP DefaultLit material (white) | High |
| ASSET-007 | Generate placeholder audio (shoot, hit, death, pickup, wave_complete) | Low |

## Prefab Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| PREFAB-001 | Create Player prefab with PlayerController, Rigidbody2D, CircleCollider2D, WeaponSystem, HitDetection | High |
| PREFAB-002 | Create Enemy prefabs (FastWeak, SlowStrong, Ranged) with EnemyAI, EnemyManager, HitDetection | High |
| PREFAB-003 | Create Projectile prefab with Projectile script | High |
| PREFAB-004 | Create HitEffect VFX prefab | Medium |
| PREFAB-005 | Create ScrapMetal collectible prefab with trigger | High |
| PREFAB-006 | Create Room prefab (20×20 platform with BoxCollider2D, DoorConnection) | High |

## Scene Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| SCENE-001 | Create Main scene | High |
| SCENE-002 | Add global managers to scene (SaveManager, WaveManager, DifficultyManager, CurrencySystem, AudioManager, EventManager, VFXPool, PerformanceMonitor) | High |
| SCENE-003 | Add LevelManager and EnemySpawner | High |
| SCENE-004 | Add Player prefab to scene | High |
| SCENE-005 | Add Main Camera with CameraFollow | High |
| SCENE-006 | Add Directional Light (URP) | High |
| SCENE-007 | Add background sprite (space theme) | Low |

## ScriptableObject Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| CONFIG-001 | Create BiomeRoomDatabase with "SpaceStation" biome (3 rooms: Start, Combat, Exit) | High |
| CONFIG-002 | Create WaveConfig with 5 waves (progressive difficulty) | High |
| CONFIG-003 | Create SkillTreeData (3 branches, 3 nodes each, minimal effects) | Medium |
| CONFIG-004 | Create CraftingRecipe (2 recipes: heal, grenade) | Medium |
| CONFIG-005 | Create AchievementDefinitions (3 achievements) | Low |
| CONFIG-006 | Create ChallengeConfig (1 challenge: "No heals") | Low |

## Integration Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| INTEGRATE-001 | Connect Enemy prefabs to EnemySpawner references | High |
| CONFIG-002 | Connect WaveConfig to WaveManager | High |
| CONFIG-003 | Connect BiomeRoomDatabase to WfcGenerator | High |
| CONFIG-004 | Connect SkillTreeData to ProgressionManager | Medium |
| CONFIG-005 | Configure SaveManager to use PlayerPrefs | High |
| CONFIG-006 | Disable SteamManager (enabled = false) | High |

## Verification Requirements

| ID | Requirement | Priority |
|----|-------------|----------|
| VERIFY-001 | Main scene opens in Unity Editor without errors | High |
| VERIFY-002 | Player moves with WASD | High |
| VERIFY-003 | Player shoots with left-click | High |
| VERIFY-004 | Enemies spawn and chase player | High |
| VERIFY-005 | Enemies drop resources on death | High |
| VERIFY-006 | Resources can be collected | High |
| VERIFY-007 | Level completes after wave 5 | High |
| VERIFY-008 | FPS ≥ 30 in editor | Medium |