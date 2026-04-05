# Tech Stack

## Languages & Runtime

- **Primary:** C# (.NET Standard 2.1 / Unity)
- **Secondary:** None (pure C# Unity project)
- **Runtime:** Unity 2022.3+ LTS

## Frameworks & Libraries

### Core Framework
- **Unity Engine** — 2022.3+ LTS — 2.5D game engine with URP
- **Unity URP** — Universal Render Pipeline for stylized 2.5D graphics
- **Unity Input System** — Cross-platform input handling

### Key Dependencies (Unity Packages)
| Package | Purpose |
|---------|---------|
| Unity.InputSystem | Controller/keyboard input abstraction |
| Unity.TextMeshPro | UI text rendering |
| Unity.Collections | ECS-compatible collections |
| Unity.Burst | C# compilation optimization |
| Unity.Jobs | Multithreading |

## Build & Tooling

- **Build:** Unity Editor / Unity Cloud Build
- **IDE:** JetBrains Rider or Visual Studio
- **Version Control:** Git (Git LFS for assets)

## Configuration

- **ProjectSettings/** — Editor and build configuration
- **Assets/Resources/** — Runtime-loadable assets
- **Packages/manifest.json** — Package dependencies (if present)

## Platform Targets

- **PC (Windows/Linux)** — Primary target
- **Steam Deck** — Optimized performance target (30fps min, 60fps target)
- **Unity WebGL** — Future consideration (not current)

## Architecture Pattern

- **Unity Component-Based** — GameObjects with MonoBehaviour scripts
- **Event-Driven** — Central EventManager for system communication
- **Singleton Pattern** — Instance-based managers (SaveManager, AudioManager, etc.)

## Key Technical Characteristics

- **2.5D Rendering:** Orthographic camera with 3D sprites/shapes
- **Physics:** Unity 2D Physics (Rigidbody2D, Collider2D)
- **Serialization:** JSON for saves, ScriptableObjects for data
- **No external databases:** Local file storage only
