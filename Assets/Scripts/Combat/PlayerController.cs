using UnityEngine;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Player controller with WASD movement and mouse aim.
    /// Implements twin-stick controls for PC (D-11, D-12).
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

        private Rigidbody2D rb;
        private Vector2 moveInput;
        private Vector2 aimInput;
        private bool isAttacking;

        private void Awake()
        {
            rb = GetComponent<Rigidbody2D>();
            rb.gravityScale = 0f;
            rb.freezeRotation = true;
            
            // Default to PC input if not set
            if (inputSource == null)
                inputSource = new PCInput();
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
            aimInput = inputSource.GetAim();
            isAttacking = inputSource.GetAttack();

            // Attack on input press
            if (isAttacking && weapons != null && weapons.Length > 0)
            {
                Attack();
            }
        }

        private void FixedUpdate()
        {
            // Apply movement
            Vector2 velocity = moveInput.normalized * moveSpeed;
            rb.velocity = velocity;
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
    }
}