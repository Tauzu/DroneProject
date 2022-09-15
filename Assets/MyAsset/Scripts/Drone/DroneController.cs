using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//ドローン（自機）の操縦を行うスクリプト
//キーボード入力を受け付け、それに応じてDroneクラス（コンポーネント）のpublic関数を呼び出す

public class DroneController : MonoBehaviour
{
    Drone drone;

    [System.NonSerialized]
    public bool isCameraMode = true;

    Transform cameraTf;

    // Start is called before the first frame update
    void Start()
    {
        drone = this.GetComponent<Drone>();

        cameraTf = Camera.main.transform;
    }

    // Update is called once per frame
    void Update()
    {
        if (isCameraMode) { drone.SetTargetAngleY(cameraTf.eulerAngles.y); }

        Vector2 targetMotionDirection = new Vector2(Input.GetAxis("D-A"), Input.GetAxis("W-S"));
        if(targetMotionDirection.sqrMagnitude > 1f) { targetMotionDirection.Normalize(); }
        drone.SetTargetMotionDirection(targetMotionDirection);
        //Debug.Log(drone.targetVector);

        drone.SetBoosting(Input.GetKey(KeyCode.Q));

        drone.SetTargetVeritical(Input.GetAxis("Ctrl-Shift_Left"));

        if (Input.GetKeyDown(KeyCode.C)) drone.SwitchHovering(!drone.IsHovering());

        if (Input.GetKeyDown(KeyCode.E)) drone.magnetObj.SetActive(!drone.magnetObj.activeSelf);

        drone.barrierObj.SetActive(Input.GetKey(KeyCode.X));

    }

}
