---
phase: 01-core-loop
plan: P2-Combat-Wave2
type: auto
wave: 2
depends_on: [P2-Combat, P1-ProcGen-Wave2]
autonomous: true
files_modified:
  - Assets/Scripts/Combat/WeaponSystem.cs
  - Assets/Scripts/Combat/EnemyManager.cs
  - Assets/Scripts/Combat/CombatFeedbackFX.cs
must_haves:
  - "[ ] All 3 weapon types functional with distinct behaviors"
  - "[ ] All 3 enemy archetypes spawn with correct AI patterns"
  - "[ ] Combat feedback shows damage numbers and hit effects"
---

# Plan P2-Combat-Wave2 — Weapons + Enemies + Combat Feedback

## Objective
Implement weapon systems, enemy archetypes, and combat feedback systems.

## Scope
- COMB-02: Weapon system (melee, ranged, explosive)
- COMB-03: Enemy archetypes (fast/weak, slow/strong, ranged)
- COMB-05: Visual feedback (damage numbers, hit effects)

## Deliverables
1. Enhanced **WeaponSystem** — Weapon base class + 3 weapon types
2. Enhanced **EnemyManager** — Spawning and archetype management
3. Enhanced **CombatFeedbackFX** — Damage numbers, hit flash, knockback

## Key Decisions
- Hitboxes: Melee = arc sector, Ranged = projectile, Explosive = circle
- Enemy AI: Simple state machine (chase → attack pattern)
- Damage numbers: Floating text, color-coded by damage type

---