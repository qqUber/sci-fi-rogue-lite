# Architecture Research: Roguelite Game

**Domain:** 2.5D Action Roguelite (Unity URP)
**Researched:** 2026-04-04
**Overall confidence:** HIGH

## Executive Summary

Roguelite games use layered architecture separating core game loop, entity management, procedural generation, AI behavior, progression, and event systems. The Unity/C# stack should use standard MonoBehaviour patterns with event-driven communication between components, behavior trees for NPC AI, and a dual-layer save system (run-state + meta-progression). The Python AI subsystem (LangChain/Ray) requires separate process communication via IPC or network sockets. Steam Deck optimization focuses on draw calls, shader complexity, and memory budget.

## Core Systems

### Game Loop
**Purpose:** Main game state management, frame pacing, input processing
**Components:**
- `GameManager` — Singleton coordinating game state (menu, playing, paused, run_complete)
- `TimeManager` — Fixed delta time for physics, scaled time for effects
- `InputManager` — Unified input (controller + keyboard) abstraction
- `StateMachine` — Main menu / Run /结果 / Upgrade shop states
**Data Flow:**
```
Input → InputManager → GameManager → StateMachine → Active State Update
                                        ↓
                                  EventSystem (fires state events)
```

### Entity System
**Purpose:** Game objects, NPCs, items, projectiles
**Architecture:** Hybrid MonoBehaviour + Custom Component
- Entity components implement `IEntityComponent` for lifecycle
- Factories create entities from `EntityData` (ScriptableObject)
- Spatial partitioning for frustum culling (Quadtree for 2.5D)
- Object pooling required for combat (projectiles, particles)
**Patterns:**
- `Entity` base class with `EntityType`, `EntityId`
- `Damageable` interface for health/damage
- `Effectible` interface for status effects
- Tags for collision layers (Enemy, Player, Prop, Interactive)

| Entity Type | Base Class | Specializes |
|------------|-----------|-------------|
| Player | `Entity` | Movement, combat, inventory |
| Enemy | `AIEntity` | BehaviorTree, adaptive AI |
| NPC | `AIEntity` | Dialogue, shop, quest |
| Item | `PickupEntity` | Collect, equip |
| Prop | `Entity` | Destructible, interactive |
| Projectile | `ProjectileEntity` | Velocity, lifetime |

### Procedural Generation
**Purpose:** Level/world creation with biomes
**Pipeline:**
```
1. Biome Selection
   └─ Weighted random (station/colonize/ship)
   └─ Difficulty scaling based on run depth
   
2. WFC Grid Initialization
   └─ Load tile constraints per biome
   └─ Apply designer adjacency rules
   
3. Wave Collapse
   └─ Entropy-based tile selection
   └─ Backtrack on failure (max attempts)
   
4. Post-Process
   └─ Spawn point validation
   └─ Hazard density check
   └─ Secret room injection
   
5. Prefab Placement
   └─ Spawn enemy groups
   └─ Place items, NPCs
   └─ Add scannable lore objects
   
6. Lighting/Baked Data
   └─ Light probe groups
   └─ Navigation mesh bake
```

**WFC Configuration:**
- Tile categories: Floor, Wall, Door, Platform, Hazard,spawn, Exit
- Adjacency rules per biome (space station = industrial, colony = habitation)
- Constraint overrides for guaranteed paths

