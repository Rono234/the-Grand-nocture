using GrandNocturne.Dialogue;
using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    public sealed class RealityInterpretationPuzzle : MonoBehaviour
    {
        [Header("State")]
        [SerializeField] private GameState gameState;
        [SerializeField] private string puzzleId = "puzzle.hall_of_contradictions";
        [SerializeField] private string transformPassageEventId = "room2.aligned_open_passage_complete";
        [SerializeField] private string openPassageClueId = "clue.room2_open_passage_mirror";
        [SerializeField] private string revealProgramEventId = "room2.reveal_program";
        [SerializeField] private string identityClueId = "VesperIdentityClue";

        [Header("Presentation")]
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private GameObject wallVisual;
        [SerializeField] private Collider2D wallCollider;
        [SerializeField] private Interactable wallInteractable;
        [SerializeField] private MirrorAlignmentZone correctAlignmentZone;
        [SerializeField] private Collider2D alignedMirrorCollider;
        [SerializeField] private GameStateEvidenceRequirement evidenceRequirement = new();
        [SerializeField] private GameObject concealedProgramVisual;
        [SerializeField] private ProgressFeedbackUI feedbackUI;

        private void OnEnable()
        {
            if (dialogueManager != null) dialogueManager.OnDialogueEvent.AddListener(HandleDialogueEvent);
            if (gameState != null)
            {
                gameState.StateChanged += RefreshPresentation;
                gameState.StateReset += ResetPuzzle;
            }
        }

        private void Start() => RefreshPresentation();

        private void OnDisable()
        {
            if (dialogueManager != null) dialogueManager.OnDialogueEvent.RemoveListener(HandleDialogueEvent);
            if (gameState != null)
            {
                gameState.StateChanged -= RefreshPresentation;
                gameState.StateReset -= ResetPuzzle;
            }
        }

        public void HandleDialogueEvent(string eventId)
        {
            if (gameState == null) return;

            if (eventId == transformPassageEventId)
            {
                bool canTransform = gameState.HasClue(openPassageClueId) &&
                                    evidenceRequirement.IsMet(gameState) &&
                                    correctAlignmentZone != null && correctAlignmentZone.IsAligned;
                if (canTransform && gameState.CompletePuzzle(puzzleId))
                    feedbackUI?.ShowMessage("Puzzle Complete — The Hall of Contradictions");
            }
            else if (eventId == revealProgramEventId)
            {
                if (gameState.AddClue(identityClueId))
                    feedbackUI?.ShowMessage("Secret discovered — A Concealed Historical Program");
            }
        }

        public void ResetPuzzle()
        {
            wallInteractable?.ResetInteraction();
            RefreshPresentation();
        }

        private void RefreshPresentation()
        {
            if (gameState == null) return;
            bool solved = gameState.IsPuzzleComplete(puzzleId);
            if (wallVisual != null) wallVisual.SetActive(!solved);
            if (wallCollider != null) wallCollider.enabled = !solved;
            if (wallInteractable != null) wallInteractable.SetInteractionEnabled(!solved);
            if (alignedMirrorCollider != null) alignedMirrorCollider.enabled = !solved;
            if (concealedProgramVisual != null)
                concealedProgramVisual.SetActive(gameState.HasClue(identityClueId));
        }
    }
}
