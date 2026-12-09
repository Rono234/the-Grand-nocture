using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    public enum GameStateActionType
    {
        DiscoverClue,
        AcquireItem,
        CompletePuzzle,
        SetNarrativeFlag,
        UnlockSecret
    }

    [RequireComponent(typeof(Interactable))]
    public sealed class GameStateAction : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private GameStateActionType actionType;
        [SerializeField] private string identifier;
        [SerializeField] private bool flagValue = true;
        [SerializeField] private ProgressFeedbackUI feedbackUI;
        [SerializeField] private string firstTimeFeedback;

        private Interactable interactable;

        private void Awake()
        {
            interactable = GetComponent<Interactable>();
        }

        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(ApplyStateChange);
        }

        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(ApplyStateChange);
        }

        public void ApplyStateChange()
        {
            bool changed = actionType switch
            {
                GameStateActionType.DiscoverClue => gameState.AddClue(identifier),
                GameStateActionType.AcquireItem => gameState.AddItem(identifier),
                GameStateActionType.CompletePuzzle => gameState.CompletePuzzle(identifier),
                GameStateActionType.SetNarrativeFlag => gameState.SetNarrativeFlag(identifier, flagValue),
                GameStateActionType.UnlockSecret => gameState.UnlockSecret(identifier),
                _ => false
            };

            if (changed && !string.IsNullOrWhiteSpace(firstTimeFeedback))
            {
                feedbackUI?.ShowMessage(firstTimeFeedback);
            }
        }
    }
}

