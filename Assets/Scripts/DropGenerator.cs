using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DropGenerator : MonoBehaviour
{
    public Terrain Ground;//insert terrain to be changed
    public int SizeOfWave;//size of wave is bigger when smaller numbers are used
    public int NumberOfWaves;
    public int waveControl;
    public int startXWave, startYWave;
    private float change = 0;
    private int waveTime = 0;
    public bool codeMovement;
    private float targetTime = 0.0f;
    private float newHeight;

    void Update()
    {
        targetTime += Time.deltaTime;
        //transform.position += new Vector3(0f, 0, 100f) * Time.deltaTime;
        if (waveTime == waveControl)
        {
            waveTime = 0;
            int xRes = Ground.terrainData.heightmapResolution;
            int yRes = Ground.terrainData.heightmapResolution;
            float distance, xdist, ydist;
            if (codeMovement) { change = change + .1f; }


            float[,] heights = Ground.terrainData.GetHeights(0, 0, xRes, yRes);
            for (int i = 0; i < xRes; i++)
            {
                for (int j = 0; j < yRes; j++)
                {
                    xdist = ((startXWave - 1) / 2 - (i));
                    ydist = ((startYWave - 1) / 2 - (j));
                    distance = Mathf.Sqrt(xdist * xdist + ydist * ydist);
                    newHeight = Mathf.Sin(change - NumberOfWaves * distance * Mathf.PI * 2 / (xRes - 1));
                    heights[i, j] = 0.5f + (newHeight) / SizeOfWave;
                }
            }
            Ground.terrainData.SetHeights(0, 0, heights);
            if (change > xRes)
            {
                change = 0;
            }
        }
        //Debug.Log(targetTime);
        targetTime = 0.0f;
    }
}
