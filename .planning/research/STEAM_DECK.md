# Steam Deck Optimization: v3.0 Early Access

**Domain:** Steam Deck Performance
**Researched:** 2026-04-06

## Steam Deck Hardware Profile

| Component | Specification | Implication |
|-----------|--------------|--------------|
| APU | AMD custom (Zen 2 + RDNA 2) | Console-class GPU, efficient |
| RAM | 16GB LPDDR5 | Memory constrained |
| Display | 1280x800 | Lower than PC |
| Battery | 40Wh | Power limit ~15W sustained |
| Cooling | Passive + fan | Thermal throttling possible |

## Critical Optimizations Required

### 1. Dynamic Resolution Scaling

```csharp
public class DynamicResolutionScaler : MonoBehaviour
{
    [Header("Targets")]
    public float targetFPS = 30f;  // Deck target
    public float maxFPS = 60f;     // PC target
    
    [Header("Scaling Bounds")]
    public float minScale = 0.5f;
    public float maxScale = 1.0f;
    
    [Header("Response")]
    public float adjustSpeed = 0.1f;
    public float stabilizingFrames = 30;
    
    private float currentScale = 1.0f;
    private int frameCount = 0;
    private float avgFrameTime = 0f;
    
    void Update()
    {
        avgFrameTime = Mathf.Lerp(
            avgFrameTime, 
            Time.unscaledDeltaTime * 1000f, 
            0.1f
        );
        
        frameCount++;
        if (frameCount < stabilizingFrames) return;
        
        float targetFrameTime = 1000f / targetFPS;
        
        if (avgFrameTime > targetFrameTime * 1.1f)
        {
            // Scale down
            currentScale = Mathf.Max(minScale, currentScale - adjustSpeed);
            ApplyScale();
        }
        else if (avgFrameTime < targetFrameTime * 0.8f)
        {
            // Scale up (slower recovery)
            currentScale = Mathf.Min(maxScale, currentScale + adjustSpeed * 0.5f);
            ApplyScale();
        }
    }
    
    void ApplyScale()
    {
        UniversalRenderPipeline.asset.renderScale = currentScale;
    }
}
```

### 2. Particle Budget Controller

```csharp
public class ParticleBudgetController : MonoBehaviour
{
    public enum QualityLevel { Low, Medium, High }
    
    [Header("Particle Budgets")]
    public int lowBudget = 200;
    public int medBudget = 500;
    public int highBudget = 1500;
    
    private int currentBudget;
    
    void Start()
    {
        if (SteamDeckOptimizer.IsRunningOnSteamDeck())
        {
            currentBudget = lowBudget;
        }
        else
        {
            currentBudget = highBudget;
        }
        
        ApplyBudget();
    }
    
    void ApplyBudget()
    {
        // Reduce all particle systems to budget
        ParticleSystem[] allParticles = FindObjectsOfType<ParticleSystem>();
        int budgetPerSystem = currentBudget / allParticles.Length;
        
        foreach (var ps in allParticles)
        {
            var main = ps.main;
            main.maxParticles = Mathf.Min(main.maxParticles, budgetPerSystem);
        }
    }
}
```

### 3. Object Pool Pre-warming

```csharp
public class PoolPreWarmer : MonoBehaviour
{
    [Header("Pool Sizes (Deck)")]
    public int enemyPool = 20;
    public int projectilePool = 50;
    public int vfxPool = 100;
    
    [Header("Pool Sizes (PC)")]
    public int enemyPoolPC = 30;
    public int projectilePoolPC = 100;
    public int vfxPoolPC = 300;
    
    void Start()
    {
        bool isDeck = SteamDeckOptimizer.IsRunningOnSteamDeck();
        
        PreWarmPool<EnemyAI>(isDeck ? enemyPool : enemyPoolPC);
        PreWarmPool<Projectile>(isDeck ? projectilePool : projectilePoolPC);
        PreWarmPool<ParticleSystem>(isDeck ? vfxPool : vfxPoolPC);
    }
    
    void PreWarmPool<T>(int count) where T : MonoBehaviour
    {
        // Implementation depends on pool manager
        // Pre-instantiate objects at scene load
    }
}
```

### 4. URP Quality Settings for Deck

