using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

namespace SciFiRogueLite.Input
{
    /// <summary>
    /// Controller navigation system for full UI navigation parity.
    /// Per UI-001: Full keyboard + controller parity.
    /// Per D-19, D-20: Soft magnetism and full parity with keyboard/mouse.
    /// Detects gamepad connection and toggles button prompts.
    /// </summary>
    public class ControllerNavigator : MonoBehaviour
    {
        public static ControllerNavigator Instance { get; private set; }

        [Header("Navigation Settings")]
        [SerializeField] private float navigationDeadzone = 0.5f;
        [SerializeField] private float repeatDelay = 0.5f;
        [SerializeField] private float repeatRate = 0.1f;

        [Header("Button Prompts")]
        [SerializeField] private GameObject keyboardPrompts;
        [SerializeField] private GameObject controllerPrompts;

        // Track navigation state
        private GameObject currentSelected;
        private float lastNavigationTime;
        private bool isGamepadActive;

        // Input state
        private Vector2 navigationInput;
        private bool submitPressed;
        private bool cancelPressed;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            // Detect initial gamepad state
            UpdateGamepadState();

            // Auto-select first element if none selected
            if (EventSystem.current != null && EventSystem.current.currentSelectedGameObject == null)
            {
                AutoSelectFirstElement();
            }
        }

        private void Update()
        {
            // Poll input state
            PollInput();

            // Check for gamepad connection changes
            bool wasGamepadActive = isGamepadActive;
            UpdateGamepadState();

            // Update button prompts on state change
            if (wasGamepadActive != isGamepadActive)
            {
                UpdateButtonPrompts();
            }

            // Process navigation
            if (navigationInput.sqrMagnitude > navigationDeadzone * navigationDeadzone)
            {
                HandleNavigation();
            }

            // Process actions
            if (submitPressed)
            {
                Submit();
            }

            if (cancelPressed)
            {
                Cancel();
            }
        }

        /// <summary>
        /// Poll input from Unity Input System (or legacy Input).
        /// Per D-20: Full parity with keyboard/mouse.
        /// </summary>
        private void PollInput()
        {
#if ENABLE_INPUT_SYSTEM
            // Unity Input System
            if (Gamepad.current != null)
            {
                navigationInput = Gamepad.current.leftStick.ReadValue();
                submitPressed = Gamepad.current.buttonSouth.wasPressedThisFrame; // A button
                cancelPressed = Gamepad.current.buttonEast.wasPressedThisFrame; // B button
            }
            else
            {
                // Fallback to keyboard
                navigationInput = new Vector2(
                    UnityEngine.Input.GetKeyDown(KeyCode.UpArrow) ? 1f : UnityEngine.Input.GetKeyDown(KeyCode.DownArrow) ? -1f : 0f,
                    UnityEngine.Input.GetKeyDown(KeyCode.RightArrow) ? 1f : UnityEngine.Input.GetKeyDown(KeyCode.LeftArrow) ? -1f : 0f
                );
                submitPressed = UnityEngine.Input.GetKeyDown(KeyCode.Return) || UnityEngine.Input.GetKeyDown(KeyCode.KeypadEnter);
                cancelPressed = UnityEngine.Input.GetKeyDown(KeyCode.Escape);
            }
#else
            // Legacy Input
            navigationInput = new Vector2(
                UnityEngine.Input.GetAxis("Horizontal"),
                UnityEngine.Input.GetAxis("Vertical")
            );
            submitPressed = UnityEngine.Input.GetButtonDown("Submit");
            cancelPressed = UnityEngine.Input.GetButtonDown("Cancel");
#endif
        }

        /// <summary>
        /// Navigate in a specific direction using Selectable.navigation.
        /// Per D-20: Full controller navigation parity.
        /// </summary>
        /// <param name="direction">Navigation direction (up/down/left/right)</param>
        public void Navigate(Vector2 direction)
        {
            if (EventSystem.current == null)
            {
                Debug.LogWarning("[ControllerNavigator] No EventSystem found");
                return;
            }

            currentSelected = EventSystem.current.currentSelectedGameObject;
            if (currentSelected == null)
            {
                AutoSelectFirstElement();
                return;
            }

            // Get Selectable component
            Selectable currentSelectable = currentSelected.GetComponent<Selectable>();
            if (currentSelectable == null)
            {
                Debug.LogWarning($"[ControllerNavigator] {currentSelected.name} has no Selectable component");
                return;
            }

            // Determine navigation direction
            Selectable next = null;
            if (Mathf.Abs(direction.x) > Mathf.Abs(direction.y))
            {
                // Horizontal navigation
                next = direction.x > 0 ? currentSelectable.FindSelectableOnRight() : currentSelectable.FindSelectableOnLeft();
            }
            else
            {
                // Vertical navigation
                next = direction.y > 0 ? currentSelectable.FindSelectableOnUp() : currentSelectable.FindSelectableOnDown();
            }

            // Select next element
            if (next != null)
            {
                EventSystem.current.SetSelectedGameObject(next.gameObject);
                currentSelected = next.gameObject;
            }
        }

