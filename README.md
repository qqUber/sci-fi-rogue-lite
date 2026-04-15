<!-- generated-by: gsd-doc-writer -->
# Sci-Fi Rogue Lite

> A 2.5D top-down roguelite built in Unity URP — tight 10–20 minute runs with AI-adaptive enemies, procedural worlds, and emergent story events. Targeting Steam Deck + PC.

![Unity 6.5](https://img.shields.io/badge/Unity-6.5-57b9d3?logo=unity)
![C#](https://img.shields.io/badge/C%23-239120?logo=csharp&logoColor=white)
![Steam Deck](https://img.shields.io/badge/Steam%20Deck-Verified-1a9fff)
![License](https://img.shields.io/badge/License-All%20Rights%20Reserved-lightgrey)

## Installation

This project requires Unity 6.5. No installation commands are needed beyond cloning the repository and opening it in Unity Hub.

## Features

### Core Gameplay
- **Twin-stick combat** — 3 weapon types (Melee, Ranged, Explosive) with cooldown, ammo, and projectile systems
- **3 enemy archetypes** — FastWeak, SlowStrong, and Ranged with elite variants and scaling difficulty
- **5-wave level structure** — Escalating enemy compositions with emergency events (10% chance per wave)
- **10-level campaign** — Progressive difficulty with boss encounters at key milestones
- **Endless mode** — Post-campaign survival with infinite wave scaling and achievement milestones

### Procedural Generation
- **WFC + Noise hybrid** — Wave Function Collapse algorithm with entropy-based tile selection and BFS connectivity validation
- **3 biomes** — SpaceStation, Colony, and AbandonedShip, each with unique room templates, color palettes, and difficulty weights
- **Seeded randomness** — Reproducible runs via `LevelSeedSystem` with retry logic for disconnected layouts

### AI & Enemies
- **Behavior trees** — `NPCBehaviorTree` drives enemy decision-making with state transitions (Idle → Chase → Attack)
- **Neural network adaptation** — `AdaptiveNNComponent` adjusts enemy behavior based on player action history
- **Boss encounters** — Dedicated `BossEncounter` system with multi-phase fights and unique mechanics

### Progression & Meta-Game
- **Branching skill tree** — 3 branches (Combat, Defense, Utility) with 10+ effect types and prerequisite chains
- **Persistent currency** — Scrap system with meta-progression between runs
- **Save system** — JSON-based meta saves, checkpoint saves, and achievement/secret persistence

### Crafting & Inventory
- **8 material types** — ScrapMetal, CircuitBoard, PowerCore, OrganicTissue, CrystalShard, NaniteGel, AlloyPlate, EnergyCell
- **Recipe database** — ScriptableObject-driven crafting with discovery mechanics
- **Inventory management** — Item stacking, equipment slots, and material tracking

### Story & Narrative
- **Dialogue system** — Branch-choice dialogue with flag-gated options and consequences
- **NPCs** — QuestGiverNPC, MerchantNPC with interactive dialogue trees
- **Legend characters** — Persistent narrative figures that appear across runs
- **4 distinct endings** — Determined by accumulated story flags and player choices
- **Environmental storytelling** — Room-level narrative hints and lore discovery
- **Quest system** — Trackable quests with completion rewards

### Endgame & Replayability
- **Wave system** — Configurable wave compositions with difficulty scaling
- **Endless mode** — Infinite waves with achievement milestones at wave 5 and 10
- **Challenge modes** — Optional modifiers (double enemy speed, no health regen, etc.) with reward multipliers
- **Secret tracking** — Hidden content discovery with persistent progress
- **12 Steam achievements** — Wave, Endless, Challenge, Secret, and Special category milestones

### Platform & Performance
- **Steam Deck optimized** — Auto-detection, 1280×800 native resolution, 60fps target / 30fps floor
- **Adaptive frame rate** — `FrameRateLimiter` dynamically adjusts between min and target FPS
- **Performance monitoring** — Real-time FPS, frame time, and variance tracking with color-coded logging
- **UI scaling** — `DeckUIScaler` and `FontScaler` for readability at native resolution
- **Controller support** — Full gamepad navigation with `ControllerNavigationHelper`

## Screenshots

> _Screenshots coming soon._ Place images in `docs/screenshots/` and update the paths below.

| Main Menu | Combat | Procedural Level |
|-----------|--------|-----------------|
| ![Main Menu](docs/screenshots/main-menu.png) | ![Combat](docs/screenshots/combat.png) | ![Level](docs/screenshots/level.png) |

| Boss Encounter | Hub / Skill Tree | Steam Deck |
|---------------|-----------------|------------|
| ![Boss](docs/screenshots/boss.png) | ![Hub](docs/screenshots/hub.png) | ![Deck](docs/screenshots/deck.png) |

## Quick Start

1.  **Open in Unity** — Launch Unity Hub → Add → select the project root folder (requires Unity 6.5)
2.  **Press Play** — Open the main scene and hit ▶ in the Unity Editor toolbar
3.  **Play the game** — Move with WASD, aim with mouse, attack with left-click. On Steam Deck: left stick move, right stick aim, A button attack.

See [GETTING-STARTED.md](GETTING-STARTED.md) for full setup instructions, prerequisites, and Steam Deck deployment.

## Usage Examples

- **Basic Combat**: In a new run, move towards enemies using WASD and fire projectiles by aiming with the mouse and clicking left-click. Expect to defeat enemies and progress through waves.
- **Crafting**: Collect materials from defeated enemies or containers, then access the crafting menu to combine them into weapons or upgrades. Expect enhanced gear that improves combat effectiveness.
- **Skill Upgrades**: After completing a level, enter the hub area and navigate the skill tree to unlock abilities like increased movement speed or damage. Expect persistent improvements across multiple runs.

## Tech Stack

| Component | Technology | Purpose |
|-----------|-----------|---------|
| **Engine** | Unity 6.5 | Game engine and editor |
| **Render Pipeline** | URP | 2.5D rendering |
| **Language** | C# (.NET Standard 2.1) | Game scripting |
| **Input** | Unity Input Manager | Cross-platform input (PC + Deck) |
| **Physics** | Rigidbody2D | Top-down 2D physics |
| **AI** | Custom behavior trees + neural network | Enemy adaptation |
| **Procedural** | WFC + Noise hybrid | Level generation |
| **Serialization** | JsonUtility | Save system |
| **Steam** | Steamworks.NET | Achievements, cloud sync |
| **Testing** | NUnit (Unity Test Runner) | Unit and integration tests |

## Project Structure

```
sci-fi-rogue-lite/
├── Assets/
│   ├── Scripts/              # 160+ C# scripts across 35+ domains
│   │   ├── AI/               # Behavior trees, neural network adaptation
│   │   ├── Achievements/     # Achievement tracking and Steam sync
│   │   ├── Campaign/         # Level progression, difficulty, bosses
│   │   ├── Combat/           # Player, weapons, enemies, input
│   │   ├── Crafting/         # Recipes, materials, crafting
│   │   ├── Generation/       # WFC procedural generation
│   │   ├── Inventory/        # Item management
│   │   ├── Performance/      # FPS monitoring, frame rate limiting
│   │   ├── Platform/         # Steam Deck optimization
│   │   ├── Progression/      # Saves, skill tree, currency, HUD
│   │   ├── Story/            # Dialogue, quests, NPCs, endings
│   │   ├── UI/               # UI components, Deck adaptations
│   │   ├── Waves/            # Wave spawning and configuration
│   │   └── ...               # Audio, logging, modding, and more
│   ├── Scenes/               # Unity scene files
│   ├── Prefabs/              # Reusable game objects
│   └── Resources/            # Runtime-loadable assets (recipes, etc.)
├── Tests/                    # Test files (NUnit)
│   └── AchievementSystemTests.cs
├── .planning/                # GSD planning artifacts (not part of build)
├── README.md                 # This file
├── ARCHITECTURE.md           # System architecture and component overview
├── GETTING-STARTED.md        # Prerequisites, installation, first run
├── DEVELOPMENT.md            # Coding conventions, how-to guides
├── TESTING.md                # Testing strategy and checklists
└── CONFIGURATION.md          # ScriptableObject and settings reference
```

## Documentation

| Document | Description |
|----------|-------------|
| [ARCHITECTURE.md](ARCHITECTURE.md) | System architecture, component diagram, data flow, key abstractions |
| [GETTING-STARTED.md](GETTING-STARTED.md) | Prerequisites, installation, first run, Steam Deck testing |
| [DEVELOPMENT.md](DEVELOPMENT.md) | Coding conventions, how to add features/biomes/weapons/enemies/story content |
| [TESTING.md](TESTING.md) | Testing strategy, test categories, manual checklists, performance benchmarks |
| [CONFIGURATION.md](CONFIGURATION.md) | ScriptableObject configs, save system, performance settings, Steam integration, input mappings |

## License

All Rights Reserved. This project is not open source.</content>
<parameter name="filePath">README.md