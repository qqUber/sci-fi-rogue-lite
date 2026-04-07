---
phase: 05-story
plan: 02
subsystem: story
tags: [npc, merchant, quest, legend, persistence, save-system, tdd]

# Dependency graph
requires:
- phase: 05
  plan: 01
  provides: NPCComponent, DialogueManager, StoryFlags
provides:
- MerchantNPC with transaction validation and reputation pricing
- QuestGiverNPC with quest tracking and markers
- LegendCharacter with cross-run memory persistence
- EventManager quest tracking integration
- QuestMarker for world object guidance
affects: [quest-system, npc-interactions, story-events]

# Tech tracking
tech-stack:
added: []
patterns: [tdd-workflow, singleton-save-manager, reputation-pricing, memory-persistence]

key-files:
created:
- Assets/Scripts/Story/QuestMarker.cs
- Assets/Scripts/Story/Tests/LegendCharacterTests.cs
- Assets/Scripts/Story/Tests/SciFiRogueLite.Story.Tests.asmdef
modified:
- Assets/Scripts/Story/NPC/MerchantNPC.cs
- Assets/Scripts/Story/NPC/QuestGiverNPC.cs
- Assets/Scripts/Story/LegendCharacter.cs
- Assets/Scripts/Story/EventManager.cs
- Assets/Scripts/Story/NPC/NPCComponent.cs
- Assets/Scripts/Progression/SaveManager.cs

key-decisions:
- "Reputation-based pricing for merchants (higher rep = better prices)"
- "Quest tracking via EventManager with objective notifications"
- "Legend state uses SaveManager infrastructure (not separate SaveSystem)"
- "KnownFacts serialized as List (Unity JsonUtility doesn't support HashSet)"
- "NPCComponent.Awake() made virtual for LegendCharacter inheritance"
- "TDD workflow for LegendCharacter persistence"

patterns-established:
- "Transaction validation with rollback for merchant purchases"
- "Event-driven quest objective updates (OnEnemyKilled, OnItemCollected, OnLocationVisited)"
- "Memory system for cross-run NPC attitude evolution"
- "Fact system for NPC knowledge persistence"

requirements-completed: [NPC-02, NPC-03, NPC-04, STORY-06]

# Metrics
duration: 28min
completed: 2026-04-07
---
# Phase 05 Plan 02: NPC Specializations & Legend Persistence Summary

**Merchant trading with reputation pricing, quest giver with EventManager tracking, and TDD legend character cross-run persistence.**

## Performance

- **Duration:** 28 min
- **Started:** 2026-04-07T14:00:00Z
- **Completed:** 2026-04-07T14:28:00Z
- **Tasks:** 3
- **Files modified:** 6

## Accomplishments

- Merchant NPC with transaction validation, reputation-based pricing, and inventory overflow checks
- Quest giver NPC with active quest tracking, quest markers, and turn-in flow
- EventManager quest tracking with objective event notifications (kill, collect, visit)
- Legend character TDD implementation with cross-run memory and fact persistence
- SaveManager integration for legend state serialization

## Task Commits

Each task was committed atomically:

1. **Task 1: Merchant NPC implementation** - `2a6223d` (feat)
2. **Task 2: Quest Giver NPC system** - `e336fb3` (feat)
3. **Task 3: Legend character cross-run persistence** - `08f42de` (test) + `5dd1f8c` (feat) + `d397cb7` (chore)

## Files Created/Modified

- `Assets/Scripts/Story/NPC/MerchantNPC.cs` - Merchant trading with reputation pricing, transaction validation
- `Assets/Scripts/Story/NPC/QuestGiverNPC.cs` - Quest giver with active tracking, markers, turn-in flow
- `Assets/Scripts/Story/QuestMarker.cs` - Quest marker component for world objects (NEW)
- `Assets/Scripts/Story/LegendCharacter.cs` - Cross-run persistence with memory and fact systems
- `Assets/Scripts/Story/EventManager.cs` - Quest tracking with objective notifications
- `Assets/Scripts/Story/NPC/NPCComponent.cs` - Made Awake() virtual for inheritance
- `Assets/Scripts/Progression/SaveManager.cs` - Added legend state save/load methods
- `Assets/Scripts/Story/Tests/LegendCharacterTests.cs` - TDD tests for legend persistence (NEW)
- `Assets/Scripts/Story/Tests/SciFiRogueLite.Story.Tests.asmdef` - Test assembly definition (NEW)

