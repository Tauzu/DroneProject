using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickGrocery : MonoBehaviour, IPointerClickHandler
{
    Drone drone;
    bool isFocused = false;
    Transform droneTf;

    Transform tf;

    // Start is called before the first frame update
    void Start()
    {
        GameObject droneObj = GameObject.FindGameObjectWithTag("Player");
        drone = droneObj.GetComponent<Drone>();
        droneTf = droneObj.transform;

        tf = this.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (isFocused)
        {
            drone.SetTargetHeight(tf.position.y);

            Vector3 relation = tf.position - droneTf.position;
            float targetAngleY = Mathf.Atan2(relation.x, relation.z) * Mathf.Rad2Deg;
            drone.SetTargetAngleY(targetAngleY);
        }
    }

        // クリックされたときに呼び出されるメソッド
    public void OnPointerClick(PointerEventData eventData)
    {
        isFocused = !isFocused;
        Debug.Log((name, isFocused));
    }

}
