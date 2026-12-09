using System;
using GrandNocturne.Gameplay;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandNocturne.Interaction
{
    public sealed class ExaminationPanelUI : MonoBehaviour
    {
        [Header("Panel")]
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private TMP_Text titleText;
        [SerializeField] private UnityEngine.UI.Image examinationImage;
        [SerializeField] private TMP_Text captionText;
        [SerializeField] private UnityEngine.UI.Button closeButton;

        [Header("Player Control")]
        [SerializeField] private TopDownPlayerController playerMovement;
        [SerializeField] private PlayerInteraction playerInteraction;

        private InputAction closeAction;
        private Action closedCallback;
        private bool movementWasEnabled;
        private bool interactionWasEnabled;

        public bool IsVisible { get; private set; }

        private void Awake()
        {
            closeAction = new InputAction("Close Examination", InputActionType.Button);
            closeAction.AddBinding("<Keyboard>/escape");
            closeButton?.onClick.AddListener(Close);
            SetVisible(false);
        }

        private void OnEnable()
        {
            closeAction.performed += HandleClose;
            closeAction.Enable();
        }

        private void OnDisable()
        {
            closeAction.performed -= HandleClose;
            closeAction.Disable();
            if (IsVisible)
            {
                closedCallback = null;
                Close();
            }
        }

        private void OnDestroy()
        {
            closeButton?.onClick.RemoveListener(Close);
            closeAction?.Dispose();
        }

        public void Show(string title, Sprite image, string caption, Action onClosed = null)
        {
            if (IsVisible)
            {
                Close();
            }

            titleText.text = title;
            examinationImage.sprite = image;
            examinationImage.preserveAspect = true;
            captionText.text = caption;
            closedCallback = onClosed;
            LockPlayerControl();
            IsVisible = true;
            SetVisible(true);
            closeButton?.Select();
        }

        public void Close()
        {
            if (!IsVisible) return;

            IsVisible = false;
            SetVisible(false);
            RestorePlayerControl();
            Action callback = closedCallback;
            closedCallback = null;
            callback?.Invoke();
        }

        private void HandleClose(InputAction.CallbackContext context)
        {
            if (IsVisible) Close();
        }

        private void LockPlayerControl()
        {
            if (playerMovement != null)
            {
                movementWasEnabled = playerMovement.enabled;
                playerMovement.enabled = false;
            }

            if (playerInteraction != null)
            {
                interactionWasEnabled = playerInteraction.InteractionEnabled;
                playerInteraction.SetInteractionEnabled(false);
            }
        }

        private void RestorePlayerControl()
        {
            if (playerMovement != null) playerMovement.enabled = movementWasEnabled;
            if (playerInteraction != null) playerInteraction.SetInteractionEnabled(interactionWasEnabled);
        }

        private void SetVisible(bool visible)
        {
            if (panelGroup == null) return;
            panelGroup.alpha = visible ? 1f : 0f;
            panelGroup.interactable = visible;
            panelGroup.blocksRaycasts = visible;
        }
    }
}
