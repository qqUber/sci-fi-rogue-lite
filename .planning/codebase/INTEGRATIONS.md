# Integrations

## External Services

### Steam
- **Purpose:** Steam Deck optimization, achievements, cloud saves
- **Integration:** Steamworks.NET or official Steamworks SDK
- **Key files:** `Assets/Scripts/Steam/SteamManager.cs`
- **Features:** Achievements, cloud sync, controller detection

### Unity Services (Optional)
- **Unity Analytics** — Player behavior tracking
- **Unity Cloud Build** — Automated builds
- **Unity Engage** — Push notifications (future)

## Databases

### Local Storage
- **Type:** JSON files (Application.persistentDataPath)
- **Save files:** `save_meta.json`, `save_checkpoint.json`
- **Key files:** `Assets/Scripts/Progression/SaveManager.cs`

### ScriptableObjects
- **Type:** Unity asset-based database
- **Usage:** Weapon configs, recipe databases, biome definitions
- **Key files:** `Assets/Scripts/Crafting/RecipeDatabase.cs`, `Assets/Scripts/Generation/BiomeRoomDatabase.cs`

## No External APIs

The game does not currently integrate with:
- No authentication services
- No backend servers
- No third-party analytics (privacy-focused)
- No online multiplayer

## Modding Support

- **ModManager** — `Assets/Scripts/Modding/ModManager.cs`
- **Purpose:** Community mod support (future feature)
- **Implementation:** JSON mod loading from user directories

## Audio

- **Audio Manager** — `Assets/Scripts/Audio/AudioManager.cs`
- **Implementation:** Unity AudioSource with mixer support

## Networking

- **NetworkManager** — `Assets/Scripts/Networking/NetworkManager.cs`
- **Purpose:** Placeholder for future online features
- **Current state:** No actual networking implemented
