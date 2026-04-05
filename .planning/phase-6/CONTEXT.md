# Phase 6 CONTEXT.md
## Waves, Challenges, Secrets & Achievements
---

## 📌 INHERITED IMPLEMENTATION DECISIONS (NON-NEGOTIABLE)
These decisions are already made and fixed from Phases 1-5. Do not deviate:

| Decision | Source | Implementation Requirement |
|---|---|---|
| **Singleton Manager Pattern** | All existing systems | Every Phase 6 manager uses the exact singleton implementation |
| **Event Only Communication** | Core architecture | No direct cross-manager references. All communication via System.Action events |
| **ScriptableObject Configuration** | All systems | All balance data lives in ScriptableObjects. NO hardcoded values in logic |
| **Global Enemy Cap** | Performance constraint | Maximum **20 active enemies** at all times. All waves MUST respect this limit |
| **Sigmoid Difficulty Curve** | Progression system | All scaling uses existing `DifficultyManager` formulas. No custom scaling |
| **Standard Wave Structure** | Phase 3 implementation | 5 normal waves + 1 boss wave per level. Endless mode +15% stats per wave |
| **JSON Save Format** | Save system | All progress, achievements, secrets saved as plain human readable JSON |
| **10-20 minute run target** | Game design | No achievement / challenge requires sessions longer than 20 minutes |
| **State Machine Enums** | Code convention | No boolean flags for state management - always use explicit enums |

---

## 🧩 REUSABLE EXISTING SYSTEMS
These components are already fully implemented and ready for integration:

| System | Status | File Path | Integration Points |
|---|---|---|---|
| `WaveManager` | 85% Complete | `Assets/Scripts/Waves/WaveManager.cs` | OnWaveStarted, OnWaveCompleted, OnWaveFailed events |
| `EnemySpawner` | 100% Complete | `Assets/Scripts/Combat/EnemySpawner.cs` | SpawnEnemy(), GetActiveEnemyCount() |
| `EnemyManager` | 100% Complete | `Assets/Scripts/Combat/EnemyManager.cs` | OnEnemyKilled, OnEnemySpawned events |
| `ProgressionManager` | 90% Complete | `Assets/Scripts/Progression/ProgressionManager.cs` | Run state events, checkpoint saves |
| `DifficultyManager` | 100% Complete | `Assets/Scripts/Campaign/DifficultyManager.cs` | GetScalingValue(), GetCurrentDifficulty() |
| `SaveManager` | 100% Complete | `Assets/Scripts/Progression/SaveManager.cs` | RegisterSaveData(), LoadSaveData() |
| `AchievementSystem` | 60% Complete | `Assets/Scripts/Achievements/AchievementSystem.cs` | Base implementation, needs definitions |
| `ChallengeManager` | 40% Complete | `Assets/Scripts/Challenges/ChallengeManager.cs` | Skeleton implementation |

---

## 🎯 REMAINING DECISION POINTS (WITH RECOMMENDATIONS)
These are open decisions that need to be resolved for Phase 6 planning:

| Decision | Recommended Option | Rationale | Alternatives |
|---|---|---|---|
| **Achievement Granularity** | 3 tiers: Bronze (common), Silver (rare), Gold (ultra rare) | Matches standard Steam achievement distribution expectations | 2 tiers / 4 tiers |
| **Challenge Modifier Stacking** | Max 3 active modifiers per run | Prevents broken / unplayable combinations. Good balance of risk/reward | Unlimited / 5 modifiers |
| **Secret Trigger Logic** | Implicit trigger detection, no UI hints | Secrets should feel earned. Players discover them organically | Explicit hints / progress trackers |
| **Endless Wave Cap** | No hard cap, difficulty plateaus at wave 50 | Preserves performance while allowing infinite runs | Hard cap at 100 waves |
| **Achievement Unlock Timing** | Unlock immediately when conditions met, persist even if run fails | Reduces player frustration. Keep achievement progress separate from run success | Only unlock on successful run completion |
| **Secret Rewards** | Cosmetic only, no gameplay advantages | Maintains game balance. Secrets are for fun not power | Minor gameplay bonuses / permanent upgrades |
| **Wave Scoring System** | Combo multiplier based on clear time + damage taken | Creates competitive leaderboard potential for endless mode | Simple enemy kill count |
| **Easter Egg Visibility** | 1:1000 random chance triggers | Extremely rare events feel special when discovered | Fixed unlock conditions |

---

## ⛔ IMPLEMENTATION BOUNDARIES
Do NOT modify or change anything outside these boundaries:

✅ **ALLOWED CHANGES:**
- Add new managers for Phase 6 systems
- Add new ScriptableObject configuration assets
- Subscribe to existing events from core systems
- Add new events for Phase 6 systems
- Implement new UI panels for achievements / challenges
- Add Steam API integration for achievement publishing

❌ **PROHIBITED CHANGES:**
- Modify existing singleton manager pattern
- Change difficulty scaling formulas
- Increase global enemy count limit
- Modify wave state machine structure
- Change save system serialization format
- Add direct cross-manager references
- Introduce hardcoded balance values
- Break existing API contracts

---

## 📋 REQUIREMENT ALLOCATION (20 TOTAL)
Phase 6 will implement exactly these 20 requirements:

| Category | Count | Requirement Areas |
|---|---|---|
| **Enemy Waves** | 5 | Endless mode, wave scaling, difficulty breakpoints, reward tables, wave scoring |
| **Challenge Modifiers** | 5 | Modifier system, stacking rules, difficulty multipliers, reward bonuses, leaderboard eligibility |
| **Achievements** | 5 | Achievement definitions, progress tracking, Steam integration, unlock UI, persistence |
| **Secrets & Easter Eggs** | 5 | Secret wave triggers, hidden encounters, easter eggs, secret tracking, unlock rewards |

---

## 📊 SUCCESS METRICS
Phase 6 is considered complete when:

1.  All 20 requirements are implemented and passing
2.  Performance maintains 60fps minimum on Steam Deck even at wave 50
3.  All existing game systems remain fully functional
4.  No regressions in prior phase functionality
5.  All code follows existing project conventions 100%
6.  All new systems use singleton + event architecture
7.  All balance data is fully configurable via ScriptableObjects
8.  All achievements properly persist across game restarts
9.  Challenge modifiers correctly apply to all game systems
10. No new hardcoded values introduced anywhere in implementation

---

## 🚫 CONSTRAINTS
- ✅ Steam Deck performance target is non negotiable
- ✅ Run length target 10-20 minutes must be maintained
- ✅ All existing save data must remain compatible
- ✅ No external dependencies may be added
- ✅ All new code must be covered by unit tests

---

## 🔍 RESEARCH TOPICS FOR PHASE 6
Prior to planning, research should be performed on:
1.  Steamworks Achievement API integration patterns for Unity
2.  Standard roguelite achievement distribution best practices
3.  Challenge modifier balancing methodologies
4.  Secret / easter egg implementation patterns that avoid spoilers
5.  Endless mode scaling plateau techniques
