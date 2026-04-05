# Codebase Concerns

**Analysis Date:** 2026-04-05

## Incomplete Implementations

### WFC Constraint Propagation Stub
- Issue: Core WFC algorithm has a TODO stub — constraint propagation loop iterates but `ReduceConstraints` doesn't actually enforce adjacency rules properly. The `GetNeighborConstraints` method starts with all possible tiles and only filters against already-collapsed neighbors, meaning the propagation phase is effectively a no-op until collapse begins.
- Files: `Assets/Scripts/Generation/WfcGenerator.cs:151`
- Impact: Level generation may produce disconnected or invalid layouts. This is the #1 rewrite risk per project notes.
- Fix approach: Implement proper constraint propagation that iteratively removes incompatible tiles from all slots before any collapse occurs.

### Audio Log Spawning Not Implemented
- Issue: `PlaceAudioLogs` finds valid tiles but never spawns the collectible — the spawn logic is a TODO comment.
- Files: `Assets/Scripts/Story/EnvironmentalStorytelling.cs:149`
- Impact: Audio log collectibles never appear, breaking environmental storytelling.
- Fix approach: Instantiate audio log prefab at the selected tile position.

### Quest Prerequisite Checking Not Implemented
- Issue: `GetAvailableQuests` always sets `prerequisitesMet = true` — prerequisite logic is a TODO stub.
- Files: `Assets/Scripts/Story/NPC/QuestGiverNPC.cs:30`
- Impact: All quests appear available regardless of player progress, breaking quest gating.
- Fix approach: Check player's completed quests, story flags, and level requirements before marking quest available.

### Wave Progression Integration Missing
- Issue: `CompleteWave` has an empty block where progression rewards should be granted.
- Files: `Assets/Scripts/Waves/WaveManager.cs:176`
- Impact: Players receive no scrap or rewards for completing waves.
- Fix approach: Call `CurrencySystem.AddScrap()` and integrate with `ProgressionManager`.

### Procedural Endless Wave Generation Incomplete
- Issue: `GenerateProceduralEndlessWave` creates a WaveConfig with no enemy entries.
- Files: `Assets/Scripts/Waves/WaveManager.cs:223`
- Impact: Endless mode spawns no enemies after fixed waves complete.
- Fix approach: Populate `waveConfig.enemies` based on biome and difficulty scaling.

### Enemy Stat Modifiers Not Applied
- Issue: `WaveSpawner.SpawnEnemy` calculates difficulty modifiers but never applies them to the spawned enemy.
- Files: `Assets/Scripts/Waves/WaveSpawner.cs:126`
- Impact: Difficulty scaling has no effect on spawned enemies — all enemies use base stats.
- Fix approach: Access enemy's `HitDetection` and scale `maxHealth`, `damage`, and `moveSpeed`.

### Biome Material Override Not Implemented
- Issue: `ApplyBiomeVariance` iterates renderers but does nothing — the material override is a TODO.
- Files: `Assets/Scripts/Generation/NoiseDetailGenerator.cs:169`
- Impact: All rooms look identical regardless of biome — no visual differentiation.
- Fix approach: Apply biome accent colors to material properties or swap materials.

### Spawn Point Detection Not Enhanced
- Issue: `FindSpawnPoint` defaults to first valid tile at (0,0) instead of finding a designated start room.
- Files: `Assets/Scripts/Generation/ConnectivityValidator.cs:103`
- Impact: Connectivity validation may start from wrong position, giving false results.
- Fix approach: Search for a start room marker tag or use level metadata.

## Singleton Proliferation

