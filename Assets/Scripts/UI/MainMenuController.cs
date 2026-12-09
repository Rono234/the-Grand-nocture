using UnityEngine;

namespace GrandNocturne.UI
{
    public sealed class MainMenuController : MonoBehaviour
    {
        [SerializeField] private CanvasGroup mainPanel;
        [SerializeField] private CanvasGroup controlsPanel;
        [SerializeField] private UnityEngine.UI.Button newGameButton;
        [SerializeField] private UnityEngine.UI.Button controlsButton;
        [SerializeField] private UnityEngine.UI.Button quitButton;
        [SerializeField] private UnityEngine.UI.Button closeControlsButton;

        private void Awake()
        {
            Time.timeScale = 1f;
            newGameButton?.onClick.AddListener(SceneFlow.StartNewGame);
            controlsButton?.onClick.AddListener(ShowControls);
            quitButton?.onClick.AddListener(SceneFlow.QuitGame);
            closeControlsButton?.onClick.AddListener(HideControls);
            SetVisible(mainPanel, true);
            SetVisible(controlsPanel, false);
        }

        private void OnDestroy()
        {
            newGameButton?.onClick.RemoveListener(SceneFlow.StartNewGame);
            controlsButton?.onClick.RemoveListener(ShowControls);
            quitButton?.onClick.RemoveListener(SceneFlow.QuitGame);
            closeControlsButton?.onClick.RemoveListener(HideControls);
        }

        public void ShowControls()
        {
            SetVisible(mainPanel, false);
            SetVisible(controlsPanel, true);
            closeControlsButton?.Select();
        }

        public void HideControls()
        {
            SetVisible(controlsPanel, false);
            SetVisible(mainPanel, true);
            controlsButton?.Select();
        }

        private static void SetVisible(CanvasGroup group, bool visible)
        {
            if (group == null) return;
            group.alpha = visible ? 1f : 0f;
            group.interactable = visible;
            group.blocksRaycasts = visible;
        }
    }
}
