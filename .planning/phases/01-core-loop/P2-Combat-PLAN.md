---
phase: 01-core-loop
plan: P2-Combat
type: auto
wave: 1
depends_on: [P1-ProcGen]
autonomous: true
files_modified:
  - Assets/Scripts/Combat/PlayerController.cs
  - Assets/Scripts/Combat/WeaponSystem.cs
  - Assets/Scripts/Combat/EnemyManager.cs
  - Assets/Scripts/Combat/HitDetection.cs
  - Assets/Scripts/Combat/CombatFeedbackFX.cs
  - Assets/Scripts/Combat/CameraFollow.cs
  - Assets/Scripts/Combat/InputMapper.cs
must_haves:
  - "[ ] Player can move and attack simultaneously (no input lock)"
  - "[ ] All 3 weapon types functional and distinct"
  - "[ ] All 3 enemy archetypes spawn with correct behavior"
  - "[ ] Hits register with visual/audio feedback"
  - "[ ] Deck controls work: left stick move, right stick aim, A attack"
---

# Plan P2-Combat — 2.5D Combat System

## Objective
Implement twin-stick combat with orthographic camera, 3 weapon types, and 3 enemy archetypes producing responsive, readable combat.

## Scope
- COMB-01: Player controller (movement + aim + attack)
- COMB-02: Weapon system (melee, ranged, explosive)
- COMB-03: Enemy archetypes (fast/weak, slow/strong, ranged)
- COMB-04: Hit detection and damage system
- COMB-05: Visual feedback (damage numbers, hit effects)
- COMB-06: Camera following with dead zone
- LOOP-03: Combat interactions in rooms
- LOOP-04: Enemy spawning per room
- DECK-03: Deck control mapping (left stick + right stick aim + A)

## Deliverables
1. **PlayerController.cs** — WASD movement, mouse aim, left-click attack
2. **WeaponSystem** — Weapon base class + 3 weapon types
3. **EnemyManager** — Spawning and archetype management
4. **HitDetection** — Collision-based damage with iframes
5. **CombatFeedbackFX** — Damage numbers, hit flash, knockback
6. **CameraFollow** — Orthographic follow with dead zone
7. **InputMapper** — PC (WASD+click) and Deck (dual-stick) abstraction

## Key Decisions
- Orthographic camera — true 2.5D, simplifies aim to 2D
- Hitboxes: Melee = arc sector, Ranged = projectile, Explosive = circle
- Enemy AI: Simple state machine (chase → attack pattern)
- Damage numbers: Floating text, color-coded by damage type
- Input abstraction: IInputSource interface for PC/Deck swap

## Verification
- [ ] Player can move and attack simultaneously (no input lock)
- [ ] All 3 weapon types functional and distinct
- [ ] All 3 enemy archetypes spawn with correct behavior
- [ ] Hits register with visual/audio feedback
- [ ] Deck controls work: left stick move, right stick aim, A attack

---