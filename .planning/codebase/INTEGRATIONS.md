# External Integrations

**Analysis Date:** 2026-04-04

## APIs & External Services

**[AI/ML Services]:**
- Unity ML-Agents - Reinforcement learning framework for AI behavior training
  - SDK/Client: ML-Agents Python package (mlagents)
  - Auth: None required (local training)
- PyTorch - Deep learning framework for training neural networks
  - SDK/Client: torch Python package
  - Auth: None required (local computation)
- LangChain 0.3+ - Agent orchestration for NPC decision-making
  - SDK/Client: langchain Python package
  - Auth: None required (local LLM inference or API keys for external LLMs)
- ONNX Runtime - Enables inference of trained models in Unity
  - SDK/Client: ONNX Runtime Unity package
  - Auth: None required (local inference)

## Data Storage

**Databases:**
- PlayerPrefs / Serialization - Local player data storage
  - Connection: Built-in Unity PlayerPrefs and custom binary/json serialization
  - Client: Custom SaveManager (Assets/Scripts/Progression/SaveManager.cs)
- File System - Asset bundles, procedural generation caches
  - Connection: Local filesystem access
  - Client: Procedural generation systems, asset loading

**File Storage:**
- Local filesystem only - Procedural level caching, save files, asset bundles

**Caching:**
- Procedural generation cache - Generated level layouts stored temporarily
- Asset bundle cache - Loaded assets stored in memory
- ML model cache - Trained AI models stored for quick inference

## Authentication & Identity

**Auth Provider:**
- None - No external authentication required for v1
  - Implementation: All data stored locally, no online services

## Monitoring & Observability

**Error Tracking:**
- Unity Console - Built-in error logging and exception reporting
- Custom logging - Debug.Log calls throughout codebase (seen in PlayerController.cs)

**Logs:**
- Unity Editor Console - Primary logging during development
- Build logs - Runtime logging in standalone builds
- ML training logs - Python console output during AI training sessions

## CI/CD & Deployment

**Hosting:**
- Steam Deck + PC - Target platforms (Steam via Steamworks implied)

**CI Pipeline:**
- Jenkins - Continuous integration for automated builds
- Docker - Containerized build environments for consistency across agents
- Unity Batch Mode - Command-line build execution for headless CI

## Environment Configuration

**Required env vars:**
- None detected for core game functionality
- Python virtual environment paths (for ML components)
- Unity license activation (CI/CD agents)

**Secrets location:**
- Not applicable - No API keys or secrets required for v1 scope
- ML training uses local data only
- Any future external LLM integration would use environment variables

## Webhooks & Callbacks

**Incoming:**
- None - No incoming webhooks planned for v1

**Outgoing:**
- None - No outgoing webhooks planned for v1
- Future potential: Telemetry reporting, update checking, cloud saves

---

*Integration audit: 2026-04-04*