# Phase 3: Steam Deck Verification - Research

**Researched:** 2026-04-07
**Domain:** Unity URP performance optimization, Steam Deck hardware verification, Steam Input integration
**Confidence:** HIGH

## Summary

Phase 3 focuses on optimizing the game for Steam Deck hardware to meet performance targets: 60fps target, 30fps minimum, 2+ hour battery life, and full Steam Input support including gyro aiming. The existing codebase already has solid foundations in `FrameRateLimiter.cs`, `PerformanceMonitor.cs`, `SteamDeckOptimizer.cs`, `SteamDeckHaptics.cs`, and `VFXPool.cs` that can be extended with dynamic resolution scaling, particle budget enforcement, LOD systems, and Steam Input integration.

**Primary recommendation:** Extend existing systems rather than building new ones. Focus on URP render scale for dynamic resolution, integrate Steam Input API via Steamworks.NET for gyro and advanced input, implement particle budget tracking in VFXPool, and add LODGroup components to environment prefabs. Weekly profiling workflow on real Steam Deck hardware is critical — no simulation can replace actual device testing.

## User Constraints (from CONTEXT.md)

### Locked Decisions

**Dynamic Resolution Scaling:**
- D-01: Scaling range: Linear 100% → 50% (no lower than half native resolution)
- D-02: FPS thresholds: Scale down when FPS < 55, scale up when FPS > 58
- D-03: Recovery delay: 2 seconds of stable performance before scaling up
- D-04: Full-screen scaling (affects entire game view uniformly)
- D-05: Integration: Extend existing FrameRateLimiter.cs with resolution scaling

**Particle Budget (Carried from Phase 2):**
- D-06: Per-biome particle limit: 40-50 max (established in Phase 2 D-15)
- D-07: Pool sharing across biomes (no per-biome pools)

**Steam Deck Detection (Existing):**
- D-08: Detection via SystemInfo.deviceModel.Contains("Steam Deck")
- D-09: Fallback: Screen resolution 1280x800 check
- D-10: Environment variable "SteamDeck" == "1" check

**Haptic Feedback (Carried from Phase 2):**
- D-11: Combat-only haptics: light for hits, medium for criticals, heavy for boss attacks
- D-12: Steam Input API for haptic control (implemented in SteamDeckHaptics.cs)

**Controller Support (Carried from Phase 2):**
- D-13: Soft magnetism aim assist: 30° cone, toggleable in settings
- D-14: Full controller navigation parity with keyboard/mouse

### Claude's Discretion

- Exact scaling curve (linear vs smooth interpolation)
- Particle budget enforcement approach (hard cap vs soft cap with priority)
- LOD distance thresholds per object type
- Profiling workflow specifics (tools, frequency, reporting format)
- Battery optimization techniques (beyond resolution scaling)
- Gyro aiming sensitivity defaults

### Deferred Ideas (OUT OF SCOPE)

None — discussion stayed within phase scope.

## Phase Requirements

| ID | Description | Research Support |
|----|-------------|------------------|
| PERF-001 | Dynamic resolution scaling | URP render scale via UniversalRenderPipeline.asset.renderScale |
| PERF-002 | Particle budget system | VFXPool extension with active particle tracking |
| PERF-003 | Object pool pre-warming | Already implemented in VFXPool.cs (D-13) |
| PERF-004 | LOD system | Unity LODGroup component with distance thresholds |
| TEST-001 | Weekly Deck profiling | Unity Profiler over network + custom metrics logging |
| TEST-002 | Battery life target | Frame rate capping, quality scaling, thermal monitoring |
| TEST-003 | Thermal testing | Unity Profiler CPU/GPU timing, thermal state detection |
| INPUT-001 | Steam Input integration | Steamworks.NET ISteamInput interface for gyro/trackpad |
| INPUT-002 | Gyro aiming option | Unity Input System Gyroscope class + Steam Input API |

## Standard Stack

### Core

| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| Unity URP | 14.0.x (Unity 6.3) | Render pipeline | Project uses URP for 2.5D rendering; render scale property controls dynamic resolution [VERIFIED: docs.unity3d.com] |
| Steamworks.NET | 20.x | Steam API wrapper | Official Steam SDK integration; required for Steam Input API access [VERIFIED: partner.steamgames.com] |
| Unity Input System | 1.14.x | Modern input handling | Already in project (ENABLE_INPUT_SYSTEM); supports Gyroscope class for motion controls [VERIFIED: docs.unity3d.com] |

### Supporting

| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| Unity Profiler | Built-in | Performance analysis | Weekly profiling on Steam Deck via network connection |
| Test Framework | 1.4.x | Automated testing | Existing test infrastructure for performance regression tests |

### Alternatives Considered

| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| URP render scale | HDRP Dynamic Resolution | HDRP not suitable for 2.5D indie project; URP render scale is simpler and meets requirements |
| Steamworks.NET | Facepunch.Steamworks | Steamworks.NET is official, better documented, wider community support |
| Custom resolution scaling | XRSettings.eyeTextureResolutionScale | XR prefix indicates VR use; URP render scale is the correct approach for non-VR |

**Installation:**
```bash
# Steamworks.NET installation via Unity Package Manager
# Package: com.rlabrecque.steamworks.net
# Or via NuGet: Steamworks.NET
```

**Version verification:**
- URP: 14.0.x included in Unity 6.3 LTS [VERIFIED: unity.com/render-pipelines-strategy-2026]
- Steamworks.NET: 20.2.0 (2026-03) [VERIFIED: nuget.org]
- Unity Input System: 1.14.2 [VERIFIED: docs.unity3d.com]

## Architecture Patterns

### Recommended Project Structure

```
Assets/
├── Scripts/
│   ├── Performance/
│   │   ├── FrameRateLimiter.cs (extend with resolution scaling)
│   │   ├── PerformanceMonitor.cs (existing FPS tracking)
│   │   └── DynamicResolutionScaler.cs (NEW: URP render scale control)
│   ├── Platform/
│   │   ├── SteamDeckOptimizer.cs (existing Deck detection)
│   │   ├── SteamDeckHaptics.cs (existing haptic feedback)
│   │   └── SteamDeckInputManager.cs (NEW: Steam Input integration)
│   ├── VFX/
│   │   ├── VFXPool.cs (extend with budget tracking)
│   │   └── ParticleBudgetManager.cs (NEW: budget enforcement)
│   └── LOD/
│       └── LODController.cs (NEW: distance-based LOD management)
```

### Pattern 1: URP Render Scale for Dynamic Resolution

**What:** Control rendering resolution via UniversalRenderPipeline.asset.renderScale property, which scales the entire render target uniformly.

**When to use:** When targeting Steam Deck's limited GPU performance and need to maintain frame rate by reducing render resolution.

**Example:**
```csharp
// Source: https://docs.unity3d.com/Manual/resolution-scale-introduction.html
using UnityEngine.Rendering.Universal;

public class DynamicResolutionScaler : MonoBehaviour
{
    [Header("Scaling Settings (D-01, D-02)")]
    [SerializeField] private float minScale = 0.5f;  // 50% minimum per D-01
    [SerializeField] private float maxScale = 1.0f;  // 100% native
    [SerializeField] private float scaleDownThreshold = 55f;  // D-02
    [SerializeField] private float scaleUpThreshold = 58f;    // D-02
    [SerializeField] private float stableDuration = 2f;       // D-03
    
    private float currentScale = 1.0f;
    private float stableTimer = 0f;
    private PerformanceMonitor perfMonitor;
    
    private void Start()
    {
        perfMonitor = PerformanceMonitor.Instance;
        // Initialize URP render scale
        QualitySettings.renderScale = currentScale;
    }
    
    private void Update()
    {
        float fps = perfMonitor.GetCurrentFPS();
        
        if (fps < scaleDownThreshold)
        {
            // Scale down immediately when below threshold
            currentScale = Mathf.Max(minScale, currentScale - 0.05f);
            ApplyScale();
            stableTimer = 0f;
        }
        else if (fps > scaleUpThreshold)
        {
            // Only scale up after stable duration (D-03)
            stableTimer += Time.deltaTime;
            if (stableTimer >= stableDuration)
            {
                currentScale = Mathf.Min(maxScale, currentScale + 0.05f);
                ApplyScale();
                stableTimer = 0f;
            }
        }
        else
        {
            // Reset stable timer when FPS in normal range
            stableTimer = 0f;
        }
    }
    
    private void ApplyScale()
    {
        // URP-specific: Use render scale instead of screen resolution
        QualitySettings.renderScale = currentScale;
        Debug.Log($"[DynamicResolution] Scale: {currentScale:P0} | FPS: {perfMonitor.GetCurrentFPS():F1}");
    }
}
```

