using GrandNocturne.Gameplay;
using GrandNocturne.Progression;
using UnityEngine;

namespace GrandNocturne.Dialogue
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class RoomEntranceDialogueTrigger : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private DialogueSequence dialogueSequence;
        [SerializeField] private string playedFlagId;

        private bool hasTriggered;

        private void OnEnable()
        {
            if (gameState != null) gameState.StateReset += ResetTrigger;
        }

        private void OnDisable()
        {
            if (gameState != null) gameState.StateReset -= ResetTrigger;
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (hasTriggered || other.GetComponent<TopDownPlayerController>() == null) return;
            if (gameState == null || dialogueManager == null || dialogueSequence == null) return;
            if (gameState.GetNarrativeFlag(playedFlagId))
            {
                hasTriggered = true;
                return;
            }

            hasTriggered = true;
            gameState.SetNarrativeFlag(playedFlagId, true);
            dialogueManager.StartDialogue(dialogueSequence);
        }

        private void ResetTrigger()
        {
            hasTriggered = false;
        }
    }
}
