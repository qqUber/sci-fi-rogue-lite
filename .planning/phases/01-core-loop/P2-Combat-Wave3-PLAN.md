---
phase: 01-core-loop
plan: P2-Combat-Wave3
type: auto
wave: 3
depends_on: [P2-Combat-Wave2]
autonomous: true
files_modified:
  - Assets/Scripts/Combat/WeaponSystem.cs
  - Assets/Scripts/Combat/EnemyManager.cs
  - Assets/Scripts/Combat/InputMapper.cs
must_haves:
  - "[ ] WeaponSystem has balanced parameters for all 3 weapon types"
  - "[ ] EnemyManager spawns enemies with appropriate frequency and behavior"
  - "[ ] InputMapper correctly maps PC and Deck controls"
  - "[ ] CameraFollow provides smooth tracking with dead zone"
---

# Plan P2-Combat-Wave3 — Full Combat Tuning + Input Mapping

## Objective
Complete combat system tuning and implement input mapping for PC and Steam Deck.

## Scope
- COMB-02: Weapon system tuning
- COMB-03: Enemy archetype tuning
- COMB-06: Camera following with dead zone
- DECK-03: Deck control mapping (left stick + right stick aim + A)

## Deliverables
1. Enhanced **WeaponSystem** — Tuned weapon parameters for balance
2. Enhanced **EnemyManager** — Balanced enemy spawn rates and behaviors
3. Enhanced **InputMapper** — PC (WASD+click) and Deck (dual-stick) abstraction
4. Enhanced **CameraFollow** — Orthographic follow with dead zone tuning

## Key Decisions
- Weapon tuning: Adjusted damage, fire rate, and recoil for each weapon type
- Enemy tuning: Balanced health, damage, and spawn frequency per archetype
- Input abstraction: Unified interface for PC and Deck controls
- Camera: Dead zone prevents excessive camera movement on small inputs

---