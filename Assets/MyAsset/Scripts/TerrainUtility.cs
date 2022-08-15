using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainUtility : MonoBehaviour
{
    TerrainData terrain;
    float size_x_inv;
    float size_z_inv;

    const float delta = 1.0e-3f;
    float delta_inv = 1f / delta;

    // Start is called before the first frame update
    void Start()
    {
        terrain = Terrain.activeTerrain.terrainData;
        size_x_inv = 1f / terrain.size.x;
        size_z_inv = 1f / terrain.size.z;
    }

    public float GetTerrainHeight(float x, float z)
    {
        return terrain.GetInterpolatedHeight(x * size_x_inv, z * size_z_inv);
    }

    public (float, float) GetTerrainGradient(float x, float z)
    {
        float dydx = (GetTerrainHeight((x + delta), z) - GetTerrainHeight((x - delta), z)) * delta_inv * 0.5f;

        float dydz = (GetTerrainHeight(x, (z + delta)) - GetTerrainHeight(x, (z - delta))) * delta_inv * 0.5f;

        return (dydx, dydz);
    }
}
