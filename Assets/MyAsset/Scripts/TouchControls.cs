using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// スマホ用タッチUI（S2）。シーンを編集せずランタイムで生成する。
// 最初のタッチを検出してから表示するので、PCでは今まで通り何も出ない。
public class TouchControls : MonoBehaviour
{
    static TouchControls instance;
    GameObject root;
    RectTransform stickBase;
    RectTransform stickKnob;
    int stickTouchId = -1;
    int cameraTouchId = -1;
    Vector2 cameraLastPos;
    bool shown;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (instance != null) return;
        var go = new GameObject("TouchControls");
        DontDestroyOnLoad(go);
        instance = go.AddComponent<TouchControls>();
    }

    void Start()
    {
        BuildUI();
        root.SetActive(false);
    }

    void Update()
    {
        if (!shown)
        {
            // 触れていない間は何もしない（PCで毎フレーム全オブジェクトを検索しないため）
            if (Input.touchCount == 0) return;

            // タイトル画面ではタッチUIを出さない（スタートボタンのタップを邪魔しないため）
            bool started = FindObjectOfType<FirstActivate>() == null;
            if (started)
            {
                shown = true;
                root.SetActive(true);
            }
            else
            {
                TryTapToStart();
            }
            return;
        }
        HandleTouches();
    }

    // スタートボタンが表示されている間、画面タップで開始できるようにする
    // （端末によってはuGUIボタンのタッチ判定が効かない場合があるため）
    void TryTapToStart()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            if (Input.GetTouch(i).phase != TouchPhase.Ended) continue;
            var buttonGo = GameObject.Find("TitleCanvas/StartButton");
            if (buttonGo != null && buttonGo.activeInHierarchy)
            {
                var button = buttonGo.GetComponent<Button>();
                if (button != null) button.onClick.Invoke();
            }
        }
    }

    // スティックとカメラドラッグは生タッチで処理する（ボタンはuGUIのイベント）
    void HandleTouches()
    {
        VirtualInput.CameraX = 0f;
        VirtualInput.CameraY = 0f;

        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch t = Input.GetTouch(i);
            if (t.phase == TouchPhase.Began)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject(t.fingerId))
                    continue; // ボタン上のタッチはuGUIに任せる
                if (t.position.x < Screen.width * 0.45f && stickTouchId < 0)
                {
                    stickTouchId = t.fingerId;
                    stickBase.position = t.position;
                }
                else if (cameraTouchId < 0)
                {
                    cameraTouchId = t.fingerId;
                    cameraLastPos = t.position;
                }
            }
            else if (t.phase == TouchPhase.Moved || t.phase == TouchPhase.Stationary)
            {
                if (t.fingerId == stickTouchId)
                {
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
                    VirtualInput.CameraX = delta.x * 0.12f;
                    VirtualInput.CameraY = delta.y * 0.12f;
                }
            }
            else if (t.phase == TouchPhase.Ended || t.phase == TouchPhase.Canceled)
            {
                if (t.fingerId == stickTouchId)
                {
                    stickTouchId = -1;
                    VirtualInput.MoveSide = 0f;
                    VirtualInput.MoveForward = 0f;
                    ResetStick();
                }
                if (t.fingerId == cameraTouchId) cameraTouchId = -1;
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

    // 押している間だけ有効なボタン
    void HoldButton(string name, string label, Vector2 pos, float size, System.Action<bool> onHold)
    {
        var go = MakeCircle(root.transform, name, new Vector2(1f, 0f), pos, size,
            new Color(0.08f, 0.2f, 0.3f, 0.45f));
        AddLabel(go, label, 22);
        var trigger = go.AddComponent<EventTrigger>();
        var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        down.callback.AddListener(delegate { onHold(true); });
        trigger.triggers.Add(down);
        var up = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
        up.callback.AddListener(delegate { onHold(false); });
        trigger.triggers.Add(up);
    }

    // 押した瞬間に1回だけ効くボタン
    void TapButton(string name, string label, Vector2 pos, float size, System.Action onTap)
    {
        var go = MakeCircle(root.transform, name, new Vector2(1f, 0f), pos, size,
            new Color(0.08f, 0.2f, 0.3f, 0.45f));
        AddLabel(go, label, 20);
        var trigger = go.AddComponent<EventTrigger>();
        var down = new EventTrigger.Entry { eventID = EventTriggerType.PointerDown };
        down.callback.AddListener(delegate { onTap(); });
        trigger.triggers.Add(down);
    }

    void BuildUI()
    {
        var canvasGo = new GameObject("TouchCanvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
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
        baseGo.GetComponent<Image>().raycastTarget = false;
        stickBase = baseGo.GetComponent<RectTransform>();
        var knobGo = MakeCircle(baseGo.transform, "StickKnob", new Vector2(0.5f, 0.5f), Vector2.zero, 90f,
            new Color(0.2f, 0.77f, 0.91f, 0.55f));
        knobGo.GetComponent<Image>().raycastTarget = false;
        stickKnob = knobGo.GetComponent<RectTransform>();

        // 右側ボタン群
        HoldButton("Shoot", "射撃", new Vector2(-130f, 150f), 150f, delegate (bool held)
        {
            VirtualInput.Shoot = held;
            if (!held) VirtualInput.PressShootReleased();
        });
        HoldButton("Up", "上昇", new Vector2(-280f, 240f), 100f, delegate (bool held)
        {
            VirtualInput.Vertical = held ? 1f : 0f;
        });
        HoldButton("Down", "下降", new Vector2(-280f, 110f), 100f, delegate (bool held)
        {
            VirtualInput.Vertical = held ? -1f : 0f;
        });
        HoldButton("Boost", "加速", new Vector2(-130f, 320f), 90f, delegate (bool held)
        {
            VirtualInput.Boost = held;
        });
        HoldButton("Barrier", "障壁", new Vector2(-280f, 370f), 90f, delegate (bool held)
        {
            VirtualInput.Barrier = held;
        });
        TapButton("Magnet", "磁場", new Vector2(-420f, 150f), 90f, delegate { VirtualInput.PressMagnet(); });
        TapButton("Hover", "滞空", new Vector2(-420f, 270f), 90f, delegate { VirtualInput.PressHover(); });
        TapButton("View", "視点", new Vector2(-90f, 460f), 80f, delegate { VirtualInput.PressView(); });
    }
}
