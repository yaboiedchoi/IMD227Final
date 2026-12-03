using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] Transform holder;

    #region Physics Variables
    public float moveSpeed = 7f;
    public float jumpForce = 6f;
    public float scaleModifier = .15f;
    #endregion

    #region Actions
    private InputActionMap actionMap;
    private InputAction moveAction;
    private InputAction jumpAction;
    private Vector2 movementInput = Vector2.zero;
    private bool triedToJump = false;
    #endregion
    
    #region GroundCheck
    [SerializeField] LayerMask groundLayer;
    private float radius = .4f;
    private float maxDistance = .2f;
    private Vector3 anchorModifier = new Vector3(0, .5f, 0); 
    public bool isGrounded {get; private set;}= true;
    #endregion

    private float rotateUp = 0;
    private float maxUp = 80f;
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;

        // Removes the jitteriness from the RigidBody
        rb.interpolation = RigidbodyInterpolation.Interpolate;

        // Freeze rotation so the player doesnt fall over
        rb.constraints = RigidbodyConstraints.FreezeRotation; 

        actionMap = InputSystem.actions.FindActionMap("Player");
        moveAction = actionMap.FindAction("Move");
        jumpAction = actionMap.FindAction("Jump");

        moveAction.performed += ReadMovementInput;
        moveAction.canceled += ResetMovementInput;

        jumpAction.performed += ReadJumpInput;
        jumpAction.canceled += ResetJumpInput;
    }

    void Update() 
    {
        Vector2 mouseChange = Mouse.current.delta.ReadValue();
        Vector2 scaledMouseChange = mouseChange * scaleModifier;

        transform.Rotate(Vector3.up * scaledMouseChange.x);

        rotateUp -= scaledMouseChange.y;
        rotateUp = Mathf.Clamp(rotateUp, -maxUp, maxUp);
        holder.localRotation = Quaternion.Euler(rotateUp, 0f, 0f);

    }

    void FixedUpdate()
    {
        GroundCheck();
        Jump();
        Move();
    }

    void GroundCheck()
    {
        // Raycasts a Sphere down from position - anchorModifier. If it hits the groundLayer or the phantomLayer you are grounded.
        isGrounded = Physics.SphereCast(transform.position - anchorModifier, radius, Vector3.down, out _, maxDistance, groundLayer);
    }
    
    void Move()
    {   
        // Direction
        Vector3 movementDir = (transform.right * movementInput.x + transform.forward * movementInput.y).normalized;

        // Direction * moveSpeed (keeps the current y velocity)
        Vector3 velocity = new Vector3(movementDir.x * moveSpeed, rb.linearVelocity.y, movementDir.z * moveSpeed);

        // Sets velocity
        rb.linearVelocity = velocity;
    }

    void Jump()
    {   
        if (triedToJump && isGrounded)
        {
            rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0, rb.linearVelocity.z);
            rb.AddForce(transform.up * jumpForce, ForceMode.Impulse);
        }
    }

    #region Input 
    void ReadMovementInput(InputAction.CallbackContext context)
    {
        movementInput = moveAction.ReadValue<Vector2>();
    }

    void ResetMovementInput(InputAction.CallbackContext context)
    {
        movementInput = Vector2.zero;
    }

    void ReadJumpInput(InputAction.CallbackContext context)
    {
        triedToJump = true;
    }

    void ResetJumpInput(InputAction.CallbackContext context)
    {
        triedToJump = false;

    }
    #endregion
}

