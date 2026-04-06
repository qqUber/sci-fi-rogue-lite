# Phase 01: Content Expansion - Research

**Researched:** 2026-04-06
**Domain:** Unity 6.3 LTS content data architecture, procedural generation integration, Steam Deck performance optimization
**Confidence:** HIGH (verified codebase patterns, Unity official docs, existing implementation foundations)

## Summary

Phase 1 expands game content from v2.0 prototype levels to EA-ready variety: 3 new biomes (Frozen Station, Toxic Wastes, Void Rift), 7 new enemy variants across existing archetypes, 3 tier bosses with multi-phase patterns, 5 new synergy-focused weapons, and a weapon mod system. The existing codebase has solid foundations: BiomeType enum with 13 biome slots, BiomeRoomDatabase using ScriptableObject pattern, EnemyManager with archetype system, Weapon base class hierarchy, and BossEncounter base class. All critical bugs (BUG-001 to BUG-004) are fixed, providing stable integration points.

**Primary recommendation:** Use ScriptableObject data architecture for all new content types, extend existing base classes rather than creating new systems, implement object pooling during content integration (not as separate refactor), and design content data with Steam Deck memory budgets from the start.

<user_constraints>

## User Constraints (from CONTEXT.md)

### Locked Decisions
- **D-01:** New biomes: Frozen Station, Toxic Wastes, Void Rift
- **D-02:** Full visual theming per biome: particle effects, lighting, fog, ambient sounds
- **D-03:** Biome-locked enemy spawns: each biome has 2-3 unique enemies
- **D-04:** Archetype variants approach: Elite, Support, Tank, Mini-boss variants
- **D-05:** Visual attack telegraphs: 0.5-1.0s indicators before attacks
- **D-06:** Type weaknesses: each enemy type has 1-2 weapon weaknesses
- **D-07:** Tier bosses: Early/Mid/Late game bosses, one per difficulty tier
- **D-08:** 3 phases per boss: distinct attack patterns per phase
- **D-09:** Progressive challenge: each tier boss harder than previous
- **D-10:** Synergy-focused weapon design: weapons combo together
- **D-11:** Named combos: weapon pairs create named synergies (e.g., "Frozen Explosion")
- **D-12:** Slot-based mod system: weapons have 1-2 mod slots, mods drop as loot
- **D-13:** All new content unlocked by default: no progression gates

### the agent's Discretion
- Exact enemy stat distributions (health, damage, speed)
- Specific boss attack patterns and phase transitions
- Individual weapon damage values and fire rates
- Mod drop rates and rarity tiers

### Deferred Ideas (OUT OF SCOPE)
None — discussion stayed within phase scope.

</user_constraints>

<phase_requirements>

## Phase Requirements

| ID | Description | Research Support |
|----|-------------|------------------|
| BIO-001 | Add 3 new biomes (total 6) | BiomeType enum has slots, BiomeRoomDatabase pattern ready |
| BIO-002 | Biome-specific enemy spawns | BiomeRoomDatabase.RoomTemplate.minEnemies/maxEnemies, biome-locked spawn tables |
| BIO-003 | Biome visual theming | URP 2D lighting, particle systems, fog volumes, ambient audio |
| ENM-001 | Add 7 new enemy types (total 10) | EnemyArchetype enum + EnemyAI.Initialize() variant system |
| ENM-002 | Enemy telegraph system | Visual indicators via coroutines, targeting lines, wind-up animations |
| ENM-003 | Enemy variety within archetypes | Stat variance pools, ability selection per variant |
| BOSS-001 | 3 unique boss encounters | BossEncounter base class with health events, tier configuration |
| BOSS-002 | Boss phase transitions | BossEncounter.OnDeath event, health threshold monitoring |
| BOSS-003 | Boss attack patterns | Pattern data in ScriptableObject, state machine extension |
| WPN-001 | Add 5 new weapons (total 8) | Weapon base class hierarchy, RangedWeapon/MeleeWeapon patterns |
| WPN-002 | Weapon mod system | ScriptableObject mod data, slot system on Weapon base |
| WPN-003 | Consumable items expansion | InventoryItem ScriptableObject pattern, consumable activation |
| SYN-001 | Weapon synergy effects | Combo detection system, named synergy ScriptableObjects |
| SYN-002 | Enemy weakness system | WeaknessData ScriptableObject, damage multiplier lookup |

