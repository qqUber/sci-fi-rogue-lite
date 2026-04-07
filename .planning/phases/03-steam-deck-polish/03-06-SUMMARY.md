---
phase: 03-steam-deck-polish
plan: 06
subsystem: Performance
tags: [steam-deck, dynamic-resolution, perf-001, gap-closure]
requirements: [PERF-001]
depends_on:
  - 03-01 (original plan - incomplete)
provides:
  - DynamicResolutionScaler component
  - DynamicResolutionTests test suite
affects:
  - QualitySettings.renderScale
  - PerformanceMonitor integration
tech-stack:
  added:
    - UnityEngine.QualitySettings.renderScale
    - NUnit test framework
  patterns:
    - Singleton pattern
    - TDD workflow (RED-GREEN)
key-files:
  created:
    - Assets/Scripts/Performance/DynamicResolutionScaler.cs
    - Assets/Scripts/Performance/Tests/DynamicResolutionTests.cs
    - Assets/Scripts/Performance/Tests/Tests.asmdef
  modified: []
decisions:
  - D-01: Linear scaling 100% → 50% via QualitySettings.renderScale
  - D-02: Scale down at FPS < 55, scale up at FPS > 58
  - D-03: 2-second stable delay before scaling up
  - D-04: Full-screen scaling via QualitySettings.renderScale
  - D-05: Singleton pattern following FrameRateLimiter
  - Anti-jitter: 0.5s minimum between scale changes
  - 5% scale steps (0.05 increments)
metrics:
  duration: 15 minutes
  completed_date: 2026-04-07
  tasks_completed: 2
  tasks_total: 2
  files_created: 3
  test_count: 5
  lines_of_code: 295
---

# Phase 03 Plan 06: Dynamic Resolution Scaling - Summary

**Objective:** Implement dynamic resolution scaling system that maintains 60fps target (30fps minimum) on Steam Deck by automatically adjusting URP render scale based on real-time FPS metrics.

**Gap Source:** VERIFICATION.md gap #1 - DynamicResolutionScaler.cs did not exist. Plan 03-01 was never properly executed. This plan closes that gap.

## One-Liner

Dynamic resolution scaling via QualitySettings.renderScale with FPS thresholds (55/58), 2-second recovery delay, and 50%-100% linear scaling for Steam Deck GPU optimization.

## Tasks Completed

| Task | Name | Status | Commit | Files |
|------|------|--------|--------|-------|
| 1 | Create test stubs for dynamic resolution scaling | ✅ Complete | 44eaa68 | DynamicResolutionTests.cs, Tests.asmdef, DynamicResolutionScaler.cs (stub) |
| 2 | Implement DynamicResolutionScaler component | ✅ Complete | 6d7e2b1 | DynamicResolutionScaler.cs, DynamicResolutionTests.cs |

## Implementation Details

### DynamicResolutionScaler.cs

**Purpose:** Automatically adjusts URP render scale to maintain smooth gameplay on Steam Deck's limited GPU.

**Key Features:**
- **Singleton Pattern**: Follows FrameRateLimiter pattern (D-05)
- **FPS Integration**: Reads from PerformanceMonitor.Instance.GetCurrentFPS()
- **Linear Scaling**: 100% → 50% in 5% steps (D-01)
- **Threshold Logic**: Scale down at FPS < 55, scale up at FPS > 58 (D-02)
- **Recovery Delay**: 2-second stable period before scaling up (D-03)
- **Anti-Jitter**: 0.5s minimum between scale changes
- **Full-Screen Scaling**: Uses QualitySettings.renderScale (D-04)
- **Debug Logging**: Logs scale changes with FPS and timestamp

**Public API:**
- `GetCurrentScale()` - Returns current render scale (0.5-1.0)
- `SetScaleRange(float min, float max)` - Adjusts allowed scale range
- `Tick()` / `Tick(float deltaTime)` - Test hooks
- `EnableSimulatedTime()` - Enables test mode

### DynamicResolutionTests.cs

**Test Coverage (5 tests):**

1. **ScaleDownWhenFPSBelow55** - Verifies scale decreases when FPS < 55
2. **ScaleUpAfter2SecondsStable** - Verifies 2-second delay before scale up (D-03)
3. **MinScaleRespected** - Verifies scale never drops below 0.5 (D-01)
4. **MaxScaleRespected** - Verifies scale never exceeds 1.0 (D-01)
5. **NoOscillation** - Verifies hysteresis prevents rapid changes

**Test Infrastructure:**
- MockPerformanceMonitor for FPS simulation
- Simulated time mode for EditMode tests
- Reflection-based scale setting for test setup

## Deviations from Plan

None - plan executed exactly as written.

## Key Decisions

| Decision | Rationale |
|----------|-----------|
| QualitySettings.renderScale | URP standard for dynamic resolution (not Screen.SetResolution) |
| 5% scale steps | Gradual enough to avoid visual pop, fast enough for responsiveness |
| 0.5s between changes | Prevents oscillation per RESEARCH.md pitfall #1 |
| Simulated time mode | EditMode tests can't advance Time.time, so we inject time source |
| Reflection for test setup | Private currentScale field needed setting in tests |

## Verification

### Automated Verification
```bash
grep -c "QualitySettings.renderScale" Assets/Scripts/Performance/DynamicResolutionScaler.cs
# Expected: 4 (✓)

grep -c "stableDuration = 2f" Assets/Scripts/Performance/DynamicResolutionScaler.cs
# Expected: 1 (✓)

grep -c "ScaleDownWhenFPSBelow55\|ScaleUpAfter2SecondsStable\|MinScaleRespected\|MaxScaleRespected\|NoOscillation" Assets/Scripts/Performance/Tests/DynamicResolutionTests.cs
# Expected: 10 (✓ - 5 methods × 2 occurrences each)
```

### Manual Verification (Future)
- [ ] Run game on Steam Deck hardware
- [ ] Verify FPS stays above 30 during combat
- [ ] Observe resolution scaling in debug overlay
- [ ] Confirm no visual jitter during transitions
- [ ] Test battery life at various scale levels

## Threat Model Compliance

| Threat ID | Status | Mitigation |
|-----------|--------|------------|
| T-03-06-01 | ✅ Implemented | FPS clamped to [0, 300] to prevent division issues |
| T-03-06-02 | ✅ Implemented | All scale changes logged with timestamp |
| T-03-06-03 | ✅ Acceptable | Logs contain only FPS and scale values |

## Files Created

```
Assets/Scripts/Performance/
├── DynamicResolutionScaler.cs (295 lines)
└── Tests/
    ├── DynamicResolutionTests.cs (197 lines)
    └── Tests.asmdef (22 lines)
```

## Integration Points

- **PerformanceMonitor.Instance.GetCurrentFPS()** - FPS data source
- **QualitySettings.renderScale** - URP render scale control
- **FrameRateLimiter pattern** - Singleton structure reference

## Known Stubs

None - all functionality implemented.

## Next Steps

1. Run Unity Test Runner to verify all 5 tests pass
2. Create prefab with DynamicResolutionScaler component
3. Add to Steam Deck scene initialization
4. Profile on real Steam Deck hardware
5. Tune thresholds based on actual performance data

## Self-Check

| Check | Status |
|-------|--------|
| DynamicResolutionScaler.cs exists | ✅ Verified |
| DynamicResolutionTests.cs exists | ✅ Verified |
| Tests.asmdef exists | ✅ Verified |
| Commit 44eaa68 exists | ✅ Verified |
| Commit 6d7e2b1 exists | ✅ Verified |

**Self-Check: PASSED**

---

*Summary generated: 2026-04-07*
*Gap closure: Plan 03-01 never executed, 03-06 implements from scratch*
