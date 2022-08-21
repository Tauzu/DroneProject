using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RelativePositionKeeper : MonoBehaviour
{
    Transform tf;
    public Transform targetTf;
    Vector3 relativePosition;

    // Start is called before the first frame update
    void Start()
    {
        tf = this.transform;
        relativePosition = tf.position - targetTf.position;
    }

    // Update is called once per frame
    void Update()
    {
        tf.position = targetTf.position + relativePosition;
        tf.rotation = targetTf.rotation;
    }
}
