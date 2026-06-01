using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.Experimental.GraphView;
using UnityEngine;
using UnityEngine.UIElements;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private Rigidbody PlayerBody;
    [Header("Movement")]
    private float moveSpeed;
    public float walkSpeed;
    public float sprintSpeed;

    public float groundDrag;
    public float slopeDrag;

    public float currSpeed;

    [Header("Jumping")]
    public bool jumpAvailable;
    public float jumpCooldown;
    public float jumpForce;
    public float airMult;

    [Header("Crouching")]
    public float crouchSpeed;
    public float crouchYScale;
    private float startYScale;

    [Header("Keybinds")]
    public KeyCode crouchKey = KeyCode.LeftControl;
    public KeyCode sprintKey = KeyCode.LeftShift;
    
    [Header("Ground Check")]
    public float playerHeight;
    public LayerMask groundLayer;
    public bool grounded, beneathObj;

    [Header("Slope Handling")]
    public float maxSlopeAngle;
    private RaycastHit slopeHit;
    private bool exitSlope;

    public Transform orientation;

    float horzInput, vertInput;

    Vector3 moveDir;

    [Header("Slope Locking")]
    public bool slopeLocked;
    public bool slopeDebug;
    ContactPoint slopeContact;

    public MovementState state;
    public enum MovementState{
        walking,
        sprinting,
        air,
        crouching
    }
    public SlopeState slopeState;
    public enum SlopeState
    {
        frictionlessSlope,
        normalSlope
    }
    Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
        PlayerBody.GetComponent<Rigidbody>();
        PlayerBody.freezeRotation = true;
        PlayerBody.mass = 1;
        startYScale = transform.localScale.y;
        groundLayer = LayerMask.GetMask("ground");

        // Speed vars
        // - halving speeds for testing
        /* Old speeds:
        crouch = 0.08f
        walk = 0.1f
        sprint = 0.12f
        */
        crouchSpeed = 20f; 
        walkSpeed = 35f;
        sprintSpeed = 45f;

        // Jump vars
        jumpAvailable = true;
        jumpForce = 15f;

        // Slope vars
        slopeLocked = true;                        // DEBUG: set false
        maxSlopeAngle = 90f;

        // Drag vars (considering airmult as current airdrag) 
        // old drags:
        // ground = 1.5f
        // slope = 0.5f
        // airmult = 0.5f
        groundDrag = 1f;
        slopeDrag = 0.5f;
        airMult = 0.2f; 
    }
    private void FixedUpdate()
    {
        movePlayer();
        currSpeed = PlayerBody.velocity.magnitude;
    }
    // Update is called once per frame
    void Update()
    {
        // 60fps, check if player is on ground or beneath object
        grounded = Physics.Raycast(transform.position, Vector3.down, 1.0f /*playerHeight * .5f + 1f*/, groundLayer);
        beneathObj = Physics.Raycast(transform.position, Vector3.up, .73f /*playerHeight * .73f*/, groundLayer);
        // player input and movement checks

        // on updated frame
        if (jumpCooldown <= 0) jumpAvailable = true;
        else if (grounded == true || slopeLocked == true) jumpCooldown = 0; 
        else jumpCooldown -= Time.deltaTime;

        myInput();
        //if (!slopeLocked || grounded)
        if (grounded || !slopeLocked) speedControl();
        stateHandler();

        if (grounded) PlayerBody.drag = groundDrag;
        //if (!slopeLocked && state == MovementState.air) PlayerBody.drag = airMult;
        //else if (slopeLocked && slopeState == SlopeState.normalSlope) PlayerBody.drag = slopeDrag;
        //if (slopeLocked && slopeState == SlopeState.frictionlessSlope /*|| state == MovementState.air*/) PlayerBody.drag = 0f;

    }
    private void myInput()
    {
        horzInput = Input.GetAxisRaw("Horizontal");
        vertInput = Input.GetAxisRaw("Vertical");
        if (Input.GetButtonDown("Jump") && (grounded || slopeLocked))
        {
            jump();
        }
        switch (state)
        {
            case MovementState.crouching:
                animator.SetBool("isCrouched", true);
                //transform.localScale = new Vector3(transform.localScale.x, crouchYScale, transform.localScale.z);
                break;
            default:
                animator.SetBool("isCrouched", false);
                //transform.localScale = new Vector3(transform.localScale.x, startYScale, transform.localScale.z);
                break;
        }

    }
    private void stateHandler(){
        if(state == MovementState.crouching && beneathObj){
            state = MovementState.crouching;
        }
        else{
            if(Input.GetKey(crouchKey)){
                state = MovementState.crouching;
                if (grounded)
                {
                    moveSpeed = crouchSpeed;
                }
            }
            else if(grounded && Input.GetKey(sprintKey)){
                state = MovementState.sprinting;
                moveSpeed = sprintSpeed;
            }
            else if(grounded){
                state = MovementState.walking;
                moveSpeed = walkSpeed;   
            }
            else{
                state = MovementState.air;
            }
        }
    }

    // PLAYER MOVEMENT
    private void movePlayer()
    {
        // calc movings
        moveDir = orientation.forward * vertInput + orientation.right * horzInput;

        RaycastHit slopeNormal;
        bool test = Physics.Raycast(PlayerBody.position, transform.up * -1f, out slopeNormal, playerHeight * .5f + 2.0f);           // Raycast(Vector3 origin, Vector3 direction, out RaycastHit hitInfo, float maxDistance)
        //Debug.Log(test);                                                                                                          // original maxDistance: playerHeight * .5f + 2.0f
        //Debug.Log(slopeNormal.collider.name); 
        if (!test)
        {
            // TODO: Fix the projection default to be the plane that is parallel to orientation.forward, rather than the current default to 0
            slopeNormal.normal = orientation.up.normalized;
            //slopeNormal.normal = orientation.forward;
            slopeLocked = false;
        }
        // Detect type of slope player is on
        LayerMask frictionless = 128;
        LayerMask normalSlope = 64;
        if(Physics.Raycast(PlayerBody.position, orientation.up * -1f, playerHeight * .5f + 0.2f, frictionless))
        {
            slopeState = SlopeState.frictionlessSlope;
        }
        else if (Physics.Raycast(PlayerBody.position, orientation.up * -1f, playerHeight * .5f + 0.2f, normalSlope))
        {
            slopeState = SlopeState.normalSlope;
        }

        // player on any slope 
        if (slopeLocked)
        {
            if (slopeDebug)
            {
                Debug.DrawLine(slopeNormal.point, slopeNormal.point + slopeNormal.normal, Color.magenta, Time.deltaTime);
            }
            // Green is direction player's current velocity is
            if (slopeDebug)
            {
                Debug.DrawLine(PlayerBody.position, PlayerBody.position + PlayerBody.velocity, Color.green, Time.deltaTime);
            }
            // Add players movement
            Vector3 moveOnPlane = Vector3.ProjectOnPlane(moveDir, slopeNormal.normal).normalized;

            PlayerBody.velocity += moveDir.magnitude * moveOnPlane;                                             

            // Blue represents the force added through player's input
            if (slopeDebug)
            {
                Debug.DrawLine(PlayerBody.position, PlayerBody.position + moveOnPlane * moveDir.magnitude * 60.0f, Color.blue, Time.deltaTime);
            }
            // Get direction player is moving, project it onto a plane tangent to the slope, and get the normalized vector of this new direction
            Vector3 newDir = Vector3.ProjectOnPlane(PlayerBody.velocity, slopeNormal.normal).normalized;

            // Set the player's current velocity of the player to the previous magnitude in the new direction
            PlayerBody.velocity = newDir*PlayerBody.velocity.magnitude;
            // Red represents the player's velocity after it has been adjusted to follow the slope
            if (slopeDebug)
            {
                Debug.DrawLine(PlayerBody.position, PlayerBody.position + PlayerBody.velocity, Color.red, Time.deltaTime);
            }
            if (slopeDebug)
            {
                Debug.DrawLine(PlayerBody.position, PlayerBody.position + orientation.forward.normalized * 1.0f, Color.cyan, Time.deltaTime);
            }
            // Mannually apply gravity
            GetComponent<Rigidbody>().AddForce(Physics.gravity, ForceMode.Acceleration);
        }

        
        if (onSlope())
        {
            //Debug.Log("Player on slope ( onSlope() == true )");
            // old force: getSlopeMoveDir(orientation.forward) * moveSpeed
            float speedMod = 1f; 
            float yMod = 0.2f;
            float dragMod = 0.015f;
            if (slopeState == SlopeState.frictionlessSlope)
            {
                speedMod = 1.5f;
                dragMod = 0.0f;
            }
            Vector3 flatvel = new Vector3(PlayerBody.velocity.x, yMod * PlayerBody.velocity.y, PlayerBody.velocity.z);
            PlayerBody.AddForce((getSlopeMoveDir(moveDir) * speedMod * moveSpeed) - (getSlopeMoveDir(flatvel) * dragMod), ForceMode.Force);

        }
        else if (grounded)
        {
            // Debug.Log("Player grounded ( grounded == true )");
            Vector3 flatvel = new Vector3(PlayerBody.velocity.x, 0.0f, PlayerBody.velocity.z);
            PlayerBody.AddForce(flatvel.normalized + (moveSpeed * moveDir.normalized) , ForceMode.Force);
        }
        else if (!grounded)
        {
            // Add air movement to playerbody velocity
            Vector3 moveOnPlane = Vector3.ProjectOnPlane(moveDir, slopeNormal.normal).normalized;
            PlayerBody.velocity += 0.35f * moveDir.magnitude * moveOnPlane;

            // Fast descent
            // Note: trying to quicken descent if already falling, not just 0 ie) the start of falling
            if(PlayerBody.velocity.y < 0f)
            {
                PlayerBody.AddForce(1.25f * Physics.gravity, ForceMode.Acceleration); 
            }

            // Regular gravity in air otherwise
            PlayerBody.AddForce(Physics.gravity, ForceMode.Acceleration);
        }

        //gravity off on slope for now
        PlayerBody.useGravity = !onSlope();
    }

    private void speedControl()
    {
        float limit;
        // When not on a slope, we want a pretty hard movespeed cap
        
        if (!onSlope() && grounded)
        {
            limit = moveSpeed;
            if (PlayerBody.velocity.magnitude > limit) PlayerBody.velocity = PlayerBody.velocity.normalized * limit;
        }
        else if (!onSlope() && !grounded)
        {
            limit = 55f;
            Vector3 flatvel = new Vector3(PlayerBody.velocity.x, 0f, PlayerBody.velocity.z);

            if (flatvel.magnitude > limit)
            {
                flatvel = flatvel.normalized * limit;
                PlayerBody.velocity = new Vector3(flatvel.x, PlayerBody.velocity.y, flatvel.z);
            }
        }
        
        /* old placement of above speed control when !onSlope()
        Vector3 flatvel = new Vector3(PlayerBody.velocity.x, 0f, PlayerBody.velocity.z);

        //old check: > movespeed
        if(flatvel.magnitude > moveSpeed)
        {
            Vector3 limitvel = flatvel.normalized * moveSpeed;
            PlayerBody.velocity = new Vector3(limitvel.x, PlayerBody.velocity.y, limitvel.z);
        }
        */

    }

    private void jump()
    {
        if (jumpAvailable == true)
        {
            // Start the timer for when auto-slopelocking on terrain re-enables, and disable jumping.
            jumpAvailable = false;
            jumpCooldown = 0.5f;

            slopeLocked = false;
            state = MovementState.air;
            if (grounded || slopeLocked)
            {
                //state = MovementState.air;
                // Get current timestamp
                //double jumpStart = Time.timeAsDouble;

                // Set state to air and and the force of the jump up from the player's orientation.
                //Vector3 currJump = orientation.up.normalized * jumpForce;
                /*
                Vector3 newJump = (Vector3.up + moveDir) * jumpForce; 
                PlayerBody.AddForce(newJump, ForceMode.Impulse);
                Debug.Log(newJump);
                */
                //PlayerBody.AddForce( (orientation.up.normalized + moveDir.normalized) * jumpForce, ForceMode.Impulse);

                // Get player movement on xy plane and add to jump force
                Vector3 flatmove = moveDir.normalized;
                // Vector3 jumpDir = (jumpForce * Vector3.up) + flatmove;
                Vector3 jumpDir = (jumpForce * Vector3.up) + flatmove;
                Vector3 flatvel = new Vector3(PlayerBody.velocity.x, 0f, PlayerBody.velocity.z).normalized - flatmove;

                //Vector3 flatvel = PlayerBody.velocity;
                // old check = 20f
                //if (flatvel.magnitude > 20f)
                    //flatvel = flatvel.normalized * 20f;

                // add jumpforce 
                //PlayerBody.AddForce(flatvel + (jumpForce * jumpDir), ForceMode.Impulse);
                PlayerBody.AddForce(flatvel + jumpDir, ForceMode.Impulse);
                // Log jump time
                //Debug.Log("Time of jump: " + jumpStart);
            }
        }
    }

    private bool onSlope()
    {
        if(Physics.Raycast(transform.position, Vector3.down, out slopeHit, playerHeight * .5f + 2.0f))
        {
            float angle = Vector3.Angle(Vector3.up, slopeHit.normal);
            return angle < maxSlopeAngle && angle != 0;
        }
        return false;
    }

    private Vector3 getSlopeMoveDir(Vector3 inputVector)
    {
        return Vector3.ProjectOnPlane(inputVector, slopeHit.normal).normalized;
    }

    //  Debug draws all collisions in black, lingers for 2 seconds
    void OnCollisionEnter(Collision collision)
    {
        foreach (ContactPoint contact in collision.contacts)
        {
            slopeLocked = true;           
            Debug.DrawLine(contact.point, contact.point + contact.normal, Color.black, 2, false);
        }
    }
}
