using UnityEngine;
using UnityEngine.Events;

namespace GrandNocturne.Interaction
{
    public sealed class Interactable : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private string objectId = "interactable";
        [SerializeField] private string displayName = "Object";

        [Header("Interaction")]
        [SerializeField] private string interactionPrompt = "Inspect";
        [SerializeField, TextArea(2, 6)] private string inspectionDescription = "There is nothing unusual here.";
        [SerializeField, Min(0.1f)] private float interactionRange = 1.75f;
        [Tooltip("Higher-priority interactables are selected before overlapping lower-priority ones.")]
        [SerializeField] private int interactionPriority;
        [SerializeField] private bool interactionEnabled = true;
        [SerializeField] private bool repeatable = true;
        [SerializeField] private bool showInspectionPanel = true;

        [Header("Events")]
        [SerializeField] private UnityEvent onInteracted = new();

        private bool hasInteracted;

        public string ObjectId => objectId;
        public string DisplayName => displayName;
        public string InteractionPrompt => interactionPrompt;
        public string InspectionDescription => inspectionDescription;
        public float InteractionRange => interactionRange;
        public int InteractionPriority => interactionPriority;
        public bool InteractionEnabled => interactionEnabled;
        public bool Repeatable => repeatable;
        public bool ShowInspectionPanel => showInspectionPanel;
        public bool HasInteracted => hasInteracted;
        public UnityEvent OnInteracted => onInteracted;

        public bool CanInteractFrom(Vector2 playerPosition)
        {
            if (!interactionEnabled || (!repeatable && hasInteracted))
            {
                return false;
            }

            float rangeSquared = interactionRange * interactionRange;
            return ((Vector2)transform.position - playerPosition).sqrMagnitude <= rangeSquared;
        }

        public bool TryInteract(Vector2 playerPosition)
        {
            if (!CanInteractFrom(playerPosition))
            {
                return false;
            }

            hasInteracted = true;
            onInteracted.Invoke();
            return true;
        }

        public void SetInteractionEnabled(bool isEnabled)
        {
            interactionEnabled = isEnabled;
        }

        public void ResetInteraction()
        {
            hasInteracted = false;
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = interactionEnabled ? new Color(0.85f, 0.67f, 0.25f, 0.8f) : Color.gray;
            Gizmos.DrawWireSphere(transform.position, interactionRange);
        }
    }
}

