using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class rigid_movement : MonoBehaviour
{
    
    private Vector3 PlayerMovementInput;
    private Vector2 PlayerMouseInput;
    private float xRot;
    private float normalHeight;
    private float crouchHeight;

    void Start()
    {
        PlayerBody.freezeRotation = true;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        normalHeight = playerModel.height;
        crouchHeight = normalHeight / 2;
    }

    [SerializeField] private LayerMask ground;
    [SerializeField] private Transform groundCheck;
    [SerializeField] private Transform PlayerCamera;
    [SerializeField] private Rigidbody PlayerBody;
    [SerializeField] private CapsuleCollider playerModel;
    [Space]
    [SerializeField] private float speed;
    [SerializeField] private float sens;
    [SerializeField] private float jumpForce;
    [SerializeField] private float crouchSpeed;

    // Update is called once per frame
    private void Update()
    {
        PlayerMovementInput = new Vector3(Input.GetAxis("Horizontal"), 0f, Input.GetAxis("Vertical"));
        PlayerMouseInput = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));

        MovePlayer();
        MovePlayerCamera();
    }

    private void MovePlayer(){
        Vector3 MoveVector = transform.TransformDirection(PlayerMovementInput) * speed;
        if (Input.GetKey(KeyCode.LeftShift))
        {
            if (Physics.CheckSphere(groundCheck.position, 0.1f, ground))
            {
                MoveVector.x *= 2f;
                MoveVector.z *= 2f;
            }
        }
        PlayerBody.velocity = new Vector3(MoveVector.x, PlayerBody.velocity.y, MoveVector.z);
        if(Input.GetButtonDown("Jump")){
            if(Physics.CheckSphere(groundCheck.position, 0.1f, ground)){
                PlayerBody.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            }
        }
        if (Input.GetKey(KeyCode.LeftControl))
        {
            transform.localScale = new Vector3(transform.localScale.x, .5f, transform.localScale.z);
            PlayerBody.AddForce(Vector3.down * 2f, ForceMode.Impulse);
        }
        else
        {
            transform.localScale = new Vector3(transform.localScale.x, 1f, transform.localScale.z);
        }

    }

    private void MovePlayerCamera(){
        xRot -= PlayerMouseInput.y * sens;
        xRot = Mathf.Clamp(xRot, -90f, 90f); 
        
        transform.Rotate(0f, PlayerMouseInput.x * sens, 0f);
        PlayerCamera.transform.localRotation = Quaternion.Euler(xRot, 0f, 0f);
        
    }
}
