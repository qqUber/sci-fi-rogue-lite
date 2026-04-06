---
phase: 01-content-expansion
plan: 06a
type: execute
wave: 5
depends_on: ["01-06"]
files_modified:
- Assets/Scripts/Data/SynergyData/ToxicBurn.asset
- Assets/Scripts/Data/WeaknessData/IceWeakness.asset
- Assets/Scripts/Data/WeaknessData/VoidWeakness.asset
- Assets/Scripts/UI/SynergyIndicator.cs
- Assets/Scripts/Combat/WeaponSystem.cs
autonomous: true
requirements: [SYN-001, SYN-002]
user_setup: []
must_haves:
truths:
- 3 synergy assets exist (total)
- 2 weakness data assets exist
- SynergyIndicator UI displays active combos
- Damage calculation integrates both synergy and weakness multipliers
- Players see named combo indicators in-game
artifacts:
- path: Assets/Scripts/Data/SynergyData/ToxicBurn.asset
  provides: Toxic Burn synergy definition
  exists: true
- path: Assets/Scripts/Data/WeaknessData/IceWeakness.asset
  provides: Ice weakness definition
  exists: true
- path: Assets/Scripts/UI/SynergyIndicator.cs
  provides: UI display for active synergies
  contains: "ShowSynergy"
  min_lines: 40
key_links:
- from: SynergyIndicator
  to: SynergySystem
  via: "ShowSynergy(SynergyResult)"
  pattern: "SynergyResult"
- from: WeaponSystem
  to: SynergySystem + WeaknessSystem
  via: "CalculateDamage"
  pattern: "damageMultiplier"
---

<objective>
Complete synergy/weakness assets, create SynergyIndicator UI, and integrate with damage calculation. Per D-06, D-10, D-11.
Purpose: Full synergy detection with UI feedback, damage calculation integration.
Output: 1 synergy asset + 2 weakness assets + SynergyIndicator + WeaponSystem integration.
</objective>

<execution_context>
@$HOME/.config/opencode/get-shit-done/workflows/execute-plan.md
@$HOME/.config/opencode/get-shit-done/templates/summary.md
</execution_context>

<context>
@.planning/PROJECT.md
@.planning/phases/01-content-expansion/01-CONTEXT.md
@Assets/Scripts/Data/SynergyData.cs
@Assets/Scripts/Combat/SynergySystem.cs
@Assets/Scripts/Combat/WeaknessSystem.cs
</context>

<interfaces>
From SynergySystem.cs (Plan 01-06):
```csharp
public SynergyResult CheckCurrentLoadout();
public SynergyResult GetActiveSynergyForWeapon(WeaponData weapon);
```

From WeaknessSystem.cs (Plan 01-06):
```csharp
public float GetWeaknessMultiplier(WeaponElement weaponElement, EnemyData enemyData);
public float CalculateDamage(float baseDamage, WeaponElement weaponElement, EnemyData enemyData);
```
</interfaces>

<tasks>
<task type="auto">
<name>Task 1: Create Toxic Burn synergy asset</name>
<files>Assets/Scripts/Data/SynergyData/ToxicBurn.asset</files>
<read_first>
- Assets/Scripts/Data/SynergyData.cs
</read_first>
<action>
Create ToxicBurn.asset - Toxic + Fire synergy per D-11.

ToxicBurn.asset configuration:
1. Identity:
- synergyName: "Toxic Burn"
- description: "Toxic damage melts enemy armor, causing them to take 50% more damage for 4 seconds."

2. Weapon Pair:
- weapon1Element: Toxic
- weapon2Element: Fire

3. Effect:
- damageMultiplier: 2f
- addedEffect: ArmorMelt
- effectDuration: 4f
- effectValue: 0.5f (50% more damage)

4. Visual:
- synergyColor: Color(1f, 0.6f, 0.2f) - Toxic orange
- comboVFX: ToxicBurnEffect (placeholder)

5. Requirements:
- requireBothEquipped: true
</action>
<verify>
<automated>test -f Assets/Scripts/Data/SynergyData/ToxicBurn.asset</automated>
</verify>
<acceptance_criteria>
- ToxicBurn.asset exists
- Asset has weapon1Element: Toxic
- Asset has weapon2Element: Fire
- Asset has addedEffect: ArmorMelt
- Asset has effectDuration: 4f
- Asset has damageMultiplier >= 2f
- Asset has synergyName: "Toxic Burn"
</acceptance_criteria>
<done>
Toxic Burn synergy asset created with Toxic + Fire pair and armor melt effect.
</done>
</task>

