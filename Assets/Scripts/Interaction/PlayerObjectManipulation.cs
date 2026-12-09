using GrandNocturne.Dialogue;
using GrandNocturne.Progression;
using UnityEngine;
using UnityEngine.InputSystem;

namespace GrandNocturne.Interaction
{
    public sealed class PlayerObjectManipulation : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string actionMapName = "Player";
        [SerializeField] private string grabActionName = "Grab";
        [SerializeField] private string resetActionName = "ResetObject";

        [Header("Detection")]
        [SerializeField, Min(0.1f)] private float detectionRadius = 4f;
        [SerializeField] private LayerMask movableLayers = ~0;

        [Header("Systems")]
        [SerializeField] private PlayerInteraction playerInteraction;
        [SerializeField] private InteractionUIController interactionUI;
        [SerializeField] private DialogueManager dialogueManager;
        [SerializeField] private ExaminationPanelUI examinationPanel;
        [SerializeField] private ResearchJournalController journal;
        [SerializeField] private ProgressFeedbackUI feedbackUI;

        private readonly Collider2D[] nearby = new Collider2D[24];
        private InputAction grabAction;
        private InputAction resetAction;
        private Collider2D playerCollider;
        private MovableObject nearbyMovable;

        public MovableObject HeldObject { get; private set; }
        public bool IsHoldingObject => HeldObject != null;
        public float MovementSpeedMultiplier => HeldObject != null ? HeldObject.CarriedSpeedMultiplier : 1f;

        private void Awake()
        {
            playerCollider = GetComponent<Collider2D>();
            if (inputActions == null) { enabled = false; return; }
            InputActionMap map = inputActions.FindActionMap(actionMapName, true);
            grabAction = map.FindAction(grabActionName, true);
            resetAction = map.FindAction(resetActionName, false);
        }

        private void OnEnable()
        {
            grabAction.performed += ToggleGrab;
            grabAction.Enable();
            if (resetAction != null) { resetAction.performed += ResetNearby; resetAction.Enable(); }
        }

        private void OnDisable()
        {
            if (grabAction != null) { grabAction.performed -= ToggleGrab; grabAction.Disable(); }
            if (resetAction != null) { resetAction.performed -= ResetNearby; resetAction.Disable(); }
            ReleaseHeldObject(false);
            interactionUI?.HideMovementPrompt();
        }

        private void Update()
        {
            if (!CanManipulate())
            {
                ReleaseHeldObject(false);
                nearbyMovable = null;
                interactionUI?.HideMovementPrompt();
                return;
            }

            nearbyMovable = HeldObject == null ? FindClosest() : HeldObject;
            if (nearbyMovable == null) interactionUI?.HideMovementPrompt();
            else interactionUI?.ShowMovementPrompt(HeldObject == null
                ? $"F — Move {nearbyMovable.DisplayName}"
                : $"F — Release {HeldObject.DisplayName}");
        }

        public Vector2 ConstrainMovement(Vector2 requestedDelta)
        {
            if (HeldObject == null) return requestedDelta;
            Vector2 allowed = HeldObject.GetAllowedDelta(requestedDelta, playerCollider);
            HeldObject.MoveBy(allowed);
            return allowed;
        }

        public void ReleaseHeldObject(bool showFeedback = true)
        {
            if (HeldObject == null) return;
            MovableObject released = HeldObject;
            HeldObject = null;
            released.Release();
            if (showFeedback) feedbackUI?.ShowMessage($"Released {released.DisplayName}.");
        }

        private bool CanManipulate()
        {
            return enabled && Time.timeScale > 0f &&
                   (dialogueManager == null || !dialogueManager.IsDialogueActive) &&
                   (examinationPanel == null || !examinationPanel.IsVisible) &&
                   (journal == null || !journal.IsOpen) &&
                   (playerInteraction == null || playerInteraction.InteractionEnabled);
        }

        private MovableObject FindClosest()
        {
            ContactFilter2D filter = new();
            filter.SetLayerMask(movableLayers);
            filter.useTriggers = true;
            int count = Physics2D.OverlapCircle(transform.position, detectionRadius, filter, nearby);
            MovableObject best = null;
            float bestDistance = float.PositiveInfinity;
            for (int i = 0; i < count; i++)
            {
                MovableObject candidate = nearby[i].GetComponentInParent<MovableObject>();
                if (candidate == null || !candidate.CanGrabFrom(transform.position)) continue;
                float distance = ((Vector2)candidate.transform.position - (Vector2)transform.position).sqrMagnitude;
                if (distance < bestDistance) { best = candidate; bestDistance = distance; }
            }
            return best;
        }

        private void ToggleGrab(InputAction.CallbackContext _)
        {
            if (!CanManipulate()) return;
            if (HeldObject != null) { ReleaseHeldObject(); return; }
            nearbyMovable = FindClosest();
            if (nearbyMovable == null) return;
            HeldObject = nearbyMovable;
            HeldObject.Grab();
            feedbackUI?.ShowMessage($"Moving {HeldObject.DisplayName}.");
        }

        private void ResetNearby(InputAction.CallbackContext _)
        {
            if (!CanManipulate()) return;
            MovableObject target = HeldObject != null ? HeldObject : FindClosest();
            if (target == null || !target.AllowManualReset) return;
            if (target == HeldObject) HeldObject = null;
            target.ResetToInitialPosition();
            feedbackUI?.ShowMessage($"Reset {target.DisplayName} to its original position.");
        }
    }
}
