using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class heightgenerator : MonoBehaviour
{
    // Start is called before the first frame update
    public Terrain Ground;//insert terrain to be changed
    public int SizeOfWave;//size of wave is bigger when smaller numbers are used
    public int NumberOfWavesx, NumberOfWavesy;
    public float speedx = 0.0f, speedz = 0.0f;
    private int change = 0;
    private float newHeight;
    void Update()
    {
        int xRes = Ground.terrainData.heightmapResolution;
        int yRes = Ground.terrainData.heightmapResolution;

        float[,] heights = Ground.terrainData.GetHeights(0, 0, xRes, yRes);
        for (int i = 0; i < xRes; i++)
        {
            newHeight = Mathf.Sin(NumberOfWavesx * i * Mathf.PI * 2 / (xRes - 1));
            for (int j = 0; j < yRes; j++)
            {

                heights[(i + change) % xRes, j] = 0.5f + (newHeight + Mathf.Sin(NumberOfWavesy * j * Mathf.PI * 2 / (yRes - 1))) / SizeOfWave;
            }
        }
        Ground.terrainData.SetHeights(0, 0, heights);
        if (change > xRes)
        {
            change = 0;
        }
    }
}
