using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//プレーヤー追従カメラの挙動。
//極座標を用いてプレーヤーの周囲の座標を決定する。

// 射撃（Shooting）が同じフレームで狙いを読めるよう、先に実行する
[DefaultExecutionOrder(-50)]
public class PlayerCamera : MonoBehaviour
{
    public GameObject playerObj;
    Transform playerTf;
    Shooting shooting;

    public GameObject AimObj;

    Camera cam;

    float xzOffset;
    float yOffset;

    //極座標構造体
    struct PolarCoordinates
    {
        float theta;
        float phi;
        float r;

        public PolarCoordinates(Vector3 rectangular)
        {
            this.theta = Mathf.Acos(rectangular.y / rectangular.magnitude);
            this.phi = Mathf.Atan2(rectangular.z, rectangular.x); //xがゼロの場合も考慮するArcTangent
            this.r = rectangular.magnitude;
        }

        public PolarCoordinates Delta(float dtheta, float dphi, float dr)
        {
            PolarCoordinates polar;

            polar.theta = Mathf.Clamp(this.theta + dtheta, 0.1f, 0.9f * Mathf.PI);
            polar.phi = this.phi + dphi;
            polar.r = Mathf.Clamp(this.r + dr, 0.5f, 100f); 

            return polar;
        }

        public Vector3 Rectagular()
        {
            Vector3 rectangular;

            rectangular.y = this.r * Mathf.Cos(this.theta);
            rectangular.x = this.r * Mathf.Sin(this.theta) * Mathf.Cos(this.phi);
            rectangular.z = this.r * Mathf.Sin(this.theta) * Mathf.Sin(this.phi);

            return rectangular;
        }
    };

    PolarCoordinates PCDN;

    //private Vector3 axis;
    public float speed = 2;

    public bool reverce = false;   //矢印キーの左右だけに効く

    const float DragDegrees = 200f;

    bool isFPS = false;

    float lastDistance;
    float defaultFOV;
    float zoomFOV;        //ズームで決まる視野角
    float speedFOV;       //速いときに足す視野角

    const float MaxSpeedFOV = 14f;
    const float ShakeDegrees = 0.3f;    //微振動の大きさ（最高速のとき、片側の最大の角度）
    const float ShakeFrequency = 9f;    //微振動の速さ
    float shakeWeight;    //微振動の効き具合（0～1）。狙っている間は0
    Rigidbody playerBody;

    // Start is called before the first frame update
    void Start()
    {
        playerTf = playerObj.transform;
        shooting = playerObj.GetComponent<Shooting>();

        cam = GetComponent<Camera>();
        defaultFOV = cam.fieldOfView;
        zoomFOV = defaultFOV;
        playerBody = playerObj.GetComponent<Rigidbody>();

#if UNITY_WEBGL && !UNITY_EDITOR
        // SunShaftsは全画面ポストエフェクトで重く、sunTransformも未設定のためWebGLでは無効化する
        var sunShafts = GetComponent<UnityStandardAssets.ImageEffects.SunShafts>();
        if (sunShafts != null) sunShafts.enabled = false;
        // SunShaftsが残す深度テクスチャの要求も消す（残ると町全体が毎フレーム二重に描画される）
        cam.depthTextureMode = DepthTextureMode.None;
#endif

        Vector3 relation = this.transform.position - playerTf.position;
        xzOffset = new Vector2(relation.x, relation.z).magnitude;
        yOffset = relation.y;

        PCDN = new PolarCoordinates(relation);

    }