### AI Behavior System
**Purpose:** NPC decision making with adaptive tactics
**Components:**
- `BehaviorTreeEngine` — Runs behavior tree per tick
- `BTNodes` — Composite/Decorators/Leaf nodes (Unity-compatible)
- `Blackboard` — Shared AI state (player position, threat level, etc.)
- `AdaptiveModule` — Records player tactics, adjusts AI difficulty
- `PythonBridge` — IPC to LangChain/Ray process
**Architecture:**
```
┌─────────────────────────────────────┐
│         Behavior Tree                 │
│  Selector (Adaptive Priority)        │
│  ├─ Check Player Distance          │
│  ├─ Evaluate Combat Style         │
│  ├─ Select Tactical Action        │
│  └─ Execute (Attack/Dodge/Retreat)│
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│       Adaptive Module               │
│  - Track: attack patterns           │
│  - Track: dodge timing            │
│  - Track: weapon preferences      │
│  - Adjust: difficulty per session │
└─────────────────────────────────────┘
              ↓
┌─────────────────────────────────────┐
│      Python AI Process              │
│  LangChain Agents                 │
│  - Tactical Planner              │
│  - Dialogue Generator           │
│  - Event Story Advisor           │
└─────────────────────────────────────┘
```

**Python Communication:**
- HTTP REST or named pipes for Unity ↔ Python IPC
- Async request queue for non-blocking calls
- Fallback to native behavior trees if Python unavailable

### Progression System
**Purpose:** Run + meta progression persistence
**Data Flow:**
```
Run Progression (per run):
┌─────────────────────────────────────┐
│  RunData                           │
│  - depth, enemies_killed, damage   │
│  - collected resources              │
│  - current loadout               │
│  - unlocked shortcuts           │
└─────────────────────────────────────┘
         ↓ (on death/victory)
┌─────────────────────────────────────┐
│  MetaProgression                  │
│  - permanent unlocks             │
│  - technology tree              │
│  - character levels             │
│  - lore/story flags              │
└─────────────────────────────────────┘
```

**Architecture:**
| Layer | Storage | Persists |
|-------|---------|----------|
| Current Run | Runtime object | No |
| Run History | Save file (last 10) | Yes |
| Meta Progress | Save file | Yes |
| Settings | PlayerPrefs | Yes |

**Meta-Progression Types:**
- **Tech Tree** — Unlocks weapon types, modules (1-time purchase)
- **Character Progress** — Base stats, abilities (persistent)
- **Narrative Flags** — Story events, lore, faction reputation

### Event System
**Purpose:** Dynamic story generation, random encounters
**Architecture:** Event-driven with rule-based triggers
```
┌─────────────────────────────────────┐
│      EventManager                  │
│  - Event Queue (priority)         │
│  - Rule Engine                   │
│  - Story State                  │
└─────────────────────────────────────┘
         ↓
┌─────────────────────────────────────┐
│    Event Templates                 │
│  - Combat: ambush, reinforced   │
│  - Environmental: breach       │
│  - NPC: rescue, trade, dialogue │
│  - Story: faction encounter     │
└─────────────────────────────────────┘
```

**Event Triggers:**
- Room entry (first enter = guaranteed)
- Kill count thresholds
- Health percentage
- Random (weighted by biome/difficulty)
- Player actions (scan, help, attack)

**Python Story Integration:**
- Events pass context to LangChain for flavor text
- NPC dialogue queries trigger generation
- Fallback to template text if Python slow

### Save System
**Purpose:** Progress persistence
**Architecture:** Layered with versioning

| Layer | Format | When |
|-------|--------|------|
| Quick Save | Memory | Auto every 30s |
| Checkpoint | File | Room complete |
| Run End | File | Death/Victory |
| Meta | File | On unlock |
| Settings | PlayerPrefs | Change |

**Save Data Structure:**
```csharp
[Serializable]
public class SaveData {
    public int version;
    public DateTime timestamp;
    public RunState runState;
    public MetaProgress metaProgress;
    public List<Resource> currency;
    public Dictionary<string, bool> flags;
}
```

**Key Patterns:**
- `ISaveable` interface for entity state capture
- `SaveManager` singleton handles serialization
- Binary + compression for smallest files
- Encryption to prevent tampering

## Component Boundaries

