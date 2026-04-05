# Code Conventions

**Analysis Date:** 2026-04-05

## Code Style

- **Formatting:** Unity default C# style — Allman brace style (opening brace on new line)
- **Indentation:** 4 spaces (Unity default)
- **Quotes:** Double quotes for strings
- **Regions:** `#region` / `#endregion` used for grouping related methods (e.g., `#region Meta Save (Permanent)` in `Assets/Scripts/Progression/SaveManager.cs`)
- **Line length:** No enforced limit observed; some lines are long (e.g., `Assets/Scripts/Campaign/LevelManager.cs` line 59)

## Naming Conventions

| Type | Convention | Example |
|------|-----------|---------|
| Classes | PascalCase | `PlayerController`, `EnemyManager`, `WaveManager` |
| Interfaces | PascalCase with `I` prefix | `IInputSource` |
| Functions | PascalCase | `SpawnEnemy()`, `TakeDamage()`, `CompleteRoom()` |
| Variables | camelCase | `moveSpeed`, `currentHealth`, `lastAttackTime` |
| Private fields | `_camelCase` (inconsistent) or plain `camelCase` | `_instance` in `PerformanceMonitor.cs`, `rb` in `PlayerController.cs` |
| Constants | UPPER_SNAKE_CASE | `ACTION_HISTORY_LENGTH`, `OBSERVATION_SIZE` in `AdaptiveNNComponent.cs` |
| Enums | PascalCase | `EnemyArchetype`, `EnemyState`, `WaveState`, `DamageType` |
| Files | PascalCase | `PlayerController.cs`, `EnemyManager.cs`, `WaveManager.cs` |
| Namespaces | PascalCase, domain-scoped | `SciFiRogueLite.Combat`, `SciFiRogueLite.Progression` |
| Serialized fields | camelCase with `[SerializeField]` | `[SerializeField] private int currentWaveNumber` |

## Namespace Structure

All code uses the root namespace `SciFiRogueLite` with domain-scoped sub-namespaces:

| Namespace | Location |
|-----------|----------|
| `SciFiRogueLite.Combat` | `Assets/Scripts/Combat/` |
| `SciFiRogueLite.Progression` | `Assets/Scripts/Progression/` |
| `SciFiRogueLite.Generation` | `Assets/Scripts/Generation/` |
| `SciFiRogueLite.Campaign` | `Assets/Scripts/Campaign/` |
| `SciFiRogueLite.Waves` | `Assets/Scripts/Waves/` |
| `SciFiRogueLite.Story` | `Assets/Scripts/Story/` |
| `SciFiRogueLite.Story.Dialogue` | `Assets/Scripts/Story/Dialogue/` |
| `SciFiRogueLite.Story.NPC` | `Assets/Scripts/Story/NPC/` |
| `SciFiRogueLite.UI` | `Assets/Scripts/UI/` |
| `SciFiRogueLite.AI` | `Assets/Scripts/AI/` |
| `SciFiRogueLite.Platform` | `Assets/Scripts/Platform/` |
| `SciFiRogueLite.Performance` | `Assets/Scripts/Performance/` |
| `SciFiRogueLite.Logging` | `Assets/Scripts/Logging/` |
| `SciFiRogueLite.Accessibility` | `Assets/Scripts/Accessibility/` |
| `SciFiRogueLite.Audio` | `Assets/Scripts/Audio/` |
| `SciFiRogueLite.Crafting` | `Assets/Scripts/Crafting/` |
| `SciFiRogueLite.Bosses` | `Assets/Scripts/Bosses/` |
| `SciFiRogueLite.Steam` | `Assets/Scripts/Steam/` |
| `SciFiRogueLite.Modding` | `Assets/Scripts/Modding/` |
| `SciFiRogueLite.Networking` | `Assets/Scripts/Networking/` |

## Patterns

### Singleton Pattern (Dominant)

Nearly every manager class uses the singleton pattern with `DontDestroyOnLoad`:

```csharp
// From Assets/Scripts/Progression/ProgressionManager.cs
public static ProgressionManager Instance { get; private set; }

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
```

**29 singleton instances detected** across the codebase. This is the primary service location mechanism.

### Event-Driven Communication

Classes use C# events for decoupled communication between systems:

```csharp
// From Assets/Scripts/Campaign/LevelManager.cs
public event System.Action<int> OnLevelStarted;
public event System.Action<int> OnLevelCompleted;
public event System.Action<int> OnLevelUnlocked;

// Usage:
OnLevelStarted?.Invoke(levelNumber);
```

```csharp
// From Assets/Scripts/Waves/WaveManager.cs
public event System.Action<int> OnWaveStarted;
public event System.Action<int> OnWaveCompleted;
public event System.Action OnLevelCompleted;
```

```csharp
// From Assets/Scripts/Combat/HitDetection.cs
public event System.Action<float, float> OnHealthChanged;
public event System.Action OnDeath;
```

**Pattern:** Events use null-conditional invocation (`?.Invoke()`). Event handlers are subscribed/unsubscribed in `OnDestroy` where applicable.

### Input Abstraction

Platform-specific input is abstracted behind an interface:

```csharp
// From Assets/Scripts/Combat/InputMapper.cs
public interface IInputSource
{
    Vector2 GetMove();
    Vector2 GetAim();
    bool GetAttack();
    bool GetDash();
}
```

Two implementations: `PCInput` and `DeckInput`, with `InputMapper` auto-detecting which to use.

### State Machine (Enemy AI)

Simple enum-based state machine for enemy behavior:

```csharp
// From Assets/Scripts/Combat/EnemyManager.cs
public enum EnemyState { Idle, Chase, Attack, Stunned, Dead }

private void Update()
{
    switch (currentState)
    {
        case EnemyState.Idle: UpdateIdle(distanceToPlayer); break;
        case EnemyState.Chase: UpdateChase(distanceToPlayer); break;
        case EnemyState.Attack: UpdateAttack(distanceToPlayer); break;
    }
}
```

### Serialization

Two approaches for exposing fields in Unity Inspector:

1. **Public fields** (most common) — directly visible in Inspector:
   ```csharp
   public float moveSpeed = 5f;
   public int maxEnemies = 20;
   ```

2. **`[SerializeField] private`** — for fields that should be inspector-visible but not publicly accessible:
   ```csharp
   // From Assets/Scripts/Waves/WaveManager.cs
   [SerializeField] private int currentWaveNumber = 0;
   [SerializeField] private WaveState currentState = WaveState.Idle;
   ```

### Data Classes

Serializable data classes use `[System.Serializable]` attribute:

```csharp
// From Assets/Scripts/Progression/ProgressionManager.cs
[System.Serializable]
public class RunProgression
{
    public int runNumber;
    public int zoneIndex;
    public float currentHealth;
    // ...
}
```

### Error Handling

**Pattern:** Guard clauses with early returns, try-catch for I/O operations:

```csharp
// Guard clause — from Assets/Scripts/Combat/PlayerController.cs
public void Attack()
{
    if (weapons == null || weapons.Length == 0) return;
    if (currentWeapon >= weapons.Length) return;
    weapons[currentWeapon].Fire(transform, aimInput);
}
```

```csharp
// Try-catch for file I/O — from Assets/Scripts/Progression/SaveManager.cs
try
{
    File.WriteAllText(path, json);
    Debug.Log($"[SaveManager] Meta saved to {path}");
}
catch (System.Exception e)
{
    Debug.LogError($"[SaveManager] Failed to save meta: {e.Message}");
}
```

### Logging

**StructuredLogger** (`Assets/Scripts/Logging/StructuredLogger.cs`) provides a centralized logging facade:

