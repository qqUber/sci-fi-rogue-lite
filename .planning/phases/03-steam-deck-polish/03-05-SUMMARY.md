---
phase: 03-steam-deck-polish
plan: 05
subsystem: testing
tags: [steam-deck, hardware-testing, battery, thermal, profiling]

# Dependency graph
requires:
  - phase: 03-steam-deck-polish
    plans: [03-01, 03-02, 03-03, 03-04]
    provides: PerformanceMonitor singleton, SteamDeckOptimizer detection, DynamicResolutionScaler
provides:
  - Hardware testing workflow documentation (TEST-001, TEST-002, TEST-003)
  - BatteryProfiler component for battery life measurement
  - ThermalMonitor component for thermal throttling detection
affects: [phase-4, early-access-launch, quality-assurance]

# Tech tracking
tech-stack:
  added: []
  patterns: [singleton, fps-based-thermal-detection, periodic-logging]

key-files:
  created:
    - .planning/phases/03-steam-deck-polish/HARDWARE-TESTING-GUIDE.md
    - Assets/Scripts/Performance/BatteryProfiler.cs
    - Assets/Scripts/Performance/ThermalMonitor.cs
  modified: []

key-decisions:
  - "FPS-based thermal detection via PerformanceMonitor (Unity lacks direct thermal sensors on Steam Deck)"
  - "Log interval: 60 seconds for BatteryProfiler, 30 seconds for ThermalMonitor"
  - "Thermal states: Normal (>45fps), Warning (30-45fps), Throttling (<25fps 5+s), Critical (<20fps 5+s)"
  - "Battery sample history: last 10 samples for discharge rate calculation"

patterns-established:
  - "Singleton pattern matching PerformanceMonitor architecture"
  - "Periodic InvokeRepeating for metric logging"
  - "File-based logging to Application.persistentDataPath"

requirements-completed: [TEST-001, TEST-002, TEST-003]

# Metrics
duration: 15min
completed: 2026-04-07
---

# Phase 03 Plan 05: Hardware Testing Workflow Summary

**Hardware testing infrastructure for Steam Deck verification with weekly profiling workflow, battery profiler, and thermal monitor components**

## Performance

- **Duration:** 15 min
- **Started:** 2026-04-06T23:57:50Z
- **Completed:** 2026-04-07T00:12:52Z
- **Tasks:** 3 auto, 1 checkpoint
- **Files modified:** 3

## Accomplishments

- Created comprehensive hardware testing guide with weekly profiling workflow
- Implemented BatteryProfiler for battery level/status tracking and discharge rate calculation
- Implemented ThermalMonitor for FPS-based thermal state detection

## Task Commits

Each task was committed atomically:

1. **Task 1: Create hardware testing guide** - `d727386` (docs)
2. **Task 2: Implement BatteryProfiler component** - `082ad6d` (feat)
3. **Task 3: Implement ThermalMonitor component** - `ae469a7` (feat)

## Files Created/Modified

- `.planning/phases/03-steam-deck-polish/HARDWARE-TESTING-GUIDE.md` - Complete weekly testing workflow documentation
- `Assets/Scripts/Performance/BatteryProfiler.cs` - Battery level/status tracking with discharge rate calculation
- `Assets/Scripts/Performance/ThermalMonitor.cs` - FPS-based thermal throttling detection

## Decisions Made

1. **FPS-based thermal detection**: Unity does not expose direct thermal sensor data on Steam Deck, so using FPS patterns as proxy for thermal state
2. **Log intervals**: 60s for battery (hourly rate calculation), 30s for thermal (capture state changes)
3. **Thermal thresholds**: Normal >45fps, Warning 30-45fps, Throttling <25fps for 5s, Critical <20fps for 5s
4. **Sample history**: Keep last 10 battery samples for stable discharge rate calculation

## Deviations from Plan

None - plan executed exactly as written.

## Issues Encountered

None - all implementations compiled successfully on first attempt.

## User Setup Required

**External hardware access required for verification.** See HARDWARE-TESTING-GUIDE.md for:

- Steam Deck hardware acquisition options (Valve dev loan, personal, rental)
- Unity Profiler network connection setup
- Battery Saver preset configuration
- Test scenario execution

## Checkpoint Reached

**Task 4: Verify hardware testing setup** (checkpoint:human-verify)

### What Was Built

1. **HARDWARE-TESTING-GUIDE.md** (545 lines)
   - Weekly profiling workflow (TEST-001)
   - Battery life test procedure (TEST-002)
   - Thermal testing protocol (TEST-003)
   - 4 test scenarios with metrics tables
   - Reporting format and troubleshooting

2. **BatteryProfiler.cs** (295 lines)
   - Singleton pattern matching PerformanceMonitor
   - SystemInfo.batteryLevel and batteryStatus tracking
   - CalculateDischargeRate() from sample history
   - LogBatteryMetrics() with file logging
   - Steam Deck-only activation

3. **ThermalMonitor.cs** (370 lines)
   - FPS-based thermal state detection
   - ThermalState enum (Normal/Warning/Throttling/Critical)
   - PerformanceMonitor integration
   - LogThermalMetrics() with state change tracking
   - Sustained drop detection (5 second threshold)

### How to Verify

1. Read HARDWARE-TESTING-GUIDE.md to verify completeness
2. Check BatteryProfiler.cs compiles and references SystemInfo APIs
3. Check ThermalMonitor.cs compiles and references PerformanceMonitor
4. Confirm all 3 TEST requirements (TEST-001/002/003) are addressed

## Next Phase Readiness

- Hardware testing workflow documented and ready for execution
- BatteryProfiler and ThermalMonitor ready for deployment to Steam Deck
- Testing tools integrate with existing PerformanceMonitor singleton
- Requires actual Steam Deck hardware for full verification

---

*Phase: 03-steam-deck-polish*
*Completed: 2026-04-07*
