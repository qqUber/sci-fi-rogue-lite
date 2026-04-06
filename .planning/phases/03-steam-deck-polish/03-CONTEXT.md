# Phase 3: Steam Deck Verification - Context

**Gathered:** 2026-04-07
**Status:** Ready for planning

<domain>
## Phase Boundary

Verify and optimize the game for Steam Deck hardware to meet performance targets: 60fps target, 30fps minimum, 2+ hour battery life, full Steam Input support. This phase delivers:

- Dynamic resolution scaling (maintain FPS by reducing render resolution)
- Per-biome particle budget enforcement (40-50 max)
- LOD system for distant objects
- Weekly profiling workflow on real Deck hardware
- Battery life optimization
- Thermal testing under sustained load
- Steam Input full integration
- Gyro aiming option

**Scope anchor:** Performance optimization and hardware verification only — no new content, no gameplay changes. Content expansion was Phase 1, game feel was Phase 2.

</domain>

<decisions>
## Implementation Decisions

### Dynamic Resolution Scaling
- **D-01:** Scaling range: Linear 100% → 50% (no lower than half native resolution)
- **D-02:** FPS thresholds: Scale down when FPS < 55, scale up when FPS > 58
- **D-03:** Recovery delay: 2 seconds of stable performance before scaling up
- **D-04:** Full-screen scaling (affects entire game view uniformly)
- **D-05:** Integration: Extend existing FrameRateLimiter.cs with resolution scaling

### Particle Budget (Carried from Phase 2)
- **D-06:** Per-biome particle limit: 40-50 max (established in Phase 2 D-15)
- **D-07:** Pool sharing across biomes (no per-biome pools)

### Steam Deck Detection (Existing)
- **D-08:** Detection via SystemInfo.deviceModel.Contains("Steam Deck")
- **D-09:** Fallback: Screen resolution 1280x800 check
- **D-10:** Environment variable "SteamDeck" == "1" check

### Haptic Feedback (Carried from Phase 2)
- **D-11:** Combat-only haptics: light for hits, medium for criticals, heavy for boss attacks
- **D-12:** Steam Input API for haptic control (implemented in SteamDeckHaptics.cs)

### Controller Support (Carried from Phase 2)
- **D-13:** Soft magnetism aim assist: 30° cone, toggleable in settings
- **D-14:** Full controller navigation parity with keyboard/mouse

### Claude's Discretion
- Exact scaling curve (linear vs smooth interpolation)
- Particle budget enforcement approach (hard cap vs soft cap with priority)
- LOD distance thresholds per object type
- Profiling workflow specifics (tools, frequency, reporting format)
- Battery optimization techniques (beyond resolution scaling)
- Gyro aiming sensitivity defaults

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Project Context
- `.planning/PROJECT.md` — Project vision, constraints, platform targets
- `.planning/milestones/v3.0-REQUIREMENTS.md` — Phase 3 requirements (PERF-001 to INPUT-002)
- `.planning/STATE.md` — Current milestone status

### Phase 2 Context (Dependencies)
- `.planning/phases/02-game-feel-polish/02-CONTEXT.md` — VFX pooling, haptics, controller support decisions
- `Assets/Scripts/Performance/FrameRateLimiter.cs` — Existing FPS limiter to extend
- `Assets/Scripts/Performance/PerformanceMonitor.cs` — FPS tracking system
- `Assets/Scripts/Platform/SteamDeckOptimizer.cs` — Deck detection and basic optimization
- `Assets/Scripts/Platform/SteamDeckHaptics.cs` — Haptic feedback system

### Existing Implementation
- `Assets/Scripts/UI/UIDescaler.cs` — UI scaling for Deck resolution
- `Assets/Scripts/VFX/VFXPool.cs` — VFX pooling system (from Phase 2)
- `Assets/Scripts/Combat/CameraShake.cs` — Camera effects system

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- **FrameRateLimiter**: Singleton with dynamic FPS adjustment, needs resolution scaling extension
- **PerformanceMonitor**: FPS tracking with color-coded logging, file logging
- **SteamDeckOptimizer**: Basic Deck detection, resolution setting to 1280x800
- **SteamDeckHaptics**: Haptic feedback via Steam Input API
- **VFXPool**: Pre-warmed VFX pools, can be extended for budget enforcement

### Established Patterns
- **Singleton pattern**: FrameRateLimiter, PerformanceMonitor, SteamDeckHaptics use Instance pattern
- **Performance adaptation**: FrameRateLimiter already adjusts targetFrameRate dynamically
- **Deck detection**: Multiple fallback methods (deviceModel, resolution, env variable)

### Integration Points
- **FrameRateLimiter.Update()**: Add resolution scaling logic alongside FPS adjustment
- **PerformanceMonitor.GetCurrentFPS()**: Source of truth for FPS-based decisions
- **VFXPool.GetPooledEffect()**: Add budget checking before spawning
- **SteamDeckOptimizer.Awake()**: Entry point for Deck-specific initialization

</code_context>

<specifics>
## Specific Ideas

### Dynamic Resolution Implementation
- Extend FrameRateLimiter with resolution scale factor tracking
- Use UnityEngine.XR.XRSettings.eyeTextureResolutionScale or URP render scale
- Scale down when FPS < 55 for 0.5 seconds
- Scale up after 2 seconds of FPS > 58
- Linear interpolation between 100% and 50%

### Particle Budget Enforcement
- Add budget tracking to VFXPool or new ParticleBudgetManager
- Track active particle count per biome
- Hard cap: reject spawn requests when at limit
- Priority system: explosions > status effects > ambient

### LOD System
- Unity LODGroup component for distance-based detail
- Thresholds: Full detail at 0-10m, medium at 10-30m, low at 30m+
- Apply to enemies, props, environmental objects

</specifics>

<deferred>
## Deferred Ideas

None — discussion stayed within phase scope.

</deferred>

---

*Phase: 03-steam-deck-polish*
*Context gathered: 2026-04-07*
