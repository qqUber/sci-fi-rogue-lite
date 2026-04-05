# Phase 2: AI Differentiators - Context & Decisions

---

## Project State
✅ **Phase 1 Complete**: Core loop, WFC generation, combat, progression are implemented.  
🔜 **Phase 2**: 12 requirements, builds on existing infrastructure.

---

## Implemented Assets (Reusable)
| System | Status | Notes |
|--------|--------|-------|
| `AdaptiveNNComponent` | Mock Implementation | Barracuda stub present, observation interface defined |
| `NPCBehaviorTree` | Base Implemented | Sequence/Selector nodes, Blackboard, LearnableDecorator |
| `EventManager` | Skeleton | Registration, trigger hooks, NPC modifier stubs |
| `CraftingSystem` | Implemented | Materials, recipes, discovery system ready |

---

## Phase 2 Requirements Mapping
| ID | Requirement | Status | Gray Area? |
|----|-------------|--------|------------|
| AI-01 | Adaptive behavior based on player actions | ❌ Stubbed | ✅ Major |
| AI-02 | NPC personality variation | ❌ Not started | ✅ Major |
| AI-03 | Difficulty adjusts to player skill | ❌ Not started | ✅ Major |
| AI-04 | NPCs interact with world events | ❌ Stubbed | ✅ Minor |
| CRAFT-01 | Collect crafting materials | ✅ Done | ❌ |
| CRAFT-02 | Craft weapons/modules | ✅ Done | ❌ |
| CRAFT-03 | Equip crafted items during runs | ✅ Done | ❌ |
| CRAFT-04 | Discoverable recipes | ✅ Done | ❌ |
| STORY-01 | Dynamic events trigger during runs | ❌ Stubbed | ✅ Minor |
| STORY-02 | Events respond to player choices | ❌ Not started | ✅ Major |
| STORY-03 | Events integrate with NPC interactions | ❌ Not started | ✅ Minor |
| STORY-04 | Events unlock narrative content | ❌ Stubbed | ✅ Minor |

---

## Identified Gray Areas

### 1. AI Adaptation Implementation Strategy
- **Current**: Mock linear weights, no real training
- **Decision Required**: Unity ML-Agents vs custom Barracuda model vs heuristic weighting
- **Risk**: Performance on Steam Deck, model size, training pipeline complexity

### 2. NPC Personality Architecture
- **Current**: Uniform behavior, no variation
- **Decision Required**: Trait-based parameters vs learned personalities vs scripted archetypes
- **Risk**: Repetitive behavior, player predictability

### 3. Dynamic Story Event Trigger Logic
- **Current**: Manual registration only
- **Decision Required**: Rule-based triggers vs weighted probability vs ML-assisted selection
- **Risk**: Event spam, narrative dissonance, lack of pacing

### 4. Skill-Based Difficulty Scaling
- **Current**: Linear level scaling only
- **Decision Required**: Elo-style rating vs performance metrics vs player self-report
- **Risk**: Frustration from over/under adjustment, rubber-banding effects

---

## Confirmed Decisions
1. **Keep existing behavior tree architecture** - don't replace with external BT libraries
2. **Use Unity Barracuda for inference** - confirmed Steam Deck compatible
3. **No online training** - all inference runs locally on device
4. **Crafting system is complete** - no changes required for Phase 2

---

## Constraints for Phase 2
- **Performance**: 60fps minimum on Steam Deck → max 2ms total AI budget per frame
- **Memory**: < 64MB total for all AI models
- **Scope**: No model retraining during runtime
- **Timeline**: 2 weeks implementation window

---

## Next Steps
Run `/gsd-research-gray-area` for each major gray area to evaluate implementation options.
