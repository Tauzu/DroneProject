using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class ClickGrocery : MonoBehaviour, IPointerClickHandler
{
    int[] result;
    int counter=0;

    public Vector3 delta;

    Drone drone;
    DroneController controller;
    bool isFocused = false;
    Transform droneTf;
    //float targetAngleY_pre;
    //bool backMode = false;

    CutGrocery cutScript;

    Transform tf;

    // Start is called before the first frame update
    void Start()
    {
        //GameObject droneObj = GameObject.FindGameObjectWithTag("Player");
        GameObject droneObj = GameObject.Find("PlayerDrone");
        drone = droneObj.GetComponent<Drone>();
        controller = droneObj.GetComponent<DroneController>();
        droneTf = droneObj.transform;

        tf = this.transform;

        cutScript = this.transform.parent.gameObject.GetComponent<CutGrocery>();

    }

    // Update is called once per frame
    void Update()
    {
        if (isFocused)
        {
            drone.SetTargetHeight(tf.position.y);

            Vector3 relation = tf.position - droneTf.position;
            float targetAngleY = Mathf.Atan2(relation.x, relation.z) * Mathf.Rad2Deg;
            //Debug.Log(targetAngleY - targetAngleY_pre);
            //if (Mathf.Abs(targetAngleY - targetAngleY_pre) > 30f) backMode = !backMode;
            //if (backMode) targetAngleY += 180f;
            drone.SetTargetAngleY(targetAngleY);


            //targetAngleY_pre = targetAngleY;
        }

        controller.isCameraMode = !isFocused;
    }

    // クリックされたときに呼び出されるメソッド
    public void OnPointerClick(PointerEventData eventData)
    {
        isFocused = !isFocused;
        //Debug.Log((name, isFocused));
    }

    public void CuttingNotice(int fragmentVertices)
    {
        this.transform.position += delta;

        result[counter] = fragmentVertices;
        counter++;
        if(counter >= result.Length)
        {
            Debug.Log("result : " + string.Join(",", result));
            cutScript.finale();
            controller.isCameraMode = true;
            Destroy(this.gameObject);
        }

    }

}
