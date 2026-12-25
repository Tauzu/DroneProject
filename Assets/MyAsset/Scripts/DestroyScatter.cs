using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//破壊可能なゲームオブジェクトの破壊処理。
//指定されたオブジェクトをばらまき、自身は消滅する。

public class DestroyScatter : MonoBehaviour
{
    public string[] destroyTag = { "bullet" };

    public GameObject Obj;
    public int numObj = 10;
    public float range = 1f;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnCollisionEnter(Collision other)//  他のオブジェクトに触れた時の処理
    {
        foreach (string tag in destroyTag)
        {
            if (other.gameObject.tag == tag)
            {
                Destroy(other.gameObject);
                ScatterAndDestroy();
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        foreach (string tag in destroyTag)
        {
            if (other.gameObject.tag == tag)
            {
                // Destroy(other.gameObject);
                ScatterAndDestroy();
            }
        }
    }

    public void ScatterAndDestroy()
    {
        // WebGLでは破片の数と寿命を減らし、同時破壊時の負荷を抑える
        int count = numObj;
        float lifeTime = 5.0f;
#if UNITY_WEBGL && !UNITY_EDITOR
        count = Mathf.Min(numObj, 4);
        lifeTime = 2.0f;
#endif
        float delta = range / count;
        for (int i=0; i<count; i++)
        {
            GameObject clone = Instantiate(Obj);
            clone.transform.position = this.transform.position + new Vector3(Random.Range(-1f, 1f), delta*i, Random.Range(-1f, 1f));
            Rigidbody rbody = clone.GetComponent<Rigidbody>();
            rbody.isKinematic = false;
            var vect = new Vector3(Random.Range(-1f, 1f), Random.Range(0f, 2f), Random.Range(-1f, 1f));
            rbody.AddForce(10f*vect, ForceMode.VelocityChange);
            rbody.AddTorque(1000f*vect, ForceMode.VelocityChange);

            Destroy(clone, lifeTime);
        }

        GameObject audioObj = Instantiate((GameObject)Resources.Load("ExplosionAudio"));
        audioObj.transform.position = this.transform.position;
        Destroy(audioObj, 3.0f);

        Destroy(this.gameObject);
    }
}