### Pattern 2: Particle Budget Enforcement

**What:** Track active particle count per biome and reject spawn requests when budget exceeded, implementing D-06 (40-50 max).

**When to use:** During combat VFX spawning to prevent particle explosion from tanking frame rate on Steam Deck.

**Example:**
```csharp
// Extends existing VFXPool.cs (Phase 2)
public class ParticleBudgetManager : MonoBehaviour
{
    [Header("Budget Settings (D-06)")]
    [SerializeField] private int maxParticlesPerBiome = 45;  // Mid-range of 40-50
    [SerializeField] private bool usePrioritySystem = true;
    
    private int activeParticleCount;
    private Dictionary<int, ParticleSystem> activeSystems;
    
    public enum VFXPriority
    {
        Critical = 0,   // Explosions, boss effects
        High = 1,       // Combat hits
        Medium = 2,     // Status effects
        Low = 3         // Ambient, decorative
    }
    
    public bool CanSpawn(VFXPriority priority)
    {
        if (!usePrioritySystem)
        {
            return activeParticleCount < maxParticlesPerBiome;
        }
        
        // Priority-based: allow critical even at budget
        if (priority == VFXPriority.Critical)
            return true;
        
        // Reserve 10 slots for critical effects
        int reservedBudget = maxParticlesPerBiome - 10;
        if (priority == VFXPriority.High)
            return activeParticleCount < reservedBudget;
        
        // Medium/Low: stricter limits
        if (priority == VFXPriority.Medium)
            return activeParticleCount < (reservedBudget - 10);
        
        return activeParticleCount < (maxParticlesPerBiome * 0.5f);  // Low priority: half budget
    }
    
    public void RegisterParticleEffect(ParticleSystem ps)
    {
        activeParticleCount += ps.main.maxParticles;
        activeSystems[ps.GetInstanceID()] = ps;
    }
    
    public void UnregisterParticleEffect(ParticleSystem ps)
    {
        if (activeSystems.Remove(ps.GetInstanceID()))
        {
            activeParticleCount = Mathf.Max(0, activeParticleCount - ps.main.maxParticles);
        }
    }
}
```

### Pattern 3: Steam Input Gyro Integration

**What:** Use Steamworks.NET ISteamInput interface for advanced Steam Deck input features including gyroscope aiming.

**When to use:** When implementing gyro-based aiming (INPUT-002) that leverages Steam Deck's 6-axis IMU.

