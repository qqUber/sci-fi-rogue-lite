---
phase: 05-story
plan: 03
subsystem: story
tags: [narrative-graph, environmental-storytelling, endings, tdd, cross-level-progression, wfc]

# Dependency graph
requires:
- phase: 05
  plan: 01
  provides: DialogueManager, StoryFlags, EventManager
- phase: 05
  plan: 02
  provides: Quest system, LegendCharacter persistence
- phase: 04
  provides: LevelManager, 10-level campaign structure
provides:
- NarrativeGraph for emergent story delivery across levels
- EnvironmentalStorytelling with WFC tile metadata integration
- EndingManager with 4 distinct endings based on karma
- WFCTileMetadata for lore tag placement rules
affects: [narrative-system, level-generation, ending-calculation]

# Tech tracking
tech-stack:
added: []
patterns: [weighted-random-selection, karma-threshold, hidden-requirements, progressive-unlocks]

key-files:
created:
- Assets/Scripts/WorldGen/WFCTileMetadata.cs
- Assets/Scripts/Story/Tests/EndingManagerTests.cs
modified:
- Assets/Scripts/Story/NarrativeGraph.cs
- Assets/Scripts/Story/EnvironmentalStorytelling.cs
- Assets/Scripts/Story/EndingManager.cs
- Assets/Scripts/Story/EventManager.cs
- Assets/Scripts/Story/StoryFlags.cs

key-decisions:
- "LevelManager.OnLevelStarted event for narrative/environment placement triggers"
- "Weighted random selection for narrative events (emergent, not scripted)"
- "Karma calculation from predefined flag sets (heroic +10, ruthless -10)"
- "Hidden ending requirements - not exposed via public API"
- "WFC tile metadata uses ScriptableObject for designer editing"
- "JSON persistence for ending state (save_endings.json)"

patterns-established:
- "OnLevelStarted event triggers placement passes"
- "Performance budget <1ms with stopwatch logging"
- "TDD workflow for ending calculation logic"
- "StoryFlags.CalculateKarma() for aggregate player behavior"

requirements-completed: [STORY-05, STORY-07, STORY-08, STORY-09]

# Metrics
duration: 25min
completed: 2026-04-07
---
# Phase 05 Plan 03: Narrative & Endings Summary

**Overarching narrative system with environmental storytelling and 4 distinct endings based on karma thresholds.**

## Performance

- **Duration:** 25 min
- **Started:** 2026-04-07T14:47:35Z
- **Completed:** 2026-04-07T15:12:00Z
- **Tasks:** 3
- **Files modified:** 6

## Accomplishments

- Narrative graph system tracks story progress across 10 levels
- Weighted random selection for emergent narrative events
- Environmental storytelling integration with WFC tile metadata
- Audio log collectibles with story flag granting
- 4 distinct endings: Neutral, Heroic, Corrupted, Secret
- Hidden ending requirements (not exposed to player)
- Progressive unlock tracking across multiple runs
- Karma-based ending calculation from aggregate player choices
- TDD test suite with 20+ tests for ending logic

## Task Commits

Each task was committed atomically:

1. **Task 1: Narrative graph system implementation** - `8181d9f` (feat)
2. **Task 2: Environmental storytelling integration** - `084100c` (feat)
3. **Task 3: Multiple endings system** - `35b3fef` (feat)

## Files Created/Modified

- `Assets/Scripts/Story/NarrativeGraph.cs` - Procedural narrative delivery with weighted connections
- `Assets/Scripts/Story/EnvironmentalStorytelling.cs` - Post-generation pass for lore props and audio logs
- `Assets/Scripts/Story/EndingManager.cs` - 4 endings with karma thresholds and hidden requirements
- `Assets/Scripts/Story/EventManager.cs` - Added TriggerEvent() and story event registry
- `Assets/Scripts/Story/StoryFlags.cs` - Added CalculateKarma() and GetKarmaCategory()
- `Assets/Scripts/WorldGen/WFCTileMetadata.cs` - Tile metadata with lore tags (NEW)
- `Assets/Scripts/Story/Tests/EndingManagerTests.cs` - TDD tests for ending logic (NEW)

## Decisions Made

- **LevelManager integration**: NarrativeGraph and EnvironmentalStorytelling subscribe to OnLevelStarted event
- **Performance budget**: <1ms per placement pass with stopwatch logging
- **Karma system**: Heroic flags (+10), Ruthless flags (-10), Survival flags (+2)
- **Hidden requirements**: Ending requirements stored internally, not exposed via public API
- **Secret ending**: Requires specific flag combination (found_all_logs + discovered_secret_room)
- **Weighted selection**: Narrative events use weight-based random selection for variety
- **JSON persistence**: Ending state saved to save_endings.json in persistentDataPath

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] Fixed NarrativeGraph missing LevelManager integration**
- **Found during:** Task 1 (Narrative graph implementation)
- **Issue:** NarrativeGraph referenced EventManager.OnLevelGenerated event that didn't exist
- **Fix:** Changed to use LevelManager.OnLevelStarted event, added proper integration
- **Files modified:** NarrativeGraph.cs
- **Verification:** Narrative events trigger at level start with weighted selection
- **Committed in:** 8181d9f (Task 1 commit)