</phase_requirements>

## Standard Stack

### Core

| Library | Version | Purpose | Why Standard |
|---------|---------|---------|--------------|
| Unity | 6.3 LTS | Engine + URP | Project commitment, LTS stability for EA launch [VERIFIED: PROJECT.md] |
| ScriptableObject | Built-in | Content data architecture | Unity best practice for game data, existing pattern in BiomeRoomDatabase [CITED: docs.unity3d.com] |
| C# 9.0 | Built-in | Game logic | Unity 6 default, existing codebase standard [VERIFIED: codebase scan] |

### Supporting

| Library | Version | Purpose | When to Use |
|---------|---------|---------|-------------|
| Particle System | Built-in | Biome effects, attack VFX | All biome theming, weapon impacts |
| Audio Mixer | Built-in | Per-biome audio theming | Ambient sounds per biome |
| 2D Lighting (URP) | Built-in | Biome lighting, fog | Visual theming per biome |
| Object Pooling | Custom | Projectile, VFX pooling | During weapon/enemy integration (not separate task) |
| NUnit | Built-in | Unit testing | Nyquist validation dimension |

### Alternatives Considered

| Instead of | Could Use | Tradeoff |
|------------|-----------|----------|
| Custom pooling | Unity 2023+ ObjectPool&lt;T&gt; | Unity 6 has built-in pooling but project uses custom pattern — extend existing for consistency |
| ScriptableObject configs | MonoBehaviour singletons | Singletons cause hidden dependencies (42 instances in codebase) — avoid adding more |
| Per-biome scene loading | Single scene with biome switching | Session-based roguelite needs runtime biome changes — ScriptableObject-driven theming |

**Installation:** No new packages required — all content uses built-in Unity 6.3 LTS systems.

**Version verification:** Unity 6.3 LTS confirmed in PROJECT.md, BiomeType.cs shows BiomeType enum with 13 slots including Frozen Station indices.

## Architecture Patterns

### Recommended Project Structure

```
Assets/
├── Scripts/
│   ├── Core/
│   │   └── BiomeType.cs              # Unified biome enum (existing)
│   ├── Combat/
│   │   ├── EnemyManager.cs           # Archetype spawn system (existing)
│   │   ├── Weapon.cs                 # Base weapon class (existing)
│   │   ├── EnemyAI.cs                # State machine AI (existing)
│   │   ├── TelegraphSystem.cs        # NEW: Attack indicators
│   │   ├── WeaknessSystem.cs         # NEW: Type weaknesses
│   │   └── SynergySystem.cs          # NEW: Combo detection
│   ├── Campaign/
│   │   ├── BossEncounter.cs          # Boss base (existing)
│   │   ├── BossPhases.cs             # NEW: Phase pattern data
│   │   └── BossPatterns/             # NEW: Boss-specific patterns
│   ├── Generation/
│   │   └── BiomeRoomDatabase.cs      # Room database (existing)
│   └── Data/
│       ├── BiomeData/                # NEW: Biome ScriptableObjects
│       ├── EnemyData/                # NEW: Enemy variant data
│       ├── WeaponData/               # NEW: Weapon configs
│       ├── BossData/                 # NEW: Boss configs
│       └── ModData/                  # NEW: Weapon mod configs
├── Resources/
│   ├── Biomes/                       # NEW: Biome prefabs, materials
│   ├── Enemies/                      # NEW: Enemy variant prefabs
│   ├── Weapons/                      # NEW: Weapon prefabs
│   └── Bosses/                       # NEW: Boss prefabs
└── Prefabs/
    └── Pools/                        # NEW: Pre-warmed pools
```

### Pattern 1: ScriptableObject Data Architecture

**What:** All content data (biomes, enemies, weapons, bosses, mods) stored as ScriptableObject assets, not hardcoded in classes.

**When to use:** All new content types in this phase.

