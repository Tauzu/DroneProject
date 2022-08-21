using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// ドローンクラス（ドローン物理演算クラスを継承）。
/// 操縦は外部スクリプト（DroneController.cs）から、public変数にアクセスして行う。
/// 物理演算はFixedUpdateメソッド内で行う。
/// </summary>
public class Drone : DronePhysics
{
    Vector2 targetHorizontal;    //目標進行方向
    float targetVertical;     //上下どちらへ行きたいか
    float targetAngleY;    //機体の目標角度

    public GameObject barrierObj;
    public GameObject magnetObj;

    //privateだがインスペクター上に表示
    [SerializeField]
    TextMesh faceText;
    [SerializeField]
    MeshRenderer hoveringRenderer;
    [SerializeField]
    Renderer bodyRenderer;

    Color defaultColor;

    AudioSource audioSource;


    // Start is called before the first frame update
    protected override void Start()
    {
        base.Start();    // 継承元のStart関数

        //rend = tf.Find("BodyMesh").gameObject.GetComponent<Renderer>();
        defaultColor = bodyRenderer.material.color;

        audioSource = this.GetComponent<AudioSource>();

    }

    // Update is called once per frame
    void Update()
    {
        BoostingChange();
    }

    void FixedUpdate()
    {
        PhysicalCalculation(targetHorizontal, targetVertical, targetAngleY, Time.deltaTime); //物理演算

        //ブレード効果音
        float bladePower = GetTotalPower();
        audioSource.volume = Mathf.Clamp(2f * bladePower, 0f, 1f);
        audioSource.pitch = (bladePower - 1f) * 0.1f + 1f;

    }

    /// <summary>
    /// 加速モードかどうかチェックし、それに応じてドローンの顔文字を変更する
    /// </summary>
    void BoostingChange()
    {
        if (IsBoosting())    //加速時色変化
        {
            bodyRenderer.material.color = Color.red;

            faceText.text = "`^´";
            faceText.color = Color.yellow;

        }
        else
        {
            bodyRenderer.material.color = defaultColor;

            faceText.text = "'~'";
            faceText.color = Color.blue;
        }
    }

    /// <summary>
    /// 目標進行方向をセットする。
    /// </summary>
    /// <param name="targetVector">目標方向ベクトル</param>
    public void SetTargetMotionDirection(Vector2 targetMotionDirection)
    {
        this.targetHorizontal = targetMotionDirection;
    }

    /// <summary>
    /// 目標上下方向（上昇したいか下降したいか）をセットする。
    /// </summary>
    /// <param name="inputVertical">目標上下方向</param>
    public void SetTargetVeritical(float inputVertical)
    {
        this.targetVertical = inputVertical;
    }

    /// <summary>
    /// ドローンの向きをセットする。
    /// </summary>
    /// <param name="direction">目標方向ベクトル</param>
    public void SetTargetAngleY(float targetAngleY)
    {
        this.targetAngleY = targetAngleY;
    }


    /// <summary>
    /// ホバリング状態を切り替える。
    /// </summary>
    /// <param name="flag">切り替え先</param>
    public void SwitchHovering(bool flag)
    {
        height_pid.target = tf.position.y;
        height_pid.Reset();

        isHovering = flag;
        hoveringRenderer.enabled = flag;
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

    private void OnDisable()
    {
        bodyRenderer.material.color = Color.gray;
        faceText.text = "´^`";
        faceText.color = Color.black;

        SwitchHovering(false);
    }


}
