using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SciFiRogueLite.Story.Dialogue;
using System.Collections.Generic;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Steam Deck optimized dialogue UI controller.
    /// Handles dialogue display, option selection, and controller/keyboard input.
    /// Minimum 18pt font size, 48px touch targets for Deck compatibility.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class DialogueUI : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Text element for NPC name display")]
        public TextMeshProUGUI NPCNameText;
        
        [Tooltip("Text element for dialogue content")]
        public TextMeshProUGUI DialogueText;
        
        [Tooltip("Prefab for dialogue option buttons")]
        public GameObject DialogueOptionPrefab;
        
        [Tooltip("Container for instantiated option buttons")]
        public Transform OptionsContainer;

        [Header("Steam Deck Settings")]
        [Tooltip("Minimum font size for readability at 720p")]
        public int MinimumFontSize = 18;
        
        [Tooltip("Minimum touch target height in pixels")]
        public int OptionTouchTargetSize = 48;
        
        [Tooltip("Input delay to prevent accidental double inputs")]
        public float InputDelay = 0.2f;

        [Header("Visual Settings")]
        [SerializeField] private Color normalOptionColor = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        [SerializeField] private Color selectedOptionColor = new Color(0.3f, 0.5f, 0.8f, 1f);

        private CanvasGroup _canvasGroup;
        private List<DialogueOptionUI> _activeOptions = new List<DialogueOptionUI>();
        private int _selectedOptionIndex = 0;
        private float _lastInputTime = 0f;
        private bool _inputEnabled = true;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            
            if (_canvasGroup == null)
            {
                _canvasGroup = gameObject.AddComponent<CanvasGroup>();
            }
            
            HideDialogue();
        }

        private void OnEnable()
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.OnDialogueStarted += OnDialogueStarted;
                DialogueManager.Instance.OnDialogueNodeChanged += OnDialogueNodeChanged;
                DialogueManager.Instance.OnDialogueEnded += OnDialogueEnded;
            }
        }

        private void OnDisable()
        {
            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.OnDialogueStarted -= OnDialogueStarted;
                DialogueManager.Instance.OnDialogueNodeChanged -= OnDialogueNodeChanged;
                DialogueManager.Instance.OnDialogueEnded -= OnDialogueEnded;
            }
        }

        private void Update()
        {
            if (!_canvasGroup.interactable || !_inputEnabled) return;
            if (Time.time < _lastInputTime + InputDelay) return;

            HandleControllerInput();
            HandleKeyboardInput();
        }

        #region Input Handling

        private void HandleControllerInput()
        {
            float vertical = Input.GetAxis("Vertical");
            
            if (vertical < -0.5f)
            {
                SelectNextOption();
                _lastInputTime = Time.time;
            }
            else if (vertical > 0.5f)
            {
                SelectPreviousOption();
                _lastInputTime = Time.time;
            }

            // Confirm with gamepad A/Submit button
            if (Input.GetButtonDown("Submit") || Input.GetButtonDown("Jump"))
            {
                ConfirmSelectedOption();
                _lastInputTime = Time.time;
            }

            // Cancel with gamepad B/Cancel button
            if (Input.GetButtonDown("Cancel"))
            {
                // Could implement "go back" functionality here
            }
        }

        private void HandleKeyboardInput()
        {
            if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
            {
                SelectNextOption();
            }
            else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
            {
                SelectPreviousOption();
            }

            if (Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.Space))
            {
                ConfirmSelectedOption();
            }
        }

        #endregion

        #region Dialogue Event Handlers

        private void OnDialogueStarted(DialogueNode node)
        {
            ShowDialogue();
            DisplayNode(node);
        }

        private void OnDialogueNodeChanged(DialogueNode node)
        {
            DisplayNode(node);
        }

        private void OnDialogueEnded()
        {
            HideDialogue();
        }

        #endregion

        #region Display Logic

        private void DisplayNode(DialogueNode node)
        {
            if (node == null) return;
            
            ClearOptions();

            // Set speaker name
            if (NPCNameText != null)
            {
                NPCNameText.text = node.SpeakerName ?? "???";
                NPCNameText.fontSize = Mathf.Max(MinimumFontSize, 20);
            }

            // Set dialogue text
            if (DialogueText != null)
            {
                DialogueText.text = node.Text ?? "...";
                DialogueText.fontSize = MinimumFontSize;
            }

            // Create option buttons
            int availableIndex = 0;
            for (int i = 0; i < node.Options.Count; i++)
            {
                var option = node.Options[i];

                // Skip unavailable options (flag requirements)
                if (!string.IsNullOrEmpty(option.FlagRequired) && 
                    !StoryFlags.Instance.HasFlag(option.FlagRequired))
                {
                    continue;
                }

                CreateOption(option, availableIndex, i);
                availableIndex++;
            }

            // Select first option
            _selectedOptionIndex = 0;
            UpdateOptionSelection();
        }

        private void CreateOption(DialogueOption option, int displayIndex, int originalIndex)
        {
            if (DialogueOptionPrefab == null || OptionsContainer == null)
            {
                Debug.LogError("DialogueUI: Missing DialogueOptionPrefab or OptionsContainer");
                return;
            }

            var optionGO = Instantiate(DialogueOptionPrefab, OptionsContainer);
            
            // Ensure touch target size
            var rect = optionGO.GetComponent<RectTransform>();
            if (rect != null)
            {
                rect.sizeDelta = new Vector2(rect.sizeDelta.x, OptionTouchTargetSize);
            }

            // Setup option UI component
            var optionUI = optionGO.GetComponent<DialogueOptionUI>();
            if (optionUI == null)
            {
                optionUI = optionGO.AddComponent<DialogueOptionUI>();
            }

            optionUI.Setup(option, originalIndex);
            optionUI.OnOptionSelected += OnOptionSelected;

            _activeOptions.Add(optionUI);
        }

        private void OnOptionSelected(int optionIndex)
        {
            DialogueManager.Instance.SelectOption(optionIndex);
        }

        #endregion

        #region Option Navigation

        private void SelectNextOption()
        {
            if (_activeOptions.Count == 0) return;

            _selectedOptionIndex = (_selectedOptionIndex + 1) % _activeOptions.Count;
            UpdateOptionSelection();
        }

        private void SelectPreviousOption()
        {
            if (_activeOptions.Count == 0) return;

            _selectedOptionIndex--;
            if (_selectedOptionIndex < 0)
            {
                _selectedOptionIndex = _activeOptions.Count - 1;
            }

            UpdateOptionSelection();
        }

        private void ConfirmSelectedOption()
        {
            if (_activeOptions.Count == 0) return;
            if (_selectedOptionIndex < 0 || _selectedOptionIndex >= _activeOptions.Count) return;

            // Get the actual option index (since filtered options may differ)
            var selectedUI = _activeOptions[_selectedOptionIndex];
            if (selectedUI != null && selectedUI.IsAvailable)
            {
                // Click simulation for visual feedback
                selectedUI.SetSelected(true);
                
                // Trigger selection after brief delay for visual feedback
                StartCoroutine(ConfirmAfterDelay(0.05f));
            }
        }

        private System.Collections.IEnumerator ConfirmAfterDelay(float delay)
        {
            yield return new WaitForSecondsRealtime(delay);
            
            if (_selectedOptionIndex >= 0 && _selectedOptionIndex < _activeOptions.Count)
            {
                _activeOptions[_selectedOptionIndex].OnOptionSelected?.Invoke(
                    GetOriginalOptionIndex(_selectedOptionIndex));
            }
        }

        private int GetOriginalOptionIndex(int displayIndex)
        {
            // This is handled by the DialogueOptionUI which stores the original index
            return _activeOptions[displayIndex].IsAvailable ? displayIndex : -1;
        }

        private void UpdateOptionSelection()
        {
            for (int i = 0; i < _activeOptions.Count; i++)
            {
                if (_activeOptions[i] != null)
                {
                    _activeOptions[i].SetSelected(i == _selectedOptionIndex);
                }
            }
        }

        #endregion

        #region Show/Hide

        private void ShowDialogue()
        {
            if (_canvasGroup == null) return;

            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;

            // Pause game during dialogue
            Time.timeScale = 0f;
        }

        private void HideDialogue()
        {
            if (_canvasGroup == null) return;

            ClearOptions();

            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;

            // Resume game
            Time.timeScale = 1f;
        }

        private void ClearOptions()
        {
            foreach (var option in _activeOptions)
            {
                if (option != null)
                {
                    option.OnOptionSelected -= OnOptionSelected;
                    if (option.gameObject != null)
                    {
                        Destroy(option.gameObject);
                    }
                }
            }
            _activeOptions.Clear();
        }

        #endregion

        #region Public API

        /// <summary>
        /// Enable or disable input processing.
        /// Used for cinematic or scripted dialogue moments.
        /// </summary>
        public void SetInputEnabled(bool enabled)
        {
            _inputEnabled = enabled;
        }

        /// <summary>
        /// Check if dialogue UI is currently visible.
        /// </summary>
        public bool IsVisible => _canvasGroup != null && _canvasGroup.alpha > 0.5f;

        #endregion
    }
}
