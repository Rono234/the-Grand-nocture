using System.Collections;
using TMPro;
using UnityEngine;

namespace GrandNocturne.Progression
{
    public sealed class ProgressFeedbackUI : MonoBehaviour
    {
        [SerializeField] private CanvasGroup feedbackGroup;
        [SerializeField] private TMP_Text feedbackText;
        [SerializeField, Min(0.1f)] private float defaultDuration = 2.5f;

        private Coroutine hideCoroutine;

        private void Awake()
        {
            SetVisible(false);
        }

        public void ShowMessage(string message)
        {
            ShowMessage(message, defaultDuration);
        }

        public void ShowMessage(string message, float duration)
        {
            if (feedbackText == null || feedbackGroup == null || string.IsNullOrWhiteSpace(message))
            {
                return;
            }

            if (hideCoroutine != null)
            {
                StopCoroutine(hideCoroutine);
            }

            feedbackText.text = message;
            SetVisible(true);
            hideCoroutine = StartCoroutine(HideAfterDelay(Mathf.Max(0.1f, duration)));
        }

        private IEnumerator HideAfterDelay(float duration)
        {
            yield return new WaitForSecondsRealtime(duration);
            SetVisible(false);
            hideCoroutine = null;
        }

        private void SetVisible(bool visible)
        {
            if (feedbackGroup == null)
            {
                return;
            }

            feedbackGroup.alpha = visible ? 1f : 0f;
            feedbackGroup.interactable = false;
            feedbackGroup.blocksRaycasts = false;
        }
    }
}

