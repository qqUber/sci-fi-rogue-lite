---
phase: 01-content-expansion
plan: 05a
type: execute
wave: 4
depends_on: ["01-05"]
files_modified:
- Assets/Scripts/Data/WeaponData/Railgun.asset
- Assets/Scripts/Data/WeaponData/ShieldGenerator.asset
- Assets/Scripts/Data/WeaponData/IceRifle.asset
- Assets/Scripts/Data/WeaponData/ToxicSprayer.asset
- Assets/Scripts/Data/ModData/DamageMod.asset
- Assets/Scripts/Data/ModData/SpeedMod.asset
- Assets/Scripts/Data/ModData/RangeMod.asset
- Assets/Scripts/Data/WeaponData/HealthStim.asset
- Assets/Scripts/Data/WeaponData/EnergyShield.asset
- Assets/Scripts/Data/WeaponData/CombatStim.asset
autonomous: true
requirements: [WPN-001, WPN-002, WPN-003]
user_setup: []
must_haves:
truths:
- 5 new weapons exist (total 8)
- 3 mod assets exist for weapon customization
- 3 consumable assets exist for utility effects
- All weapons have synergy partners configured
- All weapons have mod slots defined
artifacts:
- path: Assets/Scripts/Data/WeaponData/Railgun.asset
  provides: Railgun weapon with electric element
  exists: true
- path: Assets/Scripts/Data/WeaponData/IceRifle.asset
  provides: Ice Rifle for Frozen Explosion synergy
  exists: true
- path: Assets/Scripts/Data/ModData/DamageMod.asset
  provides: Damage modification mod
  exists: true
- path: Assets/Scripts/Data/WeaponData/HealthStim.asset
  provides: Healing consumable item
  exists: true
key_links:
- from: WeaponData assets
  to: WeaponSystem
  via: "Initialize(WeaponData)"
  pattern: "WeaponData"
---

<objective>
Complete weapon roster with 4 remaining weapons, 3 mod assets, and 3 consumable items. Per D-10, D-11, D-12, WPN-003.
Purpose: Full weapon variety for replayability, mod customization, consumable utility.
Output: 4 weapon assets + 3 mod assets + 3 consumable assets.
</objective>

<execution_context>
@$HOME/.config/opencode/get-shit-done/workflows/execute-plan.md
@$HOME/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/PROJECT.md
@.planning/phases/01-content-expansion/01-CONTEXT.md
@Assets/Scripts/Data/WeaponData.cs
@Assets/Scripts/Data/ModData.cs
</context>

<interfaces>
From WeaponData.cs (Wave 4 - Plan 01-05):
```csharp
public enum WeaponElement { Physical, Fire, Ice, Electric, Toxic, Void, Explosive }
public enum ConsumableEffect { None, Heal, Shield, Speed, Damage, Teleport, AreaDamage }
public class ModSlot { public ModData mod; public ModType allowedType; }
```

Synergy pairs from CONTEXT.md (D-11):
- "Frozen Explosion": Ice + Explosive
- "Void Pierce": Void + Electric
- "Toxic Burn": Toxic + Fire
- "Chain Lightning": Electric + Rapid-fire
</interfaces>

<tasks>
<task type="auto">
<name>Task 1: Create Railgun weapon asset</name>
<files>Assets/Scripts/Data/WeaponData/Railgun.asset, Assets/Resources/Weapons/Railgun/</files>
<read_first>
- Assets/Scripts/Data/WeaponData.cs
</read_first>
<action>
Create Railgun.asset - piercing electric weapon per D-11 synergy.

Railgun.asset configuration:
1. Identity:
- weaponName: "Railgun"
- element: Electric
- description: "High-velocity projectile pierces all enemies. Combines with Void weapons for 'Void Pierce' synergy."

2. Stats:
- cooldown: 1.2f (slow, needs charge-up feel)
- damage: 50f (highest single hit)
- maxAmmo: 10
- projectileSpeed: 40f (fastest)
- projectileCount: 1
- spreadAngle: 0f
- range: 20f (longest range)

3. Mod Slots:
- modSlots: [
{ allowedType: Damage },
{ allowedType: Crit }
]
- maxModSlots: 2

4. Synergy:
- synergyPartner: Void
- synergyName: "Void Pierce"
- synergyDamageMultiplier: 1.8f
- synergyEffect: LifeSteal (heals 10% of damage dealt)

