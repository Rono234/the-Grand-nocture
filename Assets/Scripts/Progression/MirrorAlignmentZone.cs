using GrandNocturne.Interaction;
using UnityEngine;

namespace GrandNocturne.Progression
{
    public sealed class MirrorAlignmentZone : MonoBehaviour
    {
        [SerializeField] private MovableObject acceptedObject;
        [SerializeField] private Transform alignmentPoint;
        [SerializeField, Min(0.05f)] private float positionTolerance = 0.65f;
        [SerializeField] private bool requireOrientation;
        [SerializeField, Range(0f, 180f)] private float rotationTolerance = 12f;
        [SerializeField] private bool snapWhenReleased = true;
        [SerializeField, Min(0.05f)] private float snapDistance = 0.45f;
        [SerializeField] private ProgressFeedbackUI feedbackUI;
        [SerializeField] private string alignedFeedback = "The reflection and its subject are aligned.";

        public MovableObject AcceptedObject => acceptedObject;
        public bool IsAligned => CheckAlignment();

        private void OnEnable()
        {
            if (acceptedObject != null) acceptedObject.Released += HandleReleased;
        }

        private void OnDisable()
        {
            if (acceptedObject != null) acceptedObject.Released -= HandleReleased;
        }

        public bool IsObjectAligned(MovableObject candidate)
        {
            return candidate != null && candidate == acceptedObject && CheckAlignment();
        }

        private bool CheckAlignment()
        {
            if (acceptedObject == null || alignmentPoint == null || acceptedObject.IsHeld) return false;
            float distance = Vector2.Distance(acceptedObject.transform.position, alignmentPoint.position);
            if (distance > positionTolerance) return false;
            if (!requireOrientation) return true;
            return Quaternion.Angle(acceptedObject.transform.rotation, alignmentPoint.rotation) <= rotationTolerance;
        }

        private void HandleReleased(MovableObject released)
        {
            if (!snapWhenReleased || released != acceptedObject || alignmentPoint == null) return;
            if (Vector2.Distance(released.transform.position, alignmentPoint.position) > snapDistance) return;
            if (requireOrientation && Quaternion.Angle(released.transform.rotation, alignmentPoint.rotation) > rotationTolerance) return;
            released.SnapTo(alignmentPoint, requireOrientation);
            if (CheckAlignment()) feedbackUI?.ShowMessage(alignedFeedback);
        }

        private void OnDrawGizmos()
        {
            Transform point = alignmentPoint != null ? alignmentPoint : transform;
            Gizmos.color = CheckAlignment() ? new Color(0.25f, 0.9f, 0.5f, 0.8f) : new Color(0.95f, 0.72f, 0.2f, 0.65f);
            Gizmos.DrawWireSphere(point.position, positionTolerance);
            Gizmos.DrawLine(point.position, point.position + point.up * 0.8f);
        }
    }
}
