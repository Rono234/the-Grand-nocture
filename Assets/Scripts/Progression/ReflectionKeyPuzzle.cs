using GrandNocturne.Dialogue;
using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    public sealed class ReflectionKeyPuzzle : MonoBehaviour
    {
        [Header("State")]
        [SerializeField] private GameState gameState;
        [SerializeField] private string manifestedFlagId = "puzzle.reflected_key_manifested";
        [SerializeField] private string manifestationEventId = "room1.aligned_key_dialogue_complete";
        [SerializeField] private string emptyTableClueId = "clue.room1_empty_table";
        [SerializeField] private string reflectedKeyClueId = "clue.room1_mirror_key";

        [Header("Scene References")]
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private Interactable brassKeyInteractable;
        [SerializeField] private GameObject brassKeyVisual;
        [SerializeField] private Collider2D brassKeyCollider;
        [SerializeField] private Transform keySpawnPoint;
        [SerializeField] private MirrorAlignmentZone correctAlignmentZone;
        [SerializeField] private ProgressFeedbackUI feedbackUI;
        [SerializeField] private string appearedFeedback = "The reflected key has appeared on the table.";
        private Transform originalKeyParent;
        private Vector3 originalKeyLocalPosition;
        private Quaternion originalKeyLocalRotation;

        private void Awake()
        {
            if (brassKeyInteractable == null) return;
            originalKeyParent = brassKeyInteractable.transform.parent;
            originalKeyLocalPosition = brassKeyInteractable.transform.localPosition;
            originalKeyLocalRotation = brassKeyInteractable.transform.localRotation;
        }

        private void OnEnable()
        {
            if (dialogueManager != null) dialogueManager.OnDialogueEvent.AddListener(HandleDialogueEvent);
            if (gameState != null) gameState.StateReset += ResetPuzzle;
            if (gameState != null) gameState.StateChanged += RefreshPresentation;
        }

        private void Start()
        {
            RefreshPresentation();
        }

        private void OnDisable()
        {
            if (dialogueManager != null) dialogueManager.OnDialogueEvent.RemoveListener(HandleDialogueEvent);
            if (gameState != null) gameState.StateReset -= ResetPuzzle;
            if (gameState != null) gameState.StateChanged -= RefreshPresentation;
        }

        public void HandleDialogueEvent(string eventId)
        {
            if (eventId != manifestationEventId || gameState == null) return;
            if (!gameState.HasClue(emptyTableClueId) || !gameState.HasClue(reflectedKeyClueId)) return;

            PlaceKeyOnTable();
            bool changed = gameState.SetNarrativeFlag(manifestedFlagId, true);
            RefreshPresentation();
            if (changed) feedbackUI?.ShowMessage(appearedFeedback);
        }

        public void ResetPuzzle()
        {
            if (brassKeyInteractable != null && originalKeyParent != null)
            {
                brassKeyInteractable.transform.SetParent(originalKeyParent, false);
                brassKeyInteractable.transform.localPosition = originalKeyLocalPosition;
                brassKeyInteractable.transform.localRotation = originalKeyLocalRotation;
            }
            RefreshPresentation();
            brassKeyInteractable?.ResetInteraction();
        }

        private void RefreshPresentation()
        {
            if (gameState == null) return;
            bool shouldShow = gameState.GetNarrativeFlag(manifestedFlagId) &&
                              !gameState.HasItem("item.brass_key");
            if (shouldShow) PlaceKeyOnTable();
            if (brassKeyVisual != null) brassKeyVisual.SetActive(shouldShow);
            if (brassKeyCollider != null) brassKeyCollider.enabled = shouldShow;
            if (brassKeyInteractable != null) brassKeyInteractable.SetInteractionEnabled(shouldShow);
        }

        private void PlaceKeyOnTable()
        {
            if (brassKeyInteractable == null || keySpawnPoint == null) return;
            brassKeyInteractable.transform.SetParent(keySpawnPoint, false);
            brassKeyInteractable.transform.localPosition = Vector3.zero;
            brassKeyInteractable.transform.localRotation = Quaternion.identity;
        }
    }
}
