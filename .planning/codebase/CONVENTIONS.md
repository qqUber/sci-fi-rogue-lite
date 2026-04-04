# Coding Conventions

**Analysis Date:** 2026-04-04

## Naming Patterns

**Files:**
- C# scripts use PascalCase (e.g., `PlayerController.cs`, `WeaponSystem.cs`)
- Scripts are organized in folders matching their namespace (e.g., `Assets/Scripts/Combat/` for `SciFiRogueLite.Combat` namespace)

**Classes:**
- PascalCase (e.g., `PlayerController`, `Weapon`, `MeleeWeapon`)
- Abstract base classes use abstract keyword and are meant for inheritance
- Derived classes inherit from base classes (e.g., `MeleeWeapon : Weapon`)

**Variables:**
- Public fields: PascalCase with `[Header]` and `[Tooltip]` attributes for inspector organization
- Protected/private fields: camelCase (e.g., `lastFired`, `playerTransform`, `hitbox`)
- Constants: Not observed in sampled code

**Methods:**
- PascalCase (e.g., `Initialize`, `Fire`, `CanFire`, `ConsumeAmmo`)
- Event handlers: PascalCase (e.g., `Awake`, `Start`, `Update`, `FixedUpdate`, `OnTriggerEnter2D`)
- Abstract methods marked with `abstract` keyword must be implemented by derived classes

**Parameters:**
- camelCase (e.g., `player`, `origin`, `direction`, `weaponIndex`)
- Descriptive names that indicate purpose

## Code Style

**Formatting:**
- No explicit formatting tool detected (.editorconfig, .clangformat not found)
- Consistent indentation: 4 spaces
- Braces on new line for namespaces, classes, methods
- Single line for simple property accessors
- XML documentation comments for public classes and methods

**Unity-Specific:**
- `[RequireComponent(typeof(...))]` attribute used to ensure dependencies
- `[Header("...")]` and `[Tooltip("...")]` attributes for inspector organization
- `MonoBehaviour` inheritance for Unity components
- Standard Unity message methods: `Awake()`, `Start()`, `Update()`, `FixedUpdate()`

## Import Organization

**Using Statements:**
- Grouped at top of file
- System namespaces first (System, System.Collections, etc.)
- Unity namespaces second (UnityEngine)
- Project namespaces last (SciFiRogueLite.*)
- No explicit sorting pattern observed, but logical grouping present

**Path Aliases:**
- Not applicable - Unity uses filesystem paths and assembly definitions
- Namespaces mirror folder structure (e.g., `SciFiRogueLite.Combat` in `Assets/Scripts/Combat/`)

## Error Handling

**Patterns:**
- Early returns for null checks (e.g., `if (weapons == null || weapons.Length == 0) return;`)
- Defensive programming with bounds checking (e.g., `if (currentWeapon >= weapons.Length) return;`)
- LayerMask.GetMask() used for physics layer checking instead of hardcoded integers
- No try/catch blocks observed in sampled code - relies on preventive checks
- Weapon fire methods check `CanFire()` before proceeding

## Logging

**Framework:**
- No explicit logging framework observed
- Debug.Log() not used in sampled code (reliant on visual feedback and inspector)
- Debug visualization via `OnDrawGizmosSelected()` for debugging ranges and areas

**Patterns:**
- Gizmos for visual debugging in editor (e.g., wire spheres for explosion radius)
- No runtime logging observed - game relies on visual/audio feedback

## Comments

**When to Comment:**
- XML documentation comments (`/// <summary>`) used for all public classes and methods
- Inline comments explain non-obvious calculations (e.g., angle conversions, lerp usage)
- TODO/FIXME comments not observed in sampled code

**XML Documentation:**
- Standard format: `<summary>`, `<remarks>`, `<param>`, `<returns>` where applicable
- Used consistently for public APIs
- Tooltips in inspector derived from `[Tooltip]` attributes on fields

## Function Design

**Size:**
- Methods generally small and focused (10-30 lines typical)
- Complex logic broken into private methods (e.g., `SpawnProjectile`, `PerformMeleeAttack`)
- Longest methods are Fire implementations in weapon classes (50-70 lines) due to configuration options

**Parameters:**
- Clear, descriptive names
- Unity-specific types used appropriately (Vector2, Transform, GameObject, LayerMask)
- Avoid primitive obsession - use Vector2 instead of separate x/y floats where appropriate

**Return Values:**
- Void returns common for Unity event methods and commands
- Boolean returns for validation methods (e.g., `CanFire()`)
- No complex return types observed - prefers output parameters or state changes

## Module Design

**Exports:**
- Public classes accessible within assembly
- Internal implementation details kept private/protected
- Abstract base classes define contracts for derived classes

**Barrel Files:**
- Not applicable - C# uses namespaces and assembly definitions
- Organization follows folder/namespace hierarchy