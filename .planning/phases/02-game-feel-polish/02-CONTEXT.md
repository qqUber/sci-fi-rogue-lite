# Phase 2: Game Feel Polish - Context

**Gathered:** 2026-04-06
**Status:** Ready for planning

<domain>
## Phase Boundary

Polish combat feedback and UI systems to make the game feel satisfying and responsive. This phase delivers:
- Screen shake system (configurable per event type)
- Hit stop (frame pause on significant hits)
- VFX object pooling (pre-warmed, zero mid-combat allocations)
- Floating damage numbers (color-coded)
- Dynamic weapon sounds (pitch/volume variance)
- Per-biome ambient audio
- UI sound effects
- Full controller navigation
- Gamepad aim assist (soft magnetism)
- Steam Deck haptic feedback
- Contextual tutorial system
- Meta-progression (discovery-based unlocks)

**Scope anchor:** Polish and feedback systems only — no new content, no engine changes. Content expansion was Phase 1.

</domain>

<decisions>
## Implementation Decisions

### Screen Shake
- **D-01:** Subtle shake intensity: 0.1-0.2 for regular hits, 0.3-0.5 for boss attacks
- **D-02:** Shake duration: 0.1-0.2s for hits, 0.3-0.5s for boss attacks
- **D-03:** Configurable per weapon/event via ScriptableObject data
- **D-04:** CameraFollow needs shake extension (no shake support currently)

### Hit Stop
- **D-05:** Standard durations: 2 frames for regular hits, 4 for criticals, 6 for boss kills
- **D-06:** Hit stop applies to gameplay time scale, not UI/animations
- **D-07:** Stack limit: maximum 6 frames even with multiple simultaneous hits

### Damage Numbers
- **D-08:** Color-coded system: white for normal, yellow for crits, red for weakness hits
- **D-09:** Size scaling: numbers scale with damage value (10-50 damage range)
- **D-10:** Fade-out: 1 second lifetime, fade over last 0.3s
- **D-11:** Float upward with slight horizontal variance for readability

### VFX Pooling
- **D-12:** Fixed pool sizes: 20 hit effects, 10 explosions, 10 status effects
- **D-13:** Pre-warm all pools at scene load (zero mid-combat allocations)
- **D-14:** Pool sharing across biomes (no per-biome pools)
- **D-15:** Particle budget: respect Phase 1 biome limits (40-50 max per biome)

### Audio Polish
- **D-16:** Subtle variance: pitch ±5%, volume ±10% per weapon hit
- **D-17:** Variance applied via AudioManager.PlaySound() extension
- **D-18:** Per-biome ambient loops (configured in BiomeData from Phase 1)

### UI/UX Polish
- **D-19:** Soft magnetism aim assist: 30° cone, toggleable in settings
- **D-20:** Full controller navigation parity with keyboard/mouse
- **D-21:** Minimal UI sounds: subtle clicks for navigation, confirm for actions

### Haptic Feedback
- **D-22:** Combat-only haptics: light for hits, medium for criticals, heavy for boss attacks
- **D-23:** Steam Deck specific: use Steam Input API for haptic control

### Tutorial System
- **D-24:** First-time-only hints: appear once per mechanic, stored in player prefs
- **D-25:** Contextual triggers: hints appear when encountering new mechanics
- **D-26:** Dismissible: player can close hints early

### Meta-Progression
- **D-27:** Discovery-based unlocks: weapons/items unlock permanently after first pickup
- **D-28:** No grind or currency systems — pure discovery progression
- **D-29:** Unlocks persist across runs via save system

### the agent's Discretion
- Exact shake curves and falloff
- Damage number font and animation details
- Specific pool warming timing
- Tutorial hint content and triggers
- Save file format for unlocks

</decisions>

<canonical_refs>
## Canonical References

**Downstream agents MUST read these before planning or implementing.**

### Project Context
- `.planning/PROJECT.md` — Project vision, constraints, platform targets
- `.planning/milestones/v3.0-REQUIREMENTS.md` — Phase 2 requirements (GFX-001 to META-002)
- `.planning/STATE.md` — Current milestone status

### Phase 1 Context (Dependencies)
- `.planning/phases/01-content-expansion/01-CONTEXT.md` — Content systems, biome theming, weapon data
- `Assets/Scripts/Data/BiomeData.cs` — Biome ambient audio fields
- `Assets/Scripts/Data/WeaponData.cs` — Weapon configuration for shake/hit stop per weapon

### Existing Implementation
- `Assets/Scripts/Audio/AudioManager.cs` — Audio singleton, needs variance extension
- `Assets/Scripts/Combat/CameraFollow.cs` — Camera system, needs shake extension
- `Assets/Scripts/UI/UIDescaler.cs` — UI scaling for Deck
- `Assets/Scripts/Platform/DeckUIScaler.cs` — Deck-specific UI handling

</canonical_refs>

<code_context>
## Existing Code Insights

### Reusable Assets
- **AudioManager**: Singleton with music/sfx/ambience sources, needs variance methods
- **CameraFollow**: Orthographic camera with dead zone, needs shake support
- **BiomeData**: Has ambientLoop field from Phase 1 for per-biome audio
- **WeaponData**: Has weapon configuration, can extend with shake/hit stop settings

### Established Patterns
- **Singleton pattern**: AudioManager uses Instance pattern
- **ScriptableObject data**: BiomeData, WeaponData follow SO pattern
- **Steam Deck awareness**: UIDescaler, DeckUIScaler for platform-specific handling

### Integration Points
- **AudioManager.PlaySound()**: Add variance parameters
- **CameraFollow**: Add Shake(float intensity, float duration) method
- **HitDetection.OnHit**: Trigger hit stop and shake
- **EnemyAI.TakeDamage**: Spawn damage numbers
- **PlayerController**: Aim assist integration

</code_context>

<specifics>
## Specific Ideas

### Screen Shake Implementation
- Add CameraShake component that CameraFollow calls
- Shake curve: exponential falloff (strong start, quick decay)
- Per-weapon shake settings in WeaponData ScriptableObject

### Hit Stop Implementation
- Time.timeScale pause for gameplay, unscaled time for UI
- Coroutine-based: PauseGameplay(frames) method
- Called from HitDetection on significant hits

### Damage Number Prefab
- TextMeshPro with outline for readability
- Object pool of 50 numbers (active combat limit)
- Spawn at hit position, float up with slight randomization

### VFX Pool Structure
- VFXPool singleton managing all effect pools
- Pre-warm at scene load via Awake()
- GetPooledEffect(effectType) returns available object

</specifics>

<deferred>
## Deferred Ideas

None — discussion stayed within phase scope.

</deferred>

---

*Phase: 02-game-feel-polish*
*Context gathered: 2026-04-06*