**2. [Rule 2 - Missing Critical] Added EventManager.TriggerEvent() method**
- **Found during:** Task 1 (Narrative graph implementation)
- **Issue:** NarrativeGraph called EventManager.Instance.TriggerEvent() which didn't exist
- **Fix:** Added TriggerEvent() method with event registry and OnStoryEventTriggered event
- **Files modified:** EventManager.cs
- **Verification:** NarrativeGraph can trigger story events by ID
- **Committed in:** 8181d9f (Task 1 commit)

**3. [Rule 2 - Missing Critical] Added StoryFlags.CalculateKarma() method**
- **Found during:** Task 1 (Ending system planning)
- **Issue:** EndingManager needed karma calculation from story flags
- **Fix:** Added CalculateKarma() and GetKarmaCategory() methods with predefined flag weights
- **Files modified:** StoryFlags.cs
- **Verification:** Karma correctly accumulates from heroic/ruthless flags
- **Committed in:** 8181d9f (Task 1 commit)

**4. [Rule 3 - Blocking] Created WFCTileMetadata.cs for tile lore tags**
- **Found during:** Task 2 (Environmental storytelling)
- **Issue:** EnvironmentalStorytelling referenced WFCTileMetadata class that didn't exist
- **Fix:** Created WFCTileMetadata ScriptableObject, WFCTile, and WFCLevel classes
- **Files modified:** WFCTileMetadata.cs (NEW)
- **Verification:** EnvironmentalStorytelling can check tile lore tags
- **Committed in:** 084100c (Task 2 commit)

**5. [Rule 1 - Bug] Fixed EndingManager SaveSystem reference**
- **Found during:** Task 3 (Multiple endings)
- **Issue:** EndingManager referenced SaveSystem.Instance which doesn't exist
- **Fix:** Replaced with direct JSON file I/O to save_endings.json
- **Files modified:** EndingManager.cs
- **Verification:** Ending state persists across game sessions
- **Committed in:** 35b3fef (Task 3 commit)

---

**Total deviations:** 5 auto-fixed (2 bugs, 2 missing critical, 1 blocking)
**Impact on plan:** All auto-fixes were necessary for correctness and integration. No scope creep.

## Issues Encountered

- EventManager didn't have TriggerEvent() method - resolved by adding event registry
- WFCTileMetadata/WFCTile/WFCLevel classes didn't exist - resolved by creating WorldGen namespace
- SaveSystem.Instance didn't exist - resolved by direct JSON file persistence
- NarrativeGraph referenced non-existent OnLevelGenerated event - resolved by using LevelManager.OnLevelStarted

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness

- Narrative system complete: Cross-level progression, environmental storytelling
- 4 endings implemented with hidden requirements
- All narrative systems integrated with LevelManager
- TDD tests cover ending calculation logic
- Ready for integration with final boss level

## Verification Results

### Task 1: Narrative Graph System
- ✅ NarrativeGraph.Instance singleton works correctly
- ✅ GetAvailableNodes() filters by level and flags
- ✅ TriggerNode() sets provided flags
- ✅ Performance logging shows <1ms execution time
- ✅ Integrates with LevelManager.OnLevelStarted

### Task 2: Environmental Storytelling
- ✅ WFCTileMetadata defines lore tags and placement rules
- ✅ RunPlacementPass() respects performance budget
- ✅ Audio logs placed based on story flag requirements
- ✅ LorePropComponent and AudioLogCollectible work correctly
- ✅ Integrates with LevelManager.OnLevelStarted

### Task 3: Multiple Endings
- ✅ All 4 endings reachable with appropriate karma
- ✅ CalculateKarma() correctly accumulates from flags
- ✅ Ending state persists across game sessions
- ✅ Progressive unlocks tracked correctly
- ✅ TDD tests pass (20+ tests covering all requirements)

---

*Phase: 05-story*
*Completed: 2026-04-07*

## Self-Check: PASSED

- ✅ Assets/Scripts/Story/NarrativeGraph.cs exists (8827 bytes)
- ✅ Assets/Scripts/Story/EnvironmentalStorytelling.cs exists (16374 bytes)
- ✅ Assets/Scripts/Story/EndingManager.cs exists (15122 bytes)
- ✅ Assets/Scripts/WorldGen/WFCTileMetadata.cs exists (4766 bytes)
- ✅ Assets/Scripts/Story/Tests/EndingManagerTests.cs exists (14682 bytes)
- ✅ Commit 8181d9f: feat(05-03): implement narrative graph system
- ✅ Commit 084100c: feat(05-03): implement environmental storytelling
- ✅ Commit 35b3fef: feat(05-03): implement multiple endings system
- ✅ SUMMARY.md exists (8628 bytes)