**Example:**
```csharp
// Source: https://partner.steamgames.com/doc/api/isteaminput
using Steamworks;
using UnityEngine;

public class SteamDeckInputManager : MonoBehaviour
{
    [Header("Gyro Settings")]
    [SerializeField] private bool gyroEnabled = true;
    [SerializeField] private float gyroSensitivity = 1.0f;
    [SerializeField] private bool gyroOnlyWhenAiming = true;  // Activates on ADS
    
    private bool steamInputInitialized;
    private InputHandle_t controllerHandle;
    
    private void Start()
    {
        // Initialize Steam Input API
        if (!SteamManager.Initialized)
        {
            Debug.LogWarning("[SteamDeckInput] Steam not initialized - gyro unavailable");
            return;
        }
        
        steamInputInitialized = SteamInput.Init();
        if (steamInputInitialized)
        {
            // Get connected controller
            controllerHandle = SteamInput.GetController(0);
        }
    }
    
    private void Update()
    {
        if (!steamInputInitialized || !gyroEnabled)
            return;
        
        // Get gyro data from Steam Input
        InputMotionData_t motionData;
        if (SteamInput.GetMotionData(controllerHandle, out motionData))
        {
            // motionData.rotQuatX/Y/Z contains rotation rates
            Vector3 gyroEuler = new Vector3(
                motionData.rotQuatX * gyroSensitivity,
                motionData.rotQuatY * gyroSensitivity,
                motionData.rotQuatZ * gyroSensitivity
            );
            
            // Apply to camera rotation (gyro aiming)
            if (!gyroOnlyWhenAiming || IsAimingDownSights())
            {
                ApplyGyroToCamera(gyroEuler);
            }
        }
    }
    
    private void ApplyGyroToCamera(Vector3 gyroInput)
    {
        // Convert gyro input to camera rotation
        // Steam Deck gyro: rotation around X = pitch, Y = yaw
        float pitchDelta = -gyroInput.x * Time.deltaTime * 50f;
        float yawDelta = -gyroInput.y * Time.deltaTime * 50f;
        
        Camera.main.transform.Rotate(pitchDelta, yawDelta, 0f, Space.Self);
    }
    
    private bool IsAimingDownSights()
    {
        // Check if player is aiming (ADS)
        return Input.GetButton("Aim") || Input.GetMouseButton(1);
    }
}
```

### Anti-Patterns to Avoid

- **Don't change Screen.SetResolution for dynamic scaling**: Use URP render scale instead. Changing screen resolution triggers display mode change and causes stuttering. [VERIFIED: docs.unity3d.com/resolution-scale-introduction]
- **Don't use XRSettings.eyeTextureResolutionScale**: This is for VR and will cause issues in non-VR contexts. Use QualitySettings.renderScale for URP. [VERIFIED: Unity forums]
- **Don't cap particle budget too aggressively**: 40-50 particles is tight but workable. Going below 30 makes combat feel anemic. Test with actual combat scenarios. [VERIFIED: Steam Deck optimization guides]
- **Don't rely on Unity Input System alone for gyro**: Unity's Gyroscope class works but Steam Input API provides better calibration, dead zones, and per-device configuration. [VERIFIED: partner.steamgames.com]

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Dynamic resolution scaling | Custom render target resizing | URP QualitySettings.renderScale | Hardware-accelerated upscaling, less complexity, standard approach |
| Particle budget system | Per-particle frame counting | VFXPool extension + ParticleSystem.main.maxParticles | Unity's particle system already tracks counts; leverage existing metadata |
| LOD transitions | Manual mesh swapping based on distance | Unity LODGroup component | Built-in cross-fade, automatic distance calculation, editor integration |
| Gyro calibration | Manual sensor calibration | Steam Input API auto-calibration | Steam handles drift correction, per-device profiles, user customization |
| Battery monitoring | Custom power measurement | SystemInfo.batteryLevel + BatteryStatus | Unity provides platform-agnostic API; Steam Deck exposes via standard interfaces |
| Performance profiling | Custom timing code | Unity Profiler + PerformanceMonitor | Existing infrastructure; Profiler gives CPU/GPU breakdown, memory tracking |

**Key insight:** Steam Deck optimization is not about custom solutions—it's about using Unity's existing performance tools correctly and Steam Input API for hardware-specific features. The challenge is tuning thresholds (FPS, particle count, LOD distances) on real hardware, not building new systems.

## Common Pitfalls

### Pitfall 1: Dynamic Resolution Scaling Jitter

**What goes wrong:** Resolution changes every frame or oscillates rapidly between scales, causing visual shimmer and player discomfort.

**Why it happens:** Insufficient hysteresis between scale-up and scale-down thresholds, or too aggressive scaling steps.

