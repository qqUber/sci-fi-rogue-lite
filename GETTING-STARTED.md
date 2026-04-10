<!-- generated-by: gsd-doc-writer -->
# Getting Started — Sci-Fi Rogue Lite

A fully complete sci-fi roguelite game for Steam Deck and PC with 10-20 minute sessions per level. Features AI-adaptive enemies, procedural worlds, emergent story events, and full replayable campaign.

## Prerequisites

| Tool | Version | Purpose |
|------|---------|---------|
| **Unity Editor** | 6.5 | Game engine and editor |
| **IDE** | JetBrains Rider 2024+ or Visual Studio 2022+ | C# scripting |
| **Git** | >= 2.30 | Version control |
| **Git LFS** | >= 3.0 | Large asset file tracking |
| **.NET SDK** | >= 8.0 (optional, for standalone tooling) | External .NET tools |

### Unity Packages Required

The project depends on these Unity packages (installed via Package Manager):

| Package | Purpose |
|---------|---------|
| `com.unity.inputsystem` | Cross-platform input (keyboard, gamepad, Steam Deck) |
| `com.unity.textmeshpro` | UI text rendering |
| `com.unity.collections` | ECS-compatible collections |
| `com.unity.burst` | C# compilation optimization |
| `com.unity.jobs` | Multithreading |
| `com.unity.render-pipelines.universal` | URP for 2.5D rendering |

## 1. Clone the Repository

```bash
git clone <repository-url> sci-fi-rogue-lite
cd sci-fi-rogue-lite
```

If the project uses Git LFS for assets:

```bash
git lfs install
git lfs pull
```

## 2. Open in Unity

1. Launch **Unity Hub**
2. Click **"Open"** → Navigate to the `sci-fi-rogue-lite` project root folder
3. Select the folder and click **"Open"**
4. Unity will import the project and compile scripts on first open (this may take a few minutes)
5. If prompted to install missing packages, accept the defaults

> **Note:** The first open triggers Unity to generate `.csproj` and `.sln` files for your IDE. Wait for the bottom-right progress bar to complete before editing scripts.

## 3. First Run

1. Open the **Build Settings** (`File → Build Settings` or `Ctrl+Shift+B`)
2. Ensure the **Main** scene (or entry scene) is added to "Scenes In Build"
3. Press **Play** (▶) in the Unity Editor toolbar
4. You should see the game's main menu or initial level load

### Expected Behavior

- The game loads with a main menu or directly enters the first procedural level
- Player character responds to WASD/arrow keys or gamepad input
- UI elements (health, wave counter) are visible
- Performance monitor shows frame rate in the corner (if enabled)

## 4. Project Structure Overview

```
sci-fi-rogue-lite/
├── Assets/
│   ├── Scripts/              # All C# game code (30 subdirectories)
│   │   ├── AI/               # NPC behavior trees, ML-adaptive components
│   │   ├── Combat/           # Player controller, weapons, enemies, input
│   │   ├── Generation/       # WFC procedural generation, noise, connectivity
│   │   ├── Progression/      # Save system, skill tree, currency, HUD
│   │   ├── Story/            # Events, dialogue, quests, legends, NPCs
│   │   ├── UI/               # Interface components, scaling, navigation
│   │   ├── Waves/            # Wave spawning, config, HUD indicators
│   │   ├── Crafting/         # Recipes, materials, crafting manager
│   │   ├── Inventory/        # Item management
│   │   ├── Campaign/         # Level management, difficulty, biomes
│   │   ├── Bosses/           # Boss entities and encounters
│   │   ├── Platform/         # Steam Deck optimization and UI scaling
│   │   ├── Performance/      # Frame rate limiting, monitoring
│   │   ├── Audio/            # Audio management
│   │   ├── Achievements/     # Steam achievement definitions and tracking
│   │   ├── Steam/            # Steam SDK integration
│   │   ├── Accessibility/    # Accessibility features
│   │   ├── Challenges/       # Challenge mode configurations
│   │   ├── Modding/          # Mod support framework
│   │   ├── Networking/       # Network features (placeholder)
│   │   ├── Logging/          # Structured logging
│   │   ├── Monitoring/       # Health monitoring
│   │   ├── Reliability/      # Crash recovery
│   │   ├── SRE/              # Site reliability engineering
│   │   ├── Secrets/          # Easter eggs and hidden content
│   │   ├── Data/             # Configuration data structures
│   │   ├── Editor/           # Editor utilities and build tools
│   │   ├── Tests/            # In-editor test scripts
│   │   └── Gameplay/         # Challenge modes, endless mode
│   ├── Scenes/               # Unity scene files
│   ├── Prefabs/              # Reusable game objects
│   ├── Resources/            # Runtime-loadable assets
│   └── Art/                  # Sprites, materials, shaders
├── Scripts/                  # Standalone scripts (root level)
├── Tests/                    # External test files
├── .planning/                # GSD planning artifacts (not part of build)
└── .kilo/                    # GSD internal config (not part of build)
```

### Key Script Directories

| Directory | Core Files | What It Does |
|-----------|-----------|--------------|
| `Combat/` | `PlayerController.cs`, `WeaponSystem.cs`, `EnemyManager.cs` | Core 2.5D twin-stick combat |
| `Generation/` | `WfcGenerator.cs`, `ConnectivityValidator.cs` | Procedural level generation |
| `Progression/` | `SaveManager.cs`, `SkillTreeData.cs`, `CurrencySystem.cs` | Meta-progression between runs |
| `Story/` | `EventManager.cs`, `DialogueManager.cs`, `Quest.cs` | Dynamic narrative system |
| `AI/` | `NPCBehaviorTree.cs`, `AdaptiveNNComponent.cs` | AI-adaptive enemy behavior |
| `Platform/` | `SteamDeckOptimizer.cs`, `DeckUIScaler.cs` | Steam Deck-specific optimization |
| `Waves/` | `WaveSpawner.cs`, `WaveManager.cs` | Enemy wave system |

