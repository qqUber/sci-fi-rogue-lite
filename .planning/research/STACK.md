# Stack Research: v3.0 Early Access

**Research Date:** 2026-04-06
**Project Context:** v3.0 Early Access preparation - 2.5D Unity roguelite with AI-adaptive NPCs targeting Steam Deck + PC

---

## Game Engine

**Recommendation:** Unity 6.x LTS with URP (unchanged from v2.0)

**Rationale:** Unity 6.x LTS provides native Steam Deck support, excellent 2.5D tooling, and stable performance. The existing codebase is built on this stack; migrating is not worth the cost.

**v3.0 Additions:**
- Steam SDK integration (required for EA)
- Unity Analytics for telemetry
- Enhanced URP quality settings for Deck

**Confidence:** HIGH

---

## v3.0 New Systems Required

### 1. Game Feel Layer (Priority: Critical)

```
GameFeel/
├── ScreenShakeController.cs
├── HitStopController.cs
├── CombatFeedbackFX.cs (expand)
└── VFXPoolManager.cs
```

**Why:** Current codebase has basic `CombatFeedbackFX.cs` but no dedicated screen shake, hit stop, or VFX pooling. Game feel is the #1 differentiator for roguelite combat satisfaction.

### 2. Audio Pool Manager (Priority: High)

```
Audio/
├── AudioPoolManager.cs
├── WeaponImpactSounds.cs
├── EnemyDeathSounds.cs
└── BiomeAmbientTracks.cs
```

**Why:** Current `AudioManager.cs` is basic. EA requires dynamic audio with pooling for Steam Deck performance.

### 3. Steam Deck Optimization Suite (Priority: Critical)

```
Platform/
├── SteamDeckOptimizer.cs (expand)
├── DynamicResolutionScaler.cs
├── ParticleBudgetController.cs
├── ObjectPoolExpander.cs
└── PerformanceTelemetry.cs
```

**Why:** Current `SteamDeckOptimizer.cs` is minimal (resolution + VSync only). Full Deck verification requires dynamic scaling, particle budgets, and telemetry.

### 4. Content Factory System (Priority: High)

```
Content/
├── BiomeFactory.cs
├── EnemyFactory.cs
├── WeaponFactory.cs
└── BossFactory.cs
```

**Why:** Efficient content expansion requires data-driven entity creation. Current hand-crafted approach won't scale to 6-8 biomes, 10+ enemy types.

### 5. Telemetry Service (Priority: Medium)

```
Analytics/
├── PlaytestTelemetry.cs
├── BalanceMetrics.cs
└── RetentionTracker.cs
```

**Why:** EA requires data-driven balance updates. Currently no telemetry infrastructure.

---

## Performance Optimization Stack

### Current vs. Required

| System | Current | Required for EA |
|--------|---------|----------------|
| VFX Pooling | None | Category-based pools |
| Audio Pooling | Basic | Dynamic mixing + pools |
| Resolution | Fixed 0.8x | Dynamic scaling |
| Particle Budget | Unlimited | Biome-based limits |
| Object Pool | Ad-hoc | Pre-warmed, sized per platform |
| Telemetry | None | Full metrics |

### Steam Deck Specifics

```csharp
// Required Steam Deck Optimizations:

// 1. Dynamic Resolution
public class DynamicResolutionScaler : MonoBehaviour
{
    public float minScale = 0.5f;
    public float maxScale = 1.0f;
    public float targetFPS = 30f; // Deck baseline
    
    // Scale based on frame time monitoring
    // Smooth transitions to avoid jarring changes
}

// 2. Particle Budget
public class ParticleBudgetController : MonoBehaviour
{
    // Reduce particle counts on Deck:
    public int lowBudget = 200;   // Deck
    public int highBudget = 1500; // PC
    
    // Apply per-biome based on visual complexity
}

// 3. Object Pool Pre-warming
public class PoolPreWarmer : MonoBehaviour
{
    // Pre-instantiate common objects at load
    // Deck-specific pool sizes (smaller)
    // Adaptive sizing based on memory pressure
}
```

### Performance Targets

| Metric | Steam Deck | PC |
|--------|-----------|-----|
| Frame Rate | 30fps min, 60fps target | 60fps |
| Frame Time | <33ms budget | <16.6ms |
| Memory | <2GB | <4GB |
| Load Time | <5s/level | <3s/level |
| Build Size | <3GB | <5GB |

---

## Infrastructure

| Component | Tool | Purpose |
|-----------|------|---------|
| Build CI | Unity Cloud Build or Jenkins | Deck testing iteration |
| Analytics | Unity Analytics or custom | Balance telemetry |
| Playtesting | playtest.io or manual | External feedback |
| Steam SDK | Steamworks.NET | Achievements, cloud, friends |

---

## Technology Stack Summary (v3.0)

| Layer | Technology | v3.0 Additions |
|-------|------------|----------------|
| Engine | Unity 6.x LTS | — |
| Rendering | URP | Dynamic scaling, quality presets |
| Game Feel | Custom | Screen shake, hit stop, VFX pools |
| Audio | Custom | Pool manager, dynamic mixing |
| Platform | Steam Deck SDK | Full Steam Input, Deck optimization |
| Analytics | Unity Analytics | Telemetry pipeline |
| Content | Factory pattern | Data-driven entity creation |

---

## References

1. Unity URP performance documentation (HIGH)
2. 80.lv Steam Deck optimization (March 2026) (HIGH)
3. Game feel architecture patterns (MEDIUM)
4. Existing codebase review (HIGH)
