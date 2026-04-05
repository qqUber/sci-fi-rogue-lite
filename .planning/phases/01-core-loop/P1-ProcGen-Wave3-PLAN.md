---
phase: 01-core-loop
plan: P1-ProcGen-Wave3
type: auto
wave: 3
depends_on: [P1-ProcGen-Wave2]
autonomous: true
files_modified:
  - Assets/Scripts/Generation/LevelSeedSystem.cs
  - Assets/Scripts/Generation/NoiseDetailGenerator.cs
must_haves:
  - "[ ] LevelSeedSystem generates reproducible layouts from seeds"
  - "[ ] NoiseDetailGenerator adds visual variety without breaking connectivity"
  - "[ ] Same seed produces identical macro layout across runs"
---

# Plan P1-ProcGen-Wave3 — Seed System + Detail Noise

## Objective
Implement deterministic seed system and noise-based detail generation for procedural levels.

## Scope
- PROC-05: Deterministic seed + variance
- PROC-02: Noise-based detail generation

## Deliverables
1. Enhanced **LevelSeedSystem** — Seed input → reproducible layout + variance seed
2. Enhanced **NoiseDetailGenerator** — Adds variance (props, decorations) post-WFC

## Key Decisions
- Seeds: `seed = hash(run_id + zone_index)` for reproducibility
- Noise: Perlin noise for scattered content placement

---