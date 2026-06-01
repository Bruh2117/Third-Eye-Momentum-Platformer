using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class terrain_angle : MonoBehaviour
{
    public Terrain Ground;//insert terrain to be changed
    public float anglex = 0.0f, anglez = 0.0f;
    private int xRes;
    private int yRes;
    private int middle;

    private float[,] heights;
    private float[,] heightsChange;
    void Start()
    {
        xRes = Ground.terrainData.heightmapResolution;
        yRes = Ground.terrainData.heightmapResolution;
        middle = yRes / 2;
        heights = Ground.terrainData.GetHeights(0, 0, xRes, yRes);
        heightsChange = Ground.terrainData.GetHeights(0, 0, xRes, yRes);
    }

        // Update is called once per frame
    void Update()
    {
        for (int i = 0; i < xRes; i++)
        {
            float newHeight = (i/(xRes/2)) / anglex;
            for (int j = 0; j < yRes; j++)
            {
                heightsChange[i, j] = heights[i, j] + (i / (xRes * anglex)) + (j / (yRes * anglez));
                //heightsChange[i, j] = heights[i, j];
            }
        }
        Ground.terrainData.SetHeights(0, 0, heightsChange);
    }
}
