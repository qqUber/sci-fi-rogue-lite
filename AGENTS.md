# AGENTS.md — Sci-Fi Rogue Lite
> This is the authoritative guide for AI agents working in this codebase. Follow these conventions **exactly**.

---

## 🔧 PROJECT IDENTITY
- **Game**: Sci-Fi Rogue Lite (Unity URP top-down roguelite)
- **Unity Version**: 6.5
- **Target Platforms**: Steam Deck + Windows PC
- **Architecture**: Component-based, Singleton Managers, Event-driven
- **Core Loop**: 10-20 minute runs with procedural generation, twin-stick combat
- **Active Milestone**: Phase 1-6 Complete

---

## 📋 BUILD, LINT, TEST COMMANDS

### ✅ RUN TESTS
| Command | Purpose |
|---------|---------|
| Unity Editor | `Window → General → Test Runner → Run All` |
| **Single Test CLI** | `unity-editor -batchmode -runTests -testFilter "TestName" -projectPath .` |
| Edit Mode CLI | `unity-editor -batchmode -runTests -testPlatform EditMode -projectPath .` |
| Play Mode CLI | `unity-editor -batchmode -runTests -testPlatform PlayMode -projectPath .` |
| Coverage | Add `-coverageOptions "generateHtmlReport"` to CLI commands |

### ✅ BUILD COMMANDS
1. Open Unity Editor
2. File → Build Settings
3. Select Linux x86_64 (Steam Deck) / Windows
4. Use IL2CPP scripting backend, Vulkan graphics API
5. Output directory: `Builds/`

### ✅ LINT / FORMAT
- No enforced linter. Use default C# formatting from Rider/VS Code.
- **4 spaces** indentation (no tabs)
- Line length limit: **120 characters** (soft limit)

---

## ✅ CODE STYLE CONVENTIONS

### 📥 IMPORTS ORDER
Always use this exact order at the top of files:
```csharp
// 1. UnityEngine first
using UnityEngine;
// 2. System namespace
using System.Collections.Generic;
// 3. Third party
using Steamworks;
// 4. Project namespaces (internal)
using SciFiRogueLite.Steam;
using SciFiRogueLite.Progression;
```
- No unused imports, one import per line, alphabetical within groups

### 🔤 NAMING CONVENTIONS
| Element | Convention | Example |
|---------|-----------|---------|
| Files / Classes | PascalCase | `PlayerController.cs` |
| Interfaces | PascalCase + `I` prefix | `IInputSource` |
| Serialized public fields | camelCase | `moveSpeed` |
| Private fields | camelCase + `_` prefix | `_instance` |
| Methods / Properties | PascalCase | `TakeDamage()` |
| Enums | PascalCase | `EnemyArchetype` |
| Constants | UPPER_SNAKE_CASE | `ACTION_HISTORY_LENGTH` |
| Events | PascalCase with `On` prefix | `OnHealthChanged` |

### 📏 FORMATTING
- Opening braces on **new line** (Allman style)
- One empty line between methods, regions, logical blocks
- Maximum one statement per line
- Use `#region` for logical grouping

### 🚩 ERROR HANDLING
```csharp
try
{
    SteamUserStats.SetAchievement(id);
}
catch (System.Exception e)
{
    Debug.LogError($"[ClassName] Failed operation: {e.Message}");
}
```
- Always prefix logs with `[ClassName]`
- Never swallow exceptions silently
- Always use defensive null checking

---

## 🏗️ ARCHITECTURE PATTERNS

### ✅ Singleton Managers
All global services use this **exact** pattern:
```csharp
public static SaveManager Instance { get; private set; }

private void Awake()
{
    if (Instance != null && Instance != this) { Destroy(gameObject); return; }
    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```
Existing singletons: `SaveManager`, `DialogueManager`, `WaveManager`, `PerformanceMonitor`, `AchievementSystem`

### ✅ Event Communication
Always use events for cross-system communication. **Never** call methods directly across domains:
```csharp
// Define event
public event System.Action<int, bool> OnWaveComplete;
// Fire event safely
OnWaveComplete?.Invoke(waveNumber, isEndless);
// Subscribe
waveManager.OnWaveComplete += HandleWaveComplete;
```

### ✅ MonoBehaviour Rules
- One public class per file, file name **must** match class name exactly
- Use `[SerializeField]` for private fields exposed in Inspector
- Always unsubscribe from events in `OnDestroy()`
- Never call Unity `Input` directly from game logic
- Never use `FindObjectOfType` in `Update()` loops
- Never allocate objects in `Update()` / `FixedUpdate()`

---

## 🧪 TESTING GUIDELINES
- Pure logic: NUnit unit tests in `/Tests/`
- Unity dependent code: Play Mode tests in `/Assets/Scripts/Tests/`
- Test naming: `SystemName_BehaviorUnderTest_ExpectedResult`
- Always test: WFC connectivity, save/load, wave progression, damage calculation

---

## 📝 COMMIT CONVENTIONS
Use conventional commit format:
```
feat: add laser weapon type
fix: prevent WFC dead-end generation
refactor: input abstraction layer
perf: optimize frame rate for Steam Deck
docs: update development guide
test: add achievement system unit tests
```

---

> **FINAL NOTE**: When in doubt, **copy existing patterns**. The codebase already has established conventions for every common scenario. Look at working implementations first before writing new code.
>
> This document is authoritative. All changes **must** follow the conventions documented here.
