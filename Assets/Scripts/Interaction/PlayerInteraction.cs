using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandNocturne.Interaction
{
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string actionMapName = "Player";
        [SerializeField] private string interactActionName = "Interact";

        [Header("Detection")]
        [SerializeField, Min(0.1f)] private float detectionRadius = 4f;
        [SerializeField] private LayerMask interactableLayers = ~0;
        [SerializeField] private bool interactionEnabled = true;

        [Header("Presentation")]
        [SerializeField] private InteractionUIController interactionUI;
        [SerializeField] private PlayerObjectManipulation objectManipulation;

        private readonly Collider2D[] nearbyColliders = new Collider2D[24];
        private InputAction interactAction;
        private Interactable currentInteractable;

        public bool InteractionEnabled => interactionEnabled;
        public Interactable CurrentInteractable => currentInteractable;

        private void Awake()
        {
            if (inputActions == null)
            {
                Debug.LogError("No Input Action Asset is assigned to PlayerInteraction.", this);
                enabled = false;
                return;
            }

            interactAction = inputActions.FindActionMap(actionMapName, true)
                .FindAction(interactActionName, true);
        }

        private void OnEnable()
        {
            if (interactAction == null)
            {
                return;
            }

            interactAction.performed += HandleInteractPerformed;
            interactAction.Enable();
        }

        private void OnDisable()
        {
            if (interactAction != null)
            {
                interactAction.performed -= HandleInteractPerformed;
                interactAction.Disable();
            }

            SetCurrentInteractable(null);
        }

        private void Update()
        {
            if (interactionUI != null && interactionUI.IsInspectionVisible)
            {
                return;
            }

            Interactable closest = interactionEnabled ? FindClosestEligibleInteractable() : null;
            SetCurrentInteractable(closest);
        }

        public void SetInteractionEnabled(bool isEnabled)
        {
            interactionEnabled = isEnabled;
            if (!interactionEnabled)
            {
                SetCurrentInteractable(null);
            }
        }

        private Interactable FindClosestEligibleInteractable()
        {
            ContactFilter2D contactFilter = new();
            contactFilter.SetLayerMask(interactableLayers);
            contactFilter.useTriggers = true;

            int count = Physics2D.OverlapCircle(
                transform.position,
                detectionRadius,
                contactFilter,
                nearbyColliders);

            Interactable closest = null;
            float closestDistanceSquared = float.PositiveInfinity;
            int highestPriority = int.MinValue;

            for (int index = 0; index < count; index++)
            {
                Interactable candidate = nearbyColliders[index].GetComponentInParent<Interactable>();
                if (candidate == null || !candidate.CanInteractFrom(transform.position))
                {
                    continue;
                }

                float distanceSquared = ((Vector2)candidate.transform.position - (Vector2)transform.position).sqrMagnitude;
                if (candidate.InteractionPriority > highestPriority ||
                    (candidate.InteractionPriority == highestPriority && distanceSquared < closestDistanceSquared))
                {
                    closest = candidate;
                    closestDistanceSquared = distanceSquared;
                    highestPriority = candidate.InteractionPriority;
                }
            }

            return closest;
        }

        private void HandleInteractPerformed(InputAction.CallbackContext context)
        {
            if (interactionUI != null && interactionUI.IsInspectionVisible)
            {
                interactionUI.CloseInspection();
                return;
            }

            if (!interactionEnabled || currentInteractable == null)
            {
                return;
            }

            Interactable interactionTarget = currentInteractable;
            objectManipulation?.ReleaseHeldObject(false);
            if (interactionTarget.TryInteract(transform.position))
            {
                if (interactionTarget.ShowInspectionPanel)
                {
                    interactionUI?.ShowInspection(interactionTarget);
                }

                SetCurrentInteractable(null);
            }
        }

        private void SetCurrentInteractable(Interactable interactable)
        {
            if (currentInteractable == interactable)
            {
                return;
            }

            currentInteractable = interactable;
            if (currentInteractable == null)
            {
                interactionUI?.HidePrompt();
            }
            else
            {
                interactionUI?.ShowPrompt(currentInteractable);
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = new Color(0.3f, 0.8f, 0.9f, 0.6f);
            Gizmos.DrawWireSphere(transform.position, detectionRadius);
        }
    }
}