| Component | Boundary | Talks To |
|------------|----------|----------|
| GameManager | Game state, scene management | All systems |
| EntityManager | Spawning, pooling, lifecycle | GameManager, Combat |
| ProceduralGen | Level creation | EntityManager, Save |
| AIBehavior | NPC decision making | EntityManager, Event |
| ProgressionManager | Runs/meta unlocks | Save, EntityManager |
| EventManager | Story triggers | AIBehavior, UI |
| SaveManager | Persistence | ProgressionManager |
| PythonBridge | C# ↔ Python comm | AIBehavior, Event |
| UIController | HUD, menus | GameManager |

## Data Flow Summary

```
                    ┌─────────────────┐
                    │   Main Menu     │
                    └───────┬────────┘
                            │ New/Continue
                            ▼
┌─────────────────────────────────────────────────┐
│            NEW RUN                               │
│  ProceduralGen → EntityManager                  │
│       ↓                                         │
│  Game Loop (Input → Update → Render)            │
│       ↓                                         │
│  Events: Room Entry → Spawn Enemies              │
│  Combat: Player → EntityManager → AIBehavior    │
│  Progression: Collect → ProgressionManager      │
│  AI: BehaviorTree + Python adaptive             │
└─────────────────────────────────────────────────┘
                            │
                            ▼ Run Complete
                    ┌─────────────────┐
                    │  SaveManager    │
                    │  - Run state    │
                    │  - Meta progress│
                    └─────────────────┘
```

## Suggested Build Order

1. **GameManager + Basic Loop** — Core state, testing foundation
   - Why first: All other systems depend on state machine

2. **Entity System + Pooling** — Spawning, basic combat
   - Why second: Visible progress, everything is an entity

3. **Procedural Generation** — Level creation
   - Why third: Needs entities to place, validates design

4. **AI Behavior Tree** — Basic enemy AI
   - Why fourth: Requires entities, environment context

5. **Progression System** — Run + meta data
   - Why fifth: Needs existing entities to track progress

6. **Event System** — Story, random encounters
   - Why sixth: Works with AI and progression

7. **Save System** — Persistence layer
   - Why seventh: Depends on progression system structure

8. **Python AI Integration** — LangChain agents
   - Why eighth: Works with AI behavior, event system

9. **Steam Deck Optimization** — Performance tuning
   - Why last: Profile-driven, needs full game to measure

## Steam Deck Considerations

### Performance Targets
| Metric | Target | Notes |
|--------|--------|-------|
| Frame rate | 60 FPS | Locked, no tearing |
| Draw calls | < 100 | Batching essential |
| Texture VRAM | < 512MB | Shared with system |
| Memory | < 2GB total | Linux overhead |

### Key Optimizations

**Rendering:**
- URP render scale 0.75x (1280x800 effective)
- Disable post-processing on low-end
- GPU instancing for repeated sprites
- Atlasing for 2.5D sprites
- Shader LOD for simple/clear variants

**Gameplay:**
- Object pooling mandatory (spawning is expensive)
- AI tick rate: 10Hz on Deck vs 30Hz desktop
- WFC pre-computed at build time
- Culling: Only update visible entities

**UI:**
- Touch-friendly hit targets (48px minimum)
- Font scaling for 800p display
- Controller focus indicators
- Gyro aim option

**Storage:**
- Max save file: 1MB compressed
- Quick save to memory, not disk
- Async loading with loading screens

### Build Settings

```csharp
// Recommended URP Settings for Steam Deck
URPAsset.quality = Low // or Custom
RenderScale = 0.75f
VSync = true
FrameRate = 60
AntiAliasing = Off // or FXAA only
Shadows = HardOnly
ShadowDistance = 15f
```

## Sources

- **Game Architecture Patterns**: GeneralistProgrammer Game Programming Hub
- **WFC + BSP**: Medium implementation guides
- **Unity Behavior Trees**: Unity Technologies official tutorials
- **Save Systems**: GeneralistProgrammer data persistence guide 2025
- **Steam Deck**: 80.lv best practices, GeneralistProgrammer guide
- **Event Systems**: RogueBasin rule/event architecture
- **Meta-Progression**: Hades analysis (DeepWiki)