using GrandNocturne.Progression;
using UnityEngine;

namespace GrandNocturne.Dialogue
{
    public sealed class OpeningDialogueTrigger : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private DialogueSequence openingDialogue;
        [SerializeField] private string playedFlagId = "dialogue.laughing_house_opening_played";

        private void Start()
        {
            if (gameState == null || dialogueManager == null || openingDialogue == null)
            {
                return;
            }

            if (gameState.GetNarrativeFlag(playedFlagId))
            {
                return;
            }

            gameState.SetNarrativeFlag(playedFlagId, true);
            dialogueManager.StartDialogue(openingDialogue);
        }
    }
}