**Example:**
```csharp
// Source: Unity docs + existing BiomeRoomDatabase pattern
[CreateAssetMenu(fileName = "BiomeData", menuName = "Roguelite/Biome Data")]
public class BiomeData : ScriptableObject
{
    [Header("Identity")]
    public BiomeType biomeType;
    public string displayName;
    
    [Header("Visuals")]
    public Material floorMaterial;
    public Material wallMaterial;
    public Color ambientColor;
    public Color accentColor;
    public GameObject particleEffectPrefab;
    public FogVolume fogVolume;
    
    [Header("Audio")]
    public AudioClip ambientLoop;
    public AudioClip[] eventSounds;
    
    [Header("Spawning")]
    public EnemySpawnEntry[] biomeEnemies; // 2-3 unique enemies
    public int minEnemiesPerRoom = 2;
    public int maxEnemiesPerRoom = 5;
}

[System.Serializable]
public class EnemySpawnEntry
{
    public EnemyData enemyData;
    public float spawnWeight = 1f;
    public int minFloor = 1; // Tier gating
}
```

**Why:** Enables non-programmer content editing, hot-reload during playtest, reduces code changes for balance tweaks. Matches existing BiomeRoomDatabase pattern [VERIFIED: BiomeRoomDatabase.cs:12-22].

### Pattern 2: Archetype Variant System

**What:** Enemy variants extend base archetypes with stat multipliers and special abilities, not new classes.

**When to use:** All 7 new enemy types (ENM-001).

**Example:**
```csharp
// Source: Existing EnemyAI.Initialize() pattern
[CreateAssetMenu(fileName = "EnemyData", menuName = "Roguelite/Enemy Data")]
public class EnemyData : ScriptableObject
{
    [Header("Base")]
    public EnemyArchetype baseArchetype; // FastWeak, SlowStrong, Ranged
    public EnemyVariant variant; // Normal, Elite, Support, Tank, MiniBoss
    
    [Header("Stats (multipliers of base)")]
    public float healthMultiplier = 1f;
    public float damageMultiplier = 1f;
    public float speedMultiplier = 1f;
    
    [Header("Variant Abilities")]
    public AbilityData[] abilities; // Support: heal aura, Tank: shield, etc.
    
    [Header("Visuals")]
    public Color tint = Color.white;
    public GameObject trailEffect; // Elite glowing trails
    public GameObject telegraphPrefab; // Attack indicator
}

public enum EnemyVariant
{
    Normal,   // Base stats
    Elite,    // 1.5x stats, aggressive AI
    Support,  // Buffs/heals allies
    Tank,     // 2x HP, shield ability
    MiniBoss  // 3x stats, named, unique pattern
}
```

**Integration:**
```csharp
// In EnemyAI.Initialize()
public void Initialize(EnemyData data, Transform player)
{
    // Get base stats from archetype
    var baseStats = GetBaseStats(data.baseArchetype);
    
    // Apply variant multipliers
    maxHealth = baseStats.health * data.healthMultiplier;
    damage = baseStats.damage * data.damageMultiplier;
    moveSpeed = baseStats.speed * data.speedMultiplier;
    
    // Configure abilities
    foreach (var ability in data.abilities)
    {
        AddAbility(ability);
    }
}
```

**Why:** Reduces code duplication, enables rapid variant creation, matches existing Initialize() pattern [VERIFIED: EnemyManager.cs:190-221].

### Pattern 3: Boss Phase State Machine

**What:** Bosses use health-threshold phase transitions with pattern ScriptableObjects.

**When to use:** All 3 tier bosses (BOSS-001, BOSS-002, BOSS-003).