5. Visual:
- projectileColor: Color(0.2f, 0.8f, 1f) - Cyan electric

6. Special:
- Projectile piercing enabled (passes through all enemies)
</action>
<verify>
<automated>test -f Assets/Scripts/Data/WeaponData/Railgun.asset || test -d Assets/Resources/Weapons/Railgun</automated>
</verify>
<acceptance_criteria>
- Railgun.asset exists or directory exists
- Asset has element: Electric
- Asset has synergyPartner: Void
- Asset has synergyName: "Void Pierce"
- Asset has 2 modSlots
- Asset has cooldown >= 1.2f (slow, powerful)
- Asset has damage >= 50f (highest)
- Asset has projectileSpeed >= 40f (fastest)
</acceptance_criteria>
<done>
Railgun weapon asset created with electric element, piercing, and Void Pierce synergy.
</done>
</task>

<task type="auto">
<name>Task 2: Create Shield Generator weapon asset</name>
<files>Assets/Scripts/Data/WeaponData/ShieldGenerator.asset, Assets/Resources/Weapons/ShieldGenerator/</files>
<read_first>
- Assets/Scripts/Data/WeaponData.cs
</read_first>
<action>
Create ShieldGenerator.asset - defensive hybrid weapon.

ShieldGenerator.asset configuration:
1. Identity:
- weaponName: "Shield Generator"
- element: Physical
- description: "Deployable shield blocks enemy projectiles. Alt-fire reflects projectiles back."

2. Stats:
- cooldown: 0.5f
- damage: 15f (reflected projectiles)
- maxAmmo: 50
- projectileSpeed: 0f (stationary shield)
- projectileCount: 1
- spreadAngle: 0f
- range: 5f (shield radius)

3. Mod Slots:
- modSlots: [
{ allowedType: Range }
]
- maxModSlots: 1

4. Synergy:
- synergyPartner: Explosive
- synergyName: "Explosive Reflector"
- synergyDamageMultiplier: 2f
- synergyEffect: Reflected projectiles explode on contact

5. Visual:
- projectileColor: Color(0.5f, 0.7f, 1f) - Blue shield
</action>
<verify>
<automated>test -f Assets/Scripts/Data/WeaponData/ShieldGenerator.asset || test -d Assets/Resources/Weapons/ShieldGenerator</automated>
</verify>
<acceptance_criteria>
- ShieldGenerator.asset exists or directory exists
- Asset has element: Physical
- Asset has synergyPartner: Explosive
- Asset has synergyName: "Explosive Reflector"
- Asset has 1 modSlots
- Asset has description referencing shield/reflection
</acceptance_criteria>
<done>
Shield Generator weapon asset created with defensive mechanics and synergy.
</done>
</task>

<task type="auto">
<name>Task 3: Create Ice Rifle weapon asset</name>
<files>Assets/Scripts/Data/WeaponData/IceRifle.asset</files>
<read_first>
- Assets/Scripts/Data/WeaponData.cs
</read_first>
<action>
Create IceRifle.asset - ice element weapon for Frozen Station synergy.

IceRifle.asset configuration:
1. Identity:
- weaponName: "Ice Rifle"
- element: Ice
- description: "Fires freezing projectiles that slow enemies. Combines with Explosive weapons for 'Frozen Explosion' synergy."

2. Stats:
- cooldown: 0.4f
- damage: 18f
- maxAmmo: 40
- projectileSpeed: 25f
- projectileCount: 1
- spreadAngle: 0f
- range: 15f

3. Mod Slots:
- modSlots: [
{ allowedType: Damage },
{ allowedType: Speed }
]
- maxModSlots: 2

4. Synergy:
- synergyPartner: Explosive
- synergyName: "Frozen Explosion"
- synergyDamageMultiplier: 1.5f
- synergyEffect: Freeze (enemies frozen for 2s)

5. Visual:
- projectileColor: Color(0.6f, 0.9f, 1f) - Ice blue

