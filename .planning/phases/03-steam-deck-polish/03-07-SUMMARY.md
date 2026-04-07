---
phase: 03-steam-deck-polish
plan: 07
subsystem: performance
tags: [steam-deck, particles, budget, optimization, vfx]

# Dependency graph
requires:
  - phase: 02-game-feel-polish
    provides: VFXPool singleton, PooledEffect component
provides:
  - ParticleBudgetManager singleton with priority-based spawning
  - VFXPriority enum for effect classification
affects: [combat, vfx, performance]

# Tech tracking
tech-stack:
  added: []
  patterns: [singleton, priority-queue, budget-enforcement]

key-files:
  created:
    - Assets/Scripts/VFX/ParticleBudgetManager.cs
    - Assets/Scripts/VFX/Tests/ParticleBudgetTests.cs
  modified: []

key-decisions:
  - "TDD workflow: RED (test stubs) → GREEN (implementation) for particle budget"
  - "45-particle budget (midpoint of D-06: 40-50 range)"
  - "Critical priority bypass for explosions/boss effects"
  - "Top 10 slots reserved for critical effects"

patterns-established:
  - "Priority-based budget enforcement with VFXPriority enum"
  - "Clamped particle count to prevent overflow/negative values"

requirements-completed: [PERF-002]

# Metrics
duration: 15min
completed: 2026-04-07
---

# Phase 03 Plan 07: Particle Budget System Summary

**Particle budget manager with priority-based spawning for Steam Deck optimization, implementing D-06 (45 max particles) with critical bypass for explosions.**

## Performance

- **Duration:** 15 min
- **Started:** 2026-04-07T16:00:00Z
- **Completed:** 2026-04-07T16:15:00Z
- **Tasks:** 2
- **Files modified:** 2

## Accomplishments

- TDD workflow: Created failing tests first, then implemented to pass
- ParticleBudgetManager singleton tracking active particle count
- VFXPriority enum (Critical/High/Medium/Low) for effect classification
- CanSpawn() method with priority-based budget logic
- Critical bypass for explosions and boss attacks (always allowed)
- Reserved budget system (top 10 slots for critical effects)
- Register/Unregister methods with clamping for safety

## Task Commits

Each task was committed atomically:

1. **Task 1: Create test stubs for particle budget system** - `5e22ace` (test)
2. **Task 2: Implement ParticleBudgetManager component** - `f43bb72` (feat)

## Files Created/Modified

- `Assets/Scripts/VFX/Tests/ParticleBudgetTests.cs` - 5 test methods covering D-06/D-07 requirements
- `Assets/Scripts/VFX/ParticleBudgetManager.cs` - Singleton budget manager with priority system

## Decisions Made

1. **TDD Workflow**: Followed RED-GREEN pattern - tests written first to fail, implementation added to pass
2. **Budget Threshold**: Used 45 as midpoint of D-06 range (40-50)
3. **Priority Thresholds**:
   - Critical: Always allowed (bypass)
   - High: Up to 35 (leaves 10 for critical)
   - Medium: Up to 25
   - Low: Up to 22 (half budget)
4. **Threat Mitigation (T-03-07-01)**: Clamped activeParticleCount to [0, maxBudget*2] to prevent overflow/negative values

## Deviations from Plan

None - plan executed exactly as written.

## Threat Mitigation

| Threat ID | Category | Disposition | Implementation |
|-----------|----------|-------------|----------------|
| T-03-07-01 | Tampering | mitigate | Clamped activeParticleCount to prevent negative/overflow |
| T-03-07-02 | Tampering | accept | Critical bypass is intentional (explosions must show) |
| T-03-07-03 | Information Disclosure | accept | Logs contain only particle counts |

## Integration Notes

The ParticleBudgetManager is a separate system from VFXPool. Combat code should:
1. Call `ParticleBudgetManager.CanSpawn(priority)` before spawning
2. If allowed, get effect from `VFXPool.GetPooledEffect(type)`
3. Call `RegisterParticleEffect(ps)` when effect activates
4. Call `UnregisterParticleEffect(ps)` when effect returns to pool

## Next Phase Readiness

- Particle budget system ready for integration with combat code
- Tests verify D-06/D-07 requirements
- Ready for PERF-002 validation

---

*Phase: 03-steam-deck-polish*
*Plan: 07*
*Completed: 2026-04-07*
