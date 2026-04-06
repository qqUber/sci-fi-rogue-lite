---
phase: 01-content-expansion
plan: 06a
subsystem: combat-ui
tags: [synergy, weakness, ui, damage-calculation, scriptableobject, combo-system]
requires: [01-06]
provides:
- Toxic Burn synergy asset (Toxic + Fire combo)
- Ice and Void weakness data assets
- SynergyIndicator UI component for displaying active combos
- Damage calculation integration with synergy and weakness multipliers
affects: []
tech-stack:
added: []
patterns: [ScriptableObject data architecture, UI indicator with auto-hide, Damage multiplier stacking, Weapon-projectile data flow]
key-files:
created:
- Assets/Scripts/Data/SynergyData/ToxicBurn.asset
- Assets/Scripts/Data/WeaknessData/IceWeakness.asset
- Assets/Scripts/Data/WeaknessData/VoidWeakness.asset
- Assets/Scripts/UI/SynergyIndicator.cs
modified:
- Assets/Scripts/Combat/WeaponSystem.cs
key-decisions:
- "Toxic Burn: Toxic(4) + Fire(1), 2x damage, ArmorMelt effect (50% more damage for 4s)"
- "IceWeakness: 1.5x damage + 1.5s freeze on enemies weak to Ice"
- "VoidWeakness: 1.5x damage (no status effect) on enemies weak to Void"
- "SynergyIndicator uses CanvasGroup for fade animations, 3s display duration"
- "Projectile damage flow: baseDamage * weaknessMultiplier * synergyMultiplier"
- "InitializeWithWeapon method passes weapon data and systems to projectiles"
requirements-completed: [SYN-001, SYN-002]
duration: 19min
completed: 2026-04-06
---

# Phase 01 Plan 06a: Synergy UI and Integration Summary

**Complete synergy assets, UI display, and damage calculation integration**

## Performance

- **Duration:** 19 min 11 sec
- **Started:** 2026-04-06T18:01:16Z
- **Completed:** 2026-04-06T18:20:27Z
- **Tasks:** 4 (all completed)
- **Files modified:** 5 files (4 created, 1 modified)

## Accomplishments

- Toxic Burn synergy asset created (Toxic + Fire, 2x damage, ArmorMelt effect)
- Ice and Void weakness data assets created for type weakness system
- SynergyIndicator UI component created with auto-hide and color theming
- Damage calculation integrated with both SynergySystem and WeaknessSystem
- Enhanced Projectile class with InitializeWithWeapon method for data flow
- RangedWeapon updated to pass synergy/weakness systems to projectiles

## Task Commits

Each task was committed atomically:

1. **Task 1: Create Toxic Burn synergy asset** - `ac1bcf3` (feat)
2. **Task 2: Create Ice and Void weakness data assets** - `e364373` (feat)
3. **Task 3: Create SynergyIndicator UI component** - `75b1ae8` (feat)
4. **Task 4: Integrate SynergySystem with damage calculation** - `4174d52` (feat)

## Files Created/Modified

### Created

- `Assets/Scripts/Data/SynergyData/ToxicBurn.asset` - Toxic + Fire synergy (29 lines)
- `Assets/Scripts/Data/WeaknessData/IceWeakness.asset` - Ice weakness definition (18 lines)
- `Assets/Scripts/Data/WeaknessData/VoidWeakness.asset` - Void weakness definition (18 lines)
- `Assets/Scripts/UI/SynergyIndicator.cs` - UI combo indicator (218 lines)

### Modified

- `Assets/Scripts/Combat/WeaponSystem.cs` - Added SynergySystem/WeaknessSystem integration (107 lines added)

## Decisions Made

- **Toxic Burn configuration** - Toxic(4) + Fire(1), 2x damage multiplier, 4s duration, 50% armor melt effect
- **Ice weakness configuration** - 1.5x damage, 1.5s freeze status effect
- **Void weakness configuration** - 1.5x damage, no status effect (simple multiplier)
- **UI display duration** - 3 seconds auto-hide with 0.5s fade out
- **Color theming** - Frozen Explosion (ice blue), Void Pierce (purple), Toxic Burn (orange)
- **Damage calculation order** - Weakness multiplier applied first, then synergy multiplier (stacking)
- **Projectile initialization** - New InitializeWithWeapon method passes weapon data and system references

## Deviations from Plan

None - plan executed exactly as written. All 4 tasks completed without deviations or auto-fixes.

## Asset Details

### Toxic Burn Synergy

| Field | Value |
|-------|-------|
| synergyName | Toxic Burn |
| weapon1Element | Toxic (4) |
| weapon2Element | Fire (1) |
| damageMultiplier | 2.0 |
| addedEffect | ArmorMelt (5) |
| effectDuration | 4 seconds |
| effectValue | 0.5 (50% more damage) |
| synergyColor | RGB(1.0, 0.6, 0.2) - Toxic orange |
| requireBothEquipped | true |

