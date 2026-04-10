# Coding Conventions

**Analysis Date:** 2026-04-09

## Naming Patterns

**Files:**
- PascalCase, must match class name exactly: `PlayerController.cs` contains `PlayerController`

**Classes:**
- PascalCase: `EnemyManager`, `WfcGenerator`, `SaveManager`

**Interfaces:**
- PascalCase with `I` prefix: `IInputSource`, `IWeapon`

**Functions/Methods:**
- PascalCase: `TakeDamage()`, `InitializeWfc()`, `GetPrefabForArchetype()`

**Variables:**
- Public serialized fields: camelCase — `moveSpeed`, `fireCooldown`
- Private fields: camelCase with `_` prefix — `_instance`, `_currentWeapon`
- Properties: PascalCase — `CurrentHealth`, `IsUnlocked`

**Types:**
- Enums: PascalCase — `EnemyArchetype`, `WaveState`
- Enum values: PascalCase — `FastWeak`, `SlowStrong`, `Inactive`

**Constants:**
- UPPER_SNAKE_CASE — `ACTION_HISTORY_LENGTH`, `MAX_WAVE_COUNT`

**Events:**
- PascalCase with `On` prefix — `OnHealthChanged`, `OnWaveComplete`

## Code Style

**Formatting:**
- Tool: No enforced linter (default C# formatting from Rider/VS Code)
- Indentation: **4 spaces** (no tabs)
- Line length: 120 characters (soft limit)
- Opening braces on **new line** (Allman style)
- One empty line between methods, regions, and logical blocks
- Maximum one statement per line
- Use `#region` / `#endregion` for logical grouping

**Linting:**
- No enforced linter

**Imports Order:**
Always use this exact order at the top of files:
1. UnityEngine (first)
2. System namespace
3. Third party (e.g., Steamworks)
4. Project namespaces (internal)

```csharp
using UnityEngine;
using System.Collections.Generic;
using Steamworks;
using SciFiRogueLite.Steam;
using SciFiRogueLite.Progression;
```
- No unused imports
- One import per line
- Alphabetical ordering within groups

## Error Handling

**Pattern:**
```csharp
try
{
    SteamUserStats.SetAchievement(id);
}
catch (System.Exception e)
{
    Debug.LogError($"[AchievementSystem] Failed to set achievement: {e.Message}");
}
```
- Always prefix log messages with `[ClassName]`
- Use `Debug.LogWarning` for recoverable issues
- Use `Debug.LogError` for failures
- Never swallow exceptions silently
- Prefer defensive null checking: `if (instance != null)`

## Logging

- Use `Debug.Log` for development only
- Use `StructuredLogger` for production logging
- Always include system name prefix: `[ClassName]`
- Color coding for performance: green (≥30 FPS), yellow (25-29), red (<25)

## Comments

- XML doc comments **required** for all public methods
- Use `/// <summary>` for public API documentation
- Inline comments only for non-obvious logic
- Do not comment obvious code
- Keep comments updated when code changes

```csharp
/// <summary>
/// Unlock an achievement by ID. Prevents duplicate unlocks.
/// </summary>
public void UnlockAchievement(string achievementId) { ... }
```

## Function Design

**Parameters:**
- Use interface types where possible for testability
- Add `[Tooltip]` attributes for Inspector-configurable parameters

**Return Values:**
- Use expression-bodied members for simple properties: `public string Name => name;`

**Size:**
- Keep methods focused and single-purpose
- Use private helper methods for complex logic

## Module Design

**Exports:**
- One public class per file
- File name must match class name exactly

**Barrel Files:**
- Not used; import via namespace

**Singleton Pattern:**
All global managers use this exact pattern:
```csharp
public class SaveManager : MonoBehaviour
{
    public static SaveManager Instance { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
}
```

**Event Communication:**
Always use events for cross-system communication:
```csharp
public event System.Action<int, bool> OnWaveComplete;

OnWaveComplete?.Invoke(waveNumber, isEndless);
```

**MonoBehaviour Rules:**
- Use `[SerializeField]` for private fields exposed in Inspector
- Use `[Header()]` and `[Tooltip()]` attributes
- Follow Unity lifecycle order: Awake → Start → Update → FixedUpdate → OnDisable → OnDestroy

---

*Convention analysis: 2026-04-09*