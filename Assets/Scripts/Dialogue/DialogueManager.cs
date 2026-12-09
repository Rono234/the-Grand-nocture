using System;
using System.Collections;
using System.Collections.Generic;
using GrandNocturne.Gameplay;
using GrandNocturne.Interaction;
using GrandNocturne.Progression;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace GrandNocturne.Dialogue
{
    [Serializable]
    public sealed class DialogueEvent : UnityEvent<string> { }

    public sealed class DialogueManager : MonoBehaviour
    {
        [Header("Dialogue UI")]
        [SerializeField] private CanvasGroup dialogueGroup;
        [SerializeField] private TMP_Text speakerNameText;
        [SerializeField] private TMP_Text dialogueText;
        [SerializeField] private UnityEngine.UI.Image portraitImage;
        [SerializeField] private GameObject portraitContainer;
        [SerializeField] private GameObject continueIndicator;
        [SerializeField] private Transform choiceContainer;
        [SerializeField] private UnityEngine.UI.Button choiceButtonPrefab;

        [Header("Typewriter")]
        [SerializeField, Min(0f)] private float charactersPerSecond = 45f;

        [Header("Player Control")]
        [SerializeField] private GameState gameState;
        [SerializeField] private TopDownPlayerController playerMovement;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private InteractionUIController interactionUI;

        [Header("Gameplay Hooks")]
        [SerializeField] private DialogueEvent onDialogueEvent = new();
        [SerializeField] private UnityEvent onDialogueStarted = new();
        [SerializeField] private UnityEvent onDialogueEnded = new();

        private readonly List<UnityEngine.UI.Button> choiceButtons = new();
        private InputAction advanceAction;
        private DialogueSequence currentSequence;
        private DialogueEntry currentEntry;
        private Coroutine typewriterCoroutine;
        private int currentEntryIndex;
        private int ignoreAdvanceUntilFrame;
        private bool isTyping;
        private bool waitingForChoice;
        private bool movementWasEnabled;
        private bool interactionWasEnabled;

        public bool IsDialogueActive { get; private set; }
        public bool IsTyping => isTyping;
        public int CurrentEntryIndex => currentEntryIndex;
        public DialogueSequence CurrentSequence => currentSequence;
        public DialogueEvent OnDialogueEvent => onDialogueEvent;
        public UnityEvent OnDialogueEnded => onDialogueEnded;

        public void SetAdvanceInputEnabled(bool isEnabled)
        {
            if (advanceAction == null)
            {
                return;
            }

            if (isEnabled)
            {
                advanceAction.Enable();
            }
            else
            {
                advanceAction.Disable();
            }
        }

        private void Awake()
        {
            advanceAction = new InputAction("Advance Dialogue", InputActionType.Button);
            advanceAction.AddBinding("<Keyboard>/space");
            advanceAction.AddBinding("<Mouse>/leftButton");
            SetDialogueVisible(false);
        }

        private void OnEnable()
        {
            advanceAction.performed += HandleAdvancePerformed;
            advanceAction.Enable();
        }

        private void OnDisable()
        {
            advanceAction.performed -= HandleAdvancePerformed;
            advanceAction.Disable();

            if (IsDialogueActive)
            {
                EndDialogue();
            }
        }

        public void StartDialogue(DialogueSequence sequence)
        {
            if (sequence == null || sequence.Entries.Count == 0)
            {
                return;
            }

            if (IsDialogueActive)
            {
                EndDialogue();
            }

            currentSequence = sequence;
            IsDialogueActive = true;
            LockPlayerControl();
            interactionUI?.CloseInspection();
            SetDialogueVisible(true);
            onDialogueStarted.Invoke();
            ShowEntry(0);
        }

        public void EndDialogue()
        {
            if (!IsDialogueActive)
            {
                return;
            }

            StopTypewriter();
            ClearChoices();
            SetDialogueVisible(false);
            currentSequence = null;
            currentEntry = null;
            IsDialogueActive = false;
            waitingForChoice = false;
            RestorePlayerControl();
            onDialogueEnded.Invoke();
        }

        public void AdvanceDialogue()
        {
            if (!IsDialogueActive || waitingForChoice)
            {
                return;
            }

            if (isTyping)
            {
                CompleteTypewriterImmediately();
                return;
            }

            CompleteCurrentEntry();
            int nextIndex = currentEntry.NextEntryIndex == -1
                ? currentEntryIndex + 1
                : currentEntry.NextEntryIndex;

            if (nextIndex == -2 || nextIndex >= currentSequence.Entries.Count)
            {
                EndDialogue();
                return;
            }

            ShowEntry(nextIndex);
        }

        private void ShowEntry(int entryIndex)
        {
            if (entryIndex < 0 || entryIndex >= currentSequence.Entries.Count)
            {
                EndDialogue();
                return;
            }

            StopTypewriter();
            ClearChoices();
            currentEntryIndex = entryIndex;
            currentEntry = currentSequence.Entries[entryIndex];
            waitingForChoice = false;

            bool showSpeaker = !currentEntry.IsNarration && !string.IsNullOrWhiteSpace(currentEntry.SpeakerName);
            speakerNameText.gameObject.SetActive(showSpeaker);
            speakerNameText.text = showSpeaker ? currentEntry.SpeakerName : string.Empty;
            speakerNameText.color = currentEntry.SpeakerNameColor;

            bool showPortrait = !currentEntry.IsNarration && currentEntry.Portrait != null;
            portraitContainer.SetActive(showPortrait);
            portraitImage.sprite = currentEntry.Portrait;
            portraitImage.preserveAspect = true;

            dialogueText.fontStyle = currentEntry.IsNarration ? FontStyles.Italic : FontStyles.Normal;
            dialogueText.text = currentEntry.Text;
            dialogueText.maxVisibleCharacters = 0;
            dialogueText.ForceMeshUpdate();
            continueIndicator.SetActive(false);

            if (charactersPerSecond <= 0f)
            {
                CompleteTypewriterImmediately();
            }
            else
            {
                typewriterCoroutine = StartCoroutine(TypeLine());
            }
        }

        private IEnumerator TypeLine()
        {
            isTyping = true;
            int characterCount = dialogueText.textInfo.characterCount;
            float visibleCharacters = 0f;

            while (dialogueText.maxVisibleCharacters < characterCount)
            {
                visibleCharacters += charactersPerSecond * Time.unscaledDeltaTime;
                dialogueText.maxVisibleCharacters = Mathf.Min(characterCount, Mathf.FloorToInt(visibleCharacters));
                yield return null;
            }

            typewriterCoroutine = null;
            isTyping = false;
            OnLineFullyVisible();
        }

        private void CompleteTypewriterImmediately()
        {
            StopTypewriter();
            dialogueText.maxVisibleCharacters = int.MaxValue;
            OnLineFullyVisible();
        }

        private void OnLineFullyVisible()
        {
            if (currentEntry.Choices.Count > 0)
            {
                ShowChoices();
            }
            else
            {
                continueIndicator.SetActive(true);
            }
        }

        private void ShowChoices()
        {
            waitingForChoice = true;
            continueIndicator.SetActive(false);

            int visibleChoiceNumber = 1;
            for (int index = 0; index < currentEntry.Choices.Count; index++)
            {
                int choiceIndex = index;
                DialogueChoice choice = currentEntry.Choices[index];
                if (!choice.IsAvailable(gameState))
                {
                    continue;
                }

                UnityEngine.UI.Button button = Instantiate(choiceButtonPrefab, choiceContainer);
                button.gameObject.SetActive(true);
                button.GetComponentInChildren<TMP_Text>().text = $"{visibleChoiceNumber}.  {choice.Text}";
                button.onClick.AddListener(() => SelectChoice(choiceIndex));
                choiceButtons.Add(button);
                visibleChoiceNumber++;
            }

            if (choiceButtons.Count > 0)
            {
                choiceButtons[0].Select();
            }
            else
            {
                waitingForChoice = false;
                continueIndicator.SetActive(true);
            }
        }

        private void SelectChoice(int choiceIndex)
        {
            if (!IsDialogueActive || !waitingForChoice || choiceIndex < 0 || choiceIndex >= currentEntry.Choices.Count)
            {
                return;
            }

            DialogueChoice choice = currentEntry.Choices[choiceIndex];
            CompleteCurrentEntry();
            RaiseDialogueEvent(choice.CompletionEventId);
            ignoreAdvanceUntilFrame = Time.frameCount + 1;
            waitingForChoice = false;
            ClearChoices();

            if (choice.NextEntryIndex < 0)
            {
                EndDialogue();
            }
            else
            {
                ShowEntry(choice.NextEntryIndex);
            }
        }

        private void CompleteCurrentEntry()
        {
            RaiseDialogueEvent(currentEntry?.CompletionEventId);
        }

        private void RaiseDialogueEvent(string eventId)
        {
            if (!string.IsNullOrWhiteSpace(eventId))
            {
                onDialogueEvent.Invoke(eventId);
            }
        }

        private void ClearChoices()
        {
            foreach (UnityEngine.UI.Button button in choiceButtons)
            {
                if (button != null)
                {
                    Destroy(button.gameObject);
                }
            }

            choiceButtons.Clear();
        }

        private void HandleAdvancePerformed(InputAction.CallbackContext context)
        {
            if (Time.frameCount <= ignoreAdvanceUntilFrame)
            {
                return;
            }

            AdvanceDialogue();
        }

        private void LockPlayerControl()
        {
            if (playerMovement != null)
            {
                movementWasEnabled = playerMovement.enabled;
                playerMovement.enabled = false;
            }

            if (playerInteraction != null)
            {
                interactionWasEnabled = playerInteraction.InteractionEnabled;
                playerInteraction.SetInteractionEnabled(false);
            }
        }

        private void RestorePlayerControl()
        {
            if (playerMovement != null)
            {
                playerMovement.enabled = movementWasEnabled;
            }

            if (playerInteraction != null)
            {
                playerInteraction.SetInteractionEnabled(interactionWasEnabled);
            }
        }

        private void StopTypewriter()
        {
            if (typewriterCoroutine != null)
            {
                StopCoroutine(typewriterCoroutine);
                typewriterCoroutine = null;
            }

            isTyping = false;
        }

        private void SetDialogueVisible(bool visible)
        {
            if (dialogueGroup == null)
            {
                return;
            }

            dialogueGroup.alpha = visible ? 1f : 0f;
            dialogueGroup.interactable = visible;
            dialogueGroup.blocksRaycasts = visible;
        }
    }
}

