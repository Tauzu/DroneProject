using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI; // <--忘れがち

public class StatusText : MonoBehaviour
{
    GameObject gameOB;
    private float height;
    private float speed;
    private Rigidbody rbody;
    private Text statusText;
    private float updateTimer = 0f;
    // DroneMove drone;

    // Start is called before the first frame update
    void Start()
    {
        gameOB = GameObject.Find("PlayerDrone");
        rbody = gameOB.GetComponent<Rigidbody>();
        statusText = this.GetComponent<Text>();
        // drone = gameOB.GetComponent<DroneMove>();
    }

    // Update is called once per frame
    void Update()
    {
        // 文字の再構築は毎フレーム不要なので1秒に10回に抑える
        updateTimer += Time.deltaTime;
        if (updateTimer < 0.1f) return;
        updateTimer = 0f;

        height = gameOB.transform.position.y;
        speed = 3.6f * rbody.velocity.magnitude;
        statusText.text = height.ToString("0.0") + "  m  \n"
            + speed.ToString("0.0") + " km/h\n";
        // statusText.text += "時速" + string.Format("{0,6D1}", speed) + " km/h\n";

        // for(int i=0; i<drone.BladeNum; i++)
        // {
        //     statusText.text += drone.Blade[i].power.ToString("0.00") + "\n";
        // }
        
    }
}
