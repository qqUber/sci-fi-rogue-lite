# Roadmap — Sci-Fi Rogue Lite Prototype

## Phase Structure

### Phase 1: Editor Tools & Assets (2 tasks)
**Duration:** Estimated 30 minutes
**Goal:** Create Editor scripts to generate assets programmatically

| Task | Description | Status |
|------|-------------|--------|
| 1.1 | Create PlaceholderGenerator.cs (generates placeholder PNGs via Texture2D) | ✅ Complete |
| 1.2 | Create URP DefaultLit material manually | ✅ Complete |

**Deliverables:**
- `Assets/Editor/PlaceholderGenerator.cs`
- `Assets/Materials/DefaultLit.mat` (via Editor script)

### Phase 2: Prefab Editor Tool (1 task)
**Duration:** Estimated 15 minutes
**Goal:** Create tool to generate prefab structure

| Task | Description | Status |
|------|-------------|--------|
| 2.1 | Document prefab structure (manual creation required in Unity) | ✅ Complete |

**Deliverables:**
- Documentation in PROTOTYPE_SETUP.md

### Phase 3: Scene Setup Tool (2 tasks)
**Duration:** Estimated 30 minutes
**Goal:** Create Editor script to set up scene automatically

| Task | Description | Status |
|------|-------------|--------|
| 3.1 | Create PrototypeSceneSetup.cs (adds all managers to scene) | ✅ Complete |
| 3.2 | Create Prototype_Main.unity scene file | ✅ Complete |

**Deliverables:**
- `Assets/Editor/PrototypeSceneSetup.cs`
- `Assets/Scenes/Prototype_Main.unity`

### Phase 4: ScriptableObject Tools (2 tasks)
**Duration:** Estimated 45 minutes
**Goal:** Create Editor scripts to generate configs

| Task | Description | Status |
|------|-------------|--------|
| 4.1 | Create PrototypeConfigCreator.cs (WaveConfig, BiomeRoomDatabase, SkillTree) | ✅ Complete |
| 4.2 | Test config creation in Unity Editor | ⏳ Pending |

**Deliverables:**
- `Assets/Editor/PrototypeConfigCreator.cs`
- Config `.asset` files in `Assets/Data/` (requires Unity Editor)

### Phase 5: Manual Integration (2 tasks)
**Duration:** Estimated 1 hour
**Goal:** Connect prefabs and configs in Unity Editor

| Task | Description | Status |
|------|-------------|--------|
| 5.1 | Assign prefabs to EnemyManager, WaveManager, etc. | ⏳ Pending (Unity Editor) |
| 5.2 | Configure SaveManager (PlayerPrefs) and disable Steam | ⏳ Pending (Unity Editor) |

**Deliverables:**
- Scene with all references configured

### Phase 6: Verification (1 task)
**Duration:** Estimated 30 minutes
**Goal:** Verify prototype runs correctly

| Task | Description | Status |
|------|-------------|--------|
| 6.1 | Test in Unity Editor: movement, combat, waves, resources, completion | ⏳ Pending (Unity Editor) |

**Deliverables:**
- Working prototype with all success criteria met

## Phase Dependencies

```
Phase 1 (Assets) ──┬──► Phase 2 (Prefabs) ──┬──► Phase 3 (Scene) ──┬──► Phase 6 (Verify)
                    │                        │
                    │                        └──► Phase 4 (Configs) ──┤
                    │                                                 │
                    └─────────────────────► Phase 5 (Integration) ───┘
```

## Success Criteria Summary

| Metric | Target |
|--------|--------|
| Scene opens without errors | ✅ |
| Player movement works | ✅ |
| Shooting works | ✅ |
| Enemy waves spawn | ✅ |
| Resources drop and collect | ✅ |
| Level completes after wave 5 | ✅ |
| FPS in editor | ≥ 30 |

## Notes

- All code already exists; only need to create Unity asset files
- Use primitive shapes (squares, circles) as placeholders
- WFC generation uses existing code with no room prefab complexity needed
- Steam integration disabled for prototype (can enable later)