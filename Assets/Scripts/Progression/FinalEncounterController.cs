using GrandNocturne.Dialogue;
using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    [RequireComponent(typeof(Interactable))]
    public sealed class FinalEncounterController : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private DialogueSequence insufficientEvidenceDialogue;
        [SerializeField] private DialogueSequence finalDecisionDialogue;
        [SerializeField] private FinalExit finalExit;
        [SerializeField] private ProgressFeedbackUI feedbackUI;
        [SerializeField] private string[] requiredReflectionClues;
        [SerializeField] private string puzzleId = "puzzle.face_without_a_name";

        private Interactable interactable;

        private void Awake() => interactable = GetComponent<Interactable>();

        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(BeginEncounter);
            if (dialogueManager != null) dialogueManager.OnDialogueEvent.AddListener(HandleDialogueEvent);
            if (gameState != null) gameState.StateReset += ResetEncounter;
        }

        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(BeginEncounter);
            if (dialogueManager != null) dialogueManager.OnDialogueEvent.RemoveListener(HandleDialogueEvent);
            if (gameState != null) gameState.StateReset -= ResetEncounter;
        }

        public void BeginEncounter()
        {
            if (gameState == null || gameState.IsPuzzleComplete(puzzleId)) return;
            dialogueManager?.StartDialogue(AllReflectionsExamined() ? finalDecisionDialogue : insufficientEvidenceDialogue);
        }

        public void HandleDialogueEvent(string eventId)
        {
            const string prefix = "room3.final.";
            if (gameState == null || !eventId.StartsWith(prefix) || gameState.IsPuzzleComplete(puzzleId)) return;

            string interpretation = eventId.Substring(prefix.Length);
            gameState.SetNarrativeFlag("FinalInterpretation." + Capitalize(interpretation), true);
            gameState.SetNarrativeFlag("FinalInterpretationChosen", true);
            if (interpretation == "recognition") gameState.SetNarrativeFlag("SecretEncounterEligible", true);
            gameState.CompletePuzzle(puzzleId);
            interactable.SetInteractionEnabled(false);
            finalExit?.SetUnlocked(true);
            feedbackUI?.ShowMessage("Final interpretation recorded — " + Capitalize(interpretation));
        }

        private bool AllReflectionsExamined()
        {
            if (requiredReflectionClues == null || requiredReflectionClues.Length == 0) return false;
            foreach (string clue in requiredReflectionClues) if (!gameState.HasClue(clue)) return false;
            return true;
        }

        private void ResetEncounter()
        {
            interactable.SetInteractionEnabled(true);
            interactable.ResetInteraction();
        }

        private static string Capitalize(string value) => string.IsNullOrEmpty(value) ? value : char.ToUpperInvariant(value[0]) + value.Substring(1);
    }
}
