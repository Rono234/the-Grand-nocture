using UnityEngine;

namespace GrandNocturne.Gameplay
{
    public sealed class SmoothCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField, Min(0.01f)] private float smoothTime = 0.2f;
        [SerializeField] private Vector3 offset = new(0f, 0f, -10f);

        private Vector3 velocity;

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            Vector3 destination = target.position + offset;
            transform.position = Vector3.SmoothDamp(
                transform.position,
                destination,
                ref velocity,
                smoothTime);
        }
    }
}