### Excessive Singleton Pattern Usage
- Issue: **28+ classes** use the singleton pattern with `DontDestroyOnLoad`. This creates a massive web of persistent game objects that survive scene transitions and can cause initialization order issues, memory leaks, and cross-scene state pollution.
- Files: Nearly every manager class — `WaveManager`, `SaveManager`, `ProgressionManager`, `CurrencySystem`, `EnvironmentalStorytelling`, `DialogueManager`, `NarrativeGraph`, `EndingManager`, `EnemySpawner`, `BossSpawner`, `DifficultyManager`, `LevelManager`, `UIDescaler`, `FontScaler`, `ControllerNavigationHelper`, `TouchTargetEnhancer`, `FrameRateLimiter`, `PerformanceMonitor`, `AchievementSystem`, `HealthMonitor`, `CrashRecovery`, `BiomeSelector`, `ModManager`, `NetworkManager`, `ChallengeManager`, `AccessibilityManager`, `AudioManager`, `RunScaler`
- Impact: 
  - Scene transitions may leave orphaned singletons
  - No way to reset state between runs without explicit cleanup
  - Testing is extremely difficult (static state persists across tests)
  - Initialization order is non-deterministic
- Fix approach: Use a dependency injection container or service locator pattern. Group related managers into scene-specific contexts.

### Duplicate UIDescaler Classes
- Issue: Two `UIDescaler` classes exist — one at `Assets/Scripts/UIDescaler.cs` (global namespace) and one at `Assets/Scripts/UI/UIDescaler.cs` (likely in `SciFiRogueLite.UI` namespace). Both implement the same singleton + DontDestroyOnLoad pattern.
- Files: `Assets/Scripts/UIDescaler.cs`, `Assets/Scripts/UI/UIDescaler.cs`
- Impact: Confusion about which to use; potential conflicts if both are in a scene.
- Fix approach: Consolidate into one implementation.

### Duplicate NPCManager Classes
- Issue: Two `NPCManager` classes exist in different namespaces and locations — `Assets/Scripts/AI/NPCManager.cs` and `Scripts/AI/NPCManager.cs`. They have different implementations (one uses behavior trees + adaptive NN, the other is simpler).
- Files: `Assets/Scripts/AI/NPCManager.cs`, `Scripts/AI/NPCManager.cs`
- Impact: Unclear which is the canonical implementation; the `Scripts/` version is outside the standard `Assets/Scripts/` path.
- Fix approach: Merge implementations and remove the duplicate.

## FindObjectOfType Abuse

### Performance-Critical FindObjectOfType Calls
- Issue: **15+ FindObjectOfType calls** scattered across the codebase. Many are in `Update()` loops or called every frame, causing O(n) scene-wide searches.
- Files:
  - `Assets/Scripts/Combat/HitDetection.cs:162` — `FindObjectOfType<CombatFeedbackFX>()` called every time damage is taken
  - `Assets/Scripts/Progression/CurrencySystem.cs:48,89` — `FindObjectOfType<HUD>()` called every scrap change
  - `Assets/Scripts/Combat/EnemyManager.cs:369` — `FindObjectOfType<EnemyManager>()` in `Die()` method
  - `Assets/Scripts/Story/EventTriggerSystem.cs:16,22` — called on enable
  - `Assets/Scripts/Combat/InputMapper.cs:298` — `FindObjectOfType<InputMapper>()` in `OnGUI()` every frame
- Impact: Severe performance degradation on Steam Deck, especially during combat with many damage events.
- Fix approach: Cache references in `Awake()`/`Start()` or use event-based communication.

## Hard-Coded Values

### Combat Balance Values
- Issue: All combat stats are hard-coded as public serialized fields with no data-driven configuration.
- Files:
  - `Assets/Scripts/Combat/EnemyManager.cs:154-162` — Enemy stats (50 HP, 100 HP, 40 HP) hard-coded in `Initialize()`
  - `Assets/Scripts/Combat/WeaponSystem.cs:17-18` — Weapon cooldown (0.3s) and damage (10) defaults
  - `Assets/Scripts/Combat/PlayerController.cs:14` — Player move speed (5) hard-coded
- Impact: Balancing requires code changes and recompilation. Cannot tune without rebuilding.
- Fix approach: Move to ScriptableObject-based stat tables.

### RunScaler Hard-Coded Breakpoints
- Issue: Zone transition messages are hard-coded strings, and breakpoint zones are a fixed array.
- Files: `Assets/Scripts/Progression/RunScaler.cs:190-197`
- Impact: Adding new zones requires code changes.
- Fix approach: Use a data-driven zone configuration system.

