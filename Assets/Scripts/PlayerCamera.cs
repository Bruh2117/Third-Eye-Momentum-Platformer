using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public float sensX, sensY;
    public Transform orientation;
    public Camera cam;
    float xRot, yRot;

    private PlayerMovement playerExistance;

    public float player_speed;
    public float last_speed;
    public float currentFov;
    public float desiredFov;
    const float zoomStep = 20f;


    // Start is called before the first frame update
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        playerExistance = GameObject.FindGameObjectWithTag("Player").GetComponent<PlayerMovement>();
        currentFov = 60f;
        desiredFov = currentFov;
        last_speed = playerExistance.currSpeed;
    }

    void checkSpeed()
    {
        player_speed = playerExistance.currSpeed;
        if(player_speed > 30)
        {
            if (player_speed < last_speed)
            {
                //print("Player Speed Decreasing - Zoom IN!");
                last_speed = player_speed;
                desiredFov = 60f;
            }
            else if (player_speed > last_speed)
            {
                //print("Player Speed Increasing - Zoom OUT!");
                last_speed = player_speed;
                desiredFov = 90f;
            }
        }
        else
        {
            last_speed = 0f;
            desiredFov = 60f;
        }
    }

    void calcFOV()
    {
        currentFov = Mathf.MoveTowards(currentFov, desiredFov, zoomStep * Time.deltaTime);
        cam.fieldOfView = currentFov;
    }
    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxisRaw("Mouse X") * Time.deltaTime * sensX;
        float mouseY = Input.GetAxisRaw("Mouse Y") * Time.deltaTime * sensY;

        yRot += mouseX;
        xRot -= mouseY;
        xRot = Mathf.Clamp(xRot, -90f, 90f);

        transform.rotation = Quaternion.Euler(xRot, yRot, 0);
        orientation.rotation = Quaternion.Euler(0, yRot, 0);

        checkSpeed();
        calcFOV();


    }
}
