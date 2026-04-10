# Sci-Fi Rogue Lite — Prototype Goal

## Context

- **Unity Version:** 6.5 LTS with URP
- **Codebase Status:** All C# scripts written and compiled
- **Missing:** Assets, scenes, ScriptableObject configs
- **Goal:** Minimal playable prototype (1 level, 5 waves, combat loop, resource collection)

## Current State

- [x] Created `.planning/` with PROJECT.md, REQUIREMENTS.md, ROADMAP.md, config.json
- [x] Created Editor tools: PlaceholderGenerator, PrototypeConfigCreator, PrototypeSceneSetup
- [x] Created placeholder sprites (PNG) via Python script
- [x] Created ScriptableObject configs (WaveConfig, BiomeRoomDatabase)
- [x] Created scene with Player, Camera, Light, GlobalManagers
- [x] Created Player with PlayerController, HitDetection, WeaponSystem, Rigidbody2D, CircleCollider2D
- [ ] Created Enemy prefabs (needs manual creation in Unity)
- [ ] Assign prefabs to managers (needs manual in Unity)

## What This Project Creates

### Phase 1: Assets & Prefabs
- Placeholder sprites (32×32 PNG) - via Editor script
- URP materials - via Editor script

### Phase 2: Scene Setup
- Main scene with global managers - via Editor script
- Player spawn, Camera setup

### Phase 3: ScriptableObjects
- BiomeRoomDatabase (1 biome, 3 room templates)
- WaveConfig (5 waves)
- SkillTreeData (minimal 3 branches)
- AchievementDefinitions (3 achievements)

### Phase 4: Integration
- Connect prefabs to manager references
- Disable Steam integration
- Enable PlayerPrefs-based save

## Success Criteria

1. Main scene runs in Unity Editor without errors
2. Player moves (WASD) and shoots (left-click)
3. Enemies spawn in waves and chase player
4. Enemies drop resources on death
5. Level completes after wave 5
6. FPS ≥ 30

## Constraints

- Only 2D placeholder sprites
- No paid assets
- Prefabs in `Assets/Prefabs/`
- WFC uses existing code with primitive rooms