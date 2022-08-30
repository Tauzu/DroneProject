using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MeshCutAndAddRigidBody : MonoBehaviour
{
    public Material cutSurfaceMaterial;
    public ClickGrocery click;

    const float interval = 2f;
    float timer = interval;

    MeshCollider meshCollider;

    // Start is called before the first frame update
    void Start()
    {
        //Transform tf = target.transform;
        //MeshCut.CutObject(
        //    targetGameObject: target,
        //    planeAnchorPoint: tf.position + Vector3.up*3f,
        //    planeNormalDirection: tf.up
        //    );

        meshCollider = this.GetComponent<MeshCollider>();
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer < 0f) meshCollider.enabled = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "cutter")
        {
            meshCollider.enabled = false;
            timer = interval;

            (GameObject fragment, GameObject origin) = MeshCut.CutObject(
                targetGameObject: this.gameObject,
                planeAnchorPoint: other.ClosestPoint(this.transform.position),
                planeNormalDirection: - other.transform.up,
                cutSurfaceMaterial: cutSurfaceMaterial
                );

            if (fragment != null)
            {
                Mesh mesh = fragment.GetComponent<MeshFilter>().mesh;
                //Debug.Log(mesh.vertices.Length);

                Destroy(fragment.GetComponent<MeshCutAndAddRigidBody>());

                Rigidbody rbody = fragment.AddComponent<Rigidbody>();
                rbody.mass = (float)mesh.vertices.Length * 0.01f;

                click.CuttingNotice(mesh.vertices.Length);
            }

        }
    }

    //private void OnCollisionEnter(Collision collision)
    //{
    //    if (collision.gameObject.tag == "Player")
    //    {

    //        (GameObject fragment, GameObject origin) = MeshCut.CutObject(
    //            targetGameObject: this.gameObject,
    //            planeAnchorPoint: collision.contacts[0].point,
    //            planeNormalDirection: -collision.transform.up,
    //            cutSurfaceMaterial: cutSurfaceMaterial
    //            );

    //        if (fragment != null)
    //        {
    //            Destroy(fragment.GetComponent<MeshCutAndAddRigidBody>());
    //            fragment.AddComponent<Rigidbody>();
    //            click.CuttingNotice();
    //        }

    //        timer = interval;

    //    }

    //}

    public void finale()
    {
        meshCollider.enabled = true;
        this.gameObject.AddComponent<Rigidbody>();

        Destroy(this);
    }

    //private void OnDestroy()
    //{
    //    Debug.Log("desrtoy!");
    //}

}
