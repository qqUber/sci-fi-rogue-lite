# External Integrations

**Analysis Date:** 2026-04-09

## APIs & External Services

**Steam Platform:**
- **Steamworks.NET** (com.rlabrecque.steamworks.net) - Steam SDK integration
  - Location: `Assets/com.rlabrecque.steamworks.net/`
  - Namespace: `Steamworks`
  - Used by: `Assets/Scripts/Steam/SteamManager.cs`
  - Features: Achievements, User Stats, Cloud Sync, Input

**Unity Services:**
- Unity Analytics 3.8.2 - Usage telemetry and analytics
- Unity Ads 4.17.0 - In-game advertising (configured but not core to gameplay)
- Unity Purchasing 5.2.1 - In-app purchase support

## Data Storage

**File Storage:**
- Local JSON files - Save data via `SaveManager.cs`
  - Meta saves: Persistent progression between runs
  - Checkpoint saves: Mid-run saves
  - Achievement/secret persistence: Unlock tracking

**Cloud Storage:**
- Steam Cloud - Achievements and stats via SteamUserStats API
  - Synced via `AchievementSystem.cs`

**Caching:**
- Not applicable - No external caching systems used

## Authentication & Identity

**Steam Authentication:**
- Steamworks.NET `SteamAPI.Init()` for initialization
- Managed via `Assets/Scripts/Steam/SteamManager.cs`
- Automatic detection of Steam runtime presence

## Monitoring & Observability

**Logging:**
- `StructuredLogger.cs` - Production logging with system prefixes
- Unity `Debug.Log/LogWarning/LogError` for development
- No external logging services (e.g., Sentry, DataDog) detected

**Error Tracking:**
- Unity Crash Reporting (built-in)
- Custom `CrashRecovery.cs` system for graceful degradation
- No third-party error tracking service

**Performance Monitoring:**
- `PerformanceMonitor.cs` - Real-time FPS and frame time tracking
- `FrameRateLimiter.cs` - Dynamic FPS limiting
- `ThermalMonitor.cs` - Platform thermal state (Steam Deck)

## CI/CD & Deployment

**Build Pipeline:**
- Unity Editor - Manual builds via Build Settings
- Target platforms: Windows x64, Linux x86_64 (Steam Deck)
- IL2CPP scripting backend recommended

**Steam Deployment:**
- Steamworks.NET for achievement and cloud sync
- Steam Deck Verified - 1280x800 native, 60fps target/30fps floor

## Environment Configuration

**Required Configuration:**
- None - Steam and Unity handle configuration internally

**Steam Integration:**
- `steam_appid.txt` - Required for Steam builds (project-specific)
- Located at project root for build time

## Webhooks & Callbacks

**Steam Callbacks:**
- SteamAPI.RunCallbacks() - Called every frame in SteamManager.Update()
- Handles: achievement unlocks, cloud sync, user stats

**Unity Callbacks:**
- Unity Services (Analytics, Ads, Purchasing) - No custom webhook endpoints

---

*Integration audit: 2026-04-09*