### Ice Weakness

| Field | Value |
|-------|-------|
| effectiveAgainst | Ice (2) |
| damageMultiplier | 1.5 |
| causesStatusEffect | true |
| statusEffect | Freeze (1) |
| statusDuration | 1.5 seconds |
| description | "Enemies weak to ice take 50% more damage and freeze briefly." |

### Void Weakness

| Field | Value |
|-------|-------|
| effectiveAgainst | Void (5) |
| damageMultiplier | 1.5 |
| causesStatusEffect | false |
| description | "Enemies weak to void take 50% more damage." |

## System Integration

### Damage Calculation Flow

1. **Base damage** - From weapon stats (modified by mods)
2. **Weakness check** - WeaknessSystem.CalculateDamage(baseDamage, element, enemyData)
3. **Synergy check** - Multiply by synergy.damageMultiplier if active combo
4. **Apply to enemy** - HitDetection.TakeDamage(finalDamage, position, knockback)

### SynergyIndicator Flow

1. **PlayerController** - Calls SynergySystem.CheckCurrentLoadout() on weapon switch
2. **SynergySystem** - Returns SynergyResult with combo data
3. **SynergyIndicator** - Displays combo name with color theming
4. **Auto-hide** - After 3s display duration, fades out over 0.5s

### Projectile Integration

1. **RangedWeapon.Fire()** - Spawns projectile with InitializeWithWeapon()
2. **Projectile.OnTriggerEnter2D()** - Calls CalculateDamage() on enemy hit
3. **CalculateDamage()** - Applies weakness and synergy multipliers
4. **ApplySynergyEffect()** - Placeholder for status effect system

## Issues Encountered

None - all implementation proceeded smoothly without compilation errors.

- **Asset GUIDs** - Placeholder GUIDs in .asset files (Unity Editor will assign real GUIDs on import)
- **VFX/Sound references** - null for comboVFX and comboSound (asset creation required)
- **Status effect application** - Placeholder in ApplySynergyEffect() (future integration)

## User Setup Required

None - no external service configuration required. Unity Editor will import assets automatically.

## Next Phase Readiness

- **Complete synergy assets** - 3 synergies total (Frozen Explosion, Void Pierce, Toxic Burn)
- **Complete weakness assets** - 2 weaknesses (Ice, Void)
- **UI display** - SynergyIndicator ready for HUD integration
- **Damage integration** - Projectiles apply both multipliers
- **No blockers** - All requirements (SYN-001, SYN-002) covered
- **Ready for playtest** - Systems can be tested with weapon equip/unequip

## Known Stubs

| File | Line | Stub | Reason |
|------|------|------|--------|
| All synergy assets | comboVFX | null reference | Visual effect creation required |
| All synergy assets | comboSound | null reference | Audio asset creation required |
| Projectile.ApplySynergyEffect() | Debug.Log | Placeholder | Status effect system integration required |

## Threat Flags

No new threat surface introduced. All synergy and weakness data validated at load time.

**Mitigations implemented:**
- Damage multipliers clamped to 1.0-3.0 in SynergyData inspector
- Weakness multipliers clamped to 1.0-2.5 in WeaknessData inspector
- Element matching uses enum comparison (no string matching)
- UI display separated from game logic (timing doesn't affect damage)

## Self-Check

**Verification:**
- ✅ Assets/Scripts/Data/SynergyData/ToxicBurn.asset exists with weapon1Element: 4 (Toxic)
- ✅ Assets/Scripts/Data/WeaknessData/IceWeakness.asset exists with effectiveAgainst: 2 (Ice)
- ✅ Assets/Scripts/Data/WeaknessData/VoidWeakness.asset exists with effectiveAgainst: 5 (Void)
- ✅ Assets/Scripts/UI/SynergyIndicator.cs exists with ShowSynergy method
- ✅ Assets/Scripts/Combat/WeaponSystem.cs contains SynergySystem and WeaknessSystem references
- ✅ All commits exist in git history (ac1bcf3, e364373, 75b1ae8, 4174d52)
- ✅ ToxicBurn has damageMultiplier: 2 and addedEffect: 5 (ArmorMelt)
- ✅ IceWeakness has causesStatusEffect: true and statusEffect: 1 (Freeze)
- ✅ VoidWeakness has causesStatusEffect: false
- ✅ SynergyIndicator has displayDuration: 3f and fadeOutDuration: 0.5f
- ✅ Projectile has InitializeWithWeapon method
- ✅ RangedWeapon has synergySystem and weaknessSystem fields

**Self-Check: PASSED**

---

*Phase: 01-content-expansion*
*Plan: 06a*
*Completed: 2026-04-06*

**Self-Check: PASSED**

---

*Phase: 01-content-expansion*
*Plan: 06a*
*Completed: 2026-04-06*
