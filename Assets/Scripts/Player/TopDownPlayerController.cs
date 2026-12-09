using UnityEngine;
using UnityEngine.InputSystem;
using GrandNocturne.Interaction;

namespace GrandNocturne.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class TopDownPlayerController : MonoBehaviour
    {
        [Header("Input")]
        [SerializeField] private InputActionAsset inputActions;
        [SerializeField] private string actionMapName = "Player";
        [SerializeField] private string moveActionName = "Move";

        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 4f;
        [SerializeField] private PlayerObjectManipulation objectManipulation;

        private Rigidbody2D body;
        private InputAction moveAction;
        private Vector2 moveInput;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();

            if (inputActions == null)
            {
                Debug.LogError("No Input Action Asset is assigned.", this);
                enabled = false;
                return;
            }

            moveAction = inputActions.FindActionMap(actionMapName, true)
                .FindAction(moveActionName, true);
        }

        private void OnEnable()
        {
            moveAction?.Enable();
        }

        private void OnDisable()
        {
            moveAction?.Disable();
            moveInput = Vector2.zero;
        }

        private void Update()
        {
            moveInput = moveAction.ReadValue<Vector2>();
            moveInput = Vector2.ClampMagnitude(moveInput, 1f);
        }

        private void FixedUpdate()
        {
            float multiplier = objectManipulation != null ? objectManipulation.MovementSpeedMultiplier : 1f;
            Vector2 delta = moveInput * (moveSpeed * multiplier * Time.fixedDeltaTime);
            if (objectManipulation != null) delta = objectManipulation.ConstrainMovement(delta);
            body.MovePosition(body.position + delta);
        }
    }
}