```csharp
public static void Log(LogLevel level, string message, object context = null)
{
    string timestamp = System.DateTime.UtcNow.ToString("o");
    string logMessage = $"[{timestamp}] [{level}] {message}";
    if (context != null)
    {
        logMessage += $" | Context: {JsonUtility.ToJson(context)}";
    }
    // ...
}
```

**However**, most code uses raw `Debug.Log` / `Debug.LogWarning` / `Debug.LogError` directly instead of the structured logger. The structured logger is defined but rarely used.

### Coroutines for Timed Operations

Coroutines used for visual effects, invincibility frames, and timed delays:

```csharp
// From Assets/Scripts/Combat/HitDetection.cs
private IEnumerator HitFlash()
{
    if (spriteRenderer == null) yield break;
    spriteRenderer.color = Color.white;
    yield return new WaitForSeconds(hitFlashDuration);
    spriteRenderer.color = originalColor;
}
```

### Component Initialization Pattern

`Initialize()` methods are preferred over constructor logic for MonoBehaviour-derived classes:

```csharp
// From Assets/Scripts/Combat/WeaponSystem.cs
public virtual void Initialize(Transform player)
{
    playerTransform = player;
}
```

```csharp
// From Assets/Scripts/Combat/EnemyManager.cs
public void Initialize(EnemyArchetype arch, Transform player)
{
    archetype = arch;
    target = player;
    // Configure based on archetype...
}
```

### `[Header]` and `[Tooltip]` Attributes

Unity Inspector organization using `[Header("Category")]` and `[Tooltip("Description")]`:

```csharp
// From Assets/Scripts/Combat/PlayerController.cs
[Header("Movement")]
[Tooltip("Base movement speed in units/second")]
public float moveSpeed = 5f;

[Header("Combat")]
[Tooltip("Available weapons the player can use")]
public Weapon[] weapons;
```

## Anti-Patterns to Avoid

- **`FindObjectOfType` overuse** — 14 instances across the codebase. Used for service location instead of dependency injection or direct references. Examples: `Assets/Scripts/Combat/HitDetection.cs` line 162, `Assets/Scripts/Combat/EnemyManager.cs` line 369, `Assets/Scripts/Progression/CurrencySystem.cs` lines 48/89.
- **Singleton proliferation** — 29 singleton managers create tight coupling and make testing difficult.
- **Early returns with `null`** — 28 instances of `return null` used as error signaling, which can silently propagate nulls.
- **Hardcoded values** — Some values are hardcoded inline (e.g., `Assets/Scripts/Campaign/LevelManager.cs` line 29: `SECRET_SALT = "SFRG_LVL_2026"`).
- **Inconsistent private field naming** — Some files use `_camelCase` (`PerformanceMonitor.cs`), others use plain `camelCase` (`PlayerController.cs`).
- **TODO comments** — 8 TODO items left in production code, indicating incomplete features.
- **Duplicate `UIDescaler`** — Two files exist: `Assets/Scripts/UI/UIDescaler.cs` and `Assets/Scripts/UIDescaler.cs` (root-level duplicate).
- **Duplicate `NPCManager`** — Two files exist: `Assets/Scripts/AI/NPCManager.cs` and `Scripts/AI/NPCManager.cs` (outside Assets).

## Code Review Checklist

- [ ] All manager classes follow singleton pattern with duplicate destruction guard
- [ ] Events use null-conditional invocation (`?.Invoke()`)
- [ ] Public fields have `[Header]` and `[Tooltip]` attributes for Inspector clarity
- [ ] Serializable data classes use `[System.Serializable]` attribute
- [ ] File I/O operations are wrapped in try-catch blocks
- [ ] Namespaces follow `SciFiRogueLite.Domain` convention
- [ ] MonoBehaviour classes use `Initialize()` pattern instead of constructor logic
- [ ] Coroutines are used for timed visual effects and delays
- [ ] Input is abstracted through `IInputSource` interface
- [ ] No hardcoded magic numbers (use named constants or serialized fields)

---

*Convention analysis: 2026-04-05*
