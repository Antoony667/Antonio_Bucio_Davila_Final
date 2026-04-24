using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 9f;
    public float groundDrag = 5f;
    public float airMultiplier = 0.5f;

    [Header("Ground Check")]
    public float playerHeight = 2f;
    public LayerMask whatIsGround;

    [Header("References")]
    public Transform orientation;
    public Joystick mobileJoystick;

    private PlayerControls controls;
    private Vector2 moveInput;
    private Vector3 moveDirection;
    private Rigidbody rb;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        controls = new PlayerControls();
    }

    private void OnEnable() => controls.Enable();
    private void OnDisable() => controls.Disable();

    void Start()
    {
        rb.freezeRotation = true;
    }

    void Update()
    {
        GetInput();
        SpeedControl();
        UpdateDrag();
    }

    void FixedUpdate() => MovePlayer();

    private bool IsGrounded()
    {
        return Physics.Raycast(transform.position, Vector3.down, playerHeight * 0.5f + 0.3f, whatIsGround);
    }

    private void UpdateDrag()
    {
        rb.linearDamping = IsGrounded() ? groundDrag : 0f;
    }

    private void GetInput()
    {
        Vector2 keyboardInput = controls.Player.Move.ReadValue<Vector2>();
        Vector2 joystickInput = mobileJoystick != null ? mobileJoystick.axis : Vector2.zero;
        moveInput = keyboardInput + joystickInput;

        if (moveInput.magnitude < 0.05f) moveInput = Vector2.zero;
    }

    private void MovePlayer()
    {
        if (moveInput == Vector2.zero) return;

        moveDirection = orientation.forward * moveInput.y + orientation.right * moveInput.x;
        float multiplier = IsGrounded() ? 1f : airMultiplier;
        rb.AddForce(moveDirection.normalized * moveSpeed * 10f * multiplier, ForceMode.Acceleration);
    }

    private void SpeedControl()
    {
        Vector3 flatVel = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);

        if (moveInput == Vector2.zero && IsGrounded())
        {
            rb.linearVelocity = new Vector3(
                Mathf.MoveTowards(rb.linearVelocity.x, 0, Time.deltaTime * 20f),
                rb.linearVelocity.y,
                Mathf.MoveTowards(rb.linearVelocity.z, 0, Time.deltaTime * 20f)
            );
        }
        else if (flatVel.magnitude > moveSpeed)
        {
            Vector3 limitedVel = flatVel.normalized * moveSpeed;
            rb.linearVelocity = new Vector3(limitedVel.x, rb.linearVelocity.y, limitedVel.z);
        }
    }
}