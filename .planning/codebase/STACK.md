# Technology Stack

**Analysis Date:** 2026-04-04

## Languages

**Primary:**
- C# 10.0 - Game logic, Unity scripting, all core gameplay systems
- Python 3.11+ - AI training, LangChain orchestration, ML backend

**Secondary:**
- HLSL/ShaderLab - Custom shaders, visual effects
- YAML - Configuration files, CI/CD pipelines
- JSON - Data serialization, save files, configuration

## Runtime

**Environment:**
- Unity 6.3 LTS Long-Term Support - Main game engine
- .NET 4.x Equivalent - Unity's Mono runtime

**Package Manager:**
- Unity Package Manager - Built-in Unity package system
- pip [present] - Python package management for AI components
- Lockfile: requirements.txt (inferred from research)

## Frameworks

**Core:**
- Unity 6.3 LTS + URP (Universal Render Pipeline) - Game engine with 2.5D sprite layering and RenderGraph optimizations
- Unity ML-Agents - Reinforcement learning framework for AI behavior training

**Testing:**
- NUnit - Integrated with Unity Test Runner for edit-mode and playmode tests
- Unity Test Framework - Native Unity testing infrastructure

**Build/Dev:**
- Jenkins [Version not specified] - CI/CD automation
- Docker [Version not specified] - Containerization for builds and deployment
- Git [Version not specified] - Version control

## Key Dependencies

**Critical:**
- Unity 6.3 LTS - Engine choice with native Steam Deck support
- ML-Agents 3.0+ - RL training infrastructure for adaptive NPC behavior
- PyTorch 2.0+ - Deep learning framework for AI model training
- LangChain 0.3+ - Agent orchestration for NPC decision-making
- ONNX Runtime - Enables inference of trained models in Unity without real-time training

**Infrastructure:**
- Jenkins - Industry-standard game CI/CD with Unity batch mode support
- Docker - Containerized build environments for consistency
- Git LFS - Large file storage for assets (inferred)

## Configuration

**Environment:**
- Configured via Unity Editor settings and ProjectSettings/
- Key configs: Graphics quality, input management, physics settings
- AI training configuration: Python virtual environments, Ray cluster settings

**Build:**
- Jenkins CI/CD pipeline configuration
- Dockerfiles for build environments
- Unity batch mode build scripts

## Platform Requirements

**Development:**
- Windows 10/11 or macOS (Unity Editor compatible)
- 16GB RAM minimum recommended
- GPU with DirectX 11/Metal support
- Unity 6.3 LTS installed

**Production:**
- Steam Deck (AMD APU, 1280x800 resolution)
- PC (Windows 10/11, flexible hardware targets)
- Target: 60fps on PC, 30fps minimum on Steam Deck
- Build size target: <2GB

---

*Stack analysis: 2026-04-04*