6. Special:
- Applies slow effect (50% speed) for 2s on hit
</action>
<verify>
<automated>test -f Assets/Scripts/Data/WeaponData/IceRifle.asset</automated>
</verify>
<acceptance_criteria>
- IceRifle.asset exists
- Asset has element: Ice
- Asset has synergyPartner: Explosive
- Asset has synergyName: "Frozen Explosion"
- Asset has 2 modSlots
- Asset has projectileColor: Ice blue
</acceptance_criteria>
<done>
Ice Rifle weapon asset created with ice element and slow effect.
</done>
</task>

<task type="auto">
<name>Task 4: Create Toxic Sprayer weapon asset</name>
<files>Assets/Scripts/Data/WeaponData/ToxicSprayer.asset</files>
<read_first>
- Assets/Scripts/Data/WeaponData.cs
</read_first>
<action>
Create ToxicSprayer.asset - toxic element weapon for Toxic Wastes synergy.

ToxicSprayer.asset configuration:
1. Identity:
- weaponName: "Toxic Sprayer"
- element: Toxic
- description: "Sprays toxic fluid in a cone. Combines with Fire weapons for 'Toxic Burn' synergy."

2. Stats:
- cooldown: 0.25f (rapid fire)
- damage: 8f (low per hit, but DoT)
- maxAmmo: 80
- projectileSpeed: 20f
- projectileCount: 5 (shotgun pattern)
- spreadAngle: 45f (wide cone)
- range: 8f (short range)

3. Mod Slots:
- modSlots: [
{ allowedType: Damage },
{ allowedType: Element }
]
- maxModSlots: 2

4. Synergy:
- synergyPartner: Fire
- synergyName: "Toxic Burn"
- synergyDamageMultiplier: 2f
- synergyEffect: ArmorMelt (enemies take 50% more damage for 4s)

5. Visual:
- projectileColor: Color(0.5f, 1f, 0.2f) - Toxic green

6. Special:
- Applies poison DoT (5 damage/sec for 3s)
</action>
<verify>
<automated>test -f Assets/Scripts/Data/WeaponData/ToxicSprayer.asset</automated>
</verify>
<acceptance_criteria>
- ToxicSprayer.asset exists
- Asset has element: Toxic
- Asset has synergyPartner: Fire
- Asset has synergyName: "Toxic Burn"
- Asset has 2 modSlots
- Asset has projectileCount >= 5 (shotgun pattern)
- Asset has spreadAngle >= 45f
- Asset has projectileColor: Toxic green
</acceptance_criteria>
<done>
Toxic Sprayer weapon asset created with toxic element, cone spray, and poison DoT.
</done>
</task>

<task type="auto">
<name>Task 5: Create basic mod assets</name>
<files>Assets/Scripts/Data/ModData/DamageMod.asset, Assets/Scripts/Data/ModData/SpeedMod.asset, Assets/Scripts/Data/ModData/RangeMod.asset</files>
<read_first>
- Assets/Scripts/Data/ModData.cs
</read_first>
<action>
Create 3 basic mod assets for weapon customization per D-12.

DamageMod.asset (Common):
- modName: "Damage Booster"
- modType: Damage
- rarity: Common
- damageMultiplier: 1.1f
- cooldownMultiplier: 1f
- description: "Increases weapon damage by 10%."
- dropChance: 0.2f (20% drop rate)

SpeedMod.asset (Uncommon):
- modName: "Rapid Fire"
- modType: Speed
- rarity: Uncommon
- damageMultiplier: 1f
- cooldownMultiplier: 0.85f (15% faster)
- description: "Increases fire rate by 15%."
- dropChance: 0.15f (15% drop rate)

RangeMod.asset (Rare):
- modName: "Extended Barrel"
- modType: Range
- rarity: Rare
- rangeMultiplier: 1.3f
- damageMultiplier: 1f
- description: "Increases projectile range by 30%."
- dropChance: 0.08f (8% drop rate)

These mods can be equipped in weapon mod slots to customize performance.
</action>
<verify>
<automated>test -f Assets/Scripts/Data/ModData/DamageMod.asset && test -f Assets/Scripts/Data/ModData/SpeedMod.asset && test -f Assets/Scripts/Data/ModData/RangeMod.asset</automated>
</verify>
<acceptance_criteria>
- DamageMod.asset exists
- SpeedMod.asset exists
- RangeMod.asset exists
- DamageMod has modType: Damage
- SpeedMod has modType: Speed
- RangeMod has modType: Range
- All have rarity defined
- All have dropChance defined
- All have descriptions
</acceptance_criteria>
<done>
3 basic mod assets created (Damage, Speed, Range) with appropriate rarities and drop rates.
</done>
</task>

<task type="auto">
<name>Task 6: Create consumable item assets (WPN-003)</name>
<files>Assets/Scripts/Data/WeaponData/HealthStim.asset, Assets/Scripts/Data/WeaponData/EnergyShield.asset, Assets/Scripts/Data/WeaponData/CombatStim.asset</files>
<read_first>
- Assets/Scripts/Data/WeaponData.cs (ConsumableEffect enum)
</read_first>
<action>
Create 3 consumable item assets per WPN-003 requirement.

HealthStim.asset:
1. Identity:
- weaponName: "Health Stim"
- isConsumable: true
- description: "Emergency medical stimulant. Restores 30 health instantly."

2. Consumable:
- consumableEffect: Heal
- consumableCharges: 3

3. Visual:
- projectileColor: Color(0.2f, 1f, 0.3f) - Healing green
- icon: Health icon (placeholder)

EnergyShield.asset:
1. Identity:
- weaponName: "Energy Shield"
- isConsumable: true
- description: "Projects temporary energy shield. Reduces incoming damage by 50% for 5 seconds."

2. Consumable:
- consumableEffect: Shield
- consumableCharges: 2

3. Visual:
- projectileColor: Color(0.3f, 0.5f, 1f) - Shield blue
- icon: Shield icon (placeholder)

CombatStim.asset:
1. Identity:
- weaponName: "Combat Stim"
- isConsumable: true
- description: "Combat enhancement drug. Increases damage output by 25% for 10 seconds."

2. Consumable:
- consumableEffect: Damage
- consumableCharges: 2

3. Visual:
- projectileColor: Color(1f, 0.3f, 0.2f) - Combat red
- icon: Combat icon (placeholder)

These consumables provide utility effects separate from weapon systems.
</action>
<verify>
<automated>test -f Assets/Scripts/Data/WeaponData/HealthStim.asset && test -f Assets/Scripts/Data/WeaponData/EnergyShield.asset && test -f Assets/Scripts/Data/WeaponData/CombatStim.asset</automated>
</verify>
<acceptance_criteria>
- HealthStim.asset exists with isConsumable: true
- EnergyShield.asset exists with isConsumable: true
- CombatStim.asset exists with isConsumable: true
- HealthStim has consumableEffect: Heal
- EnergyShield has consumableEffect: Shield
- CombatStim has consumableEffect: Damage
- All have consumableCharges defined
- All have descriptions
</acceptance_criteria>
<done>
3 consumable item assets created (Health Stim, Energy Shield, Combat Stim) addressing WPN-003.
</done>
</task>
</tasks>

<threat_model>
## Trust Boundaries
| Boundary | Description |
|----------|-------------|
| WeaponData assets → Runtime stats | Asset data validated before weapon instantiation |
| ConsumableData → Player effects | Consumable effects validated before application |

## STRIDE Threat Register
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-01-05a-01 | Tampering | Weapon stats | mitigate | Clamp all stat ranges in inspector |
| T-01-05a-02 | Denial of Service | Consumable spam | accept | Limited charges per item |

All weapon and consumable data validated at load time.
</threat_model>

<verification>
1. In Unity Editor, verify Assets/Scripts/Data/WeaponData/ has 4 new .asset files (Railgun, ShieldGen, IceRifle, ToxicSprayer)
2. Verify Assets/Scripts/Data/ModData/ has 3 .asset files (Damage, Speed, Range)
3. Verify Assets/Scripts/Data/WeaponData/ has 3 consumable .asset files (HealthStim, EnergyShield, CombatStim)
4. Verify synergy pairs match (Ice↔Explosive, Void↔Electric, Fire↔Toxic)
5. Verify all weapons have mod slots configured
</verification>

<success_criteria>
- 4 weapon assets created (Railgun, Shield Gen, Ice Rifle, Toxic Sprayer)
- 3 mod assets created (Damage, Speed, Range)
- 3 consumable assets created (Health Stim, Energy Shield, Combat Stim)
- All synergy pairs configured correctly
- All weapons have appropriate mod slots
</success_criteria>

<output>
After completion, create `.planning/phases/01-content-expansion/01-05a-SUMMARY.md`
</output>
