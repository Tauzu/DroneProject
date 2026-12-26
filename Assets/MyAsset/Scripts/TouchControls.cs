using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// スマホ用タッチUI（S2）。シーンを編集せずランタイムで生成する。
// タッチ操作のときだけ表示するので、PCでは今まで通り何も出ない。
// ボタンもスティックと同じく生タッチで判定する（uGUIのイベントはWebGLのタッチで届かないことがあるため）。
// 押した瞬間のイベントを同じフレームで各スクリプトに読ませるため、先に実行する。
[DefaultExecutionOrder(-100)]
public class TouchControls : MonoBehaviour
{
    class TouchButton
    {
        public RectTransform rect;
        public Image image;
        public System.Action<bool> onHold;
        public System.Action onTap;
        public int touchId = -1;
    }

    static readonly Color idleColor = new Color(0.08f, 0.2f, 0.3f, 0.45f);
    static readonly Color pressedColor = new Color(0.2f, 0.77f, 0.91f, 0.75f);

    static TouchControls instance;
    GameObject root;
    RectTransform stickBase;
    RectTransform stickKnob;
    int stickTouchId = -1;
    int cameraTouchId = -1;
    Vector2 cameraLastPos;

    // スティックとボタン以外に触れた指の使い分け: 動かせばカメラ、短く触れればその場所へ射撃、止めて押し続ければ溜め
    enum LookMode { Pending, Drag, Charge }
    LookMode lookMode;
    Vector2 touchStartPos;
    float touchTime;        // 触れてからの時間。処理落ちの1フレームで一気に進まないよう、1フレーム0.05秒までで数える
    Vector2 stickStartPos;
    float stickStartTime;
    bool stickMayTap;
    const float TapTime = 0.25f;
    const float DragGraceTime = 0.7f;   // 溜め始めても、触れてからこの時間内に指を動かしたら視点操作とみなす
    readonly List<TouchButton> buttons = new List<TouchButton>();
    FirstActivate title;
    float gameOverTime;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (instance != null) return;
        var go = new GameObject("TouchControls");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<TouchControls>();
    }

    void Awake()
    {
        if (Application.isMobilePlatform) VirtualInput.TouchMode = true;
        BuildUI();
        root.SetActive(false);
        ResetForScene();
        SceneManager.sceneLoaded += delegate { ResetForScene(); };
    }

    // やり直し（シーン再読み込み）でも残るオブジェクトなので、状態を初期化する
    void ResetForScene()
    {
        ReleaseAll();
        VirtualInput.HowTo = false;
        VirtualInput.GameOver = false;
        gameOverTime = 0f;
        title = FindObjectOfType<FirstActivate>();
    }

    void Update()
    {
        if (Input.touchCount > 0) VirtualInput.TouchMode = true;
        if (!VirtualInput.TouchMode) return;

        // タイトル画面とゲームオーバーでは操作ボタンを出さない
        bool playing = title == null && !VirtualInput.GameOver;
        if (root.activeSelf != playing)
        {
            ReleaseAll();
            root.SetActive(playing);
        }

        if (playing) HandleTouches();
        else if (title != null) TapButtonObject("TitleCanvas/StartButton", false);
        else
        {
            // 射撃などの連打で誤ってやり直さないよう、少し待ってから受け付ける
            gameOverTime += Time.deltaTime;
            if (gameOverTime > 0.7f) TapButtonObject("GOCanvas/RetrytButton", true);
        }
    }

    // uGUIのボタンをタップで押す（端末によってはuGUIのタッチ判定が効かないため）
    void TapButtonObject(string path, bool insideOnly)
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.phase != TouchPhase.Ended) continue;
            var go = GameObject.Find(path);
            if (go == null) return;
            var canvas = go.GetComponentInParent<Canvas>();
            Camera cam = (canvas == null || canvas.renderMode == RenderMode.ScreenSpaceOverlay) ? null : canvas.worldCamera;
            if (insideOnly && !RectTransformUtility.RectangleContainsScreenPoint((RectTransform)go.transform, t.position, cam)) continue;
            var button = go.GetComponent<Button>();
            if (button != null) button.onClick.Invoke();
            return;
        }
    }

    void Press(TouchButton b, int touchId)
    {
        b.touchId = touchId;
        b.image.color = pressedColor;
        if (b.onHold != null) b.onHold(true);
        if (b.onTap != null) b.onTap();
    }

    void Release(TouchButton b)
    {
        if (b.touchId < 0) return;
        b.touchId = -1;
        b.image.color = idleColor;
        if (b.onHold != null) b.onHold(false);
    }

    void ReleaseStick()
    {
        stickTouchId = -1;
        VirtualInput.MoveSide = 0f;
        VirtualInput.MoveForward = 0f;
        ResetStick();
    }

    void ReleaseAll()
    {
        foreach (var b in buttons) Release(b);
        ReleaseStick();
        cameraTouchId = -1;
        VirtualInput.Shoot = false;
        VirtualInput.CameraX = 0f;
        VirtualInput.CameraY = 0f;
    }

    // 指が離れたか。画面切り替えなどで通知なしに消えた場合はfalse
    static bool IsEnded(int touchId)
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.fingerId == touchId && t.phase == TouchPhase.Ended) return true;
        }
        return false;
    }

    static float DragThreshold() { return Screen.height * 0.03f; }

    void ShootAt(Vector2 position)
    {
        VirtualInput.AimPoint = position;
        VirtualInput.Shoot = false;
        VirtualInput.PressShootReleased();
    }

    // 溜め始めたあとでも、ゆっくり動かし始めた視点操作なら射撃を取り消す
    void TurnToDragIfMoved(Vector2 position)
    {
        if (lookMode == LookMode.Drag) return;
        if (Vector2.Distance(position, touchStartPos) <= DragThreshold()) return;
        if (lookMode == LookMode.Charge)
        {
            if (touchTime > DragGraceTime) return;
            VirtualInput.Shoot = false;
            VirtualInput.PressShootCanceled();
        }
        lookMode = LookMode.Drag;
    }

    void ReleaseLook()
    {
        // 処理が重いと、動かして離すまでが1フレームに収まることがあるため、離した位置でも確かめる
        for (int i = 0; i < Input.touchCount; i++)
            if (Input.GetTouch(i).fingerId == cameraTouchId) TurnToDragIfMoved(Input.GetTouch(i).position);

        if (lookMode == LookMode.Charge) ShootAt(cameraLastPos);
        else if (lookMode == LookMode.Pending && IsEnded(cameraTouchId)) ShootAt(cameraLastPos);
        cameraTouchId = -1;
    }

    static bool IsTouching(int touchId)
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.fingerId == touchId && t.phase != TouchPhase.Ended && t.phase != TouchPhase.Canceled) return true;
        }
        return false;
    }

    TouchButton FindButton(Vector2 position)
    {
        foreach (var b in buttons)
            if (b.touchId < 0 && RectTransformUtility.RectangleContainsScreenPoint(b.rect, position, null)) return b;
        return null;
    }

    bool IsAssigned(int touchId)
    {
        if (touchId == stickTouchId || touchId == cameraTouchId) return true;
        foreach (var b in buttons) if (b.touchId == touchId) return true;
        return false;
    }

    // 移動スティックとして受け付けるのは左下だけ。ほかはカメラに使えるようにする
    bool InStickArea(Vector2 position)
    {
        float scale = stickBase.lossyScale.x;
        return position.x < 380f * scale && position.y < 400f * scale;
    }

    void HandleTouches()
    {
        VirtualInput.CameraX = 0f;
        VirtualInput.CameraY = 0f;

        // 離れた指の分を戻す（画面切り替えなどで「離した」通知が来なかった場合も含む）
        foreach (var b in buttons)
            if (b.touchId >= 0 && !IsTouching(b.touchId)) Release(b);
        if (stickTouchId >= 0 && !IsTouching(stickTouchId))
        {
            // スティックの範囲でも、短く触れただけならその場所へ射撃する
            if (stickMayTap && Time.unscaledTime - stickStartTime < TapTime && IsEnded(stickTouchId)) ShootAt(stickStartPos);
            ReleaseStick();
        }
        if (cameraTouchId >= 0 && !IsTouching(cameraTouchId)) ReleaseLook();

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled) continue;
            // WebGLでは、指を止めている間ずっとBeganのままのことがある。担当が決まった指は新しいタッチとして扱わない
            if (!IsAssigned(t.fingerId))
            {
                if (t.phase != TouchPhase.Began) continue;
                var button = FindButton(t.position);
                if (button != null) Press(button, t.fingerId);
                else if (stickTouchId < 0 && InStickArea(t.position))
                {
                    stickTouchId = t.fingerId;
                    stickStartPos = t.position;
                    stickStartTime = Time.unscaledTime;
                    // スティックの絵に触れたときは、操作の始まりとみなして撃たない
                    stickMayTap = !RectTransformUtility.RectangleContainsScreenPoint(stickBase, t.position, null);
                    stickBase.position = t.position;
                }
                else if (cameraTouchId < 0)
                {
                    cameraTouchId = t.fingerId;
                    cameraLastPos = t.position;
                    touchStartPos = t.position;
                    touchTime = 0f;
                    lookMode = LookMode.Pending;
                }
            }
            else
            {
                if (t.fingerId == stickTouchId)
                {
                    if (Vector2.Distance(t.position, stickStartPos) > DragThreshold()) stickMayTap = false;
                    Vector2 delta = t.position - (Vector2)stickBase.position;
                    float radius = 90f * UiScale();
                    Vector2 clamped = Vector2.ClampMagnitude(delta, radius);
                    stickKnob.position = (Vector2)stickBase.position + clamped;
                    VirtualInput.MoveSide = clamped.x / radius;
                    VirtualInput.MoveForward = clamped.y / radius;
                }
                else if (t.fingerId == cameraTouchId)
                {
                    Vector2 delta = t.position - cameraLastPos;
                    cameraLastPos = t.position;
                    touchTime += Mathf.Min(Time.unscaledDeltaTime, 0.05f);
                    TurnToDragIfMoved(t.position);
                    if (lookMode == LookMode.Pending && touchTime > TapTime) lookMode = LookMode.Charge;
                    if (lookMode == LookMode.Drag)
                    {
                        VirtualInput.CameraX = delta.x;
                        VirtualInput.CameraY = delta.y;
                    }
                    else if (lookMode == LookMode.Charge)
                    {
                        VirtualInput.Shoot = true;
                        VirtualInput.AimPoint = t.position;
                    }
                }
            }
        }
    }

    float UiScale()
    {
        return Mathf.Max(0.6f, Screen.height / 800f);
    }

    void ResetStick()
    {
        stickBase.anchoredPosition = new Vector2(150f, 150f);
        stickKnob.anchoredPosition = Vector2.zero;
    }

    Sprite circleSprite;
    Sprite CircleSprite()
    {
        if (circleSprite != null) return circleSprite;
        int size = 128;
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        for (int y = 0; y < size; y++)
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(size / 2f, size / 2f)) / (size / 2f);
                float a = Mathf.Clamp01((1f - d) * 8f);
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, a));
            }
        tex.Apply();
        circleSprite = Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f));
        return circleSprite;
    }

    GameObject MakeCircle(Transform parent, string name, Vector2 anchor, Vector2 pos, float size, Color color)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.transform.SetParent(parent, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = pos;
        rt.sizeDelta = new Vector2(size, size);
        var img = go.GetComponent<Image>();
        img.sprite = CircleSprite();
        img.color = color;
        img.raycastTarget = false;
        return go;
    }

    void AddLabel(GameObject parent, string text, int fontSize)
    {
        var go = new GameObject("Label", typeof(RectTransform), typeof(Text));
        go.transform.SetParent(parent.transform, false);
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
        var t = go.GetComponent<Text>();
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = TextAnchor.MiddleCenter;
        t.color = Color.white;
        var jpFont = Resources.Load<Font>("NotoSansJP-Regular");
        t.font = jpFont != null ? jpFont : Resources.GetBuiltinResource<Font>("Arial.ttf");
        t.raycastTarget = false;
    }

    void AddButton(string name, string label, Vector2 anchor, Vector2 pos, float size, System.Action<bool> onHold, System.Action onTap)
    {
        var go = MakeCircle(root.transform, name, anchor, pos, size, idleColor);
        AddLabel(go, label, 22);
        buttons.Add(new TouchButton
        {
            rect = go.GetComponent<RectTransform>(),
            image = go.GetComponent<Image>(),
            onHold = onHold,
            onTap = onTap
        });
    }

    // 押している間だけ有効なボタン
    void HoldButton(string name, string label, Vector2 pos, float size, System.Action<bool> onHold)
    {
        AddButton(name, label, new Vector2(1f, 0f), pos, size, onHold, null);
    }

    // 押した瞬間に1回だけ効くボタン
    void TapButton(string name, string label, Vector2 pos, float size, System.Action onTap)
    {
        AddButton(name, label, new Vector2(1f, 0f), pos, size, null, onTap);
    }

    void BuildUI()
    {
        var canvasGo = new GameObject("TouchCanvas", typeof(Canvas), typeof(CanvasScaler));
        canvasGo.transform.SetParent(transform, false);
        var canvas = canvasGo.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 100;
        var scaler = canvasGo.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1280f, 800f);
        scaler.matchWidthOrHeight = 0.5f;

        root = new GameObject("Root", typeof(RectTransform));
        root.transform.SetParent(canvasGo.transform, false);
        var rootRt = root.GetComponent<RectTransform>();
        rootRt.anchorMin = Vector2.zero;
        rootRt.anchorMax = Vector2.one;
        rootRt.offsetMin = Vector2.zero;
        rootRt.offsetMax = Vector2.zero;

        // 左スティック（触れた場所に移動する）
        var baseGo = MakeCircle(root.transform, "StickBase", Vector2.zero, new Vector2(150f, 150f), 200f,
            new Color(0.08f, 0.2f, 0.3f, 0.35f));
        stickBase = baseGo.GetComponent<RectTransform>();
        var knobGo = MakeCircle(baseGo.transform, "StickKnob", new Vector2(0.5f, 0.5f), Vector2.zero, 90f,
            new Color(0.2f, 0.77f, 0.91f, 0.55f));
        stickKnob = knobGo.GetComponent<RectTransform>();

        // 右側ボタン群
        HoldButton("Up", "上昇", new Vector2(-130f, 335f), 115f, delegate (bool held)
        {
            VirtualInput.Vertical = held ? 1f : 0f;
        });
        HoldButton("Down", "下降", new Vector2(-130f, 205f), 115f, delegate (bool held)
        {
            VirtualInput.Vertical = held ? -1f : 0f;
        });
        HoldButton("Boost", "加速", new Vector2(-265f, 215f), 90f, delegate (bool held)
        {
            VirtualInput.Boost = held;
        });
        HoldButton("Barrier", "バリア", new Vector2(-265f, 335f), 90f, delegate (bool held)
        {
            VirtualInput.Barrier = held;
        });
        TapButton("Magnet", "磁場", new Vector2(-385f, 215f), 90f, delegate { VirtualInput.PressMagnet(); });
        TapButton("Hover", "ホバー", new Vector2(-385f, 335f), 90f, delegate { VirtualInput.PressHover(); });
        TapButton("View", "視点", new Vector2(-130f, 460f), 80f, delegate { VirtualInput.PressView(); });
        // 右上の全画面ボタン（テンプレート側）の左隣
        AddButton("HowTo", "説明", new Vector2(1f, 1f), new Vector2(-230f, -50f), 76f, null, delegate { VirtualInput.HowTo = !VirtualInput.HowTo; });
    }
}
