using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class player_teleport : MonoBehaviour
{
    private float posx, posy, posz;
    // Start is called before the first frame update
    
    void Start()
    {
        posx = transform.position.x;
        posy = transform.position.y;
        posz = transform.position.z;
    }
    
    // Update is called once per frame
    
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Y))
        {
            posx = transform.position.x;
            posy = transform.position.y;
            posz = transform.position.z;
        }
        if (Input.GetKeyDown(KeyCode.T))
        {
            transform.position = new Vector3(posx, posy, posz);
        }
    }
}
