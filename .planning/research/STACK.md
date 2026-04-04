# Stack Research: Roguelite Game

**Research Date:** 2026-04-04
**Project Context:** 2.5D Unity roguelite with AI-adaptive NPCs targeting Steam Deck + PC

---

## Game Engine

**Recommendation:** Unity 6.3 LTS with URP (Universal Render Pipeline)

**Rationale:** Unity 6.3 LTS (released December 2025) is the current stable LTS version with native Steam Deck support, excellent 2D/2.5D tooling through the 2D Lights and Pixel Perfect packages, and mature CI/CD integration. URP provides the performance envelope needed for 60fps on Steam Deck while supporting 2.5D rendering through sprite layering and custom shaders.

**Key URP Features for 2.5D Roguelites:**
- 2D Lights for dynamic lighting on sprites
- Sprite Shape and Sprite Editor for 2D art pipelines
- GPU Instancing for rendering many sprites efficiently
- RenderGraph optimizations in 2025-2026 reduce CPU overhead by 15-40%
- Native Render Pass support improves tile-based GPU performance (Steam Deck uses AMD GCN)

**Confidence:** HIGH

**Alternatives Considered:**
- **Godot 4.5:** Strong 2D engine with zero licensing concerns. Slay the Spire 2 (574k+ concurrent players) proves Godot handles roguelites. However, ML/AI ecosystem tooling (PyTorch, LangChain) is less mature for game integration. Best for simpler AI needs or if avoiding Unity licensing entirely.
- **Custom engine:** Not recommended for indie scope—years of engine work before game content.

---

## AI/NPC Systems

**Recommendation:** Hybrid approach using Unity ML-Agents (PyTorch backend) + LangChain for agent orchestration

**Rationale:** Unity ML-Agents provides RL training infrastructure with PyTorch backend, enabling NPCs that learn from player behavior. The project context calls for AI-adaptive NPCs—this is the standard approach in 2025-2026 for reinforcement learning game AI.

**Architecture:**
```
Python Backend (LangChain + Ray + PyTorch)
    ↓ gRPC/JSON
Unity Game Runtime (ML-Agents Python inference)
    ↓ C# decision system
NPC Behavior
```

**Key Libraries:**
| Library | Version | Purpose |
|---------|---------|---------|
| Unity ML-Agents | 4.0+ | RL training and inference in Unity |
| PyTorch | 2.0+ | Neural network backend for NPC models |
| LangChain | 0.3+ | Agent orchestration for NPC decision-making |
| Ray | 2.0+ | Distributed training for RL agents |

**For Steam Deck Constraints:** Run inference (trained models) in Unity via ONNX runtime, not training. Heavy ML training happens offline/ server-side; NPCs use pre-trained models at runtime. This is critical—the Steam Deck cannot train RL models in real-time.

**Confidence:** MEDIUM — Unity ML-Agents is well-documented and stable, but specific integration patterns for roguelite enemy AI need validation during implementation.

**Alternatives:**
- **Behavior Trees + Utility AI:** More deterministic, easier to debug, no ML overhead. Works for roguelites (Dead Cells, Hades use this). Recommended if ML complexity becomes blocker.
- **GOAP (Goal-Oriented Action Planning):** Good for NPC decision-making without ML.

---

## Procedural Generation

**Recommendation:** Prefab-based hybrid with Wave Function Collapse (WFC) + Perlin/Simplex Noise

**Rationale:** Roguelites combine hand-crafted quality with procedural variety. WFC constrains tile placement based on neighbor rules—producing coherent rooms from prefab libraries. Noise algorithms create organic terrain variation within biomes.

**Tools/Algorithms:**
| Tool | Purpose |
|------|---------|
| UnityTilemap + custom WFC | Grid-based dungeon generation |
| Perlin Noise (Mathf.PerlinNoise) | Biome terrain variation |
| Simplex Noise (asset) | Better performance for organic shapes |
|DunGen or similar asset | Runtime dungeon generation framework |
| Custom WFC implementation | For specialized room constraints |

**Implementation Notes:**
- WFC works best with 50-200 room prefabs—maintain quality art pipeline
- Use seed-based deterministic generation for run replay
- Combine WFC with hand-placed setpiece prefabs for visual variety

**Confidence:** HIGH — WFC is well-established in roguelite development (Enter the Gungeon, Noita use variants).

---

## CI/CD

**Recommendation:** Jenkins + Docker with Unity Build Server

