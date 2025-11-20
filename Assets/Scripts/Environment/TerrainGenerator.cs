using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEditor.PackageManager.UI;
using UnityEngine;


public class TerrainGenerator : MonoBehaviour
{
    public delegate void TerrainReady();
    public static event TerrainReady OnTerrainReady;

    public int width = 100;
    public int height = 100;
    public float depth = 20f;

    public int octaves = 4;
    public float persistence = 0.5f;
    public float lacunarity = 2.0f;
    public float scale = 100.0f;

    private float[,] heightmap;
    void Start()
    {
        Terrain terrain = GetComponent<Terrain>();
        terrain.terrainData = GenerateTerrain(terrain.terrainData);
        OnTerrainReady?.Invoke();
    }

    TerrainData GenerateTerrain(TerrainData terrainData)
    {
        terrainData.heightmapResolution = width + 1;
        terrainData.size = new Vector3(width, depth, height);
        terrainData.SetHeights(0, 0, GenerateHeightmap());
        return terrainData;
    }
    float[,] GenerateHeightmap()
    {
        heightmap = new float[height, width];
        float offsetX = UnityEngine.Random.Range(0f, 9999f);
        float offsetY = UnityEngine.Random.Range(0f, 9999f);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                float total = 0, amplitude = 1, frequency = 1, maxValue = 0;

                for (int i = 0; i < octaves; i++)
                {
                    float sampleX = x / scale * frequency + offsetX;
                    float sampleY = y / scale * frequency + offsetY;

                    float value = Mathf.PerlinNoise(sampleX, sampleY);
                    total += value * amplitude;

                    maxValue += amplitude;
                    amplitude *= persistence;
                    frequency *= lacunarity;

                }

                heightmap[y, x] = total / maxValue;
            }
        }

        return heightmap;
    }
}
