using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshCutTest : MonoBehaviour
{
    public Material cutSurfaceMaterial;
    const float interval = 1f;
    float timer = interval;

    // Start is called before the first frame update
    void Start()
    {
        //Transform tf = target.transform;
        //MeshCut.CutObject(
        //    targetGameObject: target,
        //    planeAnchorPoint: tf.position + Vector3.up*3f,
        //    planeNormalDirection: tf.up
        //    );
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (timer < 0f && collision.gameObject.tag == "Player")
        {
            MeshCut.CutObject(
                targetGameObject: this.gameObject,
                planeAnchorPoint: collision.contacts[0].point,
                planeNormalDirection: - collision.transform.up,
                cutSurfaceMaterial: cutSurfaceMaterial
                );

            timer = interval;
            
        }
    }
}
