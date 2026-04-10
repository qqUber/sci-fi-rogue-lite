using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SciFiRogueLite.Story.Dialogue;
using SciFiRogueLite.Story;
using System;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Individual dialogue option button for Steam Deck optimized UI.
    /// Handles display and selection of a single dialogue choice.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class DialogueOptionUI : MonoBehaviour
    {
        [Header("UI Components")]
        [SerializeField] private TextMeshProUGUI optionText;
        [SerializeField] private Image selectionHighlight;
        [SerializeField] private Image background;
        
        [Header("Visual Settings")]
        [SerializeField] private Color normalColor = new Color(0.2f, 0.2f, 0.2f, 0.9f);
        [SerializeField] private Color selectedColor = new Color(0.3f, 0.5f, 0.8f, 1f);
        [SerializeField] private Color hoverColor = new Color(0.25f, 0.35f, 0.6f, 1f);
        [SerializeField] private Color disabledColor = new Color(0.15f, 0.15f, 0.15f, 0.5f);

        private Button _button;
        private DialogueOption _option;
        private int _optionIndex;
        private bool _isSelected;
        private bool _isAvailable = true;

        /// <summary>
        /// Event fired when this option is selected by the player.
        /// Passes the option index to the DialogueUI for processing.
        /// </summary>
        public event Action<int> OnOptionSelected;

        private void Awake()
        {
            _button = GetComponent<Button>();
            if (_button != null)
            {
                _button.onClick.AddListener(HandleClick);
            }

            // Find text component if not assigned
            if (optionText == null)
            {
                optionText = GetComponentInChildren<TextMeshProUGUI>();
            }

            // Find background if not assigned
            if (background == null)
            {
                background = GetComponent<Image>();
            }

            // Create selection highlight if needed
            if (selectionHighlight == null)
            {
                var highlightGO = new GameObject("SelectionHighlight");
                highlightGO.transform.SetParent(transform, false);
                selectionHighlight = highlightGO.AddComponent<Image>();
                selectionHighlight.rectTransform.anchorMin = Vector2.zero;
                selectionHighlight.rectTransform.anchorMax = Vector2.one;
                selectionHighlight.rectTransform.sizeDelta = Vector2.zero;
                selectionHighlight.color = new Color(0.3f, 0.5f, 0.8f, 0.3f);
                selectionHighlight.enabled = false;
            }
        }

        /// <summary>
        /// Setup this option with dialogue data.
        /// Called by DialogueUI when creating option buttons.
        /// </summary>
        /// <param name="option">The dialogue option data</param>
        /// <param name="index">The index of this option in the options list</param>
        public void Setup(DialogueOption option, int index)
        {
            _option = option;
            _optionIndex = index;
            _isSelected = false;

            if (optionText != null && option != null)
            {
                optionText.text = option.OptionText ?? "...";
                optionText.fontSize = 18; // Minimum font size for Steam Deck
            }

            // Check if option is available (flag requirements)
            _isAvailable = true;
            if (option != null && !string.IsNullOrEmpty(option.FlagRequired))
            {
                _isAvailable = StoryFlags.Instance.HasFlag(option.FlagRequired);
            }

            UpdateVisualState();
        }

        /// <summary>
        /// Set the selection state for this option.
        /// Called by DialogueUI for controller navigation.
        /// </summary>
        /// <param name="selected">Whether this option is currently selected</param>
        public void SetSelected(bool selected)
        {
            _isSelected = selected;
            UpdateVisualState();
        }

        /// <summary>
        /// Check if this option is currently available for selection.
        /// </summary>
        public bool IsAvailable => _isAvailable;

        private void HandleClick()
        {
        if (_isAvailable)
        {
            OnOptionSelected?.Invoke(_optionIndex);
        }
    }

    public void SelectOption()
    {
        if (_isAvailable)
        {
            OnOptionSelected?.Invoke(_optionIndex);
        }
    }

        private void UpdateVisualState()
        {
            if (!_isAvailable)
            {
                // Disabled state
                SetColor(disabledColor);
                if (selectionHighlight != null) selectionHighlight.enabled = false;
                if (_button != null) _button.interactable = false;
                return;
            }

            if (_isSelected)
            {
                // Selected state
                SetColor(selectedColor);
                if (selectionHighlight != null) selectionHighlight.enabled = true;
            }
            else
            {
                // Normal state
                SetColor(normalColor);
                if (selectionHighlight != null) selectionHighlight.enabled = false;
            }

            if (_button != null) _button.interactable = true;
        }

        private void SetColor(Color color)
        {
            if (background != null)
            {
                background.color = color;
            }
        }

        /// <summary>
        /// Handle mouse hover for mouse/keyboard input.
        /// </summary>
        public void OnPointerEnter()
        {
            if (!_isSelected && _isAvailable)
            {
                SetColor(hoverColor);
            }
        }

        /// <summary>
        /// Handle mouse exit from hover state.
        /// </summary>
        public void OnPointerExit()
        {
            if (!_isSelected && _isAvailable)
            {
                SetColor(normalColor);
            }
        }

#if UNITY_EDITOR
        private void OnValidate()
        {
            if (optionText == null)
            {
                optionText = GetComponentInChildren<TextMeshProUGUI>();
            }
        }
#endif
    }
}
