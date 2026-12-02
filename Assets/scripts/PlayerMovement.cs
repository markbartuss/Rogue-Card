using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody))]
public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;

    private Rigidbody rb;
    private PlayerInput playerInput;
    private InputAction moveAction;
    private Vector2 moveInput;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        playerInput = GetComponent<PlayerInput>();

        moveAction = playerInput.actions.FindAction("Move");

    }

    void Update()
    {
        if (moveAction == null) return;
        moveInput = moveAction.ReadValue<Vector2>();

    }

    void FixedUpdate()
    {
        if (rb == null) return;

        Vector3 direction = new Vector3(
            moveInput.x, 0f, moveInput.y
        ).normalized;

        rb.linearVelocity = new Vector3(
            direction.x * speed,
            rb.linearVelocity.y,
            direction.z * speed
        );
    }
}