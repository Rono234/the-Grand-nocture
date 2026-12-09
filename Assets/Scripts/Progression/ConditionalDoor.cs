using System.Collections.Generic;
using GrandNocturne.Dialogue;
using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    [RequireComponent(typeof(Interactable))]
    public sealed class ConditionalDoor : MonoBehaviour
    {
        [Header("State")]
        [SerializeField] private GameState gameState;
        [SerializeField] private List<GameStateCondition> unlockConditions = new();
        [SerializeField] private string completedPuzzleId;

        [Header("Door Representation")]
        [SerializeField] private GameObject doorVisual;
        [SerializeField] private Collider2D collisionBarrier;

        [Header("Feedback")]
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private DialogueSequence lockedDialogue;
        [SerializeField] private DialogueSequence unlockedDialogue;
        [SerializeField] private ProgressFeedbackUI feedbackUI;
        [SerializeField] private string completionMessage = "Puzzle complete.";

        private Interactable interactable;
        private bool initialVisualState;
        private bool initialColliderState;

        private void Awake()
        {
            interactable = GetComponent<Interactable>();
            initialVisualState = doorVisual == null || doorVisual.activeSelf;
            initialColliderState = collisionBarrier != null && collisionBarrier.enabled;
        }

        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(TryOpenDoor);
            gameState.StateReset += ResetDoor;
        }

        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(TryOpenDoor);
            gameState.StateReset -= ResetDoor;
        }

        public void TryOpenDoor()
        {
            if (!CanUnlock())
            {
                dialogueManager?.StartDialogue(lockedDialogue);
                return;
            }

            gameState.CompletePuzzle(completedPuzzleId);
            if (collisionBarrier != null) collisionBarrier.enabled = false;
            if (doorVisual != null) doorVisual.SetActive(false);
            interactable.SetInteractionEnabled(false);
            feedbackUI?.ShowMessage(completionMessage);
            dialogueManager?.StartDialogue(unlockedDialogue);
        }

        public void ResetDoor()
        {
            if (collisionBarrier != null) collisionBarrier.enabled = initialColliderState;
            if (doorVisual != null) doorVisual.SetActive(initialVisualState);
            interactable.SetInteractionEnabled(true);
            interactable.ResetInteraction();
        }

        private bool CanUnlock()
        {
            foreach (GameStateCondition condition in unlockConditions)
            {
                if (!condition.IsMet(gameState)) return false;
            }

            return unlockConditions.Count > 0;
        }
    }
}

