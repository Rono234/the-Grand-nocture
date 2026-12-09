using System;
using UnityEngine;

namespace GrandNocturne.Interaction
{
    [RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
    public sealed class MovableObject : MonoBehaviour
    {
        [Header("Identity")]
        [SerializeField] private string objectId = "movable.object";
        [SerializeField] private string displayName = "Object";

        [Header("Manipulation")]
        [SerializeField, Min(0.1f)] private float grabRange = 2f;
        [SerializeField, Range(0.1f, 1f)] private float carriedSpeedMultiplier = 0.72f;
        [SerializeField] private Collider2D permittedArea;
        [SerializeField] private LayerMask obstacleLayers = ~0;
        [SerializeField, Min(0f)] private float collisionSkin = 0.03f;

        [Header("Recovery")]
        [SerializeField] private bool allowManualReset = true;

        private readonly RaycastHit2D[] castHits = new RaycastHit2D[16];
        private Rigidbody2D body;
        private Collider2D physicalCollider;
        private Vector3 initialPosition;
        private Quaternion initialRotation;

        public event Action<MovableObject> Released;
        public string ObjectId => objectId;
        public string DisplayName => displayName;
        public float GrabRange => grabRange;
        public float CarriedSpeedMultiplier => carriedSpeedMultiplier;
        public bool IsHeld { get; private set; }
        public bool AllowManualReset => allowManualReset;
        public Rigidbody2D Body => body;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            physicalCollider = GetComponent<Collider2D>();
            initialPosition = transform.position;
            initialRotation = transform.rotation;
        }

        public bool CanGrabFrom(Vector2 playerPosition)
        {
            return enabled && gameObject.activeInHierarchy && !IsHeld &&
                   ((Vector2)transform.position - playerPosition).sqrMagnitude <= grabRange * grabRange;
        }

        public void Grab()
        {
            IsHeld = true;
        }

        public void Release(bool notify = true)
        {
            if (!IsHeld) return;
            IsHeld = false;
            if (notify) Released?.Invoke(this);
        }

        public Vector2 GetAllowedDelta(Vector2 requestedDelta, Collider2D playerCollider)
        {
            if (requestedDelta.sqrMagnitude <= Mathf.Epsilon) return Vector2.zero;

            Vector2 allowed = requestedDelta;
            float distance = requestedDelta.magnitude;
            Vector2 direction = requestedDelta / distance;
            ContactFilter2D filter = new();
            filter.SetLayerMask(obstacleLayers);
            filter.useTriggers = false;

            int count = body.Cast(direction, filter, castHits, distance + collisionSkin);
            for (int i = 0; i < count; i++)
            {
                Collider2D hit = castHits[i].collider;
                if (hit == null || hit == physicalCollider || hit == playerCollider || hit.transform.IsChildOf(transform)) continue;
                float permittedDistance = Mathf.Max(0f, castHits[i].distance - collisionSkin);
                if (permittedDistance < allowed.magnitude) allowed = direction * permittedDistance;
            }

            if (permittedArea != null)
            {
                Bounds area = permittedArea.bounds;
                Bounds objectBounds = physicalCollider.bounds;
                Vector2 nextMin = (Vector2)objectBounds.min + allowed;
                Vector2 nextMax = (Vector2)objectBounds.max + allowed;
                if (nextMin.x < area.min.x) allowed.x += area.min.x - nextMin.x;
                if (nextMax.x > area.max.x) allowed.x -= nextMax.x - area.max.x;
                if (nextMin.y < area.min.y) allowed.y += area.min.y - nextMin.y;
                if (nextMax.y > area.max.y) allowed.y -= nextMax.y - area.max.y;
            }

            return allowed;
        }

        public void MoveBy(Vector2 delta)
        {
            body.MovePosition(body.position + delta);
        }

        public void SnapTo(Transform target, bool matchRotation)
        {
            if (target == null || IsHeld) return;
            transform.position = target.position;
            body.position = target.position;
            if (matchRotation)
            {
                transform.rotation = target.rotation;
                body.rotation = target.eulerAngles.z;
            }
        }

        public void ResetToInitialPosition()
        {
            Release(false);
            transform.SetPositionAndRotation(initialPosition, initialRotation);
            body.position = initialPosition;
            body.rotation = initialRotation.eulerAngles.z;
            body.linearVelocity = Vector2.zero;
            body.angularVelocity = 0f;
            Released?.Invoke(this);
        }
    }
}
