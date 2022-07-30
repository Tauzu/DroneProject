using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;

/// <summary>
/// ドローン物理演算クラス
/// ドローンクラスに継承されたのち、継承先のFixedUpdate内で物理演算メソッドが呼び出される
/// </summary>
public class DronePhysics : MonoBehaviour
{
    bool isHovering; //ホバリング中か否か
    bool isBoosting; //高速モードか否か

    protected Transform tf;       //ドローン本体のTransform
    Rigidbody rbody;       //ドローン本体のRigidBody

    PID_Parameter height_pid;
    PD_Parameter pitch_pd;
    PD_Parameter roll_pd;
    PD_Parameter yaw_pd;

    const float baseSpeed = 10f;    //基準スピード
    const float baseSpeed_inv = 1f / baseSpeed;    //基準スピードの逆数
    const float coefficientOfPower = 10f;        //プロペラの出力係数
    const float coefficientOfTorque = 2f;        //トルクの出力係数
    const float maxAngle = 60f;     //目標角度の上限

    const float PI_inv = 1f/Mathf.PI;     //円周率の逆数

    [Graph(500)]
    public Vector2 height_mon;

    /// <summary>
    /// プロペラブレード構造体。
    /// プロペラの位置を格納するほか、位置ごとに必要な出力を計算する。
    /// </summary>
    struct Blade
    {
        Transform tf;       //Transform
        int pitchSign;      //ピッチ方向に傾けたいときの出力向き
        int rollSign;       //ロール方向に傾けたいときの出力向き

        /// <Summary>
        /// コンストラクタ。
        /// </Summary>
        /// <param name="tf">ブレードのTransform</param>
        /// <param name="pitchSign">ブレードの出力向き（ピッチ）</param>
        /// <param name="rollSign">ブレードの出力向き（ロール）</param>
        public Blade(Transform tf, int pitchSign, int rollSign)
        {
            this.tf = tf;
            this.pitchSign = pitchSign;
            this.rollSign = rollSign;
        }

        /// <Summary>
        /// ブレードの回転を行います。
        /// </Summary>
        /// <param name="power">回転強さ</param>
        public void Rotate(float power)
        {
            tf.Rotate(new Vector3(0, 100 * power * this.pitchSign, 0));
        }

        /// <summary>
        /// ブレードの座標を返します。
        /// </summary>
        /// <returns>ブレード座標</returns>
        public Vector3 Position()
        {
            return tf.position;
        }

        /// <summary>
        /// ブレードの出力を算出します。
        /// </summary>
        /// <param name="hoveringPow">ホバリング要求量</param>
        /// <param name="pitchCtrlPow">ピッチ回転要求量</param>
        /// <param name="rollCtrlPow">ロール回転要求量</param>
        /// <returns>ブレード出力</returns>
        public float GetPower(float hoveringPow, float pitchCtrlPow, float rollCtrlPow)
        {
            return hoveringPow + pitchSign * pitchCtrlPow + rollSign * rollCtrlPow;
        }


    };

    const int numBlade = 4;     //ブレード数
    Blade[] bladeArray = new Blade[numBlade];   //ブレード構造体配列

    float totalPower; //4枚のブレードの出力の合計値

    // Start is called before the first frame update
    /// <summary>
    /// ドローン物理演算用の初期化。
    /// Rigidbody、４つのプロペラを取得。
    /// </summary>
    protected virtual void Start()
    {
        Application.targetFrameRate = 30; //目標FPSを設定

        tf = this.transform;

        rbody = this.GetComponent<Rigidbody>();
        rbody.centerOfMass = Vector3.zero; //BodyBoxの中心を全体の重心とする（ブレードの質量は無視）
        // rbody = tf.Find("BodyMesh").gameObject.GetComponent<Rigidbody>();

        bladeArray[0] = new Blade(tf.Find("blade1"), -1, -1);
        bladeArray[1] = new Blade(tf.Find("blade2"), 1, -1);
        bladeArray[2] = new Blade(tf.Find("blade3"), 1, 1);
        bladeArray[3] = new Blade(tf.Find("blade4"), -1, 1);

        height_pid = new PID_Parameter(K_P: 4f, K_I: 1f, K_D: 1f);

        pitch_pd = new PD_Parameter(K_P: 2f, K_D: 0.3f);
        roll_pd = new PD_Parameter(K_P: 2f, K_D: 0.3f);

        yaw_pd = new PD_Parameter(K_P: 4f, K_D: 1f);

    }

    // Update is called once per frame
    //void Update()
    //{

    //}

