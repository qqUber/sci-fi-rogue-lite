# Project Structure

## Directory Layout

```
sci-fi-rogue-lite/
├── Assets/
│   ├── Scripts/              # All C# game code
│   │   ├── AI/               # NPC behavior, ML agents
│   │   ├── Accessibility/     # Accessibility features
│   │   ├── Achievements/     # Achievement system
│   │   ├── Audio/            # Audio management
│   │   ├── Bosses/           # Boss entities
│   │   ├── Campaign/         # Level/campaign management
│   │   ├── Challenges/       # Challenge modes
│   │   ├── Combat/           # Combat systems (player, weapons, enemies)
│   │   ├── Crafting/         # Crafting and recipes
│   │   ├── Editor/           # Editor utilities
│   │   ├── Generation/       # Procedural generation (WFC, noise)
│   │   ├── Logging/          # Structured logging
│   │   ├── Modding/          # Mod support
│   │   ├── Monitoring/       # Health monitoring
│   │   ├── Networking/       # Network features (placeholder)
│   │   ├── Performance/      # Performance optimization
│   │   ├── Platform/         # Steam Deck specific
│   │   ├── Progression/      # Saves, skills, progression
│   │   ├── Reliability/      # Crash recovery
│   │   ├── SRE/              # Site reliability
│   │   ├── Secrets/          # Easter eggs
│   │   ├── Steam/            # Steam integration
│   │   ├── Story/            # Narrative, events, dialogue, quests
│   │   ├── UI/               # User interface components
│   │   ├── Waves/            # Wave management
│   │   └── Tests/            # Test scripts
│   ├── Scenes/               # Unity scene files
│   ├── Prefabs/              # Reusable game objects
│   ├── Resources/            # Runtime-loadable assets
│   └── Art/                  # Sprites, materials, shaders
├── Scripts/                  # Standalone scripts (root level)
├── .planning/                # GSD planning artifacts
│   ├── codebase/            # This mapping
│   ├── phases/              # Phase plans
│   └── research/            # Research findings
└── .kilo/                   # GSD internal config
```

## Key Locations

| Path | Purpose |
|------|---------|
| `Assets/Scripts/Combat/` | Player, weapons, enemies, input |
| `Assets/Scripts/Progression/` | Save system, skill tree, currency |
| `Assets/Scripts/Generation/` | WFC procedural generation |
| `Assets/Scripts/Story/` | Events, dialogue, quests |
| `Assets/Scripts/Platform/SteamDeckOptimizer.cs` | Deck-specific code |

## Naming Conventions

- **Files:** PascalCase (`PlayerController.cs`, `WaveManager.cs`)
- **Classes:** PascalCase (`public class PlayerController`)
- **Methods:** PascalCase (`void Update()`, `public void TakeDamage()`)
- **Private fields:** camelCase with underscore prefix (`_moveSpeed`, `_rb`)
- **Constants:** PascalCase (`MAX_SPEED`, `DEFAULT_HEALTH`)
- **Namespaces:** PascalCase with dots (`SciFiRogueLite.Combat`)

## Module Organization

- **One class per file** — Standard Unity practice
- **Namespace-based** — Organized by feature domain
- **Monobehaviour inheritance** — Most classes extend MonoBehaviour
- **ScriptableObjects** — Data-driven assets for configs
