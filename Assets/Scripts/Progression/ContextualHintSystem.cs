using GrandNocturne.Dialogue;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandNocturne.Progression
{
    public sealed class ContextualHintSystem : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private ResearchJournalController journal;
        [SerializeField] private DialogueSequence[] roomOneHints;
        [SerializeField] private DialogueSequence[] roomTwoHints;
        [SerializeField] private DialogueSequence[] roomThreeHints;
        [SerializeField] private PhysicalPuzzleHintContext physicalPuzzleContext;
        private InputAction hintAction;
        private void Awake()=>hintAction=new InputAction("Request Hint",InputActionType.Button,"<Keyboard>/h");
        private void OnEnable(){hintAction.performed+=Request;hintAction.Enable();}
        private void OnDisable(){hintAction.performed-=Request;hintAction.Disable();}
        private void OnDestroy()=>hintAction?.Dispose();
        private void Request(InputAction.CallbackContext _)=>RequestHint();
        public void RequestHint(){if(gameState==null||dialogueManager==null||dialogueManager.IsDialogueActive||(journal!=null&&journal.IsOpen)||Time.timeScale<=0f)return;DialogueSequence hint=SelectHint();if(hint!=null)dialogueManager.StartDialogue(hint);}
        public DialogueSequence SelectHint()
        {
            if (!gameState.IsPuzzleComplete("puzzle.absent_reflection"))
            {
                if (!gameState.HasClue("clue.room1_empty_table")) return roomOneHints[0];
                if (!gameState.HasClue("clue.room1_mirror_key")) return roomOneHints[1];
                if (!gameState.GetNarrativeFlag("puzzle.reflected_key_manifested"))
                {
                    bool aligned = physicalPuzzleContext != null && physicalPuzzleContext.IsRoomOneAligned;
                    return aligned ? roomOneHints[2] : roomOneHints[roomOneHints.Length - 1];
                }
                if (!gameState.HasItem("item.brass_key")) return roomOneHints[3];
                return roomOneHints[4];
            }

            if (!gameState.IsPuzzleComplete("puzzle.hall_of_contradictions"))
            {
                int count = 0;
                foreach (string id in new[]{"clue.room2_floorboards","clue.room2_curtain","clue.room2_hollow_wall","clue.room2_painting"})
                    if (gameState.HasClue(id)) count++;
                if (count < 2) return roomTwoHints[0];
                bool aligned = physicalPuzzleContext != null && physicalPuzzleContext.IsRoomTwoAligned;
                return aligned ? roomTwoHints[1] : roomTwoHints[roomTwoHints.Length - 1];
            }

            bool all = gameState.HasClue("clue.room3_performer") && gameState.HasClue("clue.room3_monster") && gameState.HasClue("clue.room3_unknown");
            return roomThreeHints[all ? 1 : 0];
        }
    }
}
