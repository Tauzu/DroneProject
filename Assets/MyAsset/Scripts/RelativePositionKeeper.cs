using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RelativePositionKeeper : MonoBehaviour
{
    Transform tf;
    public Transform targetTf;
    Vector3 worldRelativePosition;

    // Start is called before the first frame update
    void Start()
    {
        tf = this.transform;
        worldRelativePosition = tf.position - targetTf.position;
    }

    // Update is called once per frame
    void Update()
    {
        tf.position = targetTf.position
            + worldRelativePosition.x * tf.right + worldRelativePosition.y * tf.up +  worldRelativePosition.z * tf.forward;
        tf.rotation = targetTf.rotation;
    }
}
