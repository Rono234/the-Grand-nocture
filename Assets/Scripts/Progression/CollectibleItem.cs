using System.Collections.Generic;
using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    [RequireComponent(typeof(Interactable))]
    public sealed class CollectibleItem : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private string itemId;
        [SerializeField] private List<GameStateCondition> collectionConditions = new();
        [SerializeField] private ProgressFeedbackUI feedbackUI;
        [SerializeField] private string collectedFeedback = "Item acquired.";

        private Interactable interactable;

        private void Awake()
        {
            interactable = GetComponent<Interactable>();
        }

        private void OnEnable()
        {
            interactable.OnInteracted.AddListener(Collect);
            gameState.StateReset += HandleStateReset;
        }

        private void OnDisable()
        {
            interactable.OnInteracted.RemoveListener(Collect);
            gameState.StateReset -= HandleStateReset;
        }

        public void Collect()
        {
            if (!AreConditionsMet() || !gameState.AddItem(itemId))
            {
                return;
            }

            feedbackUI?.ShowMessage(collectedFeedback);
        }

        private bool AreConditionsMet()
        {
            foreach (GameStateCondition condition in collectionConditions)
            {
                if (!condition.IsMet(gameState)) return false;
            }

            return true;
        }

        private void HandleStateReset()
        {
            interactable.ResetInteraction();
        }
    }
}