```csharp
public class URPQualitySettings : MonoBehaviour
{
    [Header("Deck Settings")]
    public int deckShadowDistance = 20;
    public int deckShadowCascades = 1;
    public float deckRenderScale = 0.8f;
    public int deckPixelLightCount = 1;
    
    [Header("PC Settings")]
    public int pcShadowDistance = 50;
    public int pcShadowCascades = 2;
    public float pcRenderScale = 1.0f;
    public int pcPixelLightCount = 4;
    
    void Start()
    {
        bool isDeck = SteamDeckOptimizer.IsRunningOnSteamDeck();
        
        ApplySettings(isDeck);
    }
    
    void ApplySettings(bool isDeck)
    {
        UniversalRenderPipeline.asset.renderScale = isDeck ? deckRenderScale : pcRenderScale;
        QualitySettings.shadowDistance = isDeck ? deckShadowDistance : pcShadowDistance;
        QualitySettings.shadowCascades = isDeck ? deckShadowCascades : pcShadowCascades;
        QualitySettings.pixelLightCount = isDeck ? deckPixelLightCount : pcPixelLightCount;
    }
}
```

## Performance Monitoring

### Frame Time Telemetry

```csharp
public class FrameTelemetry : MonoBehaviour
{
    private struct FrameData {
        public float frameTime;
        public float gpuTime;
        public float cpuTime;
        public int drawCalls;
        public int triangles;
    }
    
    private Queue<FrameData> history = new Queue<FrameData>();
    private const int HISTORY_SIZE = 120;
    
    void LateUpdate()
    {
        var data = new FrameData {
            frameTime = Time.unscaledDeltaTime * 1000f,
            drawCalls = UnityEngine.Rendering.Universal.UniversalRenderPipeline.asset,
            // GPU time requires platform-specific Profiler
        };
        
        history.Enqueue(data);
        if (history.Count > HISTORY_SIZE) history.Dequeue();
        
        if (history.Count >= HISTORY_SIZE && ShouldReport())
        {
            ReportTelemetry();
        }
    }
    
    void ReportTelemetry()
    {
        float avgFrameTime = 0;
        foreach (var f in history) avgFrameTime += f.frameTime;
        avgFrameTime /= history.Count;
        
        float maxFrameTime = Mathf.Max(history.ToArray().Select(f => f.frameTime));
        
        Debug.Log($"[Telemetry] Avg: {avgFrameTime:F2}ms, Max: {maxFrameTime:F2}ms");
    }
}
```

## Testing Protocol

### Weekly Hardware Testing (Required)

```
Week 1-2: Baseline performance profiling
  - Run through all biomes
  - Identify frame time spikes
  - Note memory usage patterns

Week 3-4: Optimization implementation
  - Implement fixes
  - Test on Deck
  - Iterate based on results

Week 5-6: Stress testing
  - Max enemy counts
  - Boss fights
  - Endless mode

Week 7+: Regression testing
  - Every build on hardware
  - Verify no new issues
```

### Performance Budget

| Phase | Frame Time | Notes |
|-------|------------|-------|
| Menu | <8ms | Relaxed, UI only |
| Exploration | <16ms | 60fps capable |
| Combat (light) | <20ms | 50fps capable |
| Combat (heavy) | <33ms | 30fps floor |
| Boss | <33ms | Maintain stable |

### Profiling Tools

1. **Unity Profiler** — CPU/GPU timing
2. **Unity Frame Debugger** — Draw call analysis
3. **Memory Profiler** — Memory pressure
4. **RenderDoc** — GPU frame capture (advanced)
5. **Steam Deck GameMode** — Real-world performance

## Known Deck-Specific Issues

### Shader Compilation Stutter
**Problem:** First-time shader compilation causes hitches.
**Solution:** Warmup scene with all shaders, or accept initial load time.

### Power Limit Thermal Throttling
**Problem:** Sustained high performance causes throttling.
**Solution:** Target 30fps as baseline, not 60fps.

### Memory Bandwidth Saturation
**Problem:** High-res textures + particles = bandwidth bottleneck.
**Solution:** Texture streaming, reduced texture resolution.

### Controller Input Latency
**Problem:** Steam Input adds input lag.
**Solution:** Use low-latency Steam Input mode, test with actual controller.

## Sources

- Unity URP performance documentation (HIGH)
- 80.lv Steam Deck optimization article (HIGH)
- Valve Steam Deck developer documentation (HIGH)
- Generalist Programmer Steam Deck guide (MEDIUM)
- Existing SteamDeckOptimizer.cs review (HIGH)
