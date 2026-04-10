using UnityEngine;

namespace SciFiRogueLite.Combat
{
    /// <summary>
    /// Input abstraction interface for PC and Steam Deck controls.
    /// PC: WASD + mouse, Deck: dual-stick (D-11, D-12, D-13, D-14).
    /// </summary>
    public interface IInputSource
    {
        Vector2 GetMove();
        Vector2 GetAim();
        bool GetAttack();
        bool GetDash();
    }

    /// <summary>
    /// PC input - WASD movement + mouse aim + left click attack.
    /// </summary>
    [System.Serializable]
    public class PCInput : IInputSource
    {
        [Header("Movement")]
        public string horizontalAxis = "Horizontal";
        public string verticalAxis = "Vertical";

        [Header("Mouse")]
        public string fireButton = "Fire1";

        [Header("Keyboard")]
        public KeyCode dashKey = KeyCode.LeftShift;
        public KeyCode weapon1Key = KeyCode.Alpha1;
        public KeyCode weapon2Key = KeyCode.Alpha2;
        public KeyCode weapon3Key = KeyCode.Alpha3;

        private Vector2 cachedMove;
        private Vector2 cachedAim;

        public Vector2 GetMove()
        {
            float h = UnityEngine.Input.GetAxisRaw(horizontalAxis);
            float v = UnityEngine.Input.GetAxisRaw(verticalAxis);
            cachedMove = new Vector2(h, v).normalized;
            return cachedMove;
        }

        public Vector2 GetAim()
        {
            if (Camera.main == null)
            {
                return Vector2.right;
            }

            Vector3 mousePos = UnityEngine.Input.mousePosition;
            mousePos.z = -Camera.main.transform.position.z;

            Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);
            Vector2 playerPos = GetPlayerPosition();

            cachedAim = (new Vector2(worldPos.x, worldPos.y) - playerPos).normalized;
            return cachedAim;
        }

        public bool GetAttack()
        {
            return UnityEngine.Input.GetButtonDown(fireButton);
        }

        public bool GetDash()
        {
            return UnityEngine.Input.GetKeyDown(dashKey);
        }

        private Vector2 GetPlayerPosition()
        {
            GameObject player = null;
            try
            {
                player = GameObject.FindGameObjectWithTag("Player");
            }
            catch (UnityException)
            {
            }

            if (player == null)
            {
                PlayerController controller = Object.FindAnyObjectByType<PlayerController>();
                if (controller != null)
                {
                    player = controller.gameObject;
                }
            }

            if (player != null)
            {
                return player.transform.position;
            }
            return Vector2.zero;
        }

        public int GetWeaponSwitch()
        {
            if (UnityEngine.Input.GetKeyDown(weapon1Key)) return 0;
            if (UnityEngine.Input.GetKeyDown(weapon2Key)) return 1;
            if (UnityEngine.Input.GetKeyDown(weapon3Key)) return 2;
            return -1;
        }
    }

    /// <summary>
    /// Steam Deck input - dual stick (left move, right aim) + A button attack.
    /// </summary>
    [System.Serializable]
    public class DeckInput : IInputSource
    {
        [Header("Movement Stick")]
        public string moveHorizontal = "JoystickX1";
        public string moveVertical = "JoystickY1";
        public float deadZone = 0.2f;

        [Header("Aim Stick")]
        public string aimHorizontal = "JoystickX2";
        public string aimVertical = "JoystickY2";

        [Header("Buttons")]
        public string attackButton = "Jump";
        public string dashButton = "Fire1";
        public string switchWeaponButton = "Fire2";

        private Vector2 cachedMove;
        private Vector2 cachedAim;

        public Vector2 GetMove()
        {
            float h = UnityEngine.Input.GetAxis(moveHorizontal);
            float v = -UnityEngine.Input.GetAxis(moveVertical);

            Vector2 input = new Vector2(h, v);

            if (input.magnitude < deadZone)
            {
                cachedMove = Vector2.zero;
            }
            else
            {
                cachedMove = input.normalized;
            }

            return cachedMove;
        }

        public Vector2 GetAim()
        {
            float h = UnityEngine.Input.GetAxis(aimHorizontal);
            float v = -UnityEngine.Input.GetAxis(aimVertical);

            Vector2 input = new Vector2(h, v);

            if (input.magnitude < deadZone)
            {
                if (cachedMove != Vector2.zero)
                {
                    cachedAim = cachedMove;
                }
                else
                {
                    cachedAim = Vector2.right;
                }
            }
            else
            {
                cachedAim = input.normalized;
            }

            return cachedAim;
        }

        public bool GetAttack()
        {
            return UnityEngine.Input.GetButtonDown(attackButton);
        }

        public bool GetDash()
        {
            return UnityEngine.Input.GetButtonDown(dashButton);
        }

        public bool GetSwitchWeapon()
        {
            return UnityEngine.Input.GetButtonDown(switchWeaponButton);
        }

        public bool GetPause()
        {
            return UnityEngine.Input.GetButtonDown("Submit");
        }
    }

    /// <summary>
    /// Input mapper that automatically selects PC or Deck based on detected input.
    /// </summary>
    public class InputMapper : MonoBehaviour
    {
        [Header("Input Sources")]
        public PCInput pcInput;
        public DeckInput deckInput;

        [Header("Current")]
        [Tooltip("Currently active input source")]
        public IInputSource currentInput;

        [Tooltip("Is currently using Deck controls")]
        public bool isUsingDeck;

        private void Awake()
        {
            if (pcInput == null) pcInput = new PCInput();
            if (deckInput == null) deckInput = new DeckInput();

            currentInput = pcInput;
            isUsingDeck = false;
        }

        private void Update()
        {
            DetectInputType();
        }

        private void DetectInputType()
        {
            bool hasJoystickInput =
                Mathf.Abs(UnityEngine.Input.GetAxis("JoystickX1")) > 0.1f ||
                Mathf.Abs(UnityEngine.Input.GetAxis("JoystickY1")) > 0.1f ||
                Mathf.Abs(UnityEngine.Input.GetAxis("JoystickX2")) > 0.1f ||
                Mathf.Abs(UnityEngine.Input.GetAxis("JoystickY2")) > 0.1f;

            bool wasUsingDeck = isUsingDeck;

            if (hasJoystickInput)
            {
                currentInput = deckInput;
                isUsingDeck = true;
            }
            else
            {
                currentInput = pcInput;
                isUsingDeck = false;
            }

            if (wasUsingDeck != isUsingDeck)
            {
                Debug.Log($"[InputMapper] Switched to {(isUsingDeck ? "Deck" : "PC")} controls");
            }
        }

        public void SetInputType(bool useDeck)
        {
            isUsingDeck = useDeck;
            currentInput = useDeck ? (IInputSource)deckInput : pcInput;
        }

        public IInputSource GetCurrentInput()
        {
            return currentInput;
        }
    }

    /// <summary>
    /// Debug display for current input state.
    /// </summary>
    public class InputDebugDisplay : MonoBehaviour
    {
        public bool showDebug = true;
        public Vector2 position = new Vector2(10, 10);

        private void OnGUI()
        {
            if (!showDebug) return;

            InputMapper mapper = Object.FindAnyObjectByType<InputMapper>();
            if (mapper == null) return;

            string inputType = mapper.isUsingDeck ? "DECK" : "PC";
            IInputSource input = mapper.GetCurrentInput();

            Vector2 move = Vector2.zero;
            Vector2 aim = Vector2.zero;
            if (input != null)
            {
                move = input.GetMove();
                aim = input.GetAim();
            }

            string text = $"Input: {inputType}\n" +
                          $"Move: {move.x:F2}, {move.y:F2}\n" +
                          $"Aim: {aim.x:F2}, {aim.y:F2}";

            GUI.Label(new Rect(position.x, position.y, 200, 100), text);
        }
    }
}
