using TMPro;
using UnityEngine;
using UnityEngine.Events;

namespace GrandNocturne.Interaction
{
    public sealed class InteractionUIController : MonoBehaviour
    {
        [Header("Prompt")]
        [SerializeField] private CanvasGroup promptGroup;
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private string keyLabel = "E";

        [Header("Inspection Panel")]
        [SerializeField] private CanvasGroup inspectionGroup;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private TMP_Text descriptionText;
        [SerializeField] private UnityEngine.UI.Button closeButton;

        [Header("Future System Hooks")]
        [SerializeField] private UnityEvent onInspectionOpened = new();
        [SerializeField] private UnityEvent onInspectionClosed = new();

        public bool IsInspectionVisible { get; private set; }

        private void Awake()
        {
            if (closeButton != null)
            {
                closeButton.onClick.AddListener(CloseInspection);
            }

            HidePrompt();
            SetGroupVisible(inspectionGroup, false, true);
        }

        private void OnDestroy()
        {
            if (closeButton != null)
            {
                closeButton.onClick.RemoveListener(CloseInspection);
            }
        }

        public void ShowPrompt(Interactable interactable)
        {
            if (interactable == null || IsInspectionVisible)
            {
                HidePrompt();
                return;
            }

            promptText.text = $"{keyLabel} — {interactable.InteractionPrompt} {interactable.DisplayName}.";
            SetGroupVisible(promptGroup, true, false);
        }

        public void HidePrompt()
        {
            SetGroupVisible(promptGroup, false, false);
        }

        public void ShowInspection(Interactable interactable)
        {
            if (interactable == null)
            {
                return;
            }

            titleText.text = interactable.DisplayName;
            descriptionText.text = interactable.InspectionDescription;
            IsInspectionVisible = true;
            HidePrompt();
            SetGroupVisible(inspectionGroup, true, true);
            closeButton?.Select();
            onInspectionOpened.Invoke();
        }

        public void CloseInspection()
        {
            if (!IsInspectionVisible)
            {
                return;
            }

            IsInspectionVisible = false;
            SetGroupVisible(inspectionGroup, false, true);
            onInspectionClosed.Invoke();
        }

        private static void SetGroupVisible(CanvasGroup group, bool visible, bool blocksRaycasts)
        {
            if (group == null)
            {
                return;
            }

            group.alpha = visible ? 1f : 0f;
            group.interactable = visible && blocksRaycasts;
            group.blocksRaycasts = visible && blocksRaycasts;
        }
    }
}

