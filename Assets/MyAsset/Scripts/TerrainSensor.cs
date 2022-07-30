using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TerrainSensor : MonoBehaviour
{
    public float delta;

    Drone drone;
    Transform tf;
    Rigidbody rb;

    Transform samplingTf1;
    Transform samplingTf2;

    TerrainData terrain;
    float size_x_inv;
    float size_z_inv;

    [Graph(500)]
    public Vector2 height_mon;


    // Start is called before the first frame update
    void Start()
    {
        drone = this.GetComponent<Drone>();
        tf = this.transform;
        rb = GetComponent<Rigidbody>();

        GameObject samplingObj = (GameObject)Resources.Load("Sampling");
        GameObject samplingClone1 = Instantiate(samplingObj);
        samplingTf1 = samplingClone1.transform;
        GameObject samplingClone2 = Instantiate(samplingObj);
        samplingTf2 = samplingClone2.transform;

        terrain = Terrain.activeTerrain.terrainData;
        size_x_inv = 1f / terrain.size.x;
        size_z_inv = 1f / terrain.size.z;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 position = tf.position;
        float height1 = GetTerrainHeight(position.x, position.z);
        samplingTf1.position = new Vector3(position.x, height1, position.z);

        Vector3 position_pred = position + rb.velocity * delta;
        float height2 = GetTerrainHeight(position_pred.x, position_pred.z);
        samplingTf2.position = new Vector3(position_pred.x, height2, position_pred.z);

        float referenceHeight = (height1 + height2) * 0.5f;
        float flyingHeight = position.y - referenceHeight;
        drone.NoticeFlyingHeight(referenceHeight, flyingHeight);

        height_mon.x = referenceHeight;
        height_mon.y = flyingHeight;
        //Debug.Log((referenceHeight, distance));
    }

    float GetTerrainHeight(float x, float z)
    {
        float height = terrain.GetInterpolatedHeight( x * size_x_inv, z * size_z_inv );

        return height;
    }
}
