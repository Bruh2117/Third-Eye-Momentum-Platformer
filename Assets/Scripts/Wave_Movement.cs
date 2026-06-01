using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Wave_Movement : MonoBehaviour
{
    public Terrain Ground;//insert terrain to be changed
    private Vector3 Dimensions;
    private Vector3 initalPos;
    public float speedx = 0.0f, speedz = 0.0f;
    public float gloabalx = 0.0f, gloabalz = 0.0f;
    public int wavesx = 1, wavesz = 1;
    // Start is called before the first frame update
    void Start()
    {
        Dimensions = Ground.GetComponent<Terrain>().terrainData.size;
        initalPos = transform.localPosition;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        transform.localPosition += new Vector3(speedx, 0, speedz);
        if (transform.localPosition.x > gloabalx + Dimensions[0]* wavesx)
        {
            transform.localPosition = new Vector3(gloabalx, transform.localPosition.y, transform.localPosition.z);
        }
        if (transform.localPosition.z > gloabalz + Dimensions[2]* wavesz)
        {
            transform.localPosition = new Vector3(transform.localPosition.x, transform.localPosition.y, gloabalz);
        }
    }
}
