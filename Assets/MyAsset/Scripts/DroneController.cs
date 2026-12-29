using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//ドローン（自機）の操縦を行うスクリプト
//キーボード入力を受け付け、それに応じてDroneクラス（コンポーネント）のpublic関数を呼び出す

public class DroneController : MonoBehaviour
{
    Drone drone;

    Transform cameraTf;

    // Start is called before the first frame update
    void Start()
    {
        drone = this.GetComponent<Drone>();

        cameraTf = Camera.main.transform;

        // 物理演算は毎秒50回なので、そのままでは画面の更新とずれて、追従するカメラの景色がカクつく。
        // 自機だけ、表示する位置と向きを物理演算の結果の間でなめらかにつなぐ（表示は最大0.02秒遅れる）
        this.GetComponent<Rigidbody>().interpolation = RigidbodyInterpolation.Interpolate;
    }

    void OnEnable() { KeyInput.Playing = true; }
    void OnDisable() { KeyInput.Playing = false; }

    // Update is called once per frame
    void Update()
    {
        float inputForward = KeyInput.Forward + VirtualInput.MoveForward;
        float inputSide = KeyInput.Side + VirtualInput.MoveSide;
        Vector3 cameraFwd = cameraTf.forward;
        Vector3 cameraRgt = cameraTf.right;
        Vector2 cameraFwdXZ = new Vector2(cameraFwd.x, cameraFwd.z).normalized;
        Vector2 cameraRgtXZ = new Vector2(cameraRgt.x, cameraRgt.z).normalized;
        Vector2 targetVector = inputForward * cameraFwdXZ + inputSide * cameraRgtXZ;
        if(targetVector.magnitude > 1f) { targetVector = targetVector.normalized; }
        drone.SetTargetVector(targetVector);
        //Debug.Log(drone.targetVector);

        drone.SetBoosting(KeyInput.Boost || VirtualInput.Boost);

        drone.SetTargetVeritical(KeyInput.Vertical + VirtualInput.Vertical);

        if (KeyInput.HoverToggled || VirtualInput.HoverPressed) drone.SwitchHovering(!drone.IsHovering());
        if (KeyInput.HoverOn && !drone.IsHovering()) drone.SwitchHovering(true);
        if (KeyInput.HoverOff && drone.IsHovering()) drone.SwitchHovering(false);

        if (KeyInput.MagnetPressed || VirtualInput.MagnetPressed) drone.magnetObj.SetActive(!drone.magnetObj.activeSelf);

        drone.barrierObj.SetActive(KeyInput.Barrier || VirtualInput.Barrier);

    }

}
