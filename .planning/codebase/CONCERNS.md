# Codebase Concerns

**Analysis Date:** 2026-04-06

## Executive Summary

| Category | Health | Priority |
|----------|--------|----------|
| Architecture | 4/10 | Critical |
| Content | 3/10 | High |
| Performance | 5/10 | High |
| Technical Debt | 6/10 | Medium |

---

## Architecture Health Score: 4/10

### Critical Issues

**[Singleton Abuse - 42+ instances]:**
- Issue: Nearly every manager uses `public static Instance { get; private set; }` with `DontDestroyOnLoad`
- Files: `ProgressionManager.cs`, `EnemyManager.cs`, `WaveManager.cs`, `CurrencySystem.cs`, `AchievementSystem.cs`, `UIDescaler.cs`, `FontScaler.cs`, `ControllerNavigationHelper.cs`, `TouchTargetEnhancer.cs`, `FrameRateLimiter.cs`, `PerformanceMonitor.cs`, `HealthMonitor.cs`, `CrashRecovery.cs`, `BiomeSelector.cs`, `ModManager.cs`, `NetworkManager.cs`, `ChallengeManager.cs`, `AccessibilityManager.cs`, `AudioManager.cs`, `RunScaler.cs`, `DialogueManager.cs`, `NarrativeGraph.cs`, `EndingManager.cs`, `EnvironmentalStorytelling.cs`, `EnemySpawner.cs`, `BossSpawner.cs`, `DifficultyManager.cs`, `LevelManager.cs`, `SaveManager.cs`, `InventoryManager.cs`
- Impact: Hidden dependencies, testability nearly impossible, initialization order issues, memory leaks across scenes
- Fix approach: Implement Service Locator or DI container (VContainer recommended for Unity)

**`FindObjectOfType` Spam - 26+ instances:**
```csharp
// BAD: Fragile, slow, creates hidden dependencies
var enemyManager = FindObjectOfType<EnemyManager>();
var progressionManager = FindObjectOfType<ProgressionManager>();

// BETTER: Inject via constructor or property
public class MySystem : MonoBehaviour {
    [SerializeField] private EnemyManager enemyManager;
    [SerializeField] private ProgressionManager progressionManager;
}
```
- Key offenders:
  - `AchievementSystem.cs:75-103` - 6 calls in methods
  - `EnemyManager.cs:62,369` - Called on spawn and death
  - `HitDetection.cs:162` - Called every damage event
  - `CurrencySystem.cs:48,89` - Called every scrap change
- Impact: Order-of-execution bugs, severe O(n) performance hits per frame on Steam Deck

**[Missing Dependency Injection Container]:**
- No DI framework despite complex inter-system dependencies
- Recommendation: VContainer (lightweight, Unity-native) or Zenject

**[Missing Event Bus - Incomplete Implementation]:**
- `EventManager.cs` exists but is incomplete, used minimally
- `StoryEvent` system exists but not integrated with combat
- Impact: Tight coupling, memory leak risk from unsubscribed events
- Fix approach: Implement event bus pattern with automatic cleanup

---

## Top 5 Refactoring Priorities

### 1. Implement Dependency Injection Container
**Priority:** CRITICAL | **Files:** 42 singleton files | **Effort:** High

**Why Critical:**
- Singleton pattern creates hidden dependencies everywhere
- Testing is nearly impossible
- Scene load order determines runtime behavior

**Implementation:**
1. Add VContainer package
2. Replace `static Instance` pattern with `[Inject]` attributes
3. Create `GameInstaller` for scene dependencies

```csharp
// Target pattern (VContainer)
public class CombatInstaller : IInstaller {
    public void Install(IContainerBuilder builder) {
        builder.Register<EnemyManager>(Lifetime.Scene);
        builder.Register<PlayerStats>(Lifetime.Scene);
        builder.RegisterEntryPoint<CombatSystem>();
    }
}
```

### 2. Complete WFC Constraint Propagation
**Priority:** CRITICAL | **Files:** `WfcGenerator.cs:231` | **Effort:** Medium

**Issue:** Line 231 has `// TODO: Implement constraint propagation`
**Impact:** Procedural generation produces suboptimal/arbitrary room connections
**Current state:** Basic WFC works but doesn't properly propagate constraints

**Fix:** The `PropagateConstraints()` method exists but needs enhancement:
- Implement full constraint propagation from collapsed neighbors
- Add connectivity validation during generation (already has `ValidateConnectivity()`)
- Ensure all rooms connect to valid adjacent rooms

### 3. Fix Biome Type Mismatch (NEW - Critical Bug)
**Priority:** HIGH | **Files:** `BiomeRoomDatabase.cs` vs `LevelManager.cs` vs `BiomeSelector.cs` | **Effort:** Low

**Issue:** 
- `BiomeRoomDatabase.cs` defines 3 biomes: SpaceStation, Colony, AbandonedShip
- `LevelManager.cs` defines 10 `BiomeType` enum values: IndustrialDeck, Hydroponics, ReactorCore, CrewQuarters, ResearchLab, StorageBay, CommandBridge, AlienNest, EngineRoom, FinalCore
- `BiomeSelector.cs:38` randomly selects from LevelManager's 10 biome types
- **These systems don't align!**

**Fix:** Either:
1. Expand `BiomeRoomDatabase` to 10 biomes matching `BiomeType` enum
2. Create mapping between the systems

### 4. Replace FindObjectOfType with Explicit Dependencies
**Priority:** HIGH | **Files:** 15 files | **Effort:** Medium

**Pattern to eliminate:**
```csharp
// BAD - Causes O(n) scans every call
var player = GameObject.FindGameObjectWithTag("Player");
var hud = FindObjectOfType<HUD>();
var enemyManager = FindObjectOfType<EnemyManager>();

// GOOD - Cached references
[SerializeField] private PlayerController player;
[SerializeField] private HUD hud;
[SerializeField] private EnemyManager enemyManager;
```

### 5. Implement Event Bus Pattern
**Priority:** MEDIUM | **Files:** All systems | **Effort:** Medium

**Current state:** Systems subscribe directly to each other
**Target state:** Decouple via events

```csharp
// Create centralized event bus
public static class EventBus {
    private static Dictionary<Type, List<Delegate>> _handlers = new();
    
    public static void Subscribe<T>(Action<T> handler) { ... }
    public static void Unsubscribe<T>(Action<T> handler) { ... }
    public static void Publish<T>(T eventData) { ... }
}

// Usage
EventBus.Subscribe<EnemyKilledEvent>(OnEnemyKilled);
EventBus.Publish(new EnemyKilledEvent { Enemy = enemy });
```

---

## Content Gaps

### Current State

