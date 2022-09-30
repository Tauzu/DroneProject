using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EntranceManager : MonoBehaviour
{
    public GameObject gameObj;
    
    class Entrance
    {
        Vector3 position;
        bool isActive;
        GroceryBehaviour grocery;

        public Entrance(Vector3 position)
        {
            this.position = position;
            this.isActive = false;
        }

        public void SetGrocery(GroceryBehaviour grocery)
        {
            this.grocery = grocery;
            this.isActive = true;
        }

        public void CheckGrocery()
        {
            if (this.isActive && this.grocery.IsFin())
            {
                this.grocery = null;
                this.isActive = false;
            }
        }

        public Vector3 GetPosition()
        {
            return this.position;
        }

        public bool IsActive()
        {
            return this.isActive;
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
        for (var i = 0; i < entrances.Length; ++i)
        {
            entrances[i].CheckGrocery();
        }
    }

    /// <summary>
    /// uGUIのボタンクリックで呼ばれる
    /// </summary>
    public void AddGrocery()
    {
        int ID = -1;
        for (var i = 0; i < entrances.Length; ++i)
        {
            if (! entrances[i].IsActive())
            {
                ID = i;
                break;
            }
        }

        if (ID >= 0)
        {
            GameObject clone = Instantiate(gameObj);
            clone.transform.position = entrances[ID].GetPosition();
            entrances[ID].SetGrocery(clone.GetComponent<GroceryBehaviour>());
        }

    }


}
