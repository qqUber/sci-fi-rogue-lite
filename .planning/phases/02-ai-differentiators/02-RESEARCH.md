# Research: AI Differentiators - Phase 2

## Technical Approach

### AI-Adaptive NPCs (AI-01 through AI-04)
For implementing adaptive NPC behavior, I recommend using Unity ML-Agents with reinforcement learning. Key considerations:

1. **Behavior Trees with Learning**: Use behavior trees as the base AI structure, but allow certain nodes to be modified through reinforcement learning based on player interactions.
2. **Observation Space**: Include player action history (last 5-10 actions), current health, weapon type, position relative to player.
3. **Action Space**: Discrete actions for attack patterns, movement patterns, special abilities.
4. **Reward Function**: Positive rewards for hitting player, surviving longer; negative rewards for taking damage, being predictable.
5. **Personality Seeds**: Initialize each NPC type with different random seeds to create variation in behavior patterns.

### Crafting System (CRAFT-01 through CRAFT-04)
For meaningful crafting that allows build customization:

1. **Material Collection System**: 
   - Different enemy types drop specific materials (melee enemies drop metal, ranged drop circuits, explosive drop volatile compounds)
   - Environmental scavenging (crates, debris, destroyed objects)
   - Rare materials from story events or elite enemies

2. **Crafting Interface**:
   - In-hub crafting station accessible between runs
   - Recipe discovery through gameplay (find blueprints, reverse engineer dropped items)
   - Equipment slots for crafted items (weapon attachments, armor mods, utility modules)

3. **Balancing Considerations**:
   - Crafted items should be comparable to found items but with unique modifiers
   - Material rarity should reflect item power level
   - Allow dismantling items back into materials (with loss)

### Dynamic Story Events (STORY-01 through STORY-04)
For emergent story that responds to player choices:

1. **Event Trigger System**:
   - Action-based triggers (kill X enemies with Y weapon, take Z damage, visit specific biome)
   - Choice-based triggers (spare enemy type, use only melee for entire run)
   - Progression-based triggers (reach certain zone, have specific crafted item equipped)

2. **Event Types**:
   - Combat modifiers (enemy buffs/debuffs for limited time)
   - Narrative reveals (audio logs, visual changes to environment)
   - Resource events (bonus material drops, special crafting opportunities)
   - NPC interaction events (unique dialogue, temporary allies/enemies)

3. **Integration with AI NPCs**:
   - Story events can modify NPC behavior parameters temporarily
   - Certain events can trigger personality shifts in NPCs
   - NPCs can react to events (flee, become aggressive, offer trades)

## Technical Dependencies
- Unity ML-Agents package (v2.0+)
- PyTorch for offline training (models imported as .nn files)
- Addressable Asset System for dynamic content loading
- Unity UI Toolkit for crafting/interaction interfaces

## Risks and Mitigations
1. **AI Training Complexity** - Mitigation: Start with simple reward functions, use curriculum learning
2. **Balance Issues** - Mitigation: Implement extensive playtesting hooks, adjustable difficulty curves
3. **Scope Creep** - Mitigation: Focus on core loops first, iterate based on playtest feedback
4. **Performance on Steam Deck** - Mitigation: Profile early, optimize neural network inference, consider model quantization

## Recommended Patterns
- Use ScriptableObjects for NPC behavior profiles and crafting recipes
- Implement event system using C# events and delegates
- Separate AI training (offline) from inference (runtime)
- Use object pooling for spawned NPCs and crafted item effects