| Content Type | Current Count | Required for V1 | Gap |
|--------------|--------------|-----------------|-----|
| Enemy Archetypes | 3 (FastWeak, SlowStrong, Ranged) | 8-12 | -9 |
| Weapon Types | 3 (Melee, Ranged, Explosive) | 6-8 | -5 |
| Biomes | 3 (mismatched with LevelManager's 10) | 10 | -7 |
| Bosses | 0 (abstract only) | 5 | -5 |
| Enemies per biome | 5 templates | 10-15 | -10 |
| Weapons per type | 1-2 implementations | 4-6 | -8 |
| Unique rooms | ~15 total | 50+ | -35 |

### Detailed Gaps

**[Enemy Types - Critical Gap]:**
Current: `FastWeak`, `SlowStrong`, `Ranged` only

**Missing archetypes needed:**
1. `Swarm` - Spawns smaller enemies on death
2. `Healer` - Buffs nearby allies  
3. `Tank` - Invulnerable phases
4. `Assassin` - Teleports behind player
5. `Builder` - Spawns environmental hazards
6. `Splitter` - Splits into 2 smaller enemies
7. `Phaser` - Becomes invulnerable periodically
8. `AOE` - Damages area around self

**Enemy variants needed per archetype:**
- Base, Elite (1.5x stats), Mini-boss (3x stats + special ability), Boss

**[Weapon Types - Moderate Gap]:**
Current: `MeleeWeapon`, `RangedWeapon`, `ExplosiveWeapon`

**Missing weapon categories:**
1. `BeamWeapon` - Continuous damage beam
2. `SummonWeapon` - Spawns minions
3. `DebuffWeapon` - Applies status effects
4. `ShieldWeapon` - Defensive/offensive hybrid
5. `BounceWeapon` - Projectiles ricochet

**Weapons per type needed:**
- Melee: Slash, Stab, Smash, Spin, Throw
- Ranged: Pistol, Rifle, Shotgun, Sniper, SMG
- Explosive: Grenade, Rocket, Mine, Mortar

**[Biome Definitions - Mismatch Bug]:**
- `BiomeRoomDatabase.cs`: SpaceStation, Colony, AbandonedShip (3)
- `LevelManager.cs`: IndustrialDeck, Hydroponics, ReactorCore, CrewQuarters, ResearchLab, StorageBay, CommandBridge, AlienNest, EngineRoom, FinalCore (10)
- `BiomeSelector.cs:38` randomly selects from LevelManager's 10 biome types

**Required:** Align these systems - create 10 biomes or map the 10 types to the 3 databases

**[Boss System - Empty]:**
- `Boss.cs` is abstract base only
- No concrete boss implementations
- Need 5 bosses (one per zone 3, 6, 9, and 2 finale bosses)
- `Boss.SetPhase()` never called - multi-phase fights don't work

---

## Performance Optimizations

### Top 5 for Steam Deck (60fps target, 30fps minimum)

### 1. Implement Object Pooling for Projectiles
**Priority:** CRITICAL | **Files:** `WeaponSystem.cs`, `Projectile.cs`

**Current:** `Instantiate()` called every shot
**Problem:** GC spikes during combat, especially with rapid-fire weapons

```csharp
// Add pooling
public class ProjectilePool : MonoBehaviour {
    private Queue<Projectile> _pool = new();
    
    public Projectile Get() {
        return _pool.Count > 0 ? _pool.Dequeue() : CreateNew();
    }
    
    public void Return(Projectile proj) {
        proj.gameObject.SetActive(false);
        _pool.Enqueue(proj);
    }
}
```

### 2. Steam Deck Optimizer is Naive
**Priority:** HIGH | **Files:** `SteamDeckOptimizer.cs`

**Current:**
```csharp
// Only sets resolution and framerate
Screen.SetResolution(1280, 800, FullScreenMode.FullScreenWindow);
```

**Missing optimizations:**
- Shadow quality reduction
- Particle system LOD
- Texture resolution scaling
- Dynamic resolution for combat scenes
- Audio quality adjustment
- Post-processing disable/reduce
- `resolutionScale` field exists but is never used

### 3. Reduce FindObjectOfType Calls Per Frame
**Priority:** HIGH | **Files:** `AchievementSystem.cs`, `EnemyManager.cs`, `HitDetection.cs`

**Problem:** Some systems call `FindObjectOfType` every frame or on events
**Impact:** O(n) scan of all GameObjects each call

**Critical fixes:**
- `HitDetection.cs:162` - Called every damage event
- `CurrencySystem.cs:48,89` - Called every scrap change
- `EnemyManager.cs:369` - Called on enemy death

### 4. Optimize WFC Generation
**Priority:** MEDIUM | **Files:** `WfcGenerator.cs`

**Current:** Runs on main thread, can cause frame drops on level load
**Problem:** WFC TODO at line 231 means generation may produce invalid layouts

**Optimizations needed:**
- Async generation with coroutines
- Limit retry attempts
- Cache intermediate results
- Use Unity Job system for constraint checking

### 5. Performance Monitor Logging Overhead
**Priority:** MEDIUM | **Files:** `PerformanceMonitor.cs`

**Current:** Logs to file every second, Debug.Log every frame below 30fps
**Problem:** I/O overhead, console spam

**Fix:**
- Reduce file logging frequency (every 30s)
- Use conditional compilation
- Batch debug logs
- Remove forced `GC.Collect()` from CrashRecovery

---

## Duplicate/Broken Code Issues

### Duplicate UIDescaler Classes
- Issue: Two `UIDescaler` classes - one global, one in `SciFiRogueLite.UI` namespace
- Files: `Assets/Scripts/UIDescaler.cs`, `Assets/Scripts/UI/UIDescaler.cs`
- Impact: Confusion about which to use

### Duplicate NPCManager Classes
- Issue: Two `NPCManager` in different namespaces and paths
- Files: `Assets/Scripts/AI/NPCManager.cs`, `Scripts/AI/NPCManager.cs`
- Impact: The `Scripts/` version is outside standard `Assets/Scripts/` path

### BFS Implementation Duplicated 4 Times
- Issue: `ConnectivityValidator` contains 4 nearly identical BFS implementations
- Files: `ConnectivityValidator.cs:119-323`
- Impact: Bug fixes must be applied in 4 places

### DifficultyManager References Non-Existent Types
- Issue: `ApplyDifficultyToEnemy` references `ICombatEntity`, `Attacker`, `NPCMovement` - none exist
- Files: `DifficultyManager.cs:68-88`
- Impact: Method silently does nothing

---

## Known Bugs (Existing Analysis + New Findings)

### WFC Constraint Propagation Stub
- Issue: `PropagateConstraints()` is a TODO - constraint loop doesn't enforce adjacency rules
- Files: `WfcGenerator.cs:231`
- Impact: Level generation may produce disconnected layouts

### Enemy Die() calls FindObjectOfType
- Issue: `Die()` calls `FindObjectOfType<EnemyManager>()` on every enemy death
- Files: `EnemyManager.cs:369`
- Impact: O(n) lookup per death, potential memory leak

### Boss Phase Transitions Not Monitored
- Issue: `Boss.SetPhase()` only called at Start - no health threshold monitoring
- Files: `Boss.cs:32-38`
- Impact: Multi-phase bosses never transition phases

### NPCManager Death Tracking Broken
- Issue: `HandleNPCDied()` removes last NPC regardless of which died
- Files: `Scripts/AI/NPCManager.cs:84-93`
- Impact: Active NPC count becomes inaccurate

### Wave Progression Integration Missing
- Issue: `CompleteWave` has empty block - no rewards granted
- Files: `WaveManager.cs:176`
- Impact: Players receive no scrap for wave completion

### Biome Type System Mismatch (NEW)
- Issue: Three biome systems don't align - causes undefined behavior
- Files: `BiomeRoomDatabase.cs`, `LevelManager.cs`, `BiomeSelector.cs`
- Impact: Procedural generation uses random mismatched biome data

### AdaptiveNNComponent is a Mock (NEW)
- Issue: AI uses random weights instead of real neural network
- Files: `AI/AdaptiveNNComponent.cs`
- Impact: "AI-adaptive enemies" core differentiator not functional

---

## UI/UX Debt

### Missing UI Systems

| System | Status | Impact |
|--------|--------|--------|
| Pause Menu | None | Critical for Deck |
| Death Screen | None | Can't restart |
| Weapon Selection Wheel | None | Can't switch weapons mid-run |
| Skill Tree UI | SkillTreeData exists, no visual | Can't upgrade |
| Boss Health Bar | None | Can't track boss HP |
| Run Summary Screen | None | No victory/defeat stats |
| Map/Compass | None | Can't navigate |

### HUD Placeholder Methods
- `HUD.cs:88-99` - `ShowDamageTaken()`, `ShowHealing()` are empty
- Combat feedback not implemented

---

## Test Coverage Gaps

### No Unit Tests Exist
- `Tests/` directory is empty
- Zero `.test.*` or `.spec.*` files
- Risk: Silent breakage on any refactoring

**Priority tests needed:**
1. WFC connectivity validation
2. Difficulty scaling curves
3. Save/load serialization
4. Combat damage calculations
5. Enemy AI state transitions

---

## Recommended v3.0 Technical Focus Areas

Based on this analysis, **v3.0 should prioritize:**

### Phase 1: Architecture Foundation (40% effort, 3 phases)
1. **Implement VContainer DI** - Replace all 42 singletons
2. **Event Bus** - Decouple all systems
3. **Remove FindObjectOfType** - Inject all dependencies
4. **Unit Test Framework** - Add automated tests

### Phase 2: Content Expansion (30% effort, 4 phases)
1. **Fill enemy gaps** - 9 missing archetypes
2. **Fill weapon gaps** - 5 missing categories
3. **Fix biome mismatch** - Align BiomeRoomDatabase with LevelManager
4. **Implement 5 bosses** - Concrete boss classes

### Phase 3: Performance (20% effort, 2 phases)
1. **Object pooling** - Projectiles, enemies, VFX
2. **Steam Deck optimizations** - Full optimizer implementation
3. **Async WFC** - Coroutine-based generation

### Phase 4: Polish (10% effort, 1 phase)
1. **Complete UI systems** - Pause, death screen, skill tree
2. **Sound effects** - No audio implementation found
3. **Controller support** - Steam Deck controls polish

---

## Risk Matrix

| Issue | Severity | Likelihood | Priority |
|-------|----------|------------|----------|
| WFC produces invalid layouts | High | High | P1 |
| Biome mismatch breaks generation | High | High | P1 |
| FindObjectOfType performance | Medium | High | P2 |
| No object pooling | Medium | High | P2 |
| Missing boss implementations | High | High | P3 |
| DifficultyManager does nothing | High | Medium | P2 |
| No tests | Medium | High | P3 |
| No pause menu | High | Medium | P2 |
| AdaptiveNN is mock | Medium | High | P2 |

---

*Concerns audit: 2026-04-06*
*Previous analysis: 2026-04-05*
