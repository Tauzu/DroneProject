using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AnimalBehaviour : MonoBehaviour
{
    [SerializeField]
    bool isGournd = false;

    Rigidbody rbody;
    Transform tf;

    const float targetSpeed = 1f;

    public TerrainUtility terrainUtility;

    // Start is called before the first frame update
    void Start()
    {
        rbody = this.GetComponent<Rigidbody>();
        tf = rbody.transform;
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
            Vector3 force = (targetVelocity - rbody.velocity) * 20f;
            Debug.Log(force);
            rbody.AddForce(force); 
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
