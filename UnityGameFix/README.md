# Unity Game Complete Fix - ONE CLICK SOLUTION

## Problem Analysis

From Unity Console, the main issues were:
1. **"The referenced script on this Behaviour is missing!"** - BasicProjectile, FastWeak, SlowStrong prefabs have no scripts attached
2. **"Weapon class is abstract"** - Already fixed in previous session
3. **Black screen** - No visual elements (floor, camera setup, sprites)

## Solution

This fix creates a COMPLETE game framework:
- Working projectile system with collision
- Working enemy AI (chasing and ranged)
- Visual scene (floor, walls, camera)
- HUD (health bar, wave counter)
- One-click editor setup

---

## Installation Instructions

### Step 1: Copy Scripts to Your Unity Project

Copy ALL folders from `UnityGameFix/` to your Unity project:

```
UnityGameFix/Scripts/  → Assets/Scripts/
UnityGameFix/Editor/   → Assets/Editor/
```

Specific mapping:
- `Scripts/Combat/Projectile.cs` → `Assets/Scripts/Combat/Projectile.cs`
- `Scripts/Combat/EnemyBase.cs` → `Assets/Scripts/Combat/EnemyBase.cs`
- `Scripts/Combat/IDamageable.cs` → `Assets/Scripts/Combat/IDamageable.cs`
- `Scripts/Combat/CharacterHealth.cs` → `Assets/Scripts/Combat/CharacterHealth.cs`
- `Scripts/Enemy/ChasingEnemy.cs` → `Assets/Scripts/Enemy/ChasingEnemy.cs`
- `Scripts/Enemy/RangedEnemy.cs` → `Assets/Scripts/Enemy/RangedEnemy.cs`
- `Scripts/Core/GameCamera.cs` → `Assets/Scripts/Core/GameCamera.cs`
- `Scripts/Core/ArenaRoom.cs` → `Assets/Scripts/Core/ArenaRoom.cs`
- `Scripts/UI/GameHUD.cs` → `Assets/Scripts/UI/GameHUD.cs`
- `Editor/OneClickGameSetup.cs` → `Assets/Editor/OneClickGameSetup.cs`

### Step 2: Run ONE-CLICK Setup

In Unity menu bar:
```
GSD Tools → ONE-CLICK FIX - Create Complete Game
```

This will:
1. Create BasicProjectile prefab with Projectile script
2. Create FastWeakEnemy, SlowStrongEnemy, RangedEnemy prefabs
3. Create Player visual (green circle sprite)
4. Setup scene with Arena (floor + walls)
5. Setup camera (orthographic, follows player)
6. Create HUD (health bar, wave counter)
7. Configure EnemyManager with proper prefab references

### Step 3: Press Play!

The game should now:
- Show a dark gray floor arena
- Show green circle player in center
- Show colored enemy circles spawning
- WASD movement works
- Mouse aim works
- Left-click shoots cyan projectiles
- Enemies take damage and die

---

## What Each Script Does

### Projectile.cs
Core projectile behavior:
- Moves in a direction at configurable speed
- Damages enemies (player projectiles) or player (enemy projectiles)
- Self-destructs after lifetime or on hit
- Uses Rigidbody2D for physics

### EnemyBase.cs (Abstract)
Base class for all enemies:
- Health system with damage and death
- Player detection
- Damage player on contact
- Visual feedback (red flash on hit)

### ChasingEnemy.cs
Melee enemy AI:
- Detects player in range
- Chases player
- Attacks when close
- Configurable detection/attack ranges

### RangedEnemy.cs
Ranged enemy AI:
- Maintains optimal distance
- Strafes to avoid being hit
- Shoots projectiles at player
- Retreats if player gets too close

### ArenaRoom.cs
Visual scene setup:
- Creates floor sprite
- Creates wall sprites with colliders
- Sets camera bounds
- Provides random spawn positions

### GameCamera.cs
Top-down camera:
- Follows player
- Stays within arena bounds
- Orthographic projection

### GameHUD.cs
UI overlay:
- Health bar (updates with player health)
- Wave counter
- Damage flash effect

### OneClickGameSetup.cs
Editor tool:
- Creates all prefabs
- Sets up scene
- Configures managers
- Run from GSD Tools menu

---

## Input System

The game uses Unity's Input System package. Based on console logs:
- `[PlayerController] Using InputSystemInputSource` - Input System is working

If you want pure Input System (no "Both" mode):
1. Go to Edit → Project Settings → Player
2. Set "Active Input Handling" to "Input System Package (New)"
3. This disables legacy Input Manager

Note: Unity 6.x has limited Input System support. If issues arise, use "Both" mode.

---

## Troubleshooting

### "The referenced script is missing!"
- Run ONE-CLICK FIX again
- Check that scripts are in correct folders
- Check for compilation errors

### Black screen
- Run ONE-CLICK FIX to create Arena
- Check Main Camera exists and has GameCamera script
- Check camera is at z = -10

### Player won't move
- Check PlayerController exists on Player
- Check Input System is configured
- Try "Both" mode in Project Settings

### Enemies don't spawn
- Check EnemyManager has prefab references
- Check WaveManager/WaveSpawner exists
- Check console for errors

### Projectiles don't damage
- Check Projectile script on prefab
- Check enemy has "Enemy" tag
- Check enemy has EnemyBase or CharacterHealth component

---

## Next Steps

After the game works:
1. Replace circle sprites with your game art
2. Add animations to PlayerController
3. Add sound effects
4. Implement upgrade system
5. Add more enemy types
6. Create multiple arenas/rooms

---

## File Structure

```
Assets/
├── Scripts/
│   ├── Combat/
│   │   ├── Projectile.cs
│   │   ├── EnemyBase.cs
│   │   ├── IDamageable.cs
│   │   ├── CharacterHealth.cs
│   │   └── PlayerController.cs (existing)
│   ├── Enemy/
│   │   ├── ChasingEnemy.cs
│   │   └── RangedEnemy.cs
│   ├── Core/
│   │   ├── GameCamera.cs
│   │   └── ArenaRoom.cs
│   ├── UI/
│   │   └── GameHUD.cs
│   └── (other existing scripts)
├── Editor/
│   └── OneClickGameSetup.cs
├── Prefabs/
│   ├── Combat/
│   │   └── BasicProjectile.prefab (created by ONE-CLICK)
│   ├── Enemies/
│   │   ├── FastWeakEnemy.prefab (created by ONE-CLICK)
│   │   ├── SlowStrongEnemy.prefab (created by ONE-CLICK)
│   │   └── RangedEnemy.prefab (created by ONE-CLICK)
│   └── Characters/
│       └── Player.prefab (existing or created by ONE-CLICK)
└── Scenes/
    └── Prototype_Main.unity (existing)
```
