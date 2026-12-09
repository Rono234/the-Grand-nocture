using GrandNocturne.Dialogue;
using GrandNocturne.Gameplay;
using GrandNocturne.Interaction;
using GrandNocturne.Progression;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace GrandNocturne.UI
{
    public sealed class PauseMenuController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup pauseGroup;
        [SerializeField] private CanvasGroup controlsGroup;
        [SerializeField] private CanvasGroup confirmationGroup;
        [SerializeField] private TMPro.TMP_Text confirmationText;
        [SerializeField] private UnityEngine.UI.Button resumeButton;
        [SerializeField] private UnityEngine.UI.Button controlsButton;
        [SerializeField] private UnityEngine.UI.Button restartButton;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;
        [SerializeField] private UnityEngine.UI.Button closeControlsButton;
        [SerializeField] private UnityEngine.UI.Button confirmButton;
        [SerializeField] private UnityEngine.UI.Button cancelButton;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private ResearchJournalController journal;
        [SerializeField] private TopDownPlayerController playerMovement;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private ChapterCompletionController chapterCompletion;

        private InputAction pauseAction;
        private System.Action confirmedAction;
        private bool movementWasEnabled;
        private bool interactionWasEnabled;

        public bool IsPaused { get; private set; }

        private void Awake()
        {
            pauseAction = new InputAction("Pause", InputActionType.Button, "<Keyboard>/escape");
            resumeButton?.onClick.AddListener(Resume);
            controlsButton?.onClick.AddListener(ShowControls);
            restartButton?.onClick.AddListener(ConfirmRestart);
            mainMenuButton?.onClick.AddListener(ConfirmMainMenu);
            closeControlsButton?.onClick.AddListener(HideControls);
            confirmButton?.onClick.AddListener(ConfirmPendingAction);
            cancelButton?.onClick.AddListener(CancelConfirmation);
            SetVisible(pauseGroup, false);
            SetVisible(controlsGroup, false);
            SetVisible(confirmationGroup, false);
        }

        private void OnEnable()
        {
            pauseAction.performed += TogglePause;
            pauseAction.Enable();
        }

        private void OnDisable()
        {
            pauseAction.performed -= TogglePause;
            pauseAction.Disable();
            if (IsPaused) Resume();
        }

        private void OnDestroy() => pauseAction?.Dispose();

        private void TogglePause(InputAction.CallbackContext _)
        {
            if (chapterCompletion != null && chapterCompletion.IsVisible) return;
            if (!IsPaused) Pause();
            else if (confirmationGroup == null || confirmationGroup.alpha <= 0f) Resume();
        }

        public void Pause()
        {
            if (IsPaused) return;
            journal?.Close();
            movementWasEnabled = playerMovement != null && playerMovement.enabled;
            interactionWasEnabled = playerInteraction != null && playerInteraction.InteractionEnabled;
            if (playerMovement != null) playerMovement.enabled = false;
            if (playerInteraction != null) playerInteraction.SetInteractionEnabled(false);
            dialogueManager?.SetAdvanceInputEnabled(false);
            IsPaused = true;
            Time.timeScale = 0f;
            SetVisible(pauseGroup, true);
            SetVisible(controlsGroup, false);
            SetVisible(confirmationGroup, false);
            resumeButton?.Select();
        }

        public void Resume()
        {
            if (!IsPaused) return;
            Time.timeScale = 1f;
            IsPaused = false;
            SetVisible(confirmationGroup, false);
            SetVisible(controlsGroup, false);
            SetVisible(pauseGroup, false);
            if (playerMovement != null) playerMovement.enabled = movementWasEnabled;
            if (playerInteraction != null) playerInteraction.SetInteractionEnabled(interactionWasEnabled);
            dialogueManager?.SetAdvanceInputEnabled(true);
            EventSystem.current?.SetSelectedGameObject(null);
        }

        public void ShowControls()
        {
            SetVisible(pauseGroup, false);
            SetVisible(controlsGroup, true);
            closeControlsButton?.Select();
        }

        public void HideControls()
        {
            SetVisible(controlsGroup, false);
            SetVisible(pauseGroup, true);
            controlsButton?.Select();
        }

        public void ConfirmRestart() => ShowConfirmation("Restart Chapter?\nAll progress in this playthrough will be lost.", SceneFlow.RestartChapter);
        public void ConfirmMainMenu() => ShowConfirmation("Return to Main Menu?\nAll progress in this playthrough will be lost.", SceneFlow.ReturnToMainMenu);

        private void ShowConfirmation(string message, System.Action action)
        {
            confirmedAction = action;
            if (confirmationText != null) confirmationText.text = message;
            SetVisible(pauseGroup, false);
            SetVisible(confirmationGroup, true);
            cancelButton?.Select();
        }

        private void ConfirmPendingAction()
        {
            Time.timeScale = 1f;
            confirmedAction?.Invoke();
        }

        private void CancelConfirmation()
        {
            confirmedAction = null;
            SetVisible(confirmationGroup, false);
            SetVisible(pauseGroup, true);
            restartButton?.Select();
        }

        private static void SetVisible(CanvasGroup group, bool visible)
        {
            if (group == null) return;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