    /// <summary>
    /// 物理演算メソッド。
    /// 継承先のFixedUpdateから呼ばれることを想定。
    /// ホバリングおよび姿勢制御に必要な力を算出し、ドローン本体のRigidBodyに加える。
    /// </summary>
    /// <param name="targetHorizontal">目標水平方向ベクトル</param>
    /// <param name="targetVertical">目標上下移動量</param>
    protected void PhysicalCalculation(
        Vector2 targetHorizontal, float targetVertical, float targetAngleY, float dt
        )
    {
        float height = tf.position.y;
        float dt_inv = 1f / dt;
        float inputMagnitude = targetHorizontal.magnitude;
        bool isNeutral = (inputMagnitude < 0.5f);

        (float yaw, float error_yaw) = CalculateYawTorque(targetAngleY, dt_inv);
        rbody.AddTorque(coefficientOfTorque * yaw * inputMagnitude * tf.up);

        float alignment = 1f - Mathf.Abs(error_yaw) * PI_inv;//カメラと機体の向きの揃い具合の指標

        float hoveringPower;
        float targetPitchAngle;
        float targetRollAngle;

        if (isHovering && (tf.up.y > 0f))
        {
            hoveringPower = HoveringPower(targetVertical, height, dt);
        }
        else
        {
            hoveringPower = targetVertical;
        }

        if (!isHovering && isNeutral)
        {
            targetPitchAngle = 0f;
            targetRollAngle = 0f;
        }
        else
        {
            (targetPitchAngle, targetRollAngle) = GetTargetAttitude(
                targetHorizontal, alignment, isNeutral, hoveringPower
                );
        }


        (float pitchCtrlPower, float rollCtrlPower) = GetAttitudeControlPower(
            targetPitchAngle, targetRollAngle, dt_inv
            );


        totalPower = 0f;
        foreach (Blade blade in bladeArray)
        {
            float power = blade.GetPower(hoveringPower, pitchCtrlPower, rollCtrlPower);

            rbody.AddForceAtPosition(tf.up * coefficientOfPower * power, blade.Position());

            blade.Rotate(power);

            totalPower += Mathf.Abs(power);   //ブレードの出力値を加算

        }

        //if (Input.GetKey(KeyCode.X)) { rbody.AddTorque(-1000f * tf.right); }

        //height_pid.target += 1.0e-3f * (height - height_pid.target); //目標高さを、自分の高さに少し近づける（安定化のため）

        height_mon.x = height_pid.target;
        height_mon.y = height; 
    }

    /// <summary>
    /// キー入力の向きと、自分との向きから、回転すべき量を算出します。
    /// </summary>
    /// <param name="targetVector">目標方向ベクトル</param>
    /// <returns>ヨー回転要求量、バックフラグ、目標ベクトルと現在ベクトルの内積</returns>
    (float, float) CalculateYawTorque(float targetAngleY, float dt_inv)
    {
        float error_yaw = GetAttitudeAngle(targetAngleY - tf.eulerAngles.y) * Mathf.Deg2Rad;

        float yaw_torque = yaw_pd.GetControlPowerWithError(error_yaw, dt_inv);

        return (yaw_torque, error_yaw);

    }

    /// <summary>
    /// ホバリングに必要なパワーを算出します。
    /// 目標高さに追従するようにPD制御を行います。
    /// </summary>
    /// <param name="targetVertical">目標方向ベクトル</param>
    /// <returns>ホバリング要求量</returns>
    float HoveringPower(float targetVertical, float height, float dt)
    {
        //Debug.Log(height_cp.target - height - height_cp.GetError());

        height_pid.target += 0.2f * targetVertical;
        //targetHeight += Mathf.Max(0.5f*inputVertical, -0.2f);

        //power = height_cp.GetControlPowerWithMonitoring(height, dt_inv);
        float power = height_pid.GetControlPower(height, -rbody.velocity.y, dt);
        //Debug.Log((targetHeight, height));

        return Mathf.Clamp(power, -10f, 10f);

    }

    /// <summary>
    /// 速さに応じた目標角度を算出します。
    /// </summary>
    /// <param name="nowSpeed">現在速さ</param>
    /// <param name="targetSpeed">目標速さ</param>
    /// <returns>目標角度</returns>
    float TargetAngle(float nowSpeed, float targetSpeed)
    {
        float difference = (targetSpeed - nowSpeed) * baseSpeed_inv;//目標速度までの差の指標
        float targetAngle = 45f * difference;
        return targetAngle;
    }

    /// <summary>
    /// ピッチおよびローの目標角度を算出。
    /// </summary>
    /// <param name="targetHorizontal">目標進行方向（十字キー入力）</param>
    /// <param name="alignment">機体とカメラの向きの揃い具合</param>
    /// <param name="hoveringPower">ホバリング要求量</param>
    /// <returns>ピッチ回転要求量、ロール回転要求量</returns>
    (float, float) GetTargetAttitude(Vector2 targetHorizontal, float alignment, bool isNeutral, float hoveringPower)
    {
        float horizontalForwardSpeed = CalcHorizontalSpeed(this.rbody.velocity, tf.forward);
        float horizontalRightSpeed = CalcHorizontalSpeed(this.rbody.velocity, tf.right);

        Vector2 targetVelocity = !isNeutral ?
            targetHorizontal * baseSpeed * alignment : - new Vector2(horizontalRightSpeed, horizontalForwardSpeed);
        if (isBoosting) { targetVelocity *= 3f; }

        Debug.DrawLine(
            tf.position, 
            tf.position + tf.right*targetVelocity.x + tf.forward*targetVelocity.y, 
            Color.green
            );

        float sign = Mathf.Sign(hoveringPower); // 上昇中か下降中かで傾けるべき向きが逆になる


        float targetPitchAngle = TargetAngle(horizontalForwardSpeed, targetVelocity.y) * sign;
        targetPitchAngle = Mathf.Clamp(targetPitchAngle, -maxAngle, maxAngle);


        //x（右手）方向に行こうとする場合、オイラー角zを負の方向に変化させる必要があるので、マイナス
        float targetRollAngle = - TargetAngle(horizontalRightSpeed, targetVelocity.x) * sign;
        targetRollAngle = Mathf.Clamp(targetRollAngle, -maxAngle, maxAngle);


        return (targetPitchAngle, targetRollAngle);

    }

