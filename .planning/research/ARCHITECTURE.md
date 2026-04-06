# Architecture Patterns: v3.0 Early Access

**Domain:** 2.5D Roguelite (Unity URP)
**Researched:** 2026-04-06

---

## Current Architecture Assessment

Existing codebase follows reasonable layered architecture:

```
GameManager (State Machine)
    ├── Campaign/Progression
    ├── Combat
    ├── Generation
    ├── AI/Story
    └── Platform
```

### Existing Components to Retain

| Component | File | v3.0 Action |
|-----------|------|-------------|
| WFC Generator | `WfcGenerator.cs` | Expand room templates |
| Combat System | `WeaponSystem.cs` | Add weapon types |
| Enemy Manager | `EnemyManager.cs` | Add archetypes |
| Steam Deck | `SteamDeckOptimizer.cs` | Expand optimizations |

---

## v3.0 Architecture Additions

### 1. Game Feel Layer (New - Critical)

```
Combat/
├── GameFeelController.cs      (NEW)
│   ├── ScreenShakeController
│   ├── HitStopController
│   └── KnockbackController
├── VFXPoolManager.cs          (NEW)
│   ├── Category-based pools
│   ├── Deck-aware sizing
│   └── Quality presets
└── CombatFeedbackFX.cs        (EXPAND)
```

**Why separate:** Game feel needs to be tunable independently from combat balance.

### 2. Audio Pool Manager (New - High)

```
Audio/
├── AudioPoolManager.cs        (NEW)
│   ├── SFX pools by category
│   ├── Dynamic mixing bus
│   └── Deck: reduced sounds
├── WeaponImpactSounds.cs      (NEW)
├── EnemyDeathSounds.cs        (NEW)
└── BiomeAmbientTracks.cs      (NEW)
```

**Priority sounds:**
1. Weapon impacts (per weapon type)
2. Enemy deaths (per archetype)
3. UI feedback (menu, selections)
4. Ambient loops (per biome)
5. Boss music transitions

### 3. Steam Deck Optimization Suite (Expand)

```
Platform/
├── SteamDeckOptimizer.cs      (EXPAND)
├── DynamicResolutionScaler.cs  (NEW)
├── ParticleBudgetController.cs (NEW)
├── ObjectPoolExpander.cs      (NEW)
└── PerformanceTelemetry.cs    (NEW)
```

### 4. Content Factory System (New - High)

```
Content/
├── BiomeFactory.cs            (NEW)
│   ├── Room template generation
│   ├── Visual theme inheritance
│   └── Enemy spawn tables
├── EnemyFactory.cs           (NEW)
│   ├── Archetype-based creation
│   ├── Stat scaling by biome
│   └── Variant inheritance
├── WeaponFactory.cs          (NEW)
│   ├── Base type + modifiers
│   ├── Upgrade paths
│   └── Synergy rules
└── BossFactory.cs           (NEW)
    ├── Phase templates
    ├── Attack patterns
    └── Weakness mapping
```

### 5. Telemetry Service (New - Medium)

```
Analytics/
├── PlaytestTelemetry.cs      (NEW)
│   ├── Frame metrics
│   ├── Memory tracking
│   └── Performance alerts
├── BalanceMetrics.cs         (NEW)
│   ├── Death locations
│   ├── Build usage
│   └── Run completion
└── RetentionTracker.cs      (NEW)
```

---

## Component Boundaries

| Component | Responsibility | Communicates With |
|-----------|----------------|-------------------|
| GameManager | State machine, scene flow | All systems |
| GameFeelController | Visual/audio response | WeaponSystem, EnemyManager |
| VFXPoolManager | Effect pooling | GameFeelController, EnemyAI |
| AudioPoolManager | Sound pooling | GameFeelController, UI |
| SteamDeckOptimizer | Platform optimization | All systems |
| ContentFactory | Entity creation | All gameplay systems |
| TelemetryService | Analytics | All systems (async) |

---

## Scalability Considerations

| Concern | At 100 Wishlists | At 1K | At 10K |
|---------|-----------------|-------|--------|
| Build iteration | Manual | Cloud build | Cloud + QA |
| Content creation | Hand-crafted | Tool-assisted | Data-driven |
| Balance data | Intuition | Internal tests | External telemetry |
| Performance | One Deck | Multiple configs | Platform matrix |

---

## Anti-Patterns to Avoid

### 1. Polish Before Content Lock
**What:** Adding game feel to systems still changing.
**Why bad:** Wastes polish time when systems change.
**Instead:** Lock content scope, then polish.

### 2. Single-Pool VFX
**What:** One shared pool for all particles.
**Why bad:** Can't tune by context (combat vs. ambient).
**Instead:** Category-based pools with independent sizing.

### 3. Hardcoded Deck Checks
**What:** `if (IsSteamDeck) { ... }` scattered everywhere.
**Why bad:** Unmaintainable.
**Instead:** Quality tier system with platform detection.

### 4. Mock Systems in Production
**What:** `AdaptiveNNComponent` mock still at launch.
**Why bad:** "AI" feels broken, destroys trust.
**Instead:** Either implement or remove.

---

## Performance Architecture Patterns

### Object Pooling (Critical for Deck)

```csharp
// Standard pool interface
public interface IPoolable {
    void OnSpawn();
    void OnDespawn();
    bool IsActive { get; }
}

// Generic pool for type-safe spawning
public class ObjectPool<T> where T : MonoBehaviour, IPoolable {
    private Queue<T> available = new Queue<T>();
    private List<T> active = new List<T>();
    
    public T Get() { /* spawn or recycle */ }
    public void Return(T obj) { /* return to pool */ }
}
```

### Frame Budget Monitoring

```csharp
public class FrameBudgetMonitor {
    public float msBudget = 16.6f; // 60fps target
    public float[] recentFrames = new float[60];
    
    public void RecordFrame(float ms) {
        // Track rolling average
        // Alert if sustained > 80% budget
        // Trigger quality reduction if > 95%
    }
}
```

---

## Game Feel Implementation Guide

### Screen Shake

```csharp
public class ScreenShakeController : MonoBehaviour
{
    public float trauma = 0f;
    public float traumaDecay = 1f;
    public float maxShake = 1f;
    
    void Update() {
        trauma = Mathf.Clamp01(trauma - traumaDecay * Time.deltaTime);
        
        float shake = trauma * trauma * maxShake;
        Vector2 offset = Random.insideUnitCircle * shake;
        transform.localPosition = (Vector3)offset;
    }
    
    public void AddTrauma(float amount) {
        trauma = Mathf.Clamp01(trauma + amount);
    }
}
```

### Hit Stop

```csharp
public class HitStopController : MonoBehaviour
{
    public float baseStopDuration = 0.05f;
    
    public void ApplyHitStop(float intensity = 1f) {
        float duration = baseStopDuration * intensity;
        Time.timeScale = 0f;
        StartCoroutine(ResumeAfter(duration));
    }
    
    IEnumerator ResumeAfter(float seconds) {
        yield return new WaitForSecondsRealtime(seconds);
        Time.timeScale = 1f;
    }
}
```

---

## Sources

- Unity best practices for object pooling (HIGH)
- Game feel architecture patterns (MEDIUM)
- Steam Deck performance case studies (HIGH)
- Existing codebase review (HIGH)
