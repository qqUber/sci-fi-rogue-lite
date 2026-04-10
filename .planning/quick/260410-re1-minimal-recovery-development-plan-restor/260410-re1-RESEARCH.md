# Quick Task 260410-re1: Minimal Recovery & Development Plan - Restore working scene and basic game objects - Research

**Researched:** 2026-04-10
**Domain:** Unity 6 scene recovery, twin-stick shooter setup, prototype bootstrapping
**Confidence:** HIGH

## Summary

This task focuses on restoring a working Unity scene for a sci-fi twin-stick roguelite prototype. The codebase has all scripts compiled and passing Unity 6 compatibility checks, but the scene setup is incomplete. Prefabs exist for Player, Enemies (FastWeak, SlowStrong, Ranged), Projectiles, and VFX. Two scenes exist: `Main.unity` and `Prototype_Main.unity`. The existing GSD Tools menu provides `PrototypeSceneSetup.cs` for automated scene configuration.

**Primary recommendation:** Run existing GSD Tools → Setup Prototype Scene, verify prefabs are assigned to managers, test basic movement and combat loop.

<user_constraints>
## User Constraints (from CONTEXT.md)

### Locked Decisions
- Twin-stick shooter controls: Left stick moves, right stick aims
- Full twin-stick controls for authentic roguelite feel
- Simple chase AI: Move toward player, attack when in range
- Minimal AI for testing core mechanics
- Single test arena for initial testing
- Flat arena for testing core mechanics - fastest to implement

### Claude's Discretion
- Specific weapon implementation details
- Enemy spawn patterns and wave logic
- HUD layout and styling
- Camera setup specifics

### Deferred Ideas (OUT OF SCOPE)
- None specified
</user_constraints>

## Standard Stack

### Core Components
| Component | Purpose | Location | Status |
|-----------|---------|----------|--------|
| PlayerController | Movement + aim + attack | `Assets/Scripts/Combat/PlayerController.cs` | ✅ Ready |
| EnemyAI | Chase + attack state machine | `Assets/Scripts/Combat/EnemyManager.cs` | ✅ Ready |
| InputMapper | PC/Deck input abstraction | `Assets/Scripts/Combat/InputMapper.cs` | ✅ Ready |
| EnemyManager | Spawn + archetype config | `Assets/Scripts/Combat/EnemyManager.cs` | ✅ Ready |
| WaveManager | Wave progression | `Assets/Scripts/Waves/WaveManager.cs` | ✅ Ready |

### Existing Prefabs [VERIFIED: glob search]
- **Player**: `Assets/Prefabs/Characters/Player.prefab`
- **Enemies**: FastWeak, SlowStrong, Ranged (both with and without "Enemy" suffix)
- **Projectiles**: PlayerProjectile, EnemyProjectile
- **VFX**: HitEffect, ExplosionEffect, StatusEffect
- **UI**: DamageNumber, TutorialHint
- **Weapons**: BasicBlaster

### Editor Tools [VERIFIED: file read]
- `GSD Tools > Setup Prototype Scene` - Creates GlobalManagers container with singletons
- `Tools > Generate Placeholders` - Creates placeholder sprites + URP material

## Architecture Patterns

### Singleton Managers (AGENTS.md § Singleton Managers)
All global services use this exact pattern:
```csharp
public static SaveManager Instance { get; private set; }
private void Awake()
{
    if (Instance != null && Instance != this) { Destroy(gameObject); return; }
    Instance = this;
    DontDestroyOnLoad(gameObject);
}
```
**Existing singletons**: SaveManager, DialogueManager, WaveManager, PerformanceMonitor, AchievementSystem, PlayerCharacter

### Input Abstraction (PlayerController.cs)
- `IInputSource` interface: GetMove(), GetAim(), GetAttack(), GetDash()
- `PCInput`: WASD + mouse + left-click (uses legacy Input Manager)
- `DeckInput`: Dual-stick with dead zone handling
- `InputMapper`: Auto-detects and switches between PC/Deck

### Event Communication (AGENTS.md § Event Communication)
**Never call methods directly across domains.** Use events:
```csharp
public event System.Action<int, bool> OnWaveComplete;
OnWaveComplete?.Invoke(waveNumber, isEndless);
```

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Scene setup | Manual GameObject creation | `GSD Tools > Setup Prototype Scene` | Automates singleton hierarchy |
| Placeholder sprites | Custom texture generation | `Tools > Generate Placeholders` | Already creates 32×32 circles with correct import settings |
| Input handling | Direct `Input.GetKey` calls | `IInputSource` via `InputMapper` | Supports PC + Deck with aim assist |
| Enemy spawning | Custom spawn logic | `EnemyManager.SpawnEnemyRandom()` | Handles archetype selection, maxEnemies, spawn distances |

## Common Pitfalls

### Pitfall 1: Missing Tag Definition
**What goes wrong:** `GameObject.FindGameObjectWithTag("Player")` throws `UnityException` if tag not defined.
**Why it happens:** Early bootstrap scenes may not have tags imported.
**How to avoid:** Code already has defensive try-catch (EnemyManager.cs:70-77, InputMapper.cs:76-84). Ensure Player prefab has "Player" tag assigned.

