---
phase: 01-core-loop
plan: P1-ProcGen-Wave3
subsystem: Procedural Generation
tags: [seeds, noise, reproducibility]
dependency_graph:
  requires: [P1-ProcGen-Wave2]
  provides: [PROC-05, PROC-02]
  affects: [Combat, Progression]
tech_stack:
  added: [Perlin Noise]
  patterns: [Deterministic seeding, Noise-based detail placement]
key_files:
  modified:
    - Assets/Scripts/Generation/LevelSeedSystem.cs
    - Assets/Scripts/Generation/NoiseDetailGenerator.cs
decisions:
  - Seed formula: seed = hash(run_id + zone_index) for reproducibility
  - Variance seed separates detail placement from layout for variation within same macro layout
  - Perlin noise for prop/decoration/hazard placement with configurable density
metrics:
  duration: ~5 minutes
  completed_date: 2026-04-05
---

# Phase 1 Plan 1 Wave 3: Seed System + Detail Noise Summary

## Implementation Status: COMPLETE

The required functionality was already implemented in the base P1-ProcGen plan.

## Verification Results

| Must-Have | Status | Evidence |
|-----------|--------|----------|
| LevelSeedSystem generates reproducible layouts from seeds | ✅ PASS | GetSeed(runId, zoneIndex) with deterministic hash |
| NoiseDetailGenerator adds visual variety without breaking connectivity | ✅ PASS | Prop/decor/hazard placement with noise thresholds |
| Same seed produces identical macro layout across runs | ✅ PASS | System.Random with seed for deterministic layout |

## Key Features Already Present

**LevelSeedSystem.cs:**
- GetSeed(runId, zoneIndex) - deterministic layout seed
- GetVarianceSeed(layoutSeed, zoneIndex) - separates detail variance
- GetNewSeed() - fresh random seed
- GetEnemySeed(), GetLootSeed() - domain-specific seeds
- GetRandom(seed) - deterministic Random for layout
- GetUnitySeed() - positive int for Unity's Random

**NoiseDetailGenerator.cs:**
- AddDetails(Room, seed) - main entry point
- GenerateProps(), GenerateDecorations(), GenerateHazards() - noise-based placement
- ApplyBiomeVariance() - per-biome accent colors
- GetNoiseValue() - Perlin noise calculation
- SetNoiseScale(), SetDetailDensity() - runtime configuration

## Self-Check: PASSED

- [x] LevelSeedSystem has GetSeed() with hash-based determinism
- [x] NoiseDetailGenerator uses Perlin noise for placement
- [x] Variance seed separates detail from layout
- [x] Methods for enemy and loot seeds exist

## Commit Reference

Existing implementation from P1-ProcGen commit.
