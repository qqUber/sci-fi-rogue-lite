using UnityEngine;
using UnityEngine.InputSystem;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Input source using Unity Input System 1.19.
    /// Uses InputAction asset directly (no static InputSystem.actions).
    /// Supports both gamepad twin-stick and mouse/keyboard controls.
    /// </summary>
    public class InputSystemInputSource : IInputSource
    {
        private InputAction moveAction;
        private InputAction lookAction;
        private InputAction attackAction;
        private InputAction dashAction;

        // For mouse aiming in top-down 2D
        private Camera mainCamera;
        private Transform playerTransform;

        // Input Action Asset reference
        private InputActionAsset actionAsset;
        private InputActionMap playerMap;

        public InputSystemInputSource(Transform playerTransform = null)
        {
            // Find the player transform if not provided
            this.playerTransform = playerTransform;
            if (this.playerTransform == null)
            {
                var playerObj = GameObject.FindGameObjectWithTag("Player");
                if (playerObj != null)
                {
                    this.playerTransform = playerObj.transform;
                }
            }

            // Find the main camera
            mainCamera = Camera.main;

            // Load Input Actions from Resources (works without Project Settings)
            InitializeActions();
        }

        private void InitializeActions()
        {
            // Try to load the InputActionAsset from Resources
            // This is the correct way - doesn't require Project Settings
            actionAsset = Resources.Load<InputActionAsset>("InputSystem_Actions");
            
            if (actionAsset == null)
            {
                // Try direct asset loading as fallback
                actionAsset = UnityEngine.InputSystem.InputSystem.actions;
            }

            if (actionAsset != null)
            {
                // Find the Player action map
                playerMap = actionAsset.FindActionMap("Player");
                
                if (playerMap != null)
                {
                    moveAction = playerMap.FindAction("Move");
                    lookAction = playerMap.FindAction("Look");
                    attackAction = playerMap.FindAction("Attack");
                    dashAction = playerMap.FindAction("Sprint");

                    // Enable the action map
                    playerMap.Enable();
                    
                    Debug.Log("[InputSystemInputSource] Input actions loaded successfully");
                }
                else
                {
                    Debug.LogError("[InputSystemInputSource] Could not find 'Player' action map!");
                }
            }
            else
            {
                Debug.LogError("[InputSystemInputSource] Could not load InputActionAsset!");
            }
        }

        public Vector2 GetMove()
        {
            if (moveAction == null)
                return Vector2.zero;

            return moveAction.ReadValue<Vector2>();
        }

        public Vector2 GetAim()
        {
            // If we have a look action (gamepad right stick), use it
            if (lookAction != null)
            {
                Vector2 aimInput = lookAction.ReadValue<Vector2>();

                // If aim stick has significant input, return it directly
                if (aimInput.sqrMagnitude > 0.01f)
                {
                    return aimInput.normalized;
                }

                // If aim stick is neutral, fall back to movement direction
                if (moveAction != null)
                {
                    Vector2 moveInput = moveAction.ReadValue<Vector2>();
                    if (moveInput.sqrMagnitude > 0.01f)
                    {
                        return moveInput.normalized;
                    }
                }
            }

            // Fallback to mouse aiming for keyboard/mouse
            return GetMouseAim();
        }

        private Vector2 GetMouseAim()
        {
            if (mainCamera == null || playerTransform == null)
                return Vector2.right;

            // Get mouse position
            Vector2 mousePos = Mouse.current.position.ReadValue();

            // Convert to world position
            Vector3 mouseWorldPos = mainCamera.ScreenToWorldPoint(
                new Vector3(mousePos.x, mousePos.y, -mainCamera.transform.position.z));

            // Calculate aim direction from player to mouse
            Vector2 aimDir = new Vector2(
                mouseWorldPos.x - playerTransform.position.x,
                mouseWorldPos.y - playerTransform.position.y);

            return aimDir.normalized;
        }

        public bool GetAttack()
        {
            if (attackAction == null)
                return false;

            return attackAction.WasPressedThisFrame();
        }

        public bool GetDash()
        {
            if (dashAction == null)
                return false;

            return dashAction.WasPressedThisFrame();
        }

        /// <summary>
        /// Disables all input actions to prevent memory leaks.
        /// Call this when the input source is no longer needed.
        /// </summary>
        public void Disable()
        {
            if (playerMap != null)
            {
                playerMap.Disable();
            }
        }
    }
}
