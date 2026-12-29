using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class BouncingBall : MonoBehaviour
{
    [Header("Input")]
    [SerializeField] private InputActionReference moveAction;
    [SerializeField] private InputActionReference bounceAction;

    [Header("Physics Tuning")]
    [SerializeField] private float horizontalForce = 18f;
    [SerializeField] private float maxHorizontalSpeed = 10f;
    [SerializeField] private float bounceImpulse = 8f;
    [SerializeField] private float groundCheckDistance = 0.15f;
    [SerializeField] private LayerMask groundLayer;

    private Rigidbody2D rb;
    private Vector2 moveInput;
    private bool bounceQueued;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnEnable()
    {
        moveAction.action.Enable();
        bounceAction.action.Enable();
        bounceAction.action.performed += OnBouncePerformed;
    }

    private void OnDisable()
    {
        bounceAction.action.performed -= OnBouncePerformed;
        moveAction.action.Disable();
        bounceAction.action.Disable();
    }

    private void OnBouncePerformed(InputAction.CallbackContext ctx)
    {
        bounceQueued = true;
    }

    private void Update()
    {
        moveInput = moveAction.action.ReadValue<Vector2>();
    }

    private void FixedUpdate()
    {
        //steering without fighting gravity or wall rebounds
        if (Mathf.Abs(moveInput.x) > 0.01f)
        {
            float speedSign = Mathf.Sign(moveInput.x);
            if (Mathf.Abs(rb.linearVelocity.x) < maxHorizontalSpeed ||
                Mathf.Sign(rb.linearVelocity.x) != speedSign)
            {
                rb.AddForce(Vector2.right * (moveInput.x * horizontalForce), ForceMode2D.Force);
            }
        }

        if (bounceQueued)
        {
            bounceQueued = false;

            if (IsGrounded())
            {
                //downward velocity slightly so a manual bounce feels snappy
                Vector2 v = rb.linearVelocity;
                if (v.y < 0f) v.y = 0f;
                rb.linearVelocity = v;

                rb.AddForce(Vector2.up * bounceImpulse, ForceMode2D.Impulse);
            }
        }
    }

    private bool IsGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayer);
        return hit.collider != null;
    }
}
