using GrandNocturne.Gameplay;
using GrandNocturne.Interaction;
using GrandNocturne.Progression;
using TMPro;
using UnityEngine;

namespace GrandNocturne.UI
{
    public sealed class ChapterCompletionController : MonoBehaviour
    {
        [SerializeField] private GameState gameState;
        [SerializeField] private CanvasGroup completionGroup;
        [SerializeField] private TMP_Text resultsText;
        [SerializeField] private TopDownPlayerController playerMovement;
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private UnityEngine.UI.Button restartButton;
        [SerializeField] private UnityEngine.UI.Button mainMenuButton;

        public bool IsVisible { get; private set; }

        private void Awake()
        {
            restartButton?.onClick.AddListener(SceneFlow.RestartChapter);
            mainMenuButton?.onClick.AddListener(SceneFlow.ReturnToMainMenu);
            SetVisible(false);
        }

        private void OnDestroy()
        {
            restartButton?.onClick.RemoveListener(SceneFlow.RestartChapter);
            mainMenuButton?.onClick.RemoveListener(SceneFlow.ReturnToMainMenu);
        }

        public void ShowCompletion()
        {
            if (IsVisible || gameState == null) return;
            IsVisible = true;
            if (playerMovement != null) playerMovement.enabled = false;
            if (playerInteraction != null) playerInteraction.SetInteractionEnabled(false);
            if (resultsText != null)
            {
                resultsText.text = $"CHAPTER COMPLETED\n\nPuzzles completed   {gameState.CompletedPuzzleCount} / 3\nFinal interpretation   {GetInterpretation()}\nOptional memory   {(gameState.IsSecretUnlocked("TheFourthMirror") ? "Discovered" : "Undiscovered")}";
            }
            SetVisible(true);
            restartButton?.Select();
        }

        private string GetInterpretation()
        {
            foreach (string value in new[] { "Recognition", "Performer", "Monster", "Unknown" })
                if (gameState.GetNarrativeFlag("FinalInterpretation." + value)) return value;
            return "Unrecorded";
        }

        private void SetVisible(bool visible)
        {
            if (completionGroup == null) return;
            completionGroup.alpha = visible ? 1f : 0f;
            completionGroup.interactable = visible;
            completionGroup.blocksRaycasts = visible;
        }
    }
}
