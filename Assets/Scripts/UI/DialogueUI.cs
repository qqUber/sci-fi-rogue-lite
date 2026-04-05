using UnityEngine;
using UnityEngine.UI;
using TMPro;
using SciFiRogueLite.Story.Dialogue;
using System.Collections.Generic;

namespace SciFiRogueLite.UI
{
    /// <summary>
    /// Steam Deck optimized dialogue UI controller.
    /// </summary>
    [RequireComponent(typeof(CanvasGroup))]
    public class DialogueUI : MonoBehaviour
    {
        [Header("UI References")]
        public TextMeshProUGUI NPCNameText;
        public TextMeshProUGUI DialogueText;
        public GameObject DialogueOptionPrefab;
        public Transform OptionsContainer;
        
        [Header("Steam Deck Settings")]
        public int MinimumFontSize = 18;
        public int OptionTouchTargetSize = 48;
        public float InputDelay = 0.2f;
        
        private CanvasGroup _canvasGroup;
        private List<DialogueOptionUI> _activeOptions = new List<DialogueOptionUI>();
        private int _selectedOptionIndex = 0;
        private float _lastInputTime = 0f;

        private void Awake()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
            HideDialogue();
        }

        private void OnEnable()
        {
            DialogueManager.Instance.OnDialogueStarted += OnDialogueStarted;
            DialogueManager.Instance.OnDialogueNodeChanged += OnDialogueNodeChanged;
            DialogueManager.Instance.OnDialogueEnded += OnDialogueEnded;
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
            if (!_canvasGroup.interactable) return;
            if (Time.time < _lastInputTime + InputDelay) return;

            // Controller navigation
            if (Input.GetAxis("Vertical") < -0.5f)
            {
                SelectNextOption();
                _lastInputTime = Time.time;
            }
            else if (Input.GetAxis("Vertical") > 0.5f)
            {
                SelectPreviousOption();
                _lastInputTime = Time.time;
            }
            
            if (Input.GetButtonDown("Submit") || Input.GetButtonDown("Jump"))
            {
                ConfirmSelectedOption();
                _lastInputTime = Time.time;
            }
        }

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

        private void DisplayNode(DialogueNode node)
        {
            ClearOptions();
            
            DialogueText.text = node.Text;
            NPCNameText.text = node.SpeakerName ?? "Unknown";

            for (int i = 0; i < node.Options.Count; i++)
            {
                var option = node.Options[i];
                
                // Skip unavailable options
                if (!string.IsNullOrEmpty(option.FlagRequired) && !StoryFlags.Instance.HasFlag(option.FlagRequired))
                {
                    continue;
                }

                CreateOption(option, i);
            }

            _selectedOptionIndex = 0;
            UpdateOptionSelection();
        }

        private void CreateOption(DialogueOption option, int index)
        {
            var optionGO = Instantiate(DialogueOptionPrefab, OptionsContainer);
            var optionUI = optionGO.GetComponent<DialogueOptionUI>();
            
            optionUI.Setup(option, index);
            optionUI.OnOptionSelected += OnOptionSelected;
            
            // Set Steam Deck touch target size
            var rect = optionGO.GetComponent<RectTransform>();
            rect.sizeDelta = new Vector2(rect.sizeDelta.x, OptionTouchTargetSize);
            
            var text = optionGO.GetComponentInChildren<TextMeshProUGUI>();
            if (text != null)
            {
                text.fontSize = MinimumFontSize;
            }

            _activeOptions.Add(optionUI);
        }

        private void OnOptionSelected(int optionIndex)
        {
            DialogueManager.Instance.SelectOption(optionIndex);
        }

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
                _selectedOptionIndex = _activeOptions.Count - 1;
                
            UpdateOptionSelection();
        }

        private void ConfirmSelectedOption()
        {
            if (_activeOptions.Count == 0) return;
            
            DialogueManager.Instance.SelectOption(_selectedOptionIndex);
        }

        private void UpdateOptionSelection()
        {
            for (int i = 0; i < _activeOptions.Count; i++)
            {
                _activeOptions[i].SetSelected(i == _selectedOptionIndex);
            }
        }

        private void ClearOptions()
        {
            foreach (var option in _activeOptions)
            {
                option.OnOptionSelected -= OnOptionSelected;
                Destroy(option.gameObject);
            }
            _activeOptions.Clear();
        }

        private void ShowDialogue()
        {
            _canvasGroup.alpha = 1f;
            _canvasGroup.interactable = true;
            _canvasGroup.blocksRaycasts = true;
            
            Time.timeScale = 0f; // Pause game during dialogue
        }

        private void HideDialogue()
        {
            ClearOptions();
            
            _canvasGroup.alpha = 0f;
            _canvasGroup.interactable = false;
            _canvasGroup.blocksRaycasts = false;
            
            Time.timeScale = 1f; // Resume game
        }
    }

    public interface IInteractable
    {
        void OnInteract(Player player);
        bool CanInteract(Player player);
    }
}
