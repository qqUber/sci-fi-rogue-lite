using UnityEngine;
using System.Collections.Generic;
using SciFiRogueLite.Player;
using SciFiRogueLite.Input;
using SciFiRogueLite.Tutorial;
using SciFiRogueLite.Data;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Player controller with WASD movement and mouse aim.
    /// Implements twin-stick controls for PC (D-11, D-12).
    /// Integrates aim assist for gamepad targeting (D-19, UI-002).
    /// 
    /// Uses WeaponData (ScriptableObject) for weapon configuration.
    /// Weapons are instantiated at runtime from data - no abstract class serialization.
    /// This matches Dead Cells/Hades pattern where weapons are data-driven.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("Base movement speed in units/second")]
        public float moveSpeed = 5f;

        [Header("Weapons (Data-Driven)")]
        [Tooltip("Weapon data assets - creates weapons at runtime")]
        public WeaponData[] weaponData;

        [Tooltip("Index of currently selected weapon")]
        public int currentWeaponIndex;

        [Header("Input")]
        [Tooltip("Input source (PC or Deck)")]
        public IInputSource inputSource;

        [Header("Aim Assist")]
        [Tooltip("Aim assist component reference (auto-found if null)")]
        public AimAssist aimAssist;

        // Runtime weapon instances
        private List<Weapon> weapons = new List<Weapon>();
        private Weapon currentWeapon;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 aimInput;
    private Vector2 rawAimInput;
    private bool isAttacking;
    private bool isDashing;

    // Dash component
    private PlayerDash playerDash;

    // Tutorial tracking
    private bool hasTriggeredWeaponTutorial = false;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            // Initialize input
            if (inputSource == null)
            {
                try
                {
                    inputSource = new InputSystemInputSource(transform);
                    Debug.Log("[PlayerController] Using InputSystemInputSource (Input System 1.19)");
                }
                catch (System.Exception e)
                {
                    Debug.LogWarning($"[PlayerController] Failed to initialize InputSystemInputSource: {e.Message}. Falling back to PCInput.");
                    inputSource = new PCInput();
                }
            }

        // Find AimAssist
        if (aimAssist == null)
        {
            aimAssist = AimAssist.Instance;
            if (aimAssist == null)
            {
                aimAssist = Object.FindAnyObjectByType<AimAssist>();
            }
        }

        // Get or add PlayerDash component
        playerDash = GetComponent<PlayerDash>();
        if (playerDash == null)
        {
            playerDash = gameObject.AddComponent<PlayerDash>();
        }

        // Create weapons from data
        InitializeWeapons();
    }

        /// <summary>
        /// Create weapon instances from WeaponData assets.
        /// This is the Dead Cells/Hades pattern - weapons are data-driven.
        /// </summary>
        private void InitializeWeapons()
        {
            weapons.Clear();

            if (weaponData == null || weaponData.Length == 0)
            {
                Debug.LogWarning("[PlayerController] No weapon data assigned. Player will have no weapons.");
                return;
            }

            for (int i = 0; i < weaponData.Length; i++)
            {
                WeaponData data = weaponData[i];
                if (data == null)
                {
                    Debug.LogWarning($"[PlayerController] Weapon data at index {i} is null, skipping.");
                    continue;
                }

                Weapon weapon = CreateWeaponFromData(data, i);
                if (weapon != null)
                {
                    weapons.Add(weapon);
                    Debug.Log($"[PlayerController] Created weapon: {data.weaponName}");
                }
            }

            // Set current weapon
            if (weapons.Count > 0 && currentWeaponIndex < weapons.Count)
            {
                currentWeapon = weapons[currentWeaponIndex];
            }
            else if (weapons.Count > 0)
            {
                currentWeapon = weapons[0];
                currentWeaponIndex = 0;
            }
        }

        /// <summary>
        /// Create a weapon instance from WeaponData.
        /// Instantiates the appropriate Weapon subclass based on data configuration.
        /// </summary>
        private Weapon CreateWeaponFromData(WeaponData data, int index)
        {
            // Create weapon GameObject as child
            GameObject weaponObj = new GameObject($"Weapon_{data.weaponName}_{index}");
            weaponObj.transform.SetParent(transform, false);
            weaponObj.transform.localPosition = Vector3.zero;

            Weapon weapon = null;

            // Determine weapon type from element (or add explicit type to WeaponData)
            // For now, default to RangedWeapon for most types
            switch (data.element)
            {
                case WeaponElement.Explosive:
                    weapon = weaponObj.AddComponent<ExplosiveWeapon>();
                    break;
                default:
                    weapon = weaponObj.AddComponent<RangedWeapon>();
                    break;
            }

            // Initialize with data
            weapon.Initialize(data);

            return weapon;
        }

        private void Start()
        {
            // Weapons are already initialized in Awake
        }

    private void Update()
    {
        // Get input
        moveInput = inputSource.GetMove();
        rawAimInput = inputSource.GetAim();
        isAttacking = inputSource.GetAttack();
        isDashing = inputSource.GetDash();

        // Apply aim assist
        if (IsGamepadActive() && aimAssist != null && aimAssist.assistEnabled)
        {
            aimInput = aimAssist.GetAimAssistPosition(rawAimInput, transform.position);
        }
        else
        {
            aimInput = rawAimInput;
        }

        // Dash (GDD 9.2: 0.2s invulnerability)
        if (isDashing && playerDash != null && !playerDash.IsDashing)
        {
            Vector2 dashDir = moveInput.sqrMagnitude > 0.01f ? moveInput : aimInput;
            playerDash.TryDash(dashDir);
        }

        // Attack
        if (isAttacking && currentWeapon != null && (playerDash == null || !playerDash.IsDashing))
        {
            Attack();

            if (!hasTriggeredWeaponTutorial)
            {
                TriggerWeaponTutorial();
            }
        }
    }

    private void FixedUpdate()
    {
        // Don't apply movement velocity while dashing (PlayerDash handles its own velocity)
        if (playerDash != null && playerDash.IsDashing)
        {
            return;
        }

        Vector2 velocity = moveInput.normalized * moveSpeed;
        rb.linearVelocity = velocity;
    }

        /// <summary>
        /// Fire the current weapon.
        /// </summary>
        public void Attack()
        {
            if (currentWeapon == null) return;
            currentWeapon.Fire(transform, aimInput);
        }

        /// <summary>
        /// Switch to a different weapon by index.
        /// </summary>
        public void SwitchWeapon(int weaponIndex)
        {
            if (weaponIndex < 0 || weaponIndex >= weapons.Count) return;
            currentWeaponIndex = weaponIndex;
            currentWeapon = weapons[currentWeaponIndex];
        }

        /// <summary>
        /// Get current facing direction.
        /// </summary>
        public Vector2 GetAimDirection()
        {
            return aimInput.normalized;
        }

        /// <summary>
        /// Get raw aim input for debugging.
        /// </summary>
        public Vector2 GetRawAimInput()
        {
            return rawAimInput.normalized;
        }

        /// <summary>
        /// Add a new weapon from WeaponData.
        /// Used for weapon pickups (Hades/Dead Cells pattern).
        /// </summary>
        public void AddWeapon(WeaponData data)
        {
            if (data == null) return;

            Weapon weapon = CreateWeaponFromData(data, weapons.Count);
            if (weapon != null)
            {
                weapons.Add(weapon);
                Debug.Log($"[PlayerController] Picked up weapon: {data.weaponName}");
            }
        }

        private void OnDestroy()
        {
            if (inputSource is InputSystemInputSource inputSystemSource)
            {
                inputSystemSource.Disable();
            }
        }

        private bool IsGamepadActive()
        {
            if (ControllerNavigator.Instance != null)
            {
                return ControllerNavigator.Instance.IsGamepadActive();
            }

            try
            {
                return UnityEngine.InputSystem.Gamepad.current != null;
            }
            catch (System.Exception)
            {
                return false;
            }
        }

        private void TriggerWeaponTutorial()
        {
            if (TutorialSystem.Instance != null)
            {
                TutorialSystem.Instance.TriggerTutorial("first_weapon_pickup");
                hasTriggeredWeaponTutorial = true;
            }
        }

        public void OnWeaponPickup()
        {
            if (!hasTriggeredWeaponTutorial)
            {
                TriggerWeaponTutorial();
            }
        }
    }
}
