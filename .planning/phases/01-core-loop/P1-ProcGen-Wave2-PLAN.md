---
phase: 01-core-loop
plan: P1-ProcGen-Wave2
type: auto
wave: 2
depends_on: [P1-ProcGen]
autonomous: true
files_modified:
  - Assets/Scripts/Generation/BiomeRoomDatabase.cs
  - Assets/Scripts/Generation/ConnectivityValidator.cs
must_haves:
  - "[ ] Biome rooms have correct connection points (doors)"
  - "[ ] Connectivity validator prevents dead-end rooms"
  - "[ ] All biomes generate with appropriate visual themes"
---

# Plan P1-ProcGen-Wave2 — Biome Rooms + Connectivity Validation

## Objective
Implement biome-specific room templates and connectivity validation for procedural generation.

## Scope
- PROC-03: Biome-aware room templates (space stations, colonies, abandoned ships)
- PROC-04: Connectivity validation (no dead ends)

## Deliverables
1. Enhanced **BiomeRoomDatabase** — Room templates for 3 biomes with connection points
2. Enhanced **ConnectivityValidator** — Guarantees all paths lead to exit

## Key Decisions
- Rooms: 4-6 connection points max — ensures connectivity
- Validation: BFS path validation from spawn to exit

---