# Phase 3: Steam Deck Verification - Discussion Log

> **Audit trail only.** Do not use as input to planning, research, or execution agents.
> Decisions are captured in CONTEXT.md — this log preserves the alternatives considered.

**Date:** 2026-04-07
**Phase:** 03-steam-deck-polish
**Areas discussed:** Dynamic Resolution Scaling

---

## Dynamic Resolution Scaling

| Option | Description | Selected |
|--------|-------------|----------|
| Linear 100%→50% | Start at 100%, scale down to 50% minimum. Simple linear scaling. Predictable, easy to tune. | ✓ |
| Aggressive 100%→25% | Start at 100%, scale down to 25% minimum. More aggressive scaling for worst-case scenarios. | |
| Stepped 100/75/50% | Fixed steps: 100%, 75%, 50%. No fractional scaling. Cleaner transitions, but less granular control. | |

**User's choice:** Linear 100%→50%
**Notes:** Simple, predictable scaling range that won't look too pixelated.

---

## FPS Thresholds

| Option | Description | Selected |
|--------|-------------|----------|
| Conservative (55/58 FPS) | Scale down when FPS drops below 55, scale up when above 58. Maintains 60fps target with small buffer. | ✓ |
| Relaxed (45/55 FPS) | Scale down when FPS drops below 45, scale up when above 55. More tolerant of dips, less resolution fluctuation. | |
| Emergency-only (30/45 FPS) | Scale down when FPS drops below 30, scale up when above 45. Only scales in severe performance situations. | |

**User's choice:** Conservative (55/58 FPS)
**Notes:** Maintains 60fps target with small buffer, scales early to prevent drops.

---

## Recovery Delay

| Option | Description | Selected |
|--------|-------------|----------|
| 2-second delay | Wait 2 seconds of stable performance before scaling up. Prevents rapid oscillation during combat spikes. | ✓ |
| 5-second delay | Wait 5 seconds of stable performance. Very conservative, may stay at lower resolution longer than needed. | |
| Immediate | Scale up immediately when FPS recovers. Fastest response but may cause visual flickering. | |

**User's choice:** 2-second delay
**Notes:** Balance between responsiveness and stability.

---

## Scaling Scope

| Option | Description | Selected |
|--------|-------------|----------|
| Full-screen scaling | Scale the entire game view. Simple implementation, affects all visuals uniformly. | ✓ |
| 3D-only scaling | Scale 3D scene only, keep UI at native resolution. UI stays crisp but more complex implementation. | |

**User's choice:** Full-screen scaling
**Notes:** Simpler implementation, uniform visual treatment.

---

## Integration Approach

| Option | Description | Selected |
|--------|-------------|----------|
| Extend FrameRateLimiter | Add resolution scaling to existing FrameRateLimiter. Single point of control for all performance adaptation. | ✓ |
| New component | Create new DynamicResolutionScaler component. Separate concerns, but requires coordination with FrameRateLimiter. | |

**User's choice:** Extend FrameRateLimiter
**Notes:** Single point of control, leverages existing singleton pattern.

---

## Claude's Discretion

- Exact scaling curve (linear vs smooth interpolation)
- Particle budget enforcement approach (hard cap vs soft cap with priority)
- LOD distance thresholds per object type
- Profiling workflow specifics (tools, frequency, reporting format)
- Battery optimization techniques (beyond resolution scaling)
- Gyro aiming sensitivity defaults

---

## Deferred Ideas

None — discussion stayed within phase scope.