        /// <summary>
        /// Handle navigation with repeat delay.
        /// Prevents navigation spam.
        /// </summary>
        private void HandleNavigation()
        {
            float timeSinceLastNavigation = Time.unscaledTime - lastNavigationTime;

            // Apply repeat delay/rate
            if (timeSinceLastNavigation < repeatDelay)
            {
                return;
            }

            if (timeSinceLastNavigation < repeatDelay + repeatRate)
            {
                return;
            }

            Navigate(navigationInput);
            lastNavigationTime = Time.unscaledTime;
        }

        /// <summary>
        /// Submit the current selection (A/Enter).
        /// Per D-20: Full parity with keyboard/mouse.
        /// </summary>
        public void Submit()
        {
            if (EventSystem.current == null)
            {
                Debug.LogWarning("[ControllerNavigator] No EventSystem found");
                return;
            }

            currentSelected = EventSystem.current.currentSelectedGameObject;
            if (currentSelected == null)
            {
                return;
            }

            // Trigger submit event
            ExecuteEvents.Execute(currentSelected, new PointerEventData(EventSystem.current), ExecuteEvents.submitHandler);
        }

        /// <summary>
        /// Cancel current action (B/Escape).
        /// Per D-20: Full parity with keyboard/mouse.
        /// </summary>
        public void Cancel()
        {
            if (EventSystem.current == null)
            {
                Debug.LogWarning("[ControllerNavigator] No EventSystem found");
                return;
            }

            currentSelected = EventSystem.current.currentSelectedGameObject;

            // Trigger cancel event
            if (currentSelected != null)
            {
                ExecuteEvents.Execute(currentSelected, new PointerEventData(EventSystem.current), ExecuteEvents.cancelHandler);
            }

            // Deselect current element
            EventSystem.current.SetSelectedGameObject(null);
        }

        /// <summary>
        /// Auto-select first valid UI element.
        /// Used when opening menus or when selection is lost.
        /// </summary>
        private void AutoSelectFirstElement()
        {
            if (EventSystem.current == null)
            {
                return;
            }

            // Find first Selectable in scene
            Selectable firstSelectable = Selectable.allSelectablesArray.Length > 0
                ? Selectable.allSelectablesArray[0]
                : null;

            if (firstSelectable != null)
            {
                EventSystem.current.SetSelectedGameObject(firstSelectable.gameObject);
                currentSelected = firstSelectable.gameObject;
            }
        }

        /// <summary>
        /// Update gamepad active state.
        /// Per D-20: Detect gamepad connection/disconnection.
        /// </summary>
        private void UpdateGamepadState()
        {
#if ENABLE_INPUT_SYSTEM
            isGamepadActive = Gamepad.current != null;
#else
            // Legacy input: check if any joystick is connected
            isGamepadActive = UnityEngine.Input.GetJoystickNames().Length > 0 &&
                              !string.IsNullOrEmpty(UnityEngine.Input.GetJoystickNames()[0]);
#endif
        }

        /// <summary>
        /// Update button prompts based on gamepad state.
        /// Shows controller prompts when gamepad active, keyboard otherwise.
        /// </summary>
        private void UpdateButtonPrompts()
        {
            if (keyboardPrompts != null)
            {
                keyboardPrompts.SetActive(!isGamepadActive);
            }

            if (controllerPrompts != null)
            {
                controllerPrompts.SetActive(isGamepadActive);
            }
        }

        /// <summary>
        /// Check if gamepad is currently active.
        /// </summary>
        public bool IsGamepadActive()
        {
            return isGamepadActive;
        }

        /// <summary>
        /// Get current selected GameObject.
        /// </summary>
        public GameObject GetCurrentSelected()
        {
            return currentSelected;
        }
    }
}