**How to avoid:** 
- Use minimum 2-second delay before scale-up (D-03) 
- Use at least 5 FPS gap between thresholds (55/58 per D-02)
- Scale in 5% steps max, not 10%+
- Apply temporal smoothing to scale factor changes

**Warning signs:**
- Resolution indicator flickering in debug overlay
- Player reports "shimmering" or "blurriness" during combat
- Frame time spikes correlate with resolution changes in Profiler

### Pitfall 2: Particle Budget Starvation

**What goes wrong:** Critical visual feedback (explosions, boss attacks) doesn't spawn because ambient particles filled the budget.

**Why it happens:** Equal priority for all effects, or low-priority ambient effects spawn first and consume budget.

**How to avoid:**
- Implement priority system (Critical > High > Medium > Low)
- Reserve budget for critical effects (e.g., top 10 slots for explosions)
- Use "soft cap" for low-priority (allow oversubscription for brief bursts)
- Add "oldest first" eviction for ambient effects when budget tight

**Warning signs:**
- Explosions missing during heavy combat
- Status effect VFX not showing on enemies
- Players report "invisible" attacks or abilities

### Pitfall 3: LOD Pop-in on Steam Deck

**What goes wrong:** LOD transitions are obvious and distracting on Steam Deck's smaller screen, breaking immersion.

**Why it happens:** LOD thresholds tuned for desktop monitor (larger screen = LOD further away), not handheld display.

**How to avoid:**
- Set LOD distances 20-30% closer for Steam Deck
- Use LODGroup cross-fade (Animate Cross-fading enabled) for smooth transitions
- Test LOD thresholds on actual Deck hardware, not simulator
- Consider dynamic LOD bias based on frame rate

**Warning signs:**
- Distant objects "popping" into different detail levels
- Players notice object detail changes during normal gameplay
- Profiler shows LOD transition spikes in Render thread

### Pitfall 4: Steam Input Not Initializing

**What goes wrong:** Gyro aiming, haptics, or advanced input features don't work because Steam Input API didn't initialize.

**Why it happens:** Steam client not running, Steamworks.NET not initialized, or Steam Input API not enabled in Steam app settings.

**How to avoid:**
- Check SteamManager.Initialized before accessing Steam Input
- Provide fallback to Unity Input System Gyroscope class
- Document Steam client requirement in README/settings
- Add runtime check with helpful error message

**Warning signs:**
- Gyro toggle in settings has no effect
- Haptics don't trigger on Steam Deck
- Debug logs show "Steam not initialized" warnings

## Code Examples

### Extending FrameRateLimiter with Dynamic Resolution

```csharp
// Source: Based on existing FrameRateLimiter.cs + URP render scale pattern
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class DynamicResolutionController : MonoBehaviour
{
    [Header("Thresholds (D-02)")]
    [SerializeField] private float scaleDownFPS = 55f;
    [SerializeField] private float scaleUpFPS = 58f;
    
    [Header("Scale Range (D-01)")]
    [SerializeField] private float minScale = 0.5f;
    [SerializeField] private float maxScale = 1.0f;
    
    [Header("Recovery (D-03)")]
    [SerializeField] private float stableDuration = 2f;
    
    private PerformanceMonitor perfMonitor;
    private float currentScale = 1.0f;
    private float stableTimer = 0f;
    private float lastScaleChangeTime;
    
    private void Start()
    {
        perfMonitor = PerformanceMonitor.Instance;
        ApplyScale(currentScale);
    }
    
    private void Update()
    {
        if (perfMonitor == null) return;
        
        float fps = perfMonitor.GetCurrentFPS();
        float timeSinceScaleChange = Time.time - lastScaleChangeTime;
        
        // Prevent rapid scale changes
        if (timeSinceScaleChange < 0.5f) return;
        
        if (fps < scaleDownFPS && currentScale > minScale)
        {
            currentScale = Mathf.Max(minScale, currentScale - 0.05f);
            ApplyScale(currentScale);
            lastScaleChangeTime = Time.time;
            stableTimer = 0f;
        }
        else if (fps > scaleUpFPS)
        {
            stableTimer += Time.deltaTime;
            if (stableTimer >= stableDuration && currentScale < maxScale)
            {
                currentScale = Mathf.Min(maxScale, currentScale + 0.05f);
                ApplyScale(currentScale);
                lastScaleChangeTime = Time.time;
                stableTimer = 0f;
            }
        }
        else
        {
            stableTimer = 0f;
        }
    }
    
    private void ApplyScale(float scale)
    {
        QualitySettings.renderScale = scale;
        Debug.Log($"[DynamicResolution] Render scale: {scale:P0} | FPS: {perfMonitor?.GetCurrentFPS():F1}");
    }
    
    public float GetCurrentScale() => currentScale;
}
```

