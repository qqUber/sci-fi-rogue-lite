---
phase: 01-core-loop
plan: P1-ProcGen
type: auto
wave: 1
depends_on: []
autonomous: true
files_modified:
  - Assets/Scripts/Generation/WfcGenerator.cs
  - Assets/Scripts/Generation/BiomeRoomDatabase.cs
  - Assets/Scripts/Generation/ConnectivityValidator.cs
  - Assets/Scripts/Generation/NoiseDetailGenerator.cs
  - Assets/Scripts/Generation/LevelSeedSystem.cs
must_haves:
  - "[ ] WFC produces valid layout for 100 consecutive seeds"
  - "[ ] All rooms reachable from spawn (path to exit exists)"
  - "[ ] Each biome generates distinct visual character"
  - "[ ] Same seed produces identical macro layout"
---

# Plan P1-ProcGen — Procedural Level Generation

## Objective
Implement WFC+Noise hybrid procedural generation producing playable levels with valid connectivity across 3 biome types.

## Scope
- PROC-01: WFC algorithm implementation
- PROC-02: Noise-based detail generation
- PROC-03: Biome-aware room templates (space stations, colonies, abandoned ships)
- PROC-04: Connectivity validation (no dead ends)
- PROC-05: Deterministic seed + variance
- LOOP-01: Level start/exit connectivity
- LOOP-02: Resource placement in rooms

## Deliverables
1. **WfcGenerator.cs** — Core WFC algorithm with constraint propagation
2. **BiomeRoomDatabase** — Room templates for 3 biomes with connection points
3. **ConnectivityValidator** — Guarantees all paths lead to exit
4. **NoiseDetailGenerator** — Adds variance (props, decorations) post-WFC
5. **Level seed system** — Seed input → reproducible layout + variance seed

## Key Decisions
- Use slot-based WFC (not wavefunction-collapse library) — full control
- Rooms: 4-6 connection points max — ensures connectivity
- Validation: Floyd-Warshall path check to exit before spawn
- Seeds: `seed = hash(run_id + zone_index)` for reproducibility

## Verification
- [ ] WFC produces valid layout for 100 consecutive seeds
- [ ] All rooms reachable from spawn (path to exit exists)
- [ ] Each biome generates distinct visual character
- [ ] Same seed produces identical macro layout

---