    // Update is called once per frame
    void Update()
    {
        Vector3 relation;
        float frameScale = 60f * Time.deltaTime;   //60FPSを基準とした補正。FPSによらず同じ速さで動かす

        if (Input.GetKey(KeyCode.L))
        {

            if (!(isFPS))
            {
                Vector3 back_direction = - playerTf.forward;
                relation = new Vector3(back_direction.x, 0, back_direction.z);
                relation = relation.normalized * xzOffset + new Vector3(0, yOffset, 0);

                // this.transform.rotation = Quaternion.Euler(60,Target.transform.localEulerAngles.y,0);
            }
            else
            {
                relation = playerTf.forward;

            }

            PCDN = new PolarCoordinates(relation);

        }
        else
        {
            float dphi = -0.01f * frameScale * speed * Input.GetAxis("Horizontal");
            if (!isFPS && reverce) dphi *= -1f;

            float dtheta = -0.01f * frameScale * speed * Input.GetAxis("Vertical");

            // ドラッグは、右へ動かすと右を、上へ動かすと上を向く（どちらの視点でも同じ）。
            // 量は画面の大きさによらず、長い辺いっぱいで横に約200度。縦は酔いにくいよう控えめにする
            float longSide = Mathf.Max(1, Screen.width, Screen.height);
            Vector2 drag = new Vector2(VirtualInput.CameraX, VirtualInput.CameraY) + KeyInput.CameraDrag;
            drag *= DragDegrees * Mathf.Deg2Rad / longSide;
            if (isFPS) drag *= zoomFOV / defaultFOV;   //ズーム中は細かく動かせるように
            dphi -= drag.x;
            dtheta += (isFPS ? -0.7f : 0.7f) * drag.y;

            float dr;
            if (isFPS)
            {
                zoomFOV = Mathf.Clamp(value: zoomFOV - 5f * KeyInput.Zoom, min: 1f, max: 90f);

                shooting.direction = this.transform.forward;

                dr = 0f;
            }
            else
            {
                dr = -2f * KeyInput.Zoom;
            }

            PCDN = PCDN.Delta(dtheta, dphi, dr);

            relation = PCDN.Rectagular();

        }

        if (KeyInput.ViewPressed || VirtualInput.ViewPressed) SwitchFPS();

        //if (Input.GetKeyDown(KeyCode.RightShift))
        //{
        //    doubleDownCount++;
        //    Invoke("SwitchFPS",0.3f);
        //}

        // Debug.Log(relation);

        this.transform.position = playerTf.position + relation;
        Vector3 direction = (isFPS)? relation : -relation;
        this.transform.rotation = Quaternion.LookRotation(direction);

        UpdateSpeedFeel();
        UpdateAim();
        UpdateShake();   //狙いの計算に影響しないよう、最後に揺らす
    }

    // 加速して速く飛んでいる間だけ、カメラをごくわずかに揺らす。
    // 狙いがぶれないよう、一人称視点と射撃の操作中は揺らさない。進む向きがほとんど変わらないよう、左右の向きも揺らさない
    void UpdateShake()
    {
        if (isFPS || !shooting.freeDirection)
        {
            shakeWeight = 0f;
            return;
        }
        shakeWeight = Mathf.MoveTowards(shakeWeight, 1f, 2f * Time.deltaTime);

        float amount = ShakeDegrees * shakeWeight * speedFOV / MaxSpeedFOV;
        if (amount < 0.01f) return;

        float t = Time.time * ShakeFrequency;
        float pitch = amount * (2f * Mathf.PerlinNoise(t, 0.5f) - 1f);
        float roll = amount * (2f * Mathf.PerlinNoise(t, 10.5f) - 1f);
        this.transform.rotation *= Quaternion.Euler(pitch, 0f, roll);
    }

    // 加速して速く飛ぶほど視野を広げ、スピード感を出す（通常の移動は秒速9m、加速中は秒速18mほど）
    void UpdateSpeedFeel()
    {
        Vector3 velocity = playerBody.velocity;
        float speedXZ = new Vector2(velocity.x, velocity.z).magnitude;
        float target = MaxSpeedFOV * Mathf.InverseLerp(10f, 18f, speedXZ);
        speedFOV = Mathf.Lerp(speedFOV, target, 1f - Mathf.Exp(-4f * Time.deltaTime));
        cam.fieldOfView = zoomFOV + speedFOV * zoomFOV / defaultFOV;
    }