    /// <summary>
    /// ピッチおよびローの目標角度へ追従するようPD制御を行い、必要な力を算出。
    /// </summary>
    /// <param name="targetPitchAngle">目標進行方向（十字キー入力）</param>
    /// <param name="targetRollAngle">機体とカメラの向きの揃い具合</param>
    /// <param name="dt_inv">時間間隔の逆数</param>
    /// <returns>ピッチ回転制御力、ロール回転制御力</returns>
    (float, float) GetAttitudeControlPower(float targetPitchAngle, float targetRollAngle, float dt_inv)
    {

        float pitch = this.GetAttitudeAngle(tf.eulerAngles.x) * Mathf.Deg2Rad;
        float roll = this.GetAttitudeAngle(tf.eulerAngles.z) * Mathf.Deg2Rad;


        pitch_pd.target = targetPitchAngle * Mathf.Deg2Rad;    //ピッチ姿勢制御
        float pitchControlPOW = pitch_pd.GetControlPower(pitch, dt_inv);


        roll_pd.target = targetRollAngle * Mathf.Deg2Rad;    //ロール姿勢制御
        float rollControlPOW = roll_pd.GetControlPower(roll, dt_inv);


        return (pitchControlPOW, rollControlPOW);

    }

    /// <summary>
    /// 機体姿勢のオイラー角（0～360°）を、-180～+180°に換算して返す
    /// </summary>
    /// <returns>ピッチ角度、ロール角度</returns>
    float GetAttitudeAngle(float eulerAngle)
    {
        return (Mathf.Repeat(eulerAngle + 180, 360) - 180);
    }

    /// <summary>
    /// 水平方向の移動速さを算出
    /// </summary>
    /// <param name="velocity">速度ベクトル</param>
    /// <param name="direction">任意の方向ベクトル</param>
    /// <returns>水平速さ</returns>
    float CalcHorizontalSpeed(Vector3 velocity, Vector3 direction)
    {
        Vector3 horizontalDirection = new Vector3(direction.x, 0f, direction.z).normalized;
        float horizontalSpeed = Vector3.Dot(velocity, horizontalDirection);
        return horizontalSpeed;
    }

    /// <summary>
    /// ホバリング状態を切り替える。
    /// </summary>
    /// <param name="flag">切り替え先</param>
    public void SwitchHovering(bool flag)
    {
        height_pid.target = tf.position.y;
        isHovering = flag;
    }

    /// <summary>
    /// ホバリング中か否かを取得
    /// </summary>
    /// <returns>ホバリング中か否か</returns>
    public bool IsHovering()
    {
        return isHovering;
    }

    /// <summary>
    /// 高速モードを指定して切り替える。
    /// </summary>
    /// <param name="isBoosting">切り替え先</param>
    public void SetBoosting(bool isBoosting)
    {
        this.isBoosting = isBoosting;
    }

    /// <summary>
    /// 高速モードか否かを取得
    /// </summary>
    /// <returns>高速モードか否か</returns>
    public bool IsBoosting()
    {
        return isBoosting;
    }

    /// <summary>
    /// ドローンの状態を強制的に指定する。
    /// ChildDroneを操作する時にしか使わない。
    /// </summary>
    /// <param name="targetHeight">目標高度</param>
    /// <param name="isHovering">ホバリング状態</param>
    /// <param name="isBoosting">高速モード</param>
    public void SpecifyStatus(float targetHeight, bool isHovering, bool isBoosting)
    {
        this.height_pid.target = targetHeight;
        this.isHovering = isHovering;
        this.isBoosting = isBoosting;
    }

    /// <summary>
    /// ブレードの出力の最大値を取得
    /// </summary>
    /// <returns>ブレードの出力の最大値</returns>
    public float GetTotalPower()
    {
        return totalPower;
    }

    /// <summary>
    /// 飛行情報の通知。
    /// </summary>
    /// <param name="terrainHeight">真下の地形の標高</param>
    /// <param name="flyingHeight">飛行高度（地表からの距離）</param>
    public void TagetHeightChange(float delta)
    {
        height_pid.target += delta;
    }
}
