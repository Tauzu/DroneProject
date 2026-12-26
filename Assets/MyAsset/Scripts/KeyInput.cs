using UnityEngine;

/// <summary>
/// PCのキーボードとマウスの入力をまとめる。覚えるキーを減らすため、2回押しと長押しを使い分ける。
///   WASD: 移動（2回押して押し続けると加速）
///   Space / Shift: 上昇 / 下降（2回押しでホバリング開始 / 解除）
///   E: 磁場の切替（長押しでバリア）
///   左ボタン: 長押しして離すと射撃　右ボタン: 視点切替　どちらもドラッグでカメラ　ホイール: ズーム
/// Ctrlは使わない（前進のWと同時に押すと、ブラウザのタブが閉じてしまう）。
/// 以前のキーのうち重ならないもの（C・Q・X・Enter・矢印）も、そのまま使える。
/// </summary>
[DefaultExecutionOrder(-90)]
public class KeyInput : MonoBehaviour
{
    const float DoubleTapTime = 0.4f;
    const float HoldTime = 0.25f;

    public static float Forward { get; private set; }
    public static float Side { get; private set; }
    public static float Vertical { get; private set; }
    public static bool Boost { get; private set; }
    public static bool Barrier { get; private set; }
    public static bool ShootHeld { get; private set; }
    public static bool ShootReleased { get; private set; }
    public static bool HoverOn { get; private set; }
    public static bool HoverOff { get; private set; }
    public static bool HoverToggled { get; private set; }
    public static bool MagnetPressed { get; private set; }
    public static bool ViewPressed { get; private set; }
    public static Vector2 CameraDrag { get; private set; }   // 画面の高さを100とした移動量
    public static float Zoom { get; private set; }           // ホイール（-1〜1）

    /// <summary>操縦できる間だけtrue。タイトルのクリックを射撃と取り違えないために使う。</summary>
    public static bool Playing;

    static readonly KeyCode[] moveKeys = { KeyCode.W, KeyCode.A, KeyCode.S, KeyCode.D };
    readonly float[] moveTapTime = { -1f, -1f, -1f, -1f };
    int boostKey = -1;
    static float clock;     // 2回押しと長押しの判定用。処理が一瞬止まっても、その間は少ししか進めない
    float spaceTapTime = -1f;
    float shiftTapTime = -1f;
    float actionDownTime = -1f;
    bool leftDown;
    bool rightDown;
    float rightDownTime;
    float rightMoved;
    Vector3 lastMouse;
    float lastTouchTime = -10f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void Begin()
    {
        // タッチを左クリックとして扱わせない（スティック操作で射撃しないように）
        Input.simulateMouseWithTouches = false;
        var go = new GameObject("KeyInput");
        DontDestroyOnLoad(go);
        go.AddComponent<KeyInput>();
    }

    void Update()
    {
        clock += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
        ShootReleased = HoverOn = HoverOff = HoverToggled = MagnetPressed = ViewPressed = false;
        CameraDrag = Vector2.zero;
        Zoom = 0f;

        if (!Playing || VirtualInput.GameOver)
        {
            Forward = Side = Vertical = 0f;
            Boost = Barrier = ShootHeld = false;
            leftDown = rightDown = false;
            boostKey = -1;
            actionDownTime = -1f;
            return;
        }

        UpdateMove();
        UpdateVertical();
        UpdateAction();
        UpdateMouse();

        HoverToggled = Input.GetKeyDown(KeyCode.C);
        ViewPressed |= Input.GetKeyDown(KeyCode.Return);
    }

    // 続けて2回押したか。成立したら次の1回目から数え直す
    static bool DoubleTap(bool down, ref float lastTime)
    {
        if (!down) return false;
        bool result = lastTime >= 0f && clock - lastTime < DoubleTapTime;
        lastTime = result ? -1f : clock;
        return result;
    }

    void UpdateMove()
    {
        Forward = Input.GetAxis("W-S");
        Side = Input.GetAxis("D-A");

        for (int i = 0; i < moveKeys.Length; i++)
            if (DoubleTap(Input.GetKeyDown(moveKeys[i]), ref moveTapTime[i])) boostKey = i;
        if (boostKey >= 0 && !Input.GetKey(moveKeys[boostKey])) boostKey = -1;
        Boost = boostKey >= 0 || Input.GetKey(KeyCode.Q);
    }

    void UpdateVertical()
    {
        bool up = Input.GetKey(KeyCode.Space);
        bool down = Input.GetKey(KeyCode.LeftShift) || Input.GetKey(KeyCode.RightShift);
        Vertical = (up ? 1f : 0f) - (down ? 1f : 0f);

        // 上昇の連打でホバリングが切れて落ちないよう、開始と解除を別のキーに分ける
        HoverOn = DoubleTap(Input.GetKeyDown(KeyCode.Space), ref spaceTapTime);
        HoverOff = DoubleTap(Input.GetKeyDown(KeyCode.LeftShift) || Input.GetKeyDown(KeyCode.RightShift), ref shiftTapTime);
    }

    void UpdateAction()
    {
        if (Input.GetKeyDown(KeyCode.E)) actionDownTime = clock;
        bool held = actionDownTime >= 0f && Input.GetKey(KeyCode.E);
        bool longPress = actionDownTime >= 0f && clock - actionDownTime >= HoldTime;
        if (actionDownTime >= 0f && !held)
        {
            if (!longPress) MagnetPressed = true;
            actionDownTime = -1f;
        }
        Barrier = (held && longPress) || Input.GetKey(KeyCode.X);
    }

    void UpdateMouse()
    {
        // タッチの直後にブラウザが送る、見せかけのマウス操作は無視する
        if (Input.touchCount > 0) lastTouchTime = Time.unscaledTime;
        if (Time.unscaledTime - lastTouchTime < 1f)
        {
            leftDown = rightDown = ShootHeld = false;
            return;
        }

        Vector3 mouse = Input.mousePosition;
        if (Input.GetMouseButtonDown(0)) { leftDown = true; lastMouse = mouse; }
        if (Input.GetMouseButtonDown(1))
        {
            rightDown = true;
            rightDownTime = Time.unscaledTime;
            rightMoved = 0f;
            lastMouse = mouse;
        }

        if (leftDown || rightDown)
        {
            CameraDrag = (Vector2)(mouse - lastMouse) * (100f / Mathf.Max(1, Screen.height));
            rightMoved += CameraDrag.magnitude;
            lastMouse = mouse;
        }

        if (leftDown && !Input.GetMouseButton(0)) { leftDown = false; ShootReleased = true; }
        if (rightDown && !Input.GetMouseButton(1))
        {
            rightDown = false;
            // 動かさずに短く押したときだけ視点を切り替える
            if (rightMoved < 1.5f && Time.unscaledTime - rightDownTime < 0.4f) ViewPressed = true;
        }
        ShootHeld = leftDown;
        Zoom = Mathf.Clamp(Input.mouseScrollDelta.y, -1f, 1f);
    }
}
