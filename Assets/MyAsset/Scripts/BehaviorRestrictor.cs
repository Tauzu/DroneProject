using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviorRestrictor : MonoBehaviour
{
    [SerializeField]
    Vector3 positionMin = new Vector3(-100f, -10f, -100f);  //行動範囲の下限
    [SerializeField]
    Vector3 positionMax = new Vector3(200f, 900f, 300f);  //行動範囲の上限

    Rigidbody rbody;
    Drone drone;

    // Start is called before the first frame update
    void Start()
    {
        rbody = this.GetComponent<Rigidbody>();
        drone = this.GetComponent<Drone>();
    }

    // Update is called once per frame
    void Update()
    {
        if(rbody.position.y < -1){
            drone.SwitchHovering(false);
            rbody.AddForce(Vector3.up * 1000f);
        }

        PositionClamp();
    }

    /// <summary>
    /// ドローンを行動範囲内にとどめる処理。
    /// 行動限界に到達した場合、速度をゼロにする。
    /// </summary>
    void PositionClamp()
    {
        // 表示位置は補間で少し遅れ、直接書き換えると補間も切れるため、物理演算上の位置で判定して戻す
        Vector3 position = rbody.position;
        Vector3 modifiedPosition;
        modifiedPosition.x = Mathf.Clamp(position.x, positionMin.x, positionMax.x);
        modifiedPosition.y = Mathf.Clamp(position.y, positionMin.y, positionMax.y);
        modifiedPosition.z = Mathf.Clamp(position.z, positionMin.z, positionMax.z);

        if (modifiedPosition != position)
        {
            rbody.position = modifiedPosition;
            rbody.velocity = Vector3.zero;
        }
    }
}
