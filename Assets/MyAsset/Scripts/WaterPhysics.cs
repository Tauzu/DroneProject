using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterPhysics : MonoBehaviour
{
    public float A;
    public float T;
    float omega;

    public float drag = 1f;
    public float angularDrag = 1f;
    public float buoyancy = 15f;

    Vector3 initialPosi;

    Transform tf;

    public Rigidbody rbody;
    float drag_air;
    float angularDrag_air;

    bool isInWater = false;

    // Start is called before the first frame update
    void Start()
    {
        tf = this.transform;
        omega = 2 * Mathf.PI / T;
        initialPosi = tf.position;

        drag_air = rbody.drag;
        angularDrag_air = rbody.angularDrag;
    }

    // Update is called once per frame
    void Update()
    {
        bool isUnder = (rbody.position.y < tf.position.y);
        if (isUnder != isInWater)
        {
            isInWater = isUnder;
            rbody.drag = (isInWater)? drag : drag_air;
            rbody.angularDrag = (isInWater) ? angularDrag : angularDrag_air;
        }

    }

    private void FixedUpdate()
    {
        tf.position = initialPosi + A * Mathf.Sin(omega * Time.time) * Vector3.up;

        if (isInWater) { rbody.AddForce(buoyancy * Vector3.up); }
    }
}