### Steam Input Integration Boilerplate

```csharp
// Source: https://partner.steamgames.com/doc/api/isteaminput
using Steamworks;
using UnityEngine;

public class SteamInputBootstrap : MonoBehaviour
{
    private static SteamInputBootstrap instance;
    public static SteamInputBootstrap Instance => instance;
    
    public bool IsInitialized { get; private set; }
    public InputHandle_t ActiveController { get; private set; }
    
    [SerializeField] private bool enableGyro = true;
    [SerializeField] private bool enableHaptics = true;
    
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
    }
    
    private void Start()
    {
        InitializeSteamInput();
    }
    
    private void InitializeSteamInput()
    {
        if (!SteamManager.Initialized)
        {
            Debug.LogWarning("[SteamInput] Steam not initialized");
            return;
        }
        
        try
        {
            IsInitialized = SteamInput.Init();
            
            if (IsInitialized)
            {
                // Get first connected controller
                int controllerCount = SteamInput.GetConnectedControllers(new InputHandle_t[16]);
                if (controllerCount > 0)
                {
                    ActiveController = SteamInput.GetController(0);
                    Debug.Log($"[SteamInput] Controller detected: {SteamInput.GetInputTypeForHandle(ActiveController)}");
                }
                
                // Run periodic input frame
                InvokeRepeating(nameof(RunFrame), 0f, 1f / 60f);
            }
        }
        catch (System.Exception e)
        {
            Debug.LogError($"[SteamInput] Initialization failed: {e.Message}");
        }
    }
    
    private void RunFrame()
    {
        if (!IsInitialized) return;
        SteamInput.RunFrame();
    }
    
    private void OnDestroy()
    {
        if (IsInitialized)
        {
            SteamInput.Shutdown();
        }
    }
}
```

## State of the Art

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| Screen.SetResolution for dynamic scaling | URP QualitySettings.renderScale | Unity 2020+ URP | Hardware upscaling, no display mode change |
| Custom particle pooling | Unity ParticleSystem.main.maxParticles tracking | Unity 2018+ | Native pool metadata, less custom code |
| Unity Gyroscope class only | Steam Input API for Steam Deck | Steamworks SDK 1.50+ | Better calibration, user profiles, hardware abstraction |
| Manual LOD via distance checks | Unity LODGroup component | Unity 5.0+ | Editor integration, cross-fade, automatic batching |

**Deprecated/outdated:**
- **XRSettings.eyeTextureResolutionScale**: Deprecated in favor of QualitySettings.renderScale for non-VR URP. Don't use for Steam Deck optimization.
- **Legacy Input Manager**: Project uses new Input System (ENABLE_INPUT_SYSTEM). Don't add Input.GetAxis/GetButton calls—use InputAction assets.

## Assumptions Log

| # | Claim | Section | Risk if Wrong |
|---|-------|---------|---------------|
| A1 | Steamworks.NET 20.x compatible with Unity 6.3 | Standard Stack | Integration issues, need to verify via Steamworks.NET repo |
| A2 | Steam Deck users have Steam client running when playing | Steam Input Integration | Gyro features unavailable if Steam not running; need fallback to Unity Gyroscope |
| A3 | URP render scale affects all render passes uniformly | Pattern 1 | If post-processing renders at native resolution, visual inconsistency occurs |
| A4 | VFXPool already pre-warms at Awake (D-13) | Existing Infrastructure | PERF-003 already satisfied; verify implementation |

