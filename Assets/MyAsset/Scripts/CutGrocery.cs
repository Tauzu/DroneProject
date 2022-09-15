using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CutGrocery : MonoBehaviour
{
    public GameObject fragmentPrefab;
    public Material cutSurfaceMaterial;
    public ClickGrocery click;

    [SerializeField]
    float interval = 2f;

    float timer;

    Transform tf;
    MeshFilter meshFilter;
    MeshCollider meshCollider;

    Material[] sharedMaterials;

    // Start is called before the first frame update
    void Start()
    {
        //Transform tf = target.transform;
        //MeshCut.CutObject(
        //    targetGameObject: target,
        //    planeAnchorPoint: tf.position + Vector3.up*3f,
        //    planeNormalDirection: tf.up
        //    );

        tf = this.transform;

        meshFilter = this.GetComponent<MeshFilter>();
        meshCollider = this.GetComponent<MeshCollider>();

        sharedMaterials = this.GetComponent<MeshRenderer>().sharedMaterials;

        timer = interval;
    }

    // Update is called once per frame
    void Update()
    {
        timer -= Time.deltaTime;

        if (timer < 0f)
        {
            meshCollider.enabled = true; //一定時間経過後、コリダーをONにする

            if (timer < -1f) meshCollider.isTrigger = false; //更に時間経過でトリガーをOFF（物理的反発が起こるようになる）
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "cutter")
        {
            meshCollider.enabled = false; //当たり判定後、いったんコリダーを無効にする
            meshCollider.isTrigger = true; //コリダーをトリガーにする（物理的反発を起こらなくする）
            timer = interval;

            (Mesh fragmentMesh, Mesh cutMesh) = MeshCut.CutMesh(
                targetMesh: meshFilter.mesh,
                targetTransform: tf,
                planeAnchorPoint: other.ClosestPoint(tf.position),
                planeNormalDirection: -other.transform.up
                );

            meshFilter.mesh = cutMesh;
            meshCollider.sharedMesh = cutMesh;

            //(GameObject fragment, GameObject origin) = MeshCut.CutObject(
            //    targetGameObject: this.gameObject,
            //    planeAnchorPoint: other.ClosestPoint(this.transform.position),
            //    planeNormalDirection: - other.transform.up,
            //    cutSurfaceMaterial: cutSurfaceMaterial
            //    );


            if (fragmentMesh != null)
            {
                GameObject fragment = Instantiate(fragmentPrefab, tf.position, tf.rotation);

                fragment.GetComponent<MeshFilter>().mesh = fragmentMesh;
                fragment.GetComponent<MeshRenderer>().sharedMaterials = sharedMaterials;

                //頂点が1点に重なっている場合にはエラーが出るので, 直したい場合はmesh.RecalculateBoundsのあとでmesh.bounds.size.magnitude<0.00001などで条件分けして対処してください
                fragment.GetComponent<MeshCollider>().sharedMesh = fragmentMesh;

                //Mesh meshInFilter = fragment.GetComponent<MeshFilter>().mesh;
                //Debug.Log(mesh.vertices.Length);

                //Destroy(fragment.GetComponent<MeshCutAndAddRigidBody>());

                Rigidbody rbody = fragment.GetComponent<Rigidbody>();
                rbody.mass = (float)fragmentMesh.vertices.Length * 0.01f;

                click.CuttingNotice(meshFilter.mesh.vertices.Length);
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
