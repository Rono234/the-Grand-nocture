using GrandNocturne.Dialogue;
using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    [RequireComponent(typeof(Interactable))]
    public sealed class SecretDiscovery : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private DialogueSequence secretDialogue;
        [SerializeField] private ProgressFeedbackUI feedbackUI;
        [SerializeField] private string secretId = "TheFourthMirror";
        [SerializeField] private string completionEventId = "secret.fourth_mirror.complete";

        private Interactable interactable;

        private void Awake() => interactable = GetComponent<Interactable>();
        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(BeginSecret);
            if (dialogueManager != null) dialogueManager.OnDialogueEvent.AddListener(HandleDialogueEvent);
            if (gameState != null) gameState.StateReset += ResetSecret;
        }
        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(BeginSecret);
            if (dialogueManager != null) dialogueManager.OnDialogueEvent.RemoveListener(HandleDialogueEvent);
            if (gameState != null) gameState.StateReset -= ResetSecret;
        }
        private void Start() => interactable.SetInteractionEnabled(gameState == null || !gameState.IsSecretUnlocked(secretId));
        public void BeginSecret(){if(gameState != null && !gameState.IsSecretUnlocked(secretId))dialogueManager?.StartDialogue(secretDialogue);}
        public void HandleDialogueEvent(string eventId)
        {
            if(eventId != completionEventId || gameState == null || !gameState.UnlockSecret(secretId))return;
            interactable.SetInteractionEnabled(false);
            feedbackUI?.ShowMessage("New memory discovered — The Fourth Mirror.");
        }
        private void ResetSecret(){interactable.SetInteractionEnabled(true);interactable.ResetInteraction();}
    }
}
