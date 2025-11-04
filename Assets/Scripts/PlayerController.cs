using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    InputAction leftAction;
    InputAction rightAction;
    InputAction upAction;

    Rigidbody2D rb;

    [Header("Movement Settings")]
    [SerializeField] private float speed = 5.0f;
    [SerializeField] private float jumpForce = 7.0f;

    [Header("Ground Check Settings")]
    [SerializeField] private float groundCheckDistance = 0.2f;
    [SerializeField] private LayerMask groundLayer;
    private bool isGrounded;

    private float moveInput;

    private void Awake()
    {
        leftAction = new InputAction(binding: "<Keyboard>/leftArrow");
        rightAction = new InputAction(binding: "<Keyboard>/rightArrow");
        upAction = new InputAction(binding: "<Keyboard>/upArrow");

        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; 
    }

    private void OnEnable()
    {
        leftAction.Enable();
        rightAction.Enable();
        upAction.Enable();
    }

    private void OnDisable()
    {
        leftAction.Disable();
        rightAction.Disable();
        upAction.Disable();
    }

    private void Update()
    {
        moveInput = 0f;
        if (leftAction.ReadValue<float>() > 0) moveInput = -1f;
        else if (rightAction.ReadValue<float>() > 0) moveInput = 1f;

        CheckGrounded();

        if (upAction.ReadValue<float>() > 0 && isGrounded)
        {
            Jump();
        }
    }

    private void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(moveInput * speed, rb.linearVelocity.y);
    }

    private void Jump()
    {
        rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
        rb.AddForce(Vector2.up * jumpForce, ForceMode2D.Impulse);
    }

    private void CheckGrounded()
    {
        RaycastHit2D hit = Physics2D.Raycast(transform.position, Vector2.down, groundCheckDistance, groundLayer);
        isGrounded = hit.collider != null;

        Color rayColor = isGrounded ? Color.green : Color.red;
        Debug.DrawRay(transform.position, Vector2.down * groundCheckDistance, rayColor);
    }
}