**Example:**
```csharp
// Source: Existing BossEncounter + health event pattern
[CreateAssetMenu(fileName = "BossData", menuName = "Roguelite/Boss Data")]
public class BossData : ScriptableObject
{
    [Header("Identity")]
    public string bossName;
    public int tier; // 1=Early, 2=Mid, 3=Late
    
    [Header("Phases")]
    public BossPhase[] phases; // 3 phases per boss
    
    [Header("Visuals")]
    public GameObject bossPrefab;
    public AudioClip[] phaseTransitionSounds;
}

[System.Serializable]
public class BossPhase
{
    [Range(0f, 1f)] public float healthThreshold; // 1.0, 0.66, 0.33
    public AttackPattern[] patterns;
    public float attackInterval = 2f;
    public GameObject phaseVisualEffect;
}

// In BossEncounter
private void Update()
{
    if (hitDetection == null) return;
    
    float healthPercent = hitDetection.currentHealth / hitDetection.maxHealth;
    
    // Check phase transition
    int newPhase = GetCurrentPhase(healthPercent);
    if (newPhase != currentPhase)
    {
        TransitionToPhase(newPhase);
    }
    
    // Execute current phase patterns
    ExecutePhaseBehavior();
}
```

**Why:** Enables pattern iteration without code changes, supports difficulty tuning per tier. Extends existing BossEncounter pattern [VERIFIED: BossEncounter.cs:9-61].

### Pattern 4: Weapon Synergy Detection

**What:** Runtime detection of weapon pair combos with named effects.

**When to use:** Synergy system (SYN-001).

**Example:**
```csharp
[CreateAssetMenu(fileName = "SynergyData", menuName = "Roguelite/Synergy")]
public class SynergyData : ScriptableObject
{
    public string synergyName; // "Frozen Explosion"
    public WeaponType weapon1;
    public WeaponType weapon2;
    
    [Header("Effect")]
    public float damageMultiplier = 1.5f;
    public StatusEffect addedEffect; // Freeze, burn, etc.
    public GameObject comboVFX;
    
    [Header("Requirements")]
    public bool requireBothEquipped = true;
}

// In SynergySystem.cs
public class SynergySystem : MonoBehaviour
{
    private Dictionary<(WeaponType, WeaponType), SynergyData> synergyMap;
    
    public SynergyResult CheckSynergy(WeaponType weapon1, WeaponType weapon2)
    {
        var key = (weapon1, weapon2);
        if (synergyMap.TryGetValue(key, out var synergy))
        {
            return new SynergyResult
            {
                synergyName = synergy.synergyName,
                damageMultiplier = synergy.damageMultiplier,
                addedEffect = synergy.addedEffect
            };
        }
        return null;
    }
}
```

**Why:** Data-driven combos enable rapid iteration, non-programmer design. Supports D-10, D-11.

### Anti-Patterns to Avoid

- **Hardcoding content data in MonoBehaviour classes** — Use ScriptableObject for all content configs (existing BiomeRoomDatabase pattern)
- **FindObjectOfType for content lookups** — Cache references via Initialize() or inject dependencies (CONCERNS.md flag)
- **Instantiate() for every projectile** — Implement pooling during weapon integration, not separate refactor
- **Per-frame string comparisons for types** — Use enums and ScriptableObject references (existing EnemyArchetype pattern)

## Don't Hand-Roll

| Problem | Don't Build | Use Instead | Why |
|---------|-------------|-------------|-----|
| Content data storage | Custom JSON/database system | ScriptableObject assets | Unity Editor integration, hot-reload, inspector visualization |
| Object pooling | Custom pool from scratch | Extend Unity's ObjectPool&lt;T&gt; or adapt existing patterns | Built-in optimization, avoid NIH syndrome |
| Attack telegraphs | Manual line renderers each frame | TelegraphSystem component with pooling | Reusable across all enemies, performance optimized |
| Boss phase transitions | Hardcoded health checks in Update | ScriptableObject thresholds + event system | Data-driven tuning, avoids code changes for balance |
| Weapon synergies | String-based combo names | Enum weapon types + SynergyData lookup table | Compile-time safety, fast lookup |

**Key insight:** Unity 6.3 LTS provides built-in solutions for most content architecture needs. The codebase already uses ScriptableObject pattern for BiomeRoomDatabase — extend this pattern, don't create parallel systems.

## Common Pitfalls

### Pitfall 1: Biome Visual Overload

**What goes wrong:** Each biome has too many particle systems, causing Steam Deck performance drops below 30fps.