## Decisions Made

- **Reputation pricing**: Used `ReputationPriceModifier` (0-0.5 range) to scale prices based on NPC reputation
- **Quest tracking via EventManager**: Centralized quest management with objective event notifications
- **Legend state in SaveManager**: Reused existing save infrastructure instead of separate SaveSystem
- **HashSet serialization**: Converted `KnownFacts` HashSet to List for Unity JsonUtility compatibility
- **Virtual Awake()**: Made NPCComponent.Awake() virtual to allow LegendCharacter override
- **TDD workflow**: Created failing tests first, then implemented to pass

## Deviations from Plan

### Auto-fixed Issues

**1. [Rule 1 - Bug] Fixed missing using directive in MerchantNPC.cs**
- **Found during:** Task 1 (Merchant NPC implementation)
- **Issue:** `List<InventoryItem>` used without `using System.Collections.Generic;` - compilation error
- **Fix:** Added missing using directive
- **Files modified:** MerchantNPC.cs
- **Verification:** Code compiles correctly
- **Committed in:** 2a6223d (Task 1 commit)

**2. [Rule 1 - Bug] Fixed EventManager missing RegisterQuest/UnregisterQuest methods**
- **Found during:** Task 2 (Quest Giver NPC)
- **Issue:** Quest.cs calls `EventManager.Instance.RegisterQuest()` but EventManager didn't have these methods
- **Fix:** Added RegisterQuest/UnregisterQuest methods with active quest tracking
- **Files modified:** EventManager.cs
- **Verification:** Quest.StartQuest() no longer throws
- **Committed in:** e336fb3 (Task 2 commit)

**3. [Rule 1 - Bug] Fixed NPCComponent.Awake() not virtual**
- **Found during:** Task 3 (Legend Character)
- **Issue:** LegendCharacter uses `protected override void Awake()` but NPCComponent.Awake() was not virtual
- **Fix:** Changed `private void Awake()` to `protected virtual void Awake()` in NPCComponent
- **Files modified:** NPCComponent.cs
- **Verification:** LegendCharacter compiles and runs
- **Committed in:** 5dd1f8c (Task 3 commit)

**4. [Rule 2 - Missing Critical] Added SaveManager legend state methods**
- **Found during:** Task 3 (Legend Character)
- **Issue:** LegendCharacter referenced `SaveSystem.Instance` which doesn't exist
- **Fix:** Added `LoadLegendState()` and `SaveLegendState()` methods to SaveManager with LegendSaveData classes
- **Files modified:** SaveManager.cs
- **Verification:** Legend state can be saved and loaded across runs
- **Committed in:** 5dd1f8c (Task 3 commit)

**5. [Rule 2 - Missing Critical] Added transaction validation for merchant purchases**
- **Found during:** Task 1 (Merchant NPC)
- **Issue:** Per threat model T-05-04, transactions need server-side validation to prevent exploits
- **Fix:** Added ValidatePurchase() and ValidateSale() methods with comprehensive checks
- **Files modified:** MerchantNPC.cs
- **Verification:** Invalid transactions rejected with reasons
- **Committed in:** 2a6223d (Task 1 commit)

---

**Total deviations:** 5 auto-fixed (3 bugs, 2 missing critical)
**Impact on plan:** All auto-fixes were necessary for correctness, security, and compilation. No scope creep.

## Issues Encountered

- Unity's JsonUtility doesn't support HashSet serialization - resolved by converting KnownFacts to List<string> for save/load
- SaveSystem.Instance didn't exist - resolved by integrating legend state into existing SaveManager
- Quest.cs referenced EventManager methods that didn't exist - resolved by adding quest tracking to EventManager

## User Setup Required

None - no external service configuration required.

## Next Phase Readiness

- NPC specializations complete: Merchant, Quest Giver, Legend
- Quest system ready for level-specific objectives
- Legend memory system ready for narrative consequences
- All NPC types follow existing AI behavior patterns (NPCComponent inheritance)

---
*Phase: 05-story*
*Completed: 2026-04-07*
