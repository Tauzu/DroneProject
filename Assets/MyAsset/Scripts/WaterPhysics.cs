using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WaterPhysics : MonoBehaviour
{
    public float A;
    public float T;
    float omega;

    Vector3 initialPosi;

    Transform tf;

    struct Drag
    {
        public float drag;
        public float angularDrag;

        public Drag(float drag, float angularDrag)
        {
            this.drag = drag;
            this.angularDrag = angularDrag;
        }
    }

    class WaterAirRigidBody
    {
        //privateだがインスペクター上に表示
        [SerializeField]
        Rigidbody rb;

        Drag drag_air;
        Drag drag_water;
        float buoyancy;
        Transform tf;

        /// <Summary>
        /// コンストラクタ
        /// </Summary>
        /// <param name="rbody">RigidBodyクラス</param>
        /// <param name="dragInWater">水中における抗力係数</param>
        /// <param name="buoyancyOfWater">水の浮力</param>
        public WaterAirRigidBody(Rigidbody rbody, Drag dragInWater, float buoyancyOfWater)
        {
            this.rb = rbody;
            this.tf = rbody.transform;

            this.drag_air = new Drag(rbody.drag, rbody.angularDrag);
            this.drag_water = dragInWater;

            this.buoyancy = buoyancyOfWater;
        }

        void UpdateDrag(Drag newDrag)
        {
            this.rb.drag = newDrag.drag;
            this.rb.angularDrag = newDrag.angularDrag;
        }

        /// <summary>
        /// 水面高さを通知。
        /// 水空判定を行い、適宜抗力係数を設定。水中なら浮力を付与。
        /// FixedUpdateから呼ばれることを想定。
        /// </summary>
        /// <param name="waterHeight">水面高さ</param>
        public void NoticeWaterHeight(float waterHeight)
        {
            if(this.tf.position.y < waterHeight)
            {
                this.UpdateDrag(drag_water);
                this.rb.AddForce(buoyancy * Vector3.up);
            }
            else
            {
                this.UpdateDrag(drag_air);
            }
        }
    }

    //privateだがインスペクター上に表示
    [SerializeField]
    Rigidbody droneRbody;

    [SerializeField]
    BulletManager bulletManager;

    [SerializeField]
    GameObject animalManager;

    List<WaterAirRigidBody> allBodies = new List<WaterAirRigidBody>();

    // Start is called before the first frame update
    void Start()
    {
        tf = this.transform;
        omega = 2 * Mathf.PI / T;
        initialPosi = tf.position;

        allBodies.Add(
            new WaterAirRigidBody(
                rbody: droneRbody,
                dragInWater: new Drag(1f, 1f),
                buoyancyOfWater: 15f
                )
            );

        GameObject[] bulletObjects = bulletManager.GetBulletObjectArray();
        for (int i = 0; i < bulletObjects.Length; i++)
        {
            allBodies.Add(
                new WaterAirRigidBody(
                    rbody: bulletObjects[i].GetComponent<Rigidbody>(),
                    dragInWater: new Drag(1f, 1f),
                    buoyancyOfWater: 5f
                    )
                );
        }

        Rigidbody[] animalRigids = animalManager.GetComponentsInChildren<Rigidbody>();
        for (int i = 0; i < animalRigids.Length; i++)
        {
            allBodies.Add(
                new WaterAirRigidBody(
                    rbody: animalRigids[i],
                    dragInWater: new Drag(1f, 1f),
                    buoyancyOfWater: 10f
                    )
                );
        }
    }

    // Update is called once per frame
    void Update()
    {
        tf.position = initialPosi + A * Mathf.Sin(omega * Time.time) * Vector3.up;
    }

    private void FixedUpdate()
    {
        foreach(WaterAirRigidBody body in allBodies)
        {
            body.NoticeWaterHeight(this.tf.position.y);
        }
    }
}
