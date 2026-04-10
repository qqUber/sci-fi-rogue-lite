using UnityEngine;
using SciFiRogueLite.Player;
using SciFiRogueLite.Input;
using SciFiRogueLite.Tutorial;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Player controller with WASD movement and mouse aim.
    /// Implements twin-stick controls for PC (D-11, D-12).
    /// Integrates aim assist for gamepad targeting (D-19, UI-002).
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement")]
        [Tooltip("Base movement speed in units/second")]
        public float moveSpeed = 5f;

        [Header("Combat")]
        [Tooltip("Available weapons the player can use")]
        public Weapon[] weapons;

        [Tooltip("Index of currently selected weapon")]
        public int currentWeapon;

        [Header("Input")]
        [Tooltip("Input source (PC or Deck)")]
        public IInputSource inputSource;

        [Header("Aim Assist")]
        [Tooltip("Aim assist component reference (auto-found if null)")]
        public AimAssist aimAssist;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private Vector2 aimInput;
    private Vector2 rawAimInput; // For debugging
    private bool isAttacking;

    // Tutorial tracking (per D-25: contextual triggers)
    private bool hasTriggeredWeaponTutorial = false;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;

            // Default to PC input if not set
            if (inputSource == null)
                inputSource = new PCInput();

            // Find AimAssist if not assigned
            if (aimAssist == null)
            {
                aimAssist = AimAssist.Instance;
                if (aimAssist == null)
                {
                    // Try to find in scene
                    aimAssist = Object.FindAnyObjectByType<AimAssist>();
                }
            }
        }

        private void Start()
        {
            if (weapons != null && weapons.Length > 0 && currentWeapon < weapons.Length)
            {
                weapons[currentWeapon].Initialize(transform);
            }
        }

        private void Update()
        {
            // Get input from abstraction layer
            moveInput = inputSource.GetMove();
            rawAimInput = inputSource.GetAim();
            isAttacking = inputSource.GetAttack();

            // Apply aim assist if gamepad is active and assist enabled
            if (IsGamepadActive() && aimAssist != null && aimAssist.assistEnabled)
            {
                aimInput = aimAssist.GetAimAssistPosition(rawAimInput, transform.position);
            }
            else
            {
                aimInput = rawAimInput;
            }

        // Attack on input press
        if (isAttacking && weapons != null && weapons.Length > 0)
        {
            Attack();

            // Trigger first weapon tutorial (D-25: contextual triggers)
            if (!hasTriggeredWeaponTutorial)
            {
                TriggerWeaponTutorial();
            }
        }
        }

        private void FixedUpdate()
        {
            // Apply movement
            Vector2 velocity = moveInput.normalized * moveSpeed;
            rb.linearVelocity = velocity;
        }

        /// <summary>
        /// Fire the current weapon in the aim direction.
        /// </summary>
        public void Attack()
        {
            if (weapons == null || weapons.Length == 0) return;
            if (currentWeapon >= weapons.Length) return;
            
            weapons[currentWeapon].Fire(transform, aimInput);
        }

        /// <summary>
        /// Switch to a different weapon by index.
        /// </summary>
        public void SwitchWeapon(int weaponIndex)
        {
            if (weapons == null || weaponIndex >= weapons.Length) return;
            currentWeapon = weaponIndex;
        }

        /// <summary>
        /// Get current facing direction for visual effects.
        /// </summary>
        public Vector2 GetAimDirection()
        {
            return aimInput.normalized;
        }

        /// <summary>
        /// Get raw aim input (before assist) for debugging.
        /// </summary>
        public Vector2 GetRawAimInput()
        {
            return rawAimInput.normalized;
        }

    /// <summary>
    /// Check if gamepad is currently active.
    /// Uses ControllerNavigator if available, else checks Input System.
    /// </summary>
    private bool IsGamepadActive()
    {
        if (ControllerNavigator.Instance != null)
        {
            return ControllerNavigator.Instance.IsGamepadActive();
        }
#if ENABLE_INPUT_SYSTEM
        return UnityEngine.InputSystem.Gamepad.current != null;
#else
        return false;
#endif
    }

    /// <summary>
    /// Trigger first weapon pickup tutorial (D-25: contextual triggers).
    /// </summary>
    private void TriggerWeaponTutorial()
    {
        if (TutorialSystem.Instance != null)
        {
            TutorialSystem.Instance.TriggerTutorial("first_weapon_pickup");
            hasTriggeredWeaponTutorial = true;
        }
    }

    /// <summary>
    /// Public method to trigger weapon tutorial (called by pickup system).
    /// </summary>
    public void OnWeaponPickup()
    {
        if (!hasTriggeredWeaponTutorial)
        {
            TriggerWeaponTutorial();
        }
    }
    }
}
