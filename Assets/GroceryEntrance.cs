using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GroceryEntrance : MonoBehaviour
{
    public GameObject gameObj;
    
    class Entrance
    {
        Vector3 position;
        public bool isActive;

        public Entrance(Vector3 position)
        {
            this.position = position;
            this.isActive = false;
        }

        public Vector3 GetPosition()
        {
            return this.position;
        }
    }

    Entrance[] entrances;


    // Start is called before the first frame update
    void Start()
    {
        Transform tf = this.transform;

        entrances = new Entrance[tf.childCount];

        for (var i = 0; i < tf.childCount; ++i)
        {
            entrances[i] = new Entrance(tf.GetChild(i).position);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void AddGrocery()
    {
        int ID = -1;
        for (var i = 0; i < entrances.Length; ++i)
        {
            if (! entrances[i].isActive)
            {
                ID = i;
                break;
            }
        }

        if (ID >= 0)
        {
            gameObj.SetActive(true);
            gameObj.transform.position = entrances[ID].GetPosition();
        }

    }


}