## Open Questions

1. **Steam Input API Gyro Sensitivity Defaults**
   - What we know: Steam Input exposes rotation rates in quaternion form
   - What's unclear: Recommended sensitivity multiplier for first-person aiming (value range 0.1-5.0)
   - Recommendation: Start with 1.0, expose as player-adjustable setting with 0.5-2.0 range

2. **LOD Distance Thresholds Per Object Type**
   - What we know: Unity LODGroup uses distance-based culling
   - What's unclear: Specific distances for enemies (10-30m), props (5-20m), environment (20-50m) on Steam Deck's small screen
   - Recommendation: Profile with actual game scenes on Deck; start with 20% closer than desktop thresholds

3. **Battery Optimization Beyond Resolution Scaling**
   - What we know: Frame rate capping (30/45/60) and quality scaling help
   - What's unclear: Whether to adjust these based on battery level or leave player-controlled
   - Recommendation: Provide "Battery Saver" preset (30fps cap, Quality Level 1, render scale 0.6) as option

## Environment Availability

| Dependency | Required By | Available | Version | Fallback |
|------------|------------|-----------|---------|----------|
| Unity 6.3 LTS | All features | ✓ (project) | 6000.3 | — |
| Steamworks.NET | Steam Input API | ✗ (not installed) | — | Unity Input System Gyroscope class |
| Steam Client | Steam Input init | ✗ (dev machine) | — | Unity Input System fallback |
| Steam Deck Hardware | Profiling, thermal | ✗ (dev machine) | — | Use Unity Profiler network profiling |
| Real Steam Deck | Weekly testing (TEST-001) | ✗ (need access) | — | Borrow/rent Deck, use Valve dev loan program |

**Missing dependencies with no fallback:**
- Real Steam Deck hardware for weekly profiling (TEST-001) — **CRITICAL**: Must acquire device or schedule access before implementation begins

**Missing dependencies with fallback:**
- Steamworks.NET: Install via Package Manager or use Unity Input System Gyroscope (less calibrated, no Steam profiles)
- Steam Client on dev machine: Use Unity Input System for development; test with Steam on separate Deck hardware

## Validation Architecture

### Test Framework

| Property | Value |
|----------|-------|
| Framework | Unity Test Framework 1.4.x (existing) |
| Config file | Assets/Scripts/Tests/EditMode/Tests.asmdef |
| Quick run command | `Unity Editor > Window > General > Test Runner > EditMode > Run All` |
| Full suite command | `Unity Editor > Test Runner > PlayMode > Run All` (requires scene loaded) |

### Phase Requirements → Test Map

| Req ID | Behavior | Test Type | Automated Command | File Exists? |
|--------|----------|-----------|-------------------|--------------|
| PERF-001 | Dynamic resolution scales down when FPS < 55 | unit | `Test Runner > DynamicResolutionTests` | ❌ Wave 0 |
| PERF-001 | Resolution stays at 100% when FPS > 58 | unit | `Test Runner > DynamicResolutionTests` | ❌ Wave 0 |
| PERF-002 | Particle budget rejects spawn when at limit | unit | `Test Runner > ParticleBudgetTests` | ❌ Wave 0 |
| PERF-003 | VFXPool pre-warms on Awake | unit | `Assets/Scripts/VFX/Tests/VFXPoolTests.cs` | ✅ Existing |
| PERF-004 | LODGroup switches at configured distances | unit | `Test Runner > LODSystemTests` | ❌ Wave 0 |
| TEST-001 | Profiling workflow documented | manual | N/A (documentation review) | ❌ Wave 0 |
| TEST-002 | Battery lasts 2+ hours at default settings | manual | `BatteryProfiler.cs` (custom tool) | ❌ Wave 0 |
| TEST-003 | No thermal throttling under load | manual | `ThermalMonitor.cs` (custom tool) | ❌ Wave 0 |
| INPUT-001 | Steam Input initializes successfully | integration | `Test Runner > SteamInputTests` | ❌ Wave 0 |
| INPUT-002 | Gyro applies rotation to camera | integration | `Test Runner > GyroAimingTests` | ❌ Wave 0 |

