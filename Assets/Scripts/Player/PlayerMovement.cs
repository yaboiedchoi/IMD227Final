using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] Transform holder;

    #region Physics Variables
    public float moveSpeed = 7f;
    public float jumpForce = 6f;

    // Scale to modify look around speed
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

    // This is used for the ground check: Modifies where the Spherecast shoots out from relative to the anchor of the character model
    private Vector3 anchorModifier = new Vector3(0, .5f, 0); 
    public bool isGrounded {get; private set;}= true;
    #endregion

    // Ref to current Y Look
    private float rotateUp = 0;
    
    // MaxAndMin Y look
    private float maxUp = 60f;

    // player controllability
    private bool mouseMove;
    private bool keyboardMove;

    public bool MouseMove
    {
        get; set;
    }

    public bool KeyboardMove
    {
        get; set;
    }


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

        mouseMove = true;
        keyboardMove = true;
    }

    void Update()
    {
        if (mouseMove)
        {
            MouseCheck();
            // Debug.Log("mouse is moving");
        }
    }

    void FixedUpdate()
    {
        GroundCheck();
        Jump();
        if (keyboardMove)
        {
            Move();
            // Debug.Log("keyboard is moving");
        }
    }
    
    void MouseCheck()
    {
        // Change x,y from last position (moving down is neg, moving up is pos)
        Vector2 mouseChange = Mouse.current.delta.ReadValue();
        // Debug.Log(mouseChange);
        
        // Modified since it's raw pixels
        Vector2 scaledMouseChange = mouseChange * scaleModifier;
        
        // Rotated around the Y-Axis, (rotates around)
        transform.Rotate(Vector3.up * scaledMouseChange.x); 
        
        // Lower numbers are higher in unity since it goes from 0, 0 at the bottom left
        // -= To account for that, += gives us inverted looking (since its left handed rotations)
        rotateUp -= scaledMouseChange.y;

        
        rotateUp = Mathf.Clamp(rotateUp, -maxUp, maxUp);
        holder.localRotation = Quaternion.Euler(rotateUp, 0f, 0f);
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