<task type="auto">
<name>Task 2: Create weakness data assets</name>
<files>Assets/Scripts/Data/WeaknessData/IceWeakness.asset, Assets/Scripts/Data/WeaknessData/VoidWeakness.asset</files>
<read_first>
- Assets/Scripts/Data/WeaknessData.cs
</read_first>
<action>
Create weakness data assets for enemy type weaknesses per D-06.

IceWeakness.asset:
- effectiveAgainst: Ice
- damageMultiplier: 1.5f
- causesStatusEffect: true
- statusEffect: Freeze
- statusDuration: 1.5f
- description: "Enemies weak to ice take 50% more damage and freeze briefly."

VoidWeakness.asset:
- effectiveAgainst: Void
- damageMultiplier: 1.5f
- causesStatusEffect: false
- description: "Enemies weak to void take 50% more damage."

These assets define the weakness behavior. EnemyData references these in their weaknesses array.

Example: FastWeakEliteFrozen has:
- weaknesses: [Ice, Explosive] // From Wave 2
- weaknessMultiplier: 1.5f
</action>
<verify>
<automated>test -f Assets/Scripts/Data/WeaknessData/IceWeakness.asset && test -f Assets/Scripts/Data/WeaknessData/VoidWeakness.asset</automated>
</verify>
<acceptance_criteria>
- IceWeakness.asset exists
- VoidWeakness.asset exists
- IceWeakness has effectiveAgainst: Ice
- VoidWeakness has effectiveAgainst: Void
- Both have damageMultiplier >= 1.5f
- IceWeakness has causesStatusEffect: true
</acceptance_criteria>
<done>
Weakness data assets created for Ice and Void elements with multipliers and status effects.
</done>
</task>

<task type="auto">
<name>Task 3: Create SynergyIndicator UI component</name>
<files>Assets/Scripts/UI/SynergyIndicator.cs</files>
<read_first>
- Assets/Scripts/Combat/SynergySystem.cs
- Assets/Scripts/Data/SynergyData.cs
</read_first>
<action>
Create SynergyIndicator UI component to display active synergies per D-11.

Create namespace: SciFiRogueLite.UI

SynergyIndicator fields:
```csharp
[Header("UI References")]
public TextMeshProUGUI synergyNameText;
public Image synergyIcon;
public Image synergyBackground;
public Animator indicatorAnimator;

[Header("Display Settings")]
public float displayDuration = 3f;
public float fadeOutDuration = 0.5f;
public Vector2 displayOffset = new Vector2(0, 100);

[Header("Colors")]
public Color frozenExplosionColor = new Color(0.7f, 0.95f, 1f);
public Color voidPierceColor = new Color(0.7f, 0.2f, 0.9f);
public Color toxicBurnColor = new Color(1f, 0.6f, 0.2f);
```

Methods:
```csharp
public void ShowSynergy(SynergyResult synergy) {
if (!synergy.hasSynergy) return;

// Update UI
synergyNameText.text = synergy.synergyName.ToUpper(); // "FROZEN EXPLOSION"
synergyBackground.color = synergy.synergyColor;

// Play animation
if (indicatorAnimator != null) {
indicatorAnimator.SetTrigger("Show");
}

// Auto-hide after duration
StartCoroutine(HideAfterDelay());
}

private IEnumerator HideAfterDelay() {
yield return new WaitForSeconds(displayDuration);

// Fade out
// ... fade logic

if (indicatorAnimator != null) {
indicatorAnimator.SetTrigger("Hide");
}
}

public void Hide() {
if (indicatorAnimator != null) {
indicatorAnimator.SetTrigger("Hide");
}
}
```

Integration point:
- PlayerController calls SynergySystem.CheckCurrentLoadout() on weapon switch
- If synergy active, call SynergyIndicator.ShowSynergy(result)
- Display combo name prominently (encourages synergy seeking)
</action>
<verify>
<automated>test -f Assets/Scripts/UI/SynergyIndicator.cs && grep -q "ShowSynergy" Assets/Scripts/UI/SynergyIndicator.cs</automated>
</verify>
<acceptance_criteria>
- File exists at Assets/Scripts/UI/SynergyIndicator.cs
- Contains "namespace SciFiRogueLite.UI"
- Contains synergyNameText field
- Contains ShowSynergy(SynergyResult) method
- Contains Hide() method
- Contains displayDuration field
- Contains synergy color fields
- File compiles without errors
</acceptance_criteria>
<done>
SynergyIndicator UI component created for displaying active synergy combos.
</done>
</task>

<task type="auto">
<name>Task 4: Integrate SynergySystem with damage calculation</name>
<files>Assets/Scripts/Combat/WeaponSystem.cs</files>
<read_first>
- Assets/Scripts/Combat/WeaponSystem.cs (modified in Wave 4)
- Assets/Scripts/Combat/SynergySystem.cs (created in Plan 01-06)
- Assets/Scripts/Combat/WeaknessSystem.cs (created in Plan 01-06)
</read_first>
<action>
Integrate SynergySystem and WeaknessSystem with weapon damage calculation.

Add to WeaponSystem.cs (or PlayerController if that handles damage):
```csharp
// Add references
private SynergySystem synergySystem;
private WeaknessSystem weaknessSystem;

// In damage calculation method
public float CalculateDamage(WeaponData weapon, EnemyData enemy) {
float baseDamage = weapon.GetModifiedDamage();

// Apply weakness multiplier
float weaknessMult = 1f;
if (weaknessSystem != null && enemy != null) {
weaknessMult = weaknessSystem.GetWeaknessMultiplier(weapon.element, enemy);
}

// Apply synergy multiplier
float synergyMult = 1f;
if (synergySystem != null) {
var synergy = synergySystem.GetActiveSynergyForWeapon(weapon);
if (synergy.hasSynergy) {
synergyMult = synergy.damageMultiplier;
// Apply synergy effect (handled by status system)
}
}

return baseDamage * weaknessMult * synergyMult;
}
```

Add to Projectile.OnTriggerEnter2D:
```csharp
private void OnTriggerEnter2D(Collider2D other) {
// ... existing hit detection

EnemyAI enemy = other.GetComponent<EnemyAI>();
if (enemy != null) {
float finalDamage = damage;

// Check weakness
if (WeaknessSystem.Instance != null) {
finalDamage = WeaknessSystem.Instance.CalculateDamage(
damage,
weaponElement,
enemy.enemyData
);
}

// Check synergy
if (SynergySystem.Instance != null) {
var synergy = SynergySystem.Instance.GetActiveSynergyForWeapon(weaponData);
if (synergy.hasSynergy) {
finalDamage *= synergy.damageMultiplier;
// Apply synergy effect
ApplySynergyEffect(synergy, enemy);
}
}

enemy.TakeDamage(finalDamage, transform.position, direction * 5f);
}
}
```

This integration ensures damage calculations include both synergy and weakness multipliers.
</action>
<verify>
<automated>grep -q "SynergySystem" Assets/Scripts/Combat/WeaponSystem.cs && grep -q "WeaknessSystem" Assets/Scripts/Combat/WeaponSystem.cs</automated>
</verify>
<acceptance_criteria>
- WeaponSystem.cs has SynergySystem reference
- WeaponSystem.cs has WeaknessSystem reference
- Damage calculation applies weakness multiplier
- Damage calculation applies synergy multiplier
- Both systems integrated in damage flow
- File compiles without errors
</acceptance_criteria>
<done>
SynergySystem and WeaknessSystem integrated with weapon damage calculation.
</done>
</task>
</tasks>

<threat_model>
## Trust Boundaries
| Boundary | Description |
|----------|-------------|
| SynergyData assets → Runtime damage | Asset data validated before damage application |
| WeaknessData assets → Damage multiplier | Multipliers validated before calculation |
| UI Display → Player perception | UI timing doesn't affect gameplay calculations |

## STRIDE Threat Register
| Threat ID | Category | Component | Disposition | Mitigation Plan |
|-----------|----------|-----------|-------------|-----------------|
| T-01-06a-01 | Tampering | Damage calculation | mitigate | Server-authoritative damage (future), client-side validation |
| T-01-06a-02 | Denial of Service | UI spam | accept | Display has cooldown, doesn't affect gameplay |

Damage calculation includes validated multipliers. UI feedback separated from game logic.
</threat_model>

<verification>
1. In Unity Editor, verify Assets/Scripts/Data/SynergyData/ has 3 .asset files
2. Verify Assets/Scripts/Data/WeaknessData/ has 2 .asset files
3. Verify SynergySystem.CheckSynergy() returns correct results for all pairs
4. Verify WeaknessSystem.GetWeaknessMultiplier() returns correct values
5. Verify SynergyIndicator displays active synergy in UI
6. Verify damage calculation includes both multipliers
</verification>

<success_criteria>
- 3 synergy assets created (Frozen Explosion, Void Pierce, Toxic Burn)
- 2 weakness assets created (Ice, Void)
- SynergyIndicator UI component created
- Systems integrated with damage calculation
- UI displays named combos when active
</success_criteria>

<output>
After completion, create `.planning/phases/01-content-expansion/01-06a-SUMMARY.md`
</output>
