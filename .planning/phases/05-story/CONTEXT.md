# Phase 5: Story, NPCs & Legends - Context & Implementation Decisions
---

## Project State
✅ **Phases 1-2 Complete**: Core loop, WFC generation, combat, progression, AI adaptive behavior, event system
✅ **Phase 3 Planned**: Steam Deck polish
✅ **Phase 4 Planning**: 10-Level Campaign + Bosses
🔜 **Phase 5**: Story, NPCs & Legends - 10 requirements

---

## Inherited Decisions From Prior Phases
| Decision | Source Phase | Status |
|----------|--------------|--------|
| Unity Barracuda for local inference | Phase 2 | ✅ Confirmed |
| No scripted linear campaign; story emerges dynamically | Project | ✅ Binding |
| All systems run locally on Steam Deck | Project | ✅ Binding |
| Existing behavior tree architecture reused | Phase 2 | ✅ Confirmed |
| EventManager hooks available for narrative triggers | Phase 2 | ✅ Implemented |
| Save system supports persistent flags across runs | Phase 1 | ✅ Implemented |
| 10-20 minute session limit for all content | Project | ✅ Binding |

---

## Existing Reusable Systems (Codebase Scouted)
| System | File | Status | Notes |
|--------|------|--------|-------|
| `DialogueManager` | `Assets/Scripts/Story/Dialogue/DialogueManager.cs` | ✅ Skeleton | Base classes present, empty implementation |
| `DialogueNode` | `Assets/Scripts/Story/Dialogue/DialogueNode.cs` | ✅ Implemented | Data structure complete |
| `NPCComponent` | `Assets/Scripts/Story/NPC/NPCComponent.cs` | ✅ Stub | Attachable component, hooks into behavior tree |
| `EventManager` | `Assets/Scripts/Story/EventManager.cs` | ✅ Working | Trigger system integrated with AI |
| `EventTriggerSystem` | `Assets/Scripts/Story/EventTriggerSystem.cs` | ✅ Implemented | Weighted probability triggers |
| `StoryFlags` | `Assets/Scripts/Story/StoryFlags.cs` | ✅ Complete | Persistent flag system with save integration |
| `StoryEvent` | `Assets/Scripts/Story/StoryEvent.cs` | ✅ Base class | Extendable for narrative events |

---

## Phase 5 Requirements Mapping
| ID | Requirement | Status | Gray Area? |
|----|-------------|--------|------------|
| STORY-05 | Overarching narrative spanning all 10 levels | ❌ Not started | ✅ Major |
| STORY-06 | Legend characters with backstories and lore | ❌ Not started | ✅ Major |
| STORY-07 | Environmental storytelling through level design | ❌ Not started | ✅ Minor |
| STORY-08 | Audio logs and narrative collectibles | ❌ Not started | ✅ Minor |
| STORY-09 | Multiple ending paths based on player choices | ❌ Not started | ✅ Major |
| NPC-01 | Friendly NPCs in hub and levels | ❌ Stubbed | ✅ Minor |
| NPC-02 | Merchant NPCs for trading and upgrades | ❌ Not started | ✅ Minor |
| NPC-03 | Quest givers with level-specific objectives | ❌ Not started | ✅ Major |
| NPC-04 | NPC allies that assist in combat temporarily | ❌ Not started | ✅ Minor |
| NPC-05 | Dialogue system with branching conversations | ❌ Skeleton | ✅ Major |

---

## Identified Decision Points
### 1. Narrative Delivery Architecture
- **Current**: No implementation
- **Options**:
  1. (Recommended) Procedural narrative graph with emergent connections
  2. Hand authored node graph with procedural variation
  3. Static scripted story arcs
- **Rationale**: Aligns with core value of every run feeling different
- **Risk**: Narrative dissonance, inconsistent pacing

### 2. Dialogue System Implementation
- **Current**: Empty skeleton
- **Options**:
  1. (Recommended) Extend existing `DialogueNode` system with Yarn Spinner integration
  2. Build custom branching dialogue system
  3. Use Unity Asset Store dialogue plugin
- **Rationale**: Existing codebase structure matches Yarn Spinner architecture
- **Risk**: Performance overhead, localization complexity

### 3. Legend Character Persistence
- **Current**: No system
- **Options**:
  1. (Recommended) NPC memory system that survives across runs
  2. Per-run NPC state only
  3. Static unchanging NPCs
- **Rationale**: Creates meta-progression narrative hook
- **Risk**: State bloat, player confusion across runs

### 4. Environmental Storytelling Integration
- **Current**: Level generator has biomes only
- **Options**:
  1. (Recommended) WFC tile metadata with lore tags
  2. Hand placed lore props only
  3. Post generation placement pass
- **Rationale**: Reuses existing level generation pipeline
- **Risk**: Overcrowding levels, performance impact

### 5. Multiple Endings Logic
- **Current**: Single victory condition
- **Options**:
  1. (Recommended) Threshold based on accumulated story flags
  2. Explicit player choice at final level
  3. Hidden secret endings only
- **Rationale**: Rewards consistent player behavior across runs
- **Risk**: Players feeling railroaded, unclear requirements

---

## Confirmed Implementation Decisions
1. **Reuse existing `NPCComponent`** - integrate with Phase 2 behavior tree system
2. **Leverage `StoryFlags` for all narrative state** - no separate save system
3. **All dialogue runs locally** - no external services
4. **Merchant NPCs use existing crafting system** - no separate economy
5. **NPC allies use existing enemy AI controllers** - reuse combat logic
6. **No voice acting** - text only for v2.0 release

---

## Constraints
- **Performance**: <1ms total narrative system budget per frame
- **Memory**: <16MB for all narrative data
- **Scope**: No full voice acting, text only interface
- **Session**: All narrative beats fit within 10-20 minute runs
- **Platform**: All UI readable at 720p on Steam Deck

---

## Success Metrics
✅ 10 requirements fully implemented
✅ All existing story skeleton classes extended and working
✅ Minimum 8 unique legend characters
✅ Minimum 3 distinct ending paths
✅ Dialogue system integrated with existing event triggers
✅ No performance degradation on Steam Deck
✅ All narrative state correctly persisted across runs

---

## Next Steps
Run `/gsd-research-phase 5` to gather implementation options for each gray area.
