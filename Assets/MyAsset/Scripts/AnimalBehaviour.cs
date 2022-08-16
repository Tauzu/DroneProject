using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalBehaviour : MonoBehaviour
{
    [SerializeField]
    bool isGournd = false;

    Rigidbody rbody;
    Transform tf;

    public float targetSpeed = 2f;

    TerrainUtility terrainUtility;

    // Start is called before the first frame update
    void Start()
    {
        rbody = this.GetComponent<Rigidbody>();
        tf = rbody.transform;

        GameObject terrainObj = GameObject.FindWithTag("terrain");
        terrainUtility = terrainObj.GetComponent<TerrainUtility>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void FixedUpdate()
    {
        if (isGournd)
        {
            (float dydx, float dydz) = terrainUtility.GetTerrainGradient(tf.position.x, tf.position.z);
            float magnitude = dydx * dydx + dydz * dydz;
            Vector3 targetVelocity = new Vector3(dydx, magnitude, dydz).normalized * targetSpeed;//斜面に沿ったベクトル

            float standUp = Mathf.Max(tf.up.y, 0f);
            Vector3 force = (targetVelocity - rbody.velocity) * 20f * standUp;
            //Debug.Log(force);
            rbody.AddForce(force);

            float theta = Mathf.Repeat(tf.eulerAngles.z + 180, 360) - 180;
            rbody.AddTorque(-theta * 0.4f * tf.forward);
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "terrain") { isGournd = true; }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.tag == "terrain") { isGournd = false; }
    }
}
