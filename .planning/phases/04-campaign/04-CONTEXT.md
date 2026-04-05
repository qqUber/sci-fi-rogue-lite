# Phase 4: 10-Level Campaign + Bosses - Context

**Gathered:** 2026-04-05
**Status:** Ready for planning

---

## Phase Boundary
Full 10-level campaign implementation with boss encounters, biome progression, and consistent level pacing.

---

## Implementation Decisions

### Level Design
- **D-01:** Biome progression uses procedural selection per run
- **D-02:** Random biome sequence per run ensures replayability
- **D-03:** 3 existing biomes (Space Station, Colony, Abandoned Ship) are reused with procedural order
- **D-04:** Average level duration remains 10-20 minutes per level

### Boss Encounters
- **D-05:** Boss levels at every 3rd level (levels 3, 6, 9, 10)
- **D-06:** Final boss at level 10
- **D-07:** Boss difficulty scales with level progression

---

## Canonical References
No external specs — requirements fully captured in decisions above.

---

## Existing Code Insights

### Reusable Assets
- `LevelManager.cs` already exists with basic progression
- Biome enumeration established with 3 types
- Procedural generation system available from Phase 1

### Integration Points
- Level system connects to existing WFC generation
- Bosses integrate with existing combat system
- Progression hooks into meta progression manager

---

## Specific Ideas
Procedural biome ordering per run means no two playthroughs will have the same level order. This maintains roguelite replayability while providing structured 10-level campaign progression.

---

## Deferred Ideas
None — discussion stayed within phase scope.

---

*Phase: 04-campaign*
*Context gathered: 2026-04-05*