## 5. Key Scenes

> **Note:** Scene files (`.unity`) are managed by Unity and may not be present in the repository if assets are stored via Git LFS or added locally. Once the project is opened in Unity, scenes will be found under `Assets/Scenes/`.

Typical scene structure for this project:

| Scene | Purpose |
|-------|---------|
| **Main Menu** | Title screen, start/new game, settings |
| **Hub / Safe Zone** | Meta-progression area between runs (skill tree, crafting) |
| **Level / Run** | Main gameplay scene — procedurally generated each run |
| **Boss Arena** | Dedicated boss encounter scenes |
| **End Screen** | Run summary, rewards, return to hub |

To find available scenes, check `Assets/Scenes/` in the Unity Project window or look for `.unity` files in the repository.

## 6. Testing on Steam Deck

### Option A: Build and Deploy via USB

1. In Unity, open **Build Settings** (`Ctrl+Shift+B`)
2. Switch platform to **Linux (x86_64)**
3. Set architecture to **x86_64**
4. Enable **IL2CPP** scripting backend for performance
5. Set graphics API to **Vulkan** (preferred) or OpenGL ES 3.1 (fallback)
6. Click **Build** and copy the output to a USB drive
7. On Steam Deck, switch to **Desktop Mode**, copy files, and run the executable

### Option B: Steam Remote Play / Streaming

1. Build for **Linux** on your development machine
2. Enable **Steam Remote Play** in Steam settings
3. Stream from your PC to the Steam Deck for testing

### Option C: Direct Network Transfer

1. Build for Linux
2. Transfer via `scp` or `rsync` to the Steam Deck over local network:
   ```bash
   scp -r BuildOutput/ deck@<steam-deck-ip>:~/Games/sci-fi-rogue-lite/
   ```
3. Run from Desktop Mode on the Deck

### Steam Deck Testing Checklist

- [ ] Game runs at **60fps target** (30fps minimum acceptable)
- [ ] All UI elements are readable at 1280x800 native resolution
- [ ] Gamepad input works correctly (Steam Deck controls)
- [ ] No input lag or stuttering during combat
- [ ] Audio levels are balanced for Deck speakers
- [ ] Battery drain is reasonable (< 15W average)
- [ ] Game suspends/resumes correctly (SteamOS sleep)

> **Important:** Profile on actual Steam Deck hardware weekly. The Unity Editor profiler does not accurately reflect Deck performance.

## 7. Common First-Time Issues

### Unity Version Mismatch

**Problem:** "Project was last opened with a newer version of Unity" error on open.

**Solution:** Install Unity 6.5 via Unity Hub. This is the exact version this project uses.

### Missing Unity Packages

**Problem:** Compile errors about `Unity.InputSystem`, `TMPro`, or `UnityEngine.Rendering.Universal` not found.

**Solution:** Open **Window → Package Manager** and install the missing packages listed in the [Prerequisites](#prerequisites) section above. Alternatively, ensure `Packages/manifest.json` is present in the project root.

### Git LFS Files Not Pulled

**Problem:** Scenes, prefabs, or art assets appear as broken references or tiny placeholder files.

**Solution:**
```bash
git lfs install
git lfs pull
```
Then reopen the project in Unity.

### Script Compilation Errors

**Problem:** Red errors in the Console window on first open.

**Solution:**
1. Wait for Unity to finish importing — the bottom-right progress bar must complete
2. If errors persist, check that all scripts use the correct namespace (`SciFiRogueLite.*`)
3. Ensure no duplicate `.cs` files exist (e.g., `NPCManager.cs` exists in both `Assets/Scripts/AI/` and `Scripts/AI/` — the root-level `Scripts/` directory may contain duplicates)

### Steam Deck Build Fails

**Problem:** Build for Linux fails or the executable crashes on Deck.

**Solution:**
1. Ensure **IL2CPP** scripting backend is selected (not Mono)
2. Set graphics API to **Vulkan** first, with OpenGL ES 3.1 as fallback
3. Disable expensive post-processing effects (Depth of Field, Motion Blur) in URP settings
4. Check `Assets/Scripts/Platform/SteamDeckOptimizer.cs` for runtime optimization settings

### Input Not Working

**Problem:** Player character doesn't respond to keyboard or gamepad input.

**Solution:**
1. Verify `Unity.InputSystem` package is installed
2. Check that the Input System is enabled: **Edit → Project Settings → Player → Active Input Handling** → set to **Input System Package (New)** or **Both**
3. Review `Assets/Scripts/Combat/InputMapper.cs` for input action mappings

### Missing Scene References
**Problem:** Scene not found errors when pressing Play.
**Solution:**
1. Open **File → Build Settings**
2. Add all required scenes from `Assets/Scenes/` to the Scenes In Build list
3. Ensure the startup scene is set as index 0

### Package Resolution Errors
**Problem:** Package manager resolution failures on first open.
**Solution:**
1. Close Unity
2. Delete the `Library/` and `Temp/` directories from project root
3. Reopen the project in Unity to force full package resolution and asset import

## Next Steps

- Read `DEVELOPMENT.md` for local development setup and workflow
- Read `TESTING.md` for test running and writing guidelines
- Read `ARCHITECTURE.md` for system architecture and component overview
- Read `CONFIGURATION.md` for project configuration options
- Read `AGENTS.md` for project-specific code standards and conventions
