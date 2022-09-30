using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroceryBehaviour : MonoBehaviour
{
    public float speed = 0.1f;
    public float lowerLimit = 0f;

    bool isFin = false;

    Transform tf;
    CutGrocery cutGrocery;

    // Start is called before the first frame update
    void Start()
    {
        tf = this.transform;

        cutGrocery = this.GetComponent<CutGrocery>();
    }

    // Update is called once per frame
    void Update()
    {
        if(tf.position.y < lowerLimit && cutGrocery != null) 
        {
            cutGrocery.finale();
            isFin = true;
        }
        else
        {
            tf.position += speed * Vector3.down;
        }
    }

    public bool IsFin()
    {
        return this.isFin;
    }

    //private void OnTriggerEnter(Collider other)
    //{
    //    Debug.Log("TriggerEnter!");
    //    if (other.CompareTag("saucer")){
    //        cutGrocery.finale();
    //    }
    //}

    //private void OnCollisionEnter(Collision collision)
    //{
    //    Debug.Log("CollisionEnter!");
    //    if (collision.collider.CompareTag("saucer"))
    //    {
    //        cutGrocery.finale();
    //    }
    //}

}