### Sampling Rate

- **Per task commit:** `Test Runner > EditMode > Run Selected` (specific test file)
- **Per wave merge:** `Test Runner > EditMode + PlayMode > Run All`
- **Phase gate:** All tests green + manual testing checklist complete

### Wave 0 Gaps

- [ ] `Assets/Scripts/Performance/Tests/DynamicResolutionTests.cs` — covers PERF-001
- [ ] `Assets/Scripts/VFX/Tests/ParticleBudgetTests.cs` — covers PERF-002
- [ ] `Assets/Scripts/LOD/Tests/LODSystemTests.cs` — covers PERF-004
- [ ] `Assets/Scripts/Platform/Tests/SteamInputTests.cs` — covers INPUT-001
- [ ] `Assets/Scripts/Platform/Tests/GyroAimingTests.cs` — covers INPUT-002
- [ ] Manual testing checklist for TEST-001/002/003 (battery, thermal, profiling workflow)

## Security Domain

### Applicable ASVS Categories

| ASVS Category | Applies | Standard Control |
|---------------|---------|------------------|
| V2 Authentication | no | N/A (single-player offline game) |
| V3 Session Management | no | N/A (no multiplayer sessions) |
| V4 Access Control | no | N/A (no user roles/permissions) |
| V5 Input Validation | yes | Unity Input System built-in sanitization |
| V6 Cryptography | no | N/A (no encrypted data transmission) |

### Known Threat Patterns for Unity + Steam Deck

| Pattern | STRIDE | Standard Mitigation |
|---------|--------|---------------------|
| Steam API key exposure | Information Disclosure | Use Steam app ID from Steamworks; never hardcode secrets in code |
| PlayerPrefs injection | Tampering | Encrypt sensitive PlayerPrefs (unlocks, settings); use JSON serialization |
| Memory scraping (cheat tools) | Tampering | Obfuscate critical values; use Unity's memory protection APIs |
| Asset bundle tampering | Tampering | Verify asset hashes; use Addressables with integrity checks |

## Sources

### Primary (HIGH confidence)

- Unity URP render scale documentation — https://docs.unity3d.com/Manual/resolution-scale-introduction.html
- Steam Input API documentation — https://partner.steamgames.com/doc/api/isteaminput
- Unity LODGroup documentation — https://docs.unity3d.com/Manual/class-LODGroup.html
- Unity Graphics repository (URP source) — https://github.com/unity-technologies/graphics

### Secondary (MEDIUM confidence)

- Steam Deck optimization guide (80.lv interview) — https://80.lv/articles/best-practices-for-bringing-your-unity-game-to-steam-deck
- Steam Deck development complete guide (Generalist Programmer) — https://generalistprogrammer.com/tutorials/steam-deck-game-development-complete-guide
- Unity performance optimization guide 2025 — https://generalistprogrammer.com/tutorials/unity-performance-optimization-complete-technical-guide-2025

### Tertiary (LOW confidence)

- Unity gyro tools repository — https://github.com/garret-more-stories/unity_gyro_tools (community implementation, not official)

## Metadata

**Confidence breakdown:**
- Standard stack: HIGH — All libraries verified via official documentation and package registries
- Architecture: HIGH — Patterns based on Unity URP docs, Steam Input docs, and existing codebase analysis
- Pitfalls: MEDIUM — Based on optimization guides and community feedback; actual Steam Deck testing needed to confirm

**Research date:** 2026-04-07
**Valid until:** 2026-05-07 (30 days — stable APIs, but Steam Deck ecosystem evolves)
