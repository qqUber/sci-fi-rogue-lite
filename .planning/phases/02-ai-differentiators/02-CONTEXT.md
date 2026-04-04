# Phase 2: AI Differentiators - Context

**Gathered:** 2026-04-04T23:55:40+02:00
**Status:** Ready for planning
**Source:** Research-based planning (discuss-phase skipped due to workflow setup)

## Phase Boundary
Add the unique features that differentiate this roguelite — AI-adaptive NPCs that learn player behavior, meaningful crafting, and emergent story events.

## Implementation Decisions

### AI-Adaptive NPCs
- **D-01:** Use Unity ML-Agents with reinforcement learning for NPC behavior adaptation
- **D-02:** Implement behavior trees as base AI structure with learnable nodes for adaptation
- **D-03:** Include player action history (last 5-10 actions), health, weapon type, and relative position in NPC observation space
- **D-04:** Initialize each NPC type with different random seeds to create personality/variation in behavior
- **D-05:** NPC difficulty adjusts dynamically based on player skill level (win/loss streaks, accuracy, survival time)
- **D-06:** NPCs interact meaningfully with world events - story events can modify NPC behavior parameters

### Crafting System
- **D-07:** Implement material collection system where different enemy types drop specific crafting materials
- **D-08:** Environmental scavenging (crates, debris) provides additional material sources
- **D-09:** Crafting interface accessible in hub between runs with recipe discovery through gameplay
- **D-10:** Crafted items can be equipped during runs and provide meaningful build customization
- **D-11:** Crafting recipes are discoverable in-game through blueprints, reverse engineering, or story events
- **D-12:** Allow dismantling crafted items back into materials (with 70% recovery rate)

### Dynamic Story Events
- **D-13:** Implement action-based story event triggers (kill X enemies with Y weapon, take specific damage)
- **D-14:** Implement choice-based triggers (spare enemy type, use only specific weapon for entire run)
- **D-15:** Story events integrate with NPC interactions - events can trigger unique dialogue or temporary allies
- **D-16:** Events unlock narrative content over time through persistent flags carried between runs
- **D-17:** Event types include combat modifiers, narrative reveals, resource bonuses, and NPC interaction events

### the agent's Discretion
- Specific reinforcement learning algorithms (PPO vs SAC vs custom)
- Exact material types and drop rates
- Specific crafting recipes and their effects
- Visual implementation of crafting interface
- Specific story event implementations and triggers
- Technical approach for saving/loading story event flags between runs

## Canonical References
- Roadmap Phase 2: .planning/ROADMAP.md (Section: ## Phase 2: AI Differentiators)
- Requirements: .planning/REQUIREMENTS.md (Sections: AI NPCs, Crafting, Story Events)
- Phase 1 Context: .planning/phases/01-core-loop/ (establishes patterns for procedural generation, combat, progression)
- Project Guidelines: ./AGENTS.md (Steam Deck + PC target, 10-20 minute runs, combat balance priority)

## Specific Ideas
- Consider using ScriptableObjects for NPC behavior profiles and crafting recipes
- Implement event system using C# events and delegates for loose coupling
- Separate AI training (offline) from inference (runtime) for Steam Deck performance
- Use Addressable Asset System for dynamic loading of story event content

## Deferred Ideas
- Multiplayer crafting trading (belongs to potential multiplayer phase)
- Complex NPC dialogue trees (beyond scope of v1 dynamic events)
- Procedurally generated storylines (too complex for v1, consider for v2)