    // 射撃している間は、マウスのカーソルかタップした位置を狙う
    void UpdateAim()
    {
        bool touchAim = VirtualInput.Shoot || VirtualInput.ShootReleased;
        bool aiming = touchAim || KeyInput.ShootHeld || KeyInput.ShootReleased;
        Vector3 aimPoint = touchAim ? (Vector3)VirtualInput.AimPoint : Input.mousePosition;
        if (aiming) shooting.direction = AimDirection(aimPoint);
        shooting.freeDirection = !aiming && !isFPS;

        // 照準の印は狙う位置に重ねる（スマホの一人称視点では、触れていない間は中央）
        if (AimObj.activeSelf != (isFPS || aiming)) AimObj.SetActive(isFPS || aiming);
        if (!AimObj.activeSelf) return;
        var aimRect = (RectTransform)AimObj.transform;
        if (VirtualInput.TouchMode && !aiming)
        {
            aimRect.anchoredPosition = Vector2.zero;
            return;
        }
        Canvas canvas = AimObj.GetComponentInParent<Canvas>();
        Vector2 point;
        if (RectTransformUtility.ScreenPointToLocalPointInRectangle((RectTransform)canvas.transform, aimPoint,
            canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera, out point))
            aimRect.anchoredPosition = point;
    }

    // 自機と、飛んでいる弾は狙わない
    bool CanAimAt(Transform t)
    {
        return !t.IsChildOf(playerTf) && !t.name.Contains("Bullet");
    }

    static readonly RaycastHit[] aimHits = new RaycastHit[32];

    // 狙った位置にある物に当たる向き。弾は重力で落ちるので、その分だけ上を向く
    Vector3 AimDirection(Vector3 aimPoint)
    {
        Ray ray = cam.ScreenPointToRay(aimPoint);
        int count = Physics.RaycastNonAlloc(ray, aimHits, 500f, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
        float nearest = float.MaxValue;
        for (int i = 0; i < count; i++)
            if (aimHits[i].distance < nearest && CanAimAt(aimHits[i].transform)) nearest = aimHits[i].distance;

        bool found = nearest < float.MaxValue;
        Vector3 target = ray.GetPoint(found ? nearest : 300f);
        if (!found)
        {
            // 空を狙ったときは、近くを飛ぶ敵に合わせる（指では正確に触れにくいため、タッチは広めに探す）
            count = Physics.SphereCastNonAlloc(ray, VirtualInput.TouchMode ? 3f : 1f, aimHits, 500f,
                Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore);
            for (int i = 0; i < count; i++)
            {
                RaycastHit hit = aimHits[i];
                if (hit.distance <= 0f || hit.distance >= nearest || hit.rigidbody == null || !CanAimAt(hit.transform)) continue;
                nearest = hit.distance;
                target = hit.collider.bounds.center;
                found = true;
            }
        }
        Vector3 toTarget = target - playerTf.position;
        Vector3 flat = new Vector3(toTarget.x, 0f, toTarget.z);
        float x = flat.magnitude;
        if (!found || x < 0.5f) return toTarget.normalized;

        float g = -Physics.gravity.y;
        float v2 = shooting.ShotSpeed * shooting.ShotSpeed;
        float d = v2 * v2 - g * (g * x * x + 2f * toTarget.y * v2);
        if (d < 0f) return toTarget.normalized;   //今の速さでは届かない
        return (flat / x + Vector3.up * ((v2 - Mathf.Sqrt(d)) / (g * x))).normalized;
    }


    void SwitchFPS()
    {
        //bool switchFlag = (doubleDownCount == 2)? true : false;
        //doubleDownCount = 0;
        //if(!switchFlag) { return; }

        isFPS = ! isFPS;
        Vector3 lastRelation = this.transform.position - playerTf.position;

        Vector3 relation;
        if (isFPS)
        {
            relation = - lastRelation.normalized;
            lastDistance = lastRelation.magnitude;//FPS切替時、切替前の距離を記憶しておく
        }
        else
        {
            relation = - lastDistance * lastRelation;
        }
        
        PCDN = new PolarCoordinates(relation);

        zoomFOV = defaultFOV;

        
    }
}