### Camera.main Usage
- Issue: `PCInput.GetAim()` uses `Camera.main` which performs a tagged GameObject search every call.
- Files: `Assets/Scripts/Combat/InputMapper.cs:68-69`
- Impact: Called every frame for aim direction — unnecessary overhead.
- Fix approach: Cache camera reference in `Awake()`.

## Missing Error Handling

### Save System Silent Failures
- Issue: `SaveManager.SaveMeta()` catches exceptions but only logs — if save fails, the game continues with no user notification or retry logic.
- Files: `Assets/Scripts/Progression/SaveManager.cs:56-64`
- Impact: Player progress can be silently lost.
- Fix approach: Add retry logic, user notification, and fallback save mechanism.

### JSON Serialization of DateTime
- Issue: `MetaSaveData` contains `System.DateTime` which Unity's `JsonUtility` does not serialize properly. It will be lost on save/load.
- Files: `Assets/Scripts/Progression/SaveManager.cs:222`
- Impact: `lastPlayed` field is always default after loading.
- Fix approach: Serialize as ISO 8601 string and parse on load.

### Null Reference Risks in ProgressionManager
- Issue: `ProgressionManager.Start()` calls `SaveManager.Instance?.LoadMeta()` but `SaveManager` may not be initialized yet due to singleton initialization order.
- Files: `Assets/Scripts/Progression/ProgressionManager.cs:42`
- Impact: Meta data may not load on game start.
- Fix approach: Use explicit initialization ordering or dependency injection.

### NetworkManager No Error Handling
- Issue: `NetworkManager.StartHost()` and `StartClient()` have no error handling — if Unity Netcode fails to start, the game continues in an undefined state.
- Files: `Assets/Scripts/Networking/NetworkManager.cs:32-46`
- Impact: Silent multiplayer failures.
- Fix approach: Check return values and display error UI.

## Performance Concerns (Steam Deck)

### Physics2D.OverlapCircleAll in Explosions
- Issue: `ExplosiveWeapon.Explode()` uses `Physics2D.OverlapCircleAll` which allocates a new array every call. In combat with multiple explosions, this creates GC pressure.
- Files: `Assets/Scripts/Combat/WeaponSystem.cs:288`
- Impact: GC spikes during combat, causing frame drops on Steam Deck.
- Fix approach: Use `Physics2D.OverlapCircleNonAlloc` with a pre-allocated buffer.

### Instantiate Without Object Pooling
- Issue: All projectiles, enemies, particles, and details use `Instantiate()` without any object pooling.
- Files: `Assets/Scripts/Combat/WeaponSystem.cs:210`, `Assets/Scripts/Combat/EnemyManager.cs:79`, `Assets/Scripts/Generation/NoiseDetailGenerator.cs:192`
- Impact: Frequent allocations and deallocations cause GC pressure, especially during combat-heavy sections.
- Fix approach: Implement object pools for projectiles, enemies, and VFX.

### PerformanceMonitor Logs Every Second
- Issue: `PerformanceMonitor.LogPerformanceMetrics()` writes to disk every second via `File.AppendAllText`. This is I/O heavy and unnecessary during gameplay.
- Files: `Assets/Scripts/Performance/PerformanceMonitor.cs:89-97`
- Impact: Disk I/O contention on Steam Deck's storage, potential frame hitches.
- Fix approach: Buffer logs in memory and flush periodically (e.g., every 30 seconds or on scene change).

### CrashRecovery GC.Collect Every Exception
- Issue: `CrashRecovery.StartRecovery()` calls `System.GC.Collect()` on every exception, which can cause a full GC pause during gameplay.
- Files: `Assets/Scripts/Reliability/CrashRecovery.cs:44`
- Impact: Visible frame hitch when exceptions occur.
- Fix approach: Remove forced GC; let Unity's incremental GC handle it.

### HealthMonitor Reduces Quality Level Aggressively
- Issue: `HealthMonitor.OnPerformanceDegradation()` reduces quality level on every frame that exceeds `maxFrameTime`. This can rapidly cascade to lowest quality.
- Files: `Assets/Scripts/Monitoring/HealthMonitor.cs:50-53`
- Impact: Visual quality can degrade rapidly during a single heavy scene.
- Fix approach: Use a moving average and only adjust after sustained degradation.

