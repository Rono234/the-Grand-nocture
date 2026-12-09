using GrandNocturne.Progression;
using TMPro;
using UnityEngine;

namespace GrandNocturne.UI
{
    public sealed class GameplayHUDController : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private TMP_Text chapterText;
        [SerializeField] private TMP_Text objectiveText;
        [SerializeField] private PhysicalPuzzleHintContext physicalPuzzleContext;

        public string CurrentObjective => objectiveText != null ? objectiveText.text : string.Empty;

        private void Awake()
        {
            if (chapterText != null) chapterText.text = "CHAPTER I  •  THE LAUGHING HOUSE";
        }

        private void OnEnable()
        {
            if (gameState != null) gameState.StateChanged += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (gameState != null) gameState.StateChanged -= Refresh;
        }

        private void Update()
        {
            // Alignment is intentionally reversible before a puzzle is completed.
            // Refreshing here keeps the objective accurate as objects are moved.
            if (physicalPuzzleContext != null) Refresh();
        }

        public void Refresh()
        {
            if (gameState == null || objectiveText == null) return;

            if (!gameState.IsPuzzleComplete("puzzle.absent_reflection"))
            {
                if (!gameState.HasClue("clue.room1_empty_table") || !gameState.HasClue("clue.room1_mirror_key"))
                    objectiveText.text = "Investigate the first chamber.";
                else if (!gameState.GetNarrativeFlag("puzzle.reflected_key_manifested"))
                    objectiveText.text = physicalPuzzleContext != null && physicalPuzzleContext.IsRoomOneAligned
                        ? "Inspect the aligned reflection."
                        : "Reconcile the physical table with its reflection.";
                else
                    objectiveText.text = "Retrieve the brass key.";
                return;
            }

            if (!gameState.IsPuzzleComplete("puzzle.hall_of_contradictions"))
            {
                objectiveText.text = physicalPuzzleContext != null && physicalPuzzleContext.IsRoomTwoAligned
                    ? "Inspect the contradiction you have created."
                    : "Test the mirrors against the obstructed passage.";
                return;
            }

            if (!AllReflectionsExamined())
            {
                objectiveText.text = "Examine Vesper's three reflections.";
                return;
            }

            if (!gameState.IsPuzzleComplete("puzzle.face_without_a_name"))
            {
                objectiveText.text = "Speak with Vesper.";
                return;
            }

            objectiveText.text = "Find your way beyond the Laughing House.";
        }

        private bool AllReflectionsExamined()
        {
            return gameState.HasClue("clue.room3_performer")
                && gameState.HasClue("clue.room3_monster")
                && gameState.HasClue("clue.room3_unknown");
        }
    }
}