**Rationale:** Jenkins provides mature automation for Unity project builds with good Docker integration. The project context already specifies Jenkins + Docker—this is the right choice for indie teams needing automated builds without managed cloud CI costs.

**Pipeline Components:**
| Component | Tool |
|-----------|------|
| Build automation | Jenkins |
| Containerization | Docker + Docker Compose |
| Unity batch mode | Unity Editor -batchmode -quit |
| Version management | Git + conventional commits |
| Artifact storage | Local NAS or cloud (AWS S3, etc.) |

**Unity Build Considerations:**
- Use Unity's Docker images for consistent build environments
- Enable IL2CPP for faster runtime performance
- Configure platform-specific builds (Linux for Steam, Windows for PC)
- Cache Unity package downloads between builds

**Alternative Options:**
- **GitHub Actions:** Easier to start, good for cloud CI. Fine for indie projects.
- **GameCI:** Open-source Unity CI/CD templates (uses GitHub Actions).
- **Unity Cloud Build:** Managed solution, less infrastructure work.

**Confidence:** HIGH — Jenkins + Docker is industry standard for game CI/CD.

---

## Performance Optimization

**Key Considerations for Steam Deck:**

### 1. Rendering Pipeline
- Use **URP Forward+** renderer (or Forward for better compatibility)
- Disable expensive post-processing (Depth of Field, Motion Blur)
- Use **GPU Instancing** for all sprite rendering
- Limit draw calls to <100 per frame
- Bake lighting where possible; use light probes for dynamic elements

### 2. Target Hardware Specs (Steam Deck LCD/OLED)
- APU: AMD Zen 2 (4 cores) + RDNA 2 GPU
- RAM: 16GB shared (reserve ~4GB for OS)
- TDP: 15W nominal, up to 25W in boost

### 3. Performance Targets
- 60fps at 1280x800 (Steam Deck native resolution)
- <16ms frame time (CPU + GPU)
- Memory budget: ~8GB for game assets

### 4. Unity-Specific Optimizations
- Use **Addressables** for runtime asset loading (manage memory)
- Enable **SRP Batcher** in URP settings
- Profile early with Unity Profiler and Steam Deck hardware
- Test on actual hardware frequently—emulator doesn't match real performance

### 5. ML Model Constraints
- ONNX runtime inference only
- Model size: <10MB per NPC type
- Run inference on C# side, not Python—this is critical for Steam Deck

### 6. Known Steam Deck Issues to Avoid
- Frame Limit option causes performance degradation in some Unity versions
- Use Vulkan API (preferred) or OpenGL ES 3.1 as fallback
- Test controller input mapping early (deck controls differ from keyboard)

**Confidence:** HIGH — Unity + Steam Deck is well-documented; many indie titles optimize successfully.

---

## Technology Stack Summary

| Layer | Technology | Version | Notes |
|-------|------------|---------|-------|
| Engine | Unity | 6.3 LTS | Current stable, Steam Deck support |
| Rendering | URP | (bundled) | 2.5D optimized |
| Language | C# | .NET 8 | Unity's default |
| AI Backend | Python | 3.11+ | ML agents, LangChain |
| ML Framework | PyTorch | 2.0+ | NPC model training |
| Agent Framework | LangChain | 0.3+ | NPC decision orchestration |
| Distributed Training | Ray | 2.0+ | RL training scale |
| Generation | WFC + Noise | custom | Procedural levels |
| CI/CD | Jenkins + Docker | latest | Build automation |
| Platform | Steam Deck + PC | — | Target platforms |

---

## References

1. Unity 6.3 LTS Release — https://unity.com/blog/unity-6-3-lts-is-now-available (Dec 2025)
2. Unity URP Changelog — https://github.com/unity-technologies/graphics (performance improvements documented)
3. Unity ML-Agents Documentation — https://unity-technologies.github.io/ml-agents/
4. Steam Deck Unity Optimization — https://80.lv/articles/best-practices-for-bringing-your-unity-game-to-steam-deck (March 2026)
5. WFC for Procedural Generation — https://www.slashskill.com/wave-function-collapse-tutorial (Jan 2026)
6. Godot vs Unity 2026 Analysis — https://gamineai.com/blog/godot-4-5-stable-vs-unity-6-3-for-2d-games-2026
7. Unity CI/CD with Jenkins — https://amaxsoftware.com/automating-unity-builds-with-ci-cd/ (Sep 2025)