### SteamDeckOptimizer Resolution Scale Ignored
- Issue: `SteamDeckOptimizer` has a `resolutionScale` field that is never used. The resolution is hard-coded to 1280x800.
- Files: `Assets/Scripts/Platform/SteamDeckOptimizer.cs:23`
- Impact: Cannot dynamically adjust resolution for performance.
- Fix approach: Apply `resolutionScale` to `Screen.SetResolution`.

### FrameRateLimiter Redundant Logic
- Issue: `FrameRateLimiter.ApplyFrameRateLimit()` duplicates the logic in `Update()` — the same frame rate adjustment code exists in two places.
- Files: `Assets/Scripts/Performance/FrameRateLimiter.cs:50-73` vs `88-108`
- Impact: Maintenance burden; changes to one copy may not be applied to the other.
- Fix approach: Extract shared logic into a private method.

## Fragile Systems

### EnemyAI Tightly Coupled to Player
- Issue: `EnemyAI` directly accesses `target.GetComponent<HitDetection>()` for melee attacks. If the player doesn't have `HitDetection`, attacks silently fail.
- Files: `Assets/Scripts/Combat/EnemyManager.cs:314-324`
- Impact: Fragile dependency on player component configuration.
- Fix approach: Use events or a damage system interface.

### WaveSpawner Falls Back to Invalid Spawn
- Issue: When no valid spawn points are found, `GetValidSpawnPoint()` returns a random point from the full list (including invalid ones).
- Files: `Assets/Scripts/Waves/WaveSpawner.cs:143-146`
- Impact: Enemies may spawn inside walls or other colliders.
- Fix approach: Return null and handle the failure case, or use a fallback spawn location.

### NPCManager Death Tracking Broken
- Issue: `HandleNPCDied()` removes the last NPC from the list regardless of which NPC actually died. The death event has no reference to the dying NPC.
- Files: `Scripts/AI/NPCManager.cs:84-93`
- Impact: Active NPC count becomes inaccurate over time.
- Fix approach: Pass the dying NPC as a parameter to the death event.

### Boss Phase Transitions Not Monitored
- Issue: `Boss.SetPhase()` is called only at start — there's no mechanism to transition phases based on health thresholds.
- Files: `Assets/Scripts/Bosses/Boss.cs:32-38`
- Impact: Multi-phase boss fights never actually transition phases.
- Fix approach: Monitor health in `Update()` and call `SetPhase()` when thresholds are crossed.

### DifficultyManager References Non-Existent Types
- Issue: `ApplyDifficultyToEnemy` references `ICombatEntity`, `Attacker`, and `NPCMovement` — none of which exist in the codebase.
- Files: `Assets/Scripts/Campaign/DifficultyManager.cs:68-88`
- Impact: Method silently does nothing — no enemies are ever difficulty-scaled through this path.
- Fix approach: Update to use actual component types (`HitDetection`, `EnemyAI`).

### LevelManager Hard-Coded Secret Salt
- Issue: `SECRET_SALT = "SFRG_LVL_2026"` is hard-coded in source. While not a critical security issue for a single-player game, it provides no real anti-tamper protection.
- Files: `Assets/Scripts/Campaign/LevelManager.cs:29`
- Impact: Trivially bypassable save file modification.
- Fix approach: Accept that client-side saves cannot be truly secure; focus on fun over anti-cheat for single-player.

## Duplicated Code

### BFS Implementation Duplicated 4 Times
- Issue: `ConnectivityValidator` contains 4 nearly identical BFS implementations (`BfsPathExists`, `BfsReachableTiles`, `BfsFindPath`, `BfsMarkConnected`) with only minor variations in what they track.
- Files: `Assets/Scripts/Generation/ConnectivityValidator.cs:119-323`
- Impact: Bug fixes must be applied in 4 places; code is hard to maintain.
- Fix approach: Extract a generic BFS method with a callback or strategy pattern.

### Singleton Awake Pattern Duplicated 28+ Times
- Issue: Every singleton has the same `if (Instance != null && Instance != this) { Destroy(gameObject); return; }` pattern.
- Impact: Boilerplate across the entire codebase.
- Fix approach: Create a `Singleton<T>` base class.

### FlashColor Duplicated
- Issue: Both `EnemyAI.FlashColor()` and `HitDetection.HitFlash()` implement the same sprite flash-on-damage pattern.
- Files: `Assets/Scripts/Combat/EnemyManager.cs:357-362`, `Assets/Scripts/Combat/HitDetection.cs:148-155`
- Impact: Inconsistent flash behavior; duplicated coroutine logic.
- Fix approach: Extract to a shared `VisualFeedback` component.

## Code Smells

### EnemyAI and EnemyManager in Same File
- Issue: `EnemyManager` and `EnemyAI` are both defined in `EnemyManager.cs`. `EnemyAI` is 200+ lines and should be its own file.
- Files: `Assets/Scripts/Combat/EnemyManager.cs:143-377`
- Impact: File is 378 lines with two unrelated responsibilities.
- Fix approach: Move `EnemyAI` to its own file.

### Weapon Classes in Single File
- Issue: `Weapon`, `MeleeWeapon`, `RangedWeapon`, `ExplosiveWeapon`, `Projectile`, and `TimedExplosive` are all in one 425-line file.
- Files: `Assets/Scripts/Combat/WeaponSystem.cs`
- Impact: Hard to navigate; violates single responsibility.
- Fix approach: Split each weapon type into its own file.

### ModManager Loads Mods from JSON Without Validation
- Issue: `ModManager.LoadMod()` parses JSON directly into a `Mod` object without validating required fields or checking for malicious content.
- Files: `Assets/Scripts/Modding/ModManager.cs:52-64`
- Impact: Malformed or malicious mod files could crash the game or inject unexpected data.
- Fix approach: Validate manifest fields and sandbox mod loading.

### AdaptiveNNComponent is a Mock
- Issue: `AdaptiveNNComponent` uses random mock weights instead of a real neural network. `SaveModel` and `LoadModel` are stubs. `TrainModel` just adds random noise.
- Files: `Assets/Scripts/AI/AdaptiveNNComponent.cs`
- Impact: The "AI-adaptive enemies" core differentiator is not functional.
- Fix approach: Integrate Unity Barracuda or a proper ML inference runtime.

### LearnableDecorator Randomly Fails
- Issue: `LearnableDecorator.Execute()` randomly returns `Failure` based on the NN signal, which means behaviors can randomly not execute even when they should.
- Files: `Assets/Scripts/AI/NPCBehaviorTree.cs:102-118`
- Impact: Enemy behavior is unpredictable in a way that feels buggy, not adaptive.
- Fix approach: Use the signal to modify behavior parameters rather than randomly skipping execution.

## Test Coverage Gaps

### No Unit Tests Exist
- Issue: The `Tests/` directory contains only `Performance/` and `UI/` subdirectories with no actual test files. Zero `.test.*` or `.spec.*` files found.
- Files: `Tests/Performance/`, `Tests/UI/` (empty)
- Risk: No automated verification of core systems. Any refactoring risks silent breakage.
- Priority: **High**

### WFC Generator Untested
- Issue: The most complex algorithm (WFC) has no tests for connectivity, constraint satisfaction, or determinism.
- Files: `Assets/Scripts/Generation/WfcGenerator.cs`
- Risk: Level generation bugs won't be caught until runtime.
- Priority: **High**

### Save/Load System Untested
- Issue: No tests for serialization, deserialization, or corruption handling.
- Files: `Assets/Scripts/Progression/SaveManager.cs`
- Risk: Save corruption could silently lose player progress.
- Priority: **High**

### Difficulty Scaling Untested
- Issue: No tests verify that difficulty curves produce expected values at breakpoints.
- Files: `Assets/Scripts/Progression/RunScaler.cs`, `Assets/Scripts/Campaign/DifficultyManager.cs`
- Risk: Difficulty could scale incorrectly, making the game impossible or trivial.
- Priority: **Medium**

---

*Concerns audit: 2026-04-05*
