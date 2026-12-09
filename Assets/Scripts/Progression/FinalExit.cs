using GrandNocturne.Dialogue;
using GrandNocturne.Interaction;
using GrandNocturne.UI;
using UnityEngine;

namespace GrandNocturne.Progression
{
    [RequireComponent(typeof(Interactable))]
    public sealed class FinalExit : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private DialogueSequence exitDialogue;
        [SerializeField] private GameObject lockedVisual;
        [SerializeField] private Collider2D collisionBarrier;
        [SerializeField] private ProgressFeedbackUI feedbackUI;
        [SerializeField] private ChapterCompletionController chapterCompletion;

        private Interactable interactable;
        private bool unlocked;
        private bool waitingForExitDialogue;

        private void Awake() => interactable = GetComponent<Interactable>();

        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(UseExit);
            if (gameState != null) gameState.StateReset += ResetExit;
        }

        private void Start() => SetUnlocked(gameState != null && gameState.IsPuzzleComplete("puzzle.face_without_a_name"));

        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(UseExit);
            if (gameState != null) gameState.StateReset -= ResetExit;
            if (dialogueManager != null) dialogueManager.OnDialogueEnded.RemoveListener(CompleteChapter);
        }

        public void SetUnlocked(bool value)
        {
            unlocked = value;
            interactable.SetInteractionEnabled(value);
            if (lockedVisual != null) lockedVisual.SetActive(true);
        }

        public void UseExit()
        {
            if (!unlocked) return;
            if (collisionBarrier != null) collisionBarrier.enabled = false;
            if (lockedVisual != null) lockedVisual.SetActive(false);
            interactable.SetInteractionEnabled(false);
            waitingForExitDialogue = true;
            if (dialogueManager != null)
            {
                dialogueManager.OnDialogueEnded.RemoveListener(CompleteChapter);
                dialogueManager.OnDialogueEnded.AddListener(CompleteChapter);
            }
            dialogueManager?.StartDialogue(exitDialogue);
        }

        private void CompleteChapter()
        {
            if (!waitingForExitDialogue) return;
            waitingForExitDialogue = false;
            dialogueManager?.OnDialogueEnded.RemoveListener(CompleteChapter);
            gameState?.SetNarrativeFlag("chapter.laughing_house.complete", true);
            chapterCompletion?.ShowCompletion();
        }

        private void ResetExit()
        {
            unlocked = false;
            waitingForExitDialogue = false;
            dialogueManager?.OnDialogueEnded.RemoveListener(CompleteChapter);
            if (collisionBarrier != null) collisionBarrier.enabled = true;
            if (lockedVisual != null) lockedVisual.SetActive(true);
            interactable.SetInteractionEnabled(false);
            interactable.ResetInteraction();
        }
    }
}
