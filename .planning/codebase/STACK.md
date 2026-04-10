# Technology Stack

**Analysis Date:** 2026-04-09

## Languages

**Primary:**
- C# (LangVersion 9.0) - Game scripting, all game logic
- Shader (HLSL) - Custom shaders for URP rendering

**Secondary:**
- None significant

## Runtime

**Environment:**
- Unity Engine 6000.5.0b2 (6.3 LTS recommended, targets 2022.3+ LTS)
- .NET Standard 2.1 - Target framework for all C# assemblies
- IL2CPP scripting backend (recommended for Steam Deck builds)

**Package Manager:**
- Unity Package Manager (npm registry: packages.unity.com)
- Lockfile: `Packages/packages-lock.json` present

## Frameworks

**Core:**
- Unity URP (Universal Render Pipeline) - 2.5D rendering
- Unity Input System 1.8.1 - Cross-platform input (keyboard, gamepad, Steam Deck)
- Unity Netcode for GameObjects 2.11.0 - Multiplayer foundation
- Unity Timeline 1.8.12 - Cinematics and cutscenes
- Unity UI (UGUI) 3.0.0 - User interface

**Testing:**
- Unity Test Framework 1.7.0 - Unit and integration tests (NUnit-based)
- NUnit - Test framework underlying Unity Test Runner

**Build/Dev:**
- JetBrains Rider 2024+ or Visual Studio 2022+ - IDE support
- Unity Source Generators - Code analysis and generation

## Key Dependencies

**Unity Packages (from `Packages/manifest.json`):**
- `com.unity.inputsystem` 1.8.1 - Cross-platform input abstraction
- `com.unity.ugui` 3.0.0 - Unity GUI system
- `com.unity.timeline` 1.8.12 - Animation and cutscenes
- `com.unity.netcode.gameobjects` 2.11.0 - Networking foundation
- `com.unity.multiplayer.center` 1.0.1 - Multiplayer tools
- `com.unity.ai.navigation` 2.0.12 - NavMesh and AI pathfinding
- `com.unity.2d.sprite` 1.0.0 - 2D sprite rendering
- `com.unity.2d.tilemap` 1.0.0 - Tilemap editor support
- `com.unity.test-framework` 1.7.0 - Testing framework
- `com.unity.analytics` 3.8.2 - Unity Analytics
- `com.unity.ads` 4.17.0 - Unity Ads
- `com.unity.purchasing` 5.2.1 - In-app purchases
- `com.unity.collab-proxy` 2.12.4 - Unity Version Control
- `com.unity.ide.rider` 3.0.39 - Rider integration
- `com.unity.ide.visualstudio` 2.0.27 - VS integration
- `com.unity.xr.legacyinputhelpers` 3.0.1 - XR input support

**Third-Party:**
- `com.rlabrecque.steamworks.net` - Steamworks.NET SDK (in `Assets/com.rlabrecque.steamworks.net/`)

**Implicit (via Unity):**
- Newtonsoft.Json 3.2.1 - JSON serialization
- Mono.Cecil - IL weaving and code analysis

## Configuration

**Environment:**
- No runtime environment variables required
- Build target platforms: Windows (x64), Linux (x86_64 for Steam Deck)

**Build:**
- `Packages/manifest.json` - Package dependencies
- `Packages/packages-lock.json` - Locked package versions
- Assembly definitions: `Assets/Scripts/*.asmdef` - Modular code organization

## Platform Requirements

**Development:**
- Unity 2022.3 LTS or newer (6.3 LTS recommended)
- JetBrains Rider 2024+ or Visual Studio 2022+
- Git 2.30+ with Git LFS 3.0+ (for large asset tracking)
- .NET SDK 8.0+ (optional, for standalone tooling)

**Production:**
- Windows 10/11 x64 (Steam/PC builds)
- Steam Deck (Linux x86_64 builds)
- IL2CPP scripting backend
- Vulkan graphics API (preferred) or OpenGL ES 3.1 (fallback)

---

*Stack analysis: 2026-04-09*