### Pitfall 2: Prefab Reference Not Assigned
**What goes wrong:** EnemyManager.fastWeakPrefab is null → no enemies spawn.
**Why it happens:** Prefabs exist but aren't wired to managers in Inspector.
**How to avoid:** After running `Setup Prototype Scene`, manually assign:
- EnemyManager: fastWeakPrefab, slowStrongPrefab, rangedPrefab
- WaveSpawner: waveConfig reference
- PlayerController: weapons array

### Pitfall 3: Rigidbody2D Linear Velocity
**What goes wrong:** Using deprecated `rb.velocity` in Unity 6.
**Why it happens:** Unity 6 API changes.
**How to avoid:** Code already uses `rb.linearVelocity` (PlayerController.cs:108, EnemyAI.cs:107, 399, 417). [VERIFIED]

### Pitfall 4: FindObjectOfType Deprecation
**What goes wrong:** `FindObjectOfType<T>()` deprecated in Unity 6.
**Why it happens:** Unity 6 prefers `FindAnyObjectByType<T>()` or `FindObjectsByType<T>()`.
**How to avoid:** Codebase already updated (STATE.md confirms 67+ files fixed). [VERIFIED]

### Pitfall 5: Steamworks.NET Compilation Errors
**What goes wrong:** Steamworks.NET shows errors in console.
**Why it happens:** Steamworks only compiles on desktop platforms (Windows/macOS/Linux), not in batch mode or certain build targets.
**How to avoid:** Expected behavior. Errors are cosmetic - only affects Steam integration. Can be ignored for prototype testing.

## Integration Points

### PlayerController → InputMapper
PlayerController expects `inputSource` field. If null, defaults to `new PCInput()`. Wire via Inspector or let auto-init.

### PlayerController → AimAssist
Optional aim assist for gamepad. Auto-finds via `AimAssist.Instance` or `FindAnyObjectByType`. If missing, uses raw aim input.

### EnemyManager → WaveManager
WaveManager calls `EnemyManager.SpawnEnemyRandom(archetype)` during wave progression. Ensure both exist in scene.

### EnemyAI → TelegraphIndicator
Ranged enemies show telegraph before attacking. Telegraph prefab must be assigned in EnemyData or instantiated at runtime.

## Environment Availability

| Dependency | Required By | Available | Version | Fallback |
|------------|------------|-----------|---------|----------|
| Unity Editor 6.5 | Scene testing, prefab inspection | Manual | 6.5 LTS | — |
| Input System package | IInputSource (optional) | ✅ | 1.19.0 | Legacy Input fallback in PCInput |
| TextMesh Pro | UI rendering | ✅ | Updated 2026-04-10 | — |
| 2D Space Kit | Placeholder assets | ✅ | 336 files | — |

**Missing dependencies:** None blocking. Steamworks.NET errors expected (desktop-only).

## Validation Architecture

**Test infrastructure:** NUnit tests in `Tests/` directory. Play Mode tests in `Assets/Scripts/Tests/`.

**Quick validation commands:**
1. Unity Editor → Window → General → Test Runner → Run All
2. Play Mode: `unity-editor -batchmode -runTests -testPlatform PlayMode -projectPath .`

**Manual verification steps:**
1. Open `Prototype_Main.unity` scene
2. Run `GSD Tools > Setup Prototype Scene`
3. Assign prefabs to EnemyManager in Inspector
4. Enter Play Mode
5. Verify: Player moves with WASD, aims with mouse, shoots with left-click
6. Verify: Enemies spawn and chase player

## Open Questions

1. **Scene Selection**: Use `Main.unity` or `Prototype_Main.unity`?
   - Recommendation: Start with `Prototype_Main.unity` (created by PrototypeSceneSetup tool)

2. **Weapon Configuration**: BasicBlaster prefab exists but weapon stats not configured?
   - Recommendation: Use default WeaponSystem parameters, tune after basic loop works

3. **Wave Configuration**: WaveConfig ScriptableObject created by PrototypeConfigCreator?
   - Recommendation: Run `GSD Tools > Create Prototype Configs` if missing

## Sources

### Primary (HIGH confidence)
- File reads: PlayerController.cs, EnemyManager.cs, InputMapper.cs, PlayerCharacter.cs, PrototypeSceneSetup.cs, PlaceholderGenerator.cs
- Glob searches: Prefab locations, scene files
- AGENTS.md - Project conventions

### Secondary (MEDIUM confidence)
- STATE.md - Compilation status, Unity 6 API fixes
- PROJECT.md - Project goals and success criteria

### Tertiary (LOW confidence)
- None

## Metadata

**Confidence breakdown:**
- Existing code structure: HIGH (verified via file reads)
- Prefab availability: HIGH (verified via glob)
- Architecture patterns: HIGH (documented in AGENTS.md, verified in code)
- Pitfalls: HIGH (STATE.md confirms API fixes complete)

**Research date:** 2026-04-10
**Valid until:** Stable - Unity 6 LTS, architecture unlikely to change
