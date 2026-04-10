# Codebase Concerns

**Analysis Date:** 2026-04-09

---

## Incomplete Implementations

### Missing WeaponDatabase Integration
- **Issue:** `WeaponSelectionUI` references a `WeaponDatabase` that does not exist
- **Files:** 
  - `Assets/Scripts/UI/WeaponSelectionUI.cs` (lines 61, 165)
- **Impact:** Weapon selection UI cannot load weapon data; TODO comments indicate this should load from database
- **Fix approach:** Create `WeaponDatabase` ScriptableObject or adjust UI to use existing weapon system

### Neural Network Not Implemented
- **Issue:** `AdaptiveNNComponent` uses rule-based behavior instead of actual neural network
- **Files:** `Assets/Scripts/AI/AdaptiveNNComponent.cs`
- **Impact:** AI adaptation uses deterministic rules rather than ML-based learning; comment states "Replaces mock neural network with deterministic rules"
- **Fix approach:** Implement actual neural network integration or document this as design decision

### Fog Volume Stub
- **Issue:** `FogVolume` class is a stub to resolve compilation errors
- **Files:** `Assets/Scripts/Core/FogVolume.cs`
- **Impact:** No actual volumetric fog implementation; placeholder class with no functionality
- **Fix approach:** Either implement volumetric fog or remove stub and fix compilation errors properly

### Boss Pattern Phase 2 Stubs
- **Issue:** Multiple boss pattern classes contain stub implementations for Phase 2
- **Files:**
  - `Assets/Scripts/Campaign/BossPatterns/VoidRiftPattern.cs` (lines 98, 156)
  - `Assets/Scripts/Campaign/BossPatterns/PoisonPoolPattern.cs` (line 84)
  - `Assets/Scripts/Campaign/BossPatterns/IceShardPattern.cs` (line 130)
- **Impact:** Boss attacks have placeholder behavior; comments indicate "full implementation in Phase 2"
- **Fix approach:** Implement Phase 2 boss attack patterns when that milestone is reached

---

## Technical Debt

### FindObjectOfType Usage
- **Issue:** 45 occurrences of `FindObjectOfType` / `FindObjectsOfType` throughout codebase
- **Files:** Multiple managers including `WaveSpawner`, `EnemyManager`, `SaveManager`, `AchievementSystem`
- **Impact:** Performance concern if called in Update/FixedUpdate loops; violates AGENTS.md rule "Never use FindObjectOfType in Update() loops"
- **Fix approach:** Cache references in Awake/Start or use dependency injection

### Unimplemented TODOs

| Location | Issue | Priority |
|----------|-------|----------|
| `WeaponSystem.cs:580` | Apply synergy effects (Freeze, Burn, etc.) | Medium |
| `NoiseDetailGenerator.cs:169` | Implement proper material override | Medium |
| `QuestGiverNPC.cs:62` | Implement prerequisite checking | Low |
| `AllyNPC.cs:311` | Integrate with actual attack animation | Medium |
| `AllyNPC.cs:327` | Add Heal method to PlayerCharacter | Medium |
| `ConnectivityValidator.cs:103` | Enhanced start room marker detection | Low |

### Placeholder Code

| Location | Issue |
|----------|-------|
| `BossEncounter.cs:197` | Placeholder for attack execution logic |
| `MiniBossSpawner.cs:275` | Placeholder return value |
| `QuestGiverNPC.cs:203` | Placeholder for location system integration |

---

## Test Coverage Gaps

### Stub Tests (Not Implemented)
The following test files contain stub implementations with no actual test logic:

- **TestBiomeData.cs** - Test stub for biome data validation (BIO-001)
- **TestWeaknessSystem.cs** - Stub for Wave 5 implementation (SYN-002)
- **TestSynergies.cs** - Stub for Wave 5 implementation (SYN-001)
- **TestWeaponData.cs** - Stub for Wave 4 implementation (WPN-001, WPN-002, WPN-003)
- **TestBossPhases.cs** - Stub for Wave 3 implementation (BOSS-001, BOSS-002, BOSS-003)
- **TestEnemyVariants.cs** - Stub for Wave 2 implementation (ENM-001, ENM-002, ENM-003)

**Risk:** These systems have no runtime test coverage; regressions may go undetected

**Priority:** High - These represent core game systems that need test implementation

---

## Performance Concerns

### Dynamic Resolution Mock Injection
- **Files:** 
  - `Assets/Scripts/Performance/DynamicResolutionScaler.cs`
  - `Assets/Scripts/Performance/Tests/DynamicResolutionTests.cs`
- **Issue:** Uses reflection-based mock injection for testing; runtime has fallback for both real and mock monitors
- **Impact:** Additional overhead from reflection in performance-critical code path
- **Mitigation:** Present only in test code; production uses direct reference

---

## Architecture Observations

### Singleton Pattern Usage
The codebase uses the singleton pattern extensively (noted in ARCHITECTURE.md):
- Identified singletons: SaveManager, DialogueManager, WaveManager, PerformanceMonitor, StoryFlags, ProgressionManager
- **Note:** No new singletons should be introduced without architectural review (matches AGENTS.md rule)

### Event Communication
- **Pattern:** Systems communicate through C# Action/event delegates
- **Quality:** Good separation of concerns; avoids tight coupling

### Input Abstraction
- **Pattern:** `IInputSource` interface decouples input from combat logic
- **Quality:** Good architecture; allows PC/Deck input switching

---

## Missing Features (Noted in Architecture)

1. **NetworkManager** - Scaffolded for future multiplayer support (`Assets/Scripts/Networking/NetworkManager.cs`)
2. **ModManager** - Community content loading scaffold (`Assets/Scripts/Modding/ModManager.cs`)
3. **Dynamic Resolution** - Partially implemented with test scaffolding

---

## Verification Notes

- **Steam Integration:** Verified working - SteamManager initializes properly
- **Save System:** Has error handling for file I/O failures
- **Logging:** Uses StructuredLogger consistently in new code; some legacy Debug.Log remains
- **No secrets detected:** No .env files or credentials in repository

---

*Concerns audit: 2026-04-09*