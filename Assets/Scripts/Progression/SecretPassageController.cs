using GrandNocturne.Dialogue;
using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    [RequireComponent(typeof(Interactable))]
    public sealed class SecretPassageController : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private GameObject curtainVisual;
        [SerializeField] private Collider2D blockingCollider;
        [SerializeField] private ProgressFeedbackUI feedbackUI;

        private Interactable interactable;
        private bool opened;

        private void Awake() => interactable = GetComponent<Interactable>();

        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(OpenPassage);
            if (gameState != null)
            {
                gameState.StateChanged += RefreshAvailability;
                gameState.StateReset += ResetPassage;
            }
            if (dialogueManager != null) dialogueManager.OnDialogueEnded.AddListener(RefreshAvailability);
        }

        private void Start() => ResetPassage();

        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(OpenPassage);
            if (gameState != null)
            {
                gameState.StateChanged -= RefreshAvailability;
                gameState.StateReset -= ResetPassage;
            }
            if (dialogueManager != null) dialogueManager.OnDialogueEnded.RemoveListener(RefreshAvailability);
        }

        public void OpenPassage()
        {
            if (opened || !ConditionsMet()) return;
            opened = true;
            if (curtainVisual != null) curtainVisual.SetActive(false);
            if (blockingCollider != null) blockingCollider.enabled = false;
            interactable.SetInteractionEnabled(false);
            feedbackUI?.ShowMessage("A hidden passage opens behind the curtain.");
        }

        public void RefreshAvailability()
        {
            bool available = !opened && ConditionsMet() && (dialogueManager == null || !dialogueManager.IsDialogueActive);
            interactable.SetInteractionEnabled(available);
        }

        private bool ConditionsMet() => gameState != null && gameState.HasClue("VesperIdentityClue") && gameState.GetNarrativeFlag("FinalInterpretation.Recognition");

        private void ResetPassage()
        {
            opened = false;
            if (curtainVisual != null) curtainVisual.SetActive(true);
            if (blockingCollider != null) blockingCollider.enabled = true;
            interactable.ResetInteraction();
            RefreshAvailability();
        }
    }
}
