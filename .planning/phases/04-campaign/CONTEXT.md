# Phase 4 Context: 10-Level Campaign + Bosses

## Phase Overview
**Goal:** Implement 10 distinct progressive levels with unique biomes, difficulty scaling, and boss encounters at each level end.
**Requirements:** LVL-01, LVL-02, LVL-03, LVL-04, LVL-05 (5 total requirements)
**Depends on:** Phase 1, Phase 2
**Predecessor completed:** ✅

---

## ✅ Already Decided Implementation Decisions

### Core Decisions (Inherited from Project)
| Decision | Rationale | Source |
|----------|-----------|--------|
| 10 levels total (0-9) | Matches original project scope, maps cleanly to Steam Deck session length | PROJECT.md:5
| 10-20 minute session **per level** | Each level is a complete run. No multi-session levels. | REQUIREMENTS.md:86
| Unique biome per level | No repeated biomes. 10 distinct environments. | REQUIREMENTS.md:87
| Boss at **every** level end | Boss is mandatory completion condition for level progression | REQUIREMENTS.md:88
| Linear unlock progression | Levels unlock sequentially. No branching campaign paths. | REQUIREMENTS.md:89
| WFC + prefab hybrid generation | Reuse existing generation system from Phase 1 | ROADMAP.md:22, STATE.md:31
| Same difficulty scaling curve | Extend `RunScaler.cs` implementation | Assets/Scripts/Progression/RunScaler.cs
| Bosses use existing AI system | Reuse `NPCBehaviorTree` + `AdaptiveNNComponent` | Phase 2 implementation
| No save mid-level | Consistent with existing run system. Full level must be completed. | SaveManager.cs

### Existing Reusable Assets
All these are already implemented and ready for use:
| Asset | Location | Status |
|-------|----------|--------|
| Level Manager skeleton | `Assets/Scripts/Campaign/LevelManager.cs` | Partial implementation
| Difficulty Manager | `Assets/Scripts/Campaign/DifficultyManager.cs` | Complete
| Boss base class | `Assets/Scripts/Campaign/BossEncounter.cs` | Stub exists
| Biome Selector | `Assets/Scripts/Campaign/BiomeSelector.cs` | Complete
| WFC Generator | `Assets/Scripts/Generation/WfcGenerator.cs` | ✅ Production ready
| Connectivity Validator | `Assets/Scripts/Generation/ConnectivityValidator.cs` | ✅ Production ready
| Biome Room Database | `Assets/Scripts/Generation/BiomeRoomDatabase.cs` | Has 3 biomes already
| Run Scaler system | `Assets/Scripts/Progression/RunScaler.cs` | ✅ Production ready
| NPC AI system | `Assets/Scripts/AI/*` | ✅ Production ready
| Combat system | `Assets/Scripts/Combat/*` | ✅ Production ready

---

## ⚠️ Remaining Decision Points

### Critical Decisions Required Before Planning
| # | Decision | Options | Recommended | Notes |
|---|----------|---------|-------------|-------|
| 1 | Level difficulty curve shape | Linear, Exponential, S-Curve, Progressive | S-Curve | Matches Hades II proven difficulty progression. Slow early, steep mid-game, plateau end-game.
| 2 | Boss scaling per run attempt | Fixed difficulty, adaptive per attempt, fixed per player level | Adaptive per attempt | Boss difficulty reduces slightly on consecutive failures (max -20%)
| 3 | Level unlock condition | Beat boss only, Beat boss + minimum score, Collect required item | Beat boss only | Simple, clean progression path
| 4 | Biome assignment order | Hardcoded, semi-random per run, player selectable | Hardcoded | Consistent campaign feel
| 5 | Between-level progression | Full heal, partial heal, carry over resources | Full heal + carry over meta-progress only | Clean reset per level
| 6 | Boss health scaling | Fixed per level, scale with player level, scale with run attempts | Fixed per level | Consistent boss encounter balancing

### Implementation Boundaries
- **Do NOT** add branching level paths
- **Do NOT** change generation algorithm (WFC only)
- **Do NOT** add mid-level checkpoints
- **Do NOT** modify core combat mechanics
- **Reuse** existing WaveManager for normal level encounters

---

## 📋 Constraints & Constraints
1. All 10 levels must work on Steam Deck at 60fps minimum
2. No level shall exceed 20 minutes average completion time
3. Boss encounters shall be 2-5 minutes long maximum
4. Minimum 3 new enemy types per biome
5. Bosses must have at least 3 distinct attack patterns
6. All existing accessibility controls must work in boss encounters

---

## 🎯 Success Metrics for Phase 4
These must be true after phase completion:
1. Player can progress from level 0 through level 9 sequentially
2. Each level has unique visuals, enemies, and boss
3. Average level completion time: 13 ±3 minutes
4. Boss win rate: ~35% on first attempt
5. No dead ends generated in any level
6. Stable 60fps on Steam Deck throughout all levels

---

## Next Action
Run `/gsd-plan-phase 4` to create detailed implementation plan based on this context.