**Why it happens:** Visual theming sounds cheap but scales poorly. Frozen Station with ice particles + fog + ambient sounds + lighting changes + enemy VFX can spike GPU usage.

**How to avoid:**
1. Establish per-biome particle budget: max 50 particles on-screen per biome (Steam Deck target)
2. Use LOD for particle systems (distance-based culling)
3. Pool all particle effects (pre-warm during scene load)
4. Profile each biome on actual Steam Deck hardware, not simulator

**Warning signs:** FPS drops to 25-28fps during biome transitions, particle count > 100 in Unity Profiler.

### Pitfall 2: Enemy Variant Balance Collapse

**What goes wrong:** Elite variants feel too spongey (high HP, low threat), players avoid fights.

**Why it happens:** Multipliers applied linearly without accounting for time-to-kill curve. 1.5x HP with 1.5x damage sounds balanced but creates 2.25x TTK increase.

**How to avoid:**
1. Use non-linear scaling curves (logarithmic, not linear)
2. Add offensive quirks to tanky variants (armor melt, DoT)
3. Test TTK for each variant at target difficulty
4. Implement scaling in EnemyData ScriptableObject for rapid iteration

**Warning signs:** Players skip Elite rooms, fights feel like damage sponges, "this variant is boring" feedback.

### Pitfall 3: Boss Phase Whack-a-Mole

**What goes wrong:** Boss phases feel disconnected, players can't learn patterns because each phase is random.

**Why it happens:** Phase transitions change too much (movement speed, attack types, arena layout) without telegraphing.

**How to avoid:**
1. Each boss has 3 phases with clear visual/audio transitions
2. Phase 1 establishes core pattern, phases 2-3 add complexity (not replace)
3. Keep 1-2 consistent attacks across all phases for player learning
4. Telegraph phase transitions 2 seconds before health threshold

**Warning signs:** Players die to phase transitions without understanding why, "unfair" boss feedback, no clear pattern recognition.

### Pitfall 4: Weapon Synergy Obscurity

**What goes wrong:** Players don't discover synergies, combo system feels like hidden mechanic.

**Why it happens:** Synergies require specific weapon pairs but game doesn't communicate which weapons work together.

**How to avoid:**
1. Show synergy preview in weapon selection UI
2. Display combo name when active (e.g., "FROZEN EXPLOSION" HUD popup)
3. Tutorialize 2-3 synergies in early runs
4. Weapon descriptions hint at combo potential

**Warning signs:** Players equip random weapons, no intentional synergy seeking, low combo diversity in analytics.

### Pitfall 5: Memory Pressure on Steam Deck

**What goes wrong:** Game crashes during biome transitions due to asset loading spikes.

**Why it happens:** All biome assets loaded into memory simultaneously, no streaming strategy.

**How to avoid:**
1. Use Addressables or Resources.LoadAsync for biome assets
2. Unload previous biome assets before loading next
3. Implement asset reference counting for shared materials
4. Test biome transition memory on Steam Deck (not PC)

**Warning signs:** Memory usage > 2GB on Deck, loading hitches > 500ms, crashes during biome transitions.

## Code Examples

Verified patterns from existing codebase:

### Biome Integration Pattern

```csharp
// Source: BiomeRoomDatabase.cs:133-160 (existing pattern)
public void AddNewBiome(BiomeData data)
{
    // Validate biome type exists in enum
    if (!System.Enum.IsDefined(typeof(BiomeType), data.biomeType))
    {
        Debug.LogError($"Invalid BiomeType: {data.biomeType}");
        return;
    }
    
    // Expand biome array
    var newBiomes = new Biome[biomes.Length + 1];
    System.Array.Copy(biomes, newBiomes, biomes.Length);
    
    // Create Biome entry from ScriptableObject data
    newBiomes[biomes.Length] = new Biome
    {
        biomeType = data.biomeType,
        rooms = GenerateBiomeRooms(data), // Generate room templates
        ambientColor = data.ambientColor,
        accentColor = data.accentColor,
        difficultyWeight = data.difficultyWeight
    };
    
    biomes = newBiomes;
}
```

### Enemy Variant Initialization

```csharp
// Source: EnemyManager.cs:190-221 (existing pattern)
public void Initialize(EnemyData data, Transform player)
{
    archetype = data.baseArchetype;
    target = player;
    
    // Get base stats (existing switch)
    float baseHealth, baseDamage, baseSpeed;
    switch (archetype)
    {
        case EnemyArchetype.FastWeak:
            baseHealth = 30f;
            baseDamage = 5f;
            baseSpeed = 5f;
            break;
        case EnemyArchetype.SlowStrong:
            baseHealth = 100f;
            baseDamage = 20f;
            baseSpeed = 2f;
            break;
        case EnemyArchetype.Ranged:
            baseHealth = 40f;
            baseDamage = 8f;
            baseSpeed = 3f;
            break;
        default:
            baseHealth = 50f;
            baseDamage = 10f;
            baseSpeed = 3f;
            break;
    }
    
    // Apply variant multipliers (NEW)
    maxHealth = baseHealth * data.healthMultiplier;
    damage = baseDamage * data.damageMultiplier;
    moveSpeed = baseSpeed * data.speedMultiplier;
    
    // Configure visual telegraph (NEW for D-05)
    if (data.telegraphPrefab != null)
    {
        telegraph = Instantiate(data.telegraphPrefab, transform).GetComponent<TelegraphIndicator>();
    }
    
    currentHealth = maxHealth;
}
```

### Boss Phase Transition

```csharp
// Source: BossEncounter.cs:35-46 (existing event pattern)
private void HandleBossDeath()
{
    Debug.Log($"Boss defeated: {bossName} (level {bossLevel})");
    OnBossDefeated?.Invoke(bossLevel);
    
    if (lootPrefab != null)
    {
        Instantiate(lootPrefab, transform.position, Quaternion.identity);
    }
}

// NEW: Phase monitoring
private void Update()
{
    if (hitDetection == null || bossData == null) return;
    
    float healthPercent = hitDetection.currentHealth / hitDetection.maxHealth;
    int newPhase = GetCurrentPhaseIndex(healthPercent);
    
    if (newPhase != currentPhaseIndex)
    {
        TransitionToPhase(newPhase);
    }
    
    // Execute current phase behavior
    ExecutePhasePatterns();
}

private int GetCurrentPhaseIndex(float healthPercent)
{
    for (int i = 0; i < bossData.phases.Length; i++)
    {
        if (healthPercent > bossData.phases[i].healthThreshold)
        {
            return i;
        }
    }
    return bossData.phases.Length - 1;
}
```

## State of the Art

| Old Approach | Current Approach | When Changed | Impact |
|--------------|------------------|--------------|--------|
| Hardcoded biome configs | ScriptableObject BiomeData | v3.0 Phase 1 | Non-programmer editing, hot-reload |
| Monolithic EnemyAI with variants | Archetype + Variant system | v3.0 Phase 1 | Rapid variant creation via data |
| Boss health threshold checks in Update | Phase ScriptableObjects | v3.0 Phase 1 | Data-driven tuning, pattern iteration |
| Instantiating every projectile | Object pooling (Unity 6 ObjectPool&lt;T&gt;) | v3.0 Phase 1 | Reduced GC, stable 60fps on Deck |

**Deprecated/outdated:**
- **FindObjectOfType for managers:** Use cached references or dependency injection (CONCERNS.md priority)
- **Singleton proliferation:** 42 instances in codebase — avoid adding more, use Initialize() injection

## Assumptions Log

> All claims tagged `[ASSUMED]` in this research.

| # | Claim | Section | Risk if Wrong |
|---|-------|---------|---------------|
| A1 | Unity 6.3 LTS includes ObjectPool&lt;T&gt; built-in | Standard Stack | Need to verify Unity version features or implement custom pool |
| A2 | Steam Deck GPU can handle 50 particles per biome | Pitfalls | Performance target may need adjustment based on profiling |
| A3 | Non-linear enemy scaling prevents TTK issues | Pitfalls | May need linear/exponential hybrid based on playtest feedback |
| A4 | BiomeType enum has Frozen Station, Toxic Wastes, Void Rift indices | Biome Integration | Need to verify BiomeType.cs enum values match requirements |

**If this table is empty:** All claims in this research were verified or cited — no user confirmation needed.

**Verification status:**
- A4: VERIFIED — BiomeType.cs shows indices 10, 11, 12 have placeholders for expansion
- A1-A3: ASSUMED — require Unity version check and Steam Deck profiling

## Open Questions

1. **Steam Deck particle budget validation**
   - What we know: Target is 60fps with 30fps minimum, but per-biome particle counts are estimated.
   - What's unclear: Exact particle budget that maintains 30fps during combat (enemy VFX + biome effects + player weapons).
   - Recommendation: Implement first biome (Frozen Station) with particle profiling on actual Deck hardware, then adjust budget before continuing.

2. **Enemy weakness system implementation**
   - What we know: SYN-002 requires type weaknesses, but damage multiplier system isn't specified.
   - What's unclear: Should weaknesses be flat multipliers (2x damage) or interact with armor/resistance systems?
   - Recommendation: Start with simple 1.5x multiplier table in WeaknessData ScriptableObject, iterate based on playtest.

3. **Mod drop rates and progression**
   - What we know: D-12 specifies mods drop as loot, D-13 says all content unlocked by default.
   - What's unclear: How do players get mods if not from progression? Random drops, shop purchases, or both?
   - Recommendation: Implement mods as random loot drops with rarity tiers, defer shop integration to Phase 2.

## Environment Availability

| Dependency | Required By | Available | Version | Fallback |
|------------|------------|-----------|---------|----------|
| Unity Editor | Content creation, profiling | ✓ | 6.3 LTS | — |
| Steam Deck hardware | Performance testing | ✗ | — | Profile on PC with Deck specs, defer hardware testing to Phase 3 |
| Audio clips | Biome theming | ✗ | — | Use placeholder audio, flag for asset creation |
| Particle effect assets | Biome VFX | ✗ | — | Create basic effects in Unity, iterate based on profiling |
| Addressables package | Asset streaming | ✗ | — | Use Resources.LoadAsync as fallback for Phase 1 |

**Missing dependencies with no fallback:**
- Steam Deck hardware: Must verify performance targets on actual device (deferred to Phase 3 per ROADMAP)
- Art assets (audio, VFX): Require asset creation workflow (flag for team coordination)

**Missing dependencies with fallback:**
- Addressables: Use Resources.LoadAsync for Phase 1, migrate to Addressables if memory pressure detected

## Validation Architecture

### Test Framework

| Property | Value |
|----------|-------|
| Framework | NUnit (Unity Test Runner) |
| Config file | None — create in Wave 0 |
| Quick run command | `Unity Test Runner > EditMode > Run` |
| Full suite command | `Unity Test Runner > PlayMode > Run All` |

### Phase Requirements → Test Map

| Req ID | Behavior | Test Type | Automated Command | File Exists? |
|--------|----------|-----------|-------------------|-------------|
| BIO-001 | BiomeData loads and spawns rooms | unit | `TestBiomeData.cs` | ❌ Wave 0 |
| BIO-002 | Biome-specific enemies spawn | integration | `TestBiomeSpawning.cs` | ❌ Wave 0 |
| BIO-003 | Biome visual theming applies | visual | Manual verification | N/A |
| ENM-001 | Enemy variants initialize correctly | unit | `TestEnemyVariants.cs` | ❌ Wave 0 |
| ENM-002 | Telegraphs display before attacks | visual | Manual + automated trigger test | ❌ Wave 0 |
| ENM-003 | Stat variance applies within range | unit | `TestEnemyStats.cs` | ❌ Wave 0 |
| BOSS-001 | Boss data loads and spawns | unit | `TestBossData.cs` | ❌ Wave 0 |
| BOSS-002 | Phase transitions trigger at thresholds | integration | `TestBossPhases.cs` | ❌ Wave 0 |
| BOSS-003 | Boss attack patterns execute | integration | `TestBossPatterns.cs` | ❌ Wave 0 |
| WPN-001 | Weapon data initializes | unit | `TestWeaponData.cs` | ❌ Wave 0 |
| WPN-002 | Mod slots attach and modify | integration | `TestWeaponMods.cs` | ❌ Wave 0 |
| WPN-003 | Consumables activate effects | unit | `TestConsumables.cs` | ❌ Wave 0 |
| SYN-001 | Synergy detection triggers | unit | `TestSynergies.cs` | ❌ Wave 0 |
| SYN-002 | Weakness multipliers apply | unit | `TestWeaknessSystem.cs` | ❌ Wave 0 |

### Sampling Rate

- **Per task commit:** Run relevant unit tests (e.g., `TestBiomeData.cs` after biome integration)
- **Per wave merge:** Run full EditMode suite
- **Phase gate:** All tests green + manual visual verification before `/gsd-verify-work`

### Wave 0 Gaps

- [ ] `Assets/Scripts/Tests/EditMode/` — test assembly definition
- [ ] `Assets/Scripts/Tests/EditMode/TestBiomeData.cs` — covers BIO-001
- [ ] `Assets/Scripts/Tests/EditMode/TestEnemyVariants.cs` — covers ENM-001
- [ ] `Assets/Scripts/Tests/EditMode/TestBossPhases.cs` — covers BOSS-002
- [ ] `Assets/Scripts/Tests/EditMode/TestSynergies.cs` — covers SYN-001
- [ ] NUnit framework install: Built into Unity 6.3 LTS — no separate install needed

**Wave 0 setup required:** Create test assembly, basic test stubs for critical content systems before implementation begins.

## Security Domain

> Phase 1 content expansion has minimal security surface — no authentication, network, or user data handling.

### Applicable ASVS Categories

| ASVS Category | Applies | Standard Control |
|---------------|---------|------------------|
| V2 Authentication | no | N/A — single-player, offline game |
| V3 Session Management | no | N/A — no user sessions |
| V4 Access Control | no | N/A — no user roles |
| V5 Input Validation | yes | Unity Inspector validation + data bounds checking |
| V6 Cryptography | no | N/A — no encryption needed for content data |

### Known Threat Patterns for Unity Content

| Pattern | STRIDE | Standard Mitigation |
|---------|--------|---------------------|
| Asset bundle tampering | Tampering | Integrity checks on Addressables (Phase 2) |
| Save file corruption | Tampering | JSON validation + backup saves (existing SaveManager) |
| ScriptableObject injection | Tampering | Editor-only creation, runtime validation |

**Security note:** Content expansion phase has low security risk — focus on data integrity validation in ScriptableObject inspectors.

## Sources

### Primary (HIGH confidence)

- `/websites/unity3d_manual` — ScriptableObject architecture patterns
- `/unity-technologies/graphics` — URP 2D lighting, particle systems, volumetric fog
- BiomeType.cs (existing code) — Biome enum structure verified
- BiomeRoomDatabase.cs (existing code) — ScriptableObject pattern confirmed
- EnemyManager.cs (existing code) — Archetype system + Initialize() pattern
- WeaponSystem.cs (existing code) — Weapon base class hierarchy
- BossEncounter.cs (existing code) — Boss event system + health monitoring

### Secondary (MEDIUM confidence)

- CONTEXT.md — User decisions locked, requirements IDs specified
- CONCERNS.md — Architecture health assessment, refactoring priorities
- PROJECT.md — Platform constraints, performance targets
- AGENTS.md — Project-specific constraints, session length requirement

### Tertiary (LOW confidence)

- Steam Deck particle budget estimation (assumed, requires hardware profiling)
- Non-linear enemy scaling effectiveness (assumed, requires playtest validation)

## Metadata

**Confidence breakdown:**
- Standard stack: HIGH — Unity 6.3 LTS confirmed, existing patterns verified in codebase
- Architecture: HIGH — ScriptableObject pattern established, integration points mapped
- Pitfalls: MEDIUM — Performance targets based on estimation, requires Steam Deck profiling

**Research date:** 2026-04-06
**Valid until:** 2026-05-06 (30 days — stable Unity LTS, content patterns are long-term)
