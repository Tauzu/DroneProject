using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// 画面のデザインを1か所にまとめる（紺の半透明パネル・シアン・白。読み込み画面と同じ配色）。
/// 既存のUIに起動時に当てるだけなので、シーンやプレハブの配置は変えない。
/// 角丸の画像は1枚を全パネルで共有する。
/// </summary>
public static class UiTheme
{
    public static readonly Color Panel = new Color(0.04f, 0.1f, 0.17f, 0.78f);
    public static readonly Color Accent = new Color(0.22f, 0.77f, 0.91f, 1f);
    public static readonly Color Ink = new Color(0.03f, 0.09f, 0.15f, 1f);
    static readonly Color Danger = new Color(1f, 0.36f, 0.36f, 1f);
    static readonly Color Special = new Color(0.95f, 0.45f, 1f, 1f);
    const string AccentTag = "<color=#38C5E8>";

    static Sprite roundedSprite;
    static Font font;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        StyleScene(SceneManager.GetActiveScene());
        SceneManager.sceneLoaded += (scene, mode) => StyleScene(scene);
    }

    // タイトルとゲームオーバー（ゲームオーバーは最初は非表示なので、親からたどる）
    static void StyleScene(Scene scene)
    {
        foreach (GameObject go in scene.GetRootGameObjects())
        {
            if (go.name == "Title") StyleTitle(go.transform.Find("TitleCanvas"));
            else if (go.name == "GameOver") StyleGameOver(go.transform.Find("GOCanvas"));
        }
    }

    static void StyleTitle(Transform canvas)
    {
        if (canvas == null) return;
        // 背景を少し暗くし、次に押すスタートボタンだけを明るく見せる
        AddDim(canvas, 0.45f);
        Text title = canvas.Find("TitleText").GetComponent<Text>();
        Label(title, 72, Color.white, TextAnchor.MiddleCenter);
        title.text = "<b>DRO" + AccentTag + "THY</color></b>";
        Place(title.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 50f), new Vector2(600f, 100f));
        Text subtitle = Object.Instantiate(title, canvas);
        subtitle.name = "Subtitle";
        Label(subtitle, 16, Color.white, TextAnchor.MiddleCenter);
        subtitle.text = "DRONE SIMULATOR";
        Place(subtitle.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, -8f), new Vector2(600f, 30f));
        StyleButton(canvas.Find("StartButton"), "スタート");
    }

    static void StyleGameOver(Transform canvas)
    {
        if (canvas == null) return;
        AddDim(canvas, 0.55f);
        Text over = canvas.Find("OverText").GetComponent<Text>();
        Label(over, 60, Color.white, TextAnchor.MiddleCenter);
        over.text = "<b>GAME <color=#FF6B6B>OVER</color></b>";
        Place(over.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 30f), new Vector2(600f, 100f));
        StyleButton(canvas.Find("RetrytButton"), "もう一度");
    }

    /// <summary>プレイ中の表示（指示文・高度と速度・操作説明）</summary>
    public static void StyleHud(Transform main, Transform howTo)
    {
        Transform window = main.Find("MessageWindow");
        PanelImage(window.GetComponent<Image>());
        Place((RectTransform)window, new Vector2(0f, 1f), new Vector2(12f, -54f), new Vector2(250f, 84f), new Vector2(0f, 1f));
        AddAccentBar(window);
        Text message = window.Find("MessageText").GetComponent<Text>();
        Label(message, 14, Color.white, TextAnchor.MiddleLeft);
        Stretch(message.rectTransform, 20f, 6f, 8f, 6f);

        // 高度と速度は、背景に埋もれないよう1枚のパネルに載せる
        Text names = main.Find("StatusBaseText").GetComponent<Text>();
        Text values = names.transform.Find("StatusText").GetComponent<Text>();
        RectTransform panel = AddPanel(main, "StatusPanel", names.transform.GetSiblingIndex());
        Place(panel, new Vector2(1f, 0f), new Vector2(-12f, 12f), new Vector2(170f, 54f), new Vector2(1f, 0f));
        names.transform.SetParent(panel, false);
        values.transform.SetParent(panel, false);
        Label(names, 14, Accent, TextAnchor.MiddleLeft);
        names.text = "高度\n速度";
        Stretch(names.rectTransform, 14f, 4f, 14f, 4f);
        Label(values, 14, Color.white, TextAnchor.MiddleRight);
        Stretch(values.rectTransform, 14f, 4f, 14f, 4f);

        Text howToKey = main.Find("HowToKey").GetComponent<Text>();
        Label(howToKey, 12, Color.white, TextAnchor.LowerLeft);
        Place(howToKey.rectTransform, Vector2.zero, new Vector2(14f, 10f), new Vector2(200f, 24f), Vector2.zero);

        Transform howToWindow = howTo.Find("HowToWindow");
        Image howToImage = howToWindow.GetComponent<Image>();
        PanelImage(howToImage);
        howToImage.color = new Color(Panel.r, Panel.g, Panel.b, 0.92f);
        Text howToText = howToWindow.Find("HowToText").GetComponent<Text>();
        Label(howToText, 14, Color.white, TextAnchor.MiddleLeft);
        Stretch(howToText.rectTransform, 28f, 12f, 20f, 12f);
    }

    /// <summary>[Space] のような操作の名前だけを色で目立たせる</summary>
    public static string HighlightKeys(string text)
    {
        return Regex.Replace(text, @"\[[^\]]+\]", "<b>" + AccentTag + "$0</color></b>");
    }

    /// <summary>射撃のチャージ。視線を動かさずに見えるよう、ドローンの少し下に横向きで出す</summary>
    public static void StyleCharge(Slider slider)
    {
        StyleBar(slider);
        Place((RectTransform)slider.transform, new Vector2(0.5f, 0.5f), new Vector2(0f, -62f), new Vector2(150f, 10f));
    }

    /// <summary>チャージの色。満タンで赤、強化弾の間は紫</summary>
    public static Color ChargeColor(float charge, bool special)
    {
        if (special) return Special;
        return charge >= 1f ? Danger : Accent;
    }

    /// <summary>ドラゴンの体力。左上の指示文と重ならないよう、画面の上端に出す</summary>
    public static void StyleBossHp(Slider slider)
    {
        StyleBar(slider);
        slider.fillRect.GetComponent<Image>().color = Danger;
        Place((RectTransform)slider.transform, new Vector2(0.5f, 1f), new Vector2(0f, -36f), new Vector2(260f, 12f));

        var go = new GameObject("BossName", typeof(RectTransform), typeof(Text));
        go.layer = slider.gameObject.layer;
        go.transform.SetParent(slider.transform, false);
        Text label = go.GetComponent<Text>();
        Label(label, 14, Color.white, TextAnchor.LowerCenter);
        label.text = "<b>DRAGON</b>";
        Place(label.rectTransform, new Vector2(0.5f, 1f), new Vector2(0f, 1f), new Vector2(260f, 20f), new Vector2(0.5f, 0f));
        var shadow = go.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0.05f, 0.1f, 0.7f);
    }

    /// <summary>左上のスコア</summary>
    public static void StyleScore(Text score)
    {
        RectTransform panel = AddPanel(score.transform.parent, "ScorePanel", score.transform.GetSiblingIndex());
        Place(panel, new Vector2(0f, 1f), new Vector2(12f, -12f), new Vector2(150f, 34f), new Vector2(0f, 1f));
        score.transform.SetParent(panel, false);
        Label(score, 16, Color.white, TextAnchor.MiddleLeft);
        Stretch(score.rectTransform, 14f, 2f, 10f, 2f);
    }

    /// <summary>建物が壊れたときの警告。ボタン・操作説明・クリアの文字と重ならないよう、下の中央に出す。表示を切り替える背景を返す</summary>
    public static Image StyleWarning(Text warning)
    {
        RectTransform panel = AddPanel(warning.transform.parent, "WarningPanel", warning.transform.GetSiblingIndex());
        Place(panel, new Vector2(0.5f, 0f), new Vector2(0f, 10f), new Vector2(190f, 46f), new Vector2(0.5f, 0f));
        warning.transform.SetParent(panel, false);
        Label(warning, 14, new Color(1f, 0.62f, 0.62f, 1f), TextAnchor.MiddleCenter);
        Stretch(warning.rectTransform, 8f, 4f, 8f, 4f);
        return panel.GetComponent<Image>();
    }

    public static string ScoreLabel(int score)
    {
        return AccentTag + "SCORE</color>  " + score;
    }

    /// <summary>ミッションクリアの文字</summary>
    public static void StyleClear(Text clear)
    {
        // 画面の大きさに合わせて拡大縮小する
        var scaler = clear.GetComponentInParent<CanvasScaler>();
        if (scaler != null)
        {
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(800f, 600f);
        }
        Label(clear, 52, Color.white, TextAnchor.MiddleCenter);
        Place(clear.rectTransform, new Vector2(0.5f, 0.5f), new Vector2(0f, 95f), new Vector2(700f, 90f));
        var shadow = clear.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0.05f, 0.1f, 0.7f);
        shadow.effectDistance = new Vector2(2f, -2f);
    }

    public static string ClearLabel(int length)
    {
        const string first = "MISSION ", second = "CLEAR!";
        if (length <= first.Length) return "<b>" + first.Substring(0, length) + "</b>";
        return "<b>" + first + AccentTag + second.Substring(0, Mathf.Min(length - first.Length, second.Length)) + "</color></b>";
    }
    public const int ClearLength = 14;

    // ---- 部品 ----

    static void StyleButton(Transform button, string label)
    {
        var image = button.GetComponent<Image>();
        PanelImage(image);
        image.color = Accent;
        ((RectTransform)button).sizeDelta = new Vector2(220f, 50f);
        Text text = button.GetComponentInChildren<Text>(true);
        Label(text, 20, Ink, TextAnchor.MiddleCenter);
        text.fontStyle = FontStyle.Bold;
        text.text = label;
    }

    static void Label(Text text, int size, Color color, TextAnchor anchor)
    {
        if (font == null) font = Resources.Load<Font>("NotoSansJP-Regular");
        if (font != null) text.font = font;
        text.fontSize = size;
        text.color = color;
        text.alignment = anchor;
        text.lineSpacing = 1f;
        text.supportRichText = true;
        text.horizontalOverflow = HorizontalWrapMode.Overflow;
        text.verticalOverflow = VerticalWrapMode.Overflow;
        text.raycastTarget = false;
        foreach (Shadow effect in text.GetComponents<Shadow>()) effect.enabled = false;
    }

    static void StyleBar(Slider slider)
    {
        slider.interactable = false;
        slider.transition = Selectable.Transition.None;
        slider.direction = Slider.Direction.LeftToRight;

        var back = slider.transform.Find("Background").GetComponent<Image>();
        PanelImage(back);
        back.raycastTarget = false;
        Stretch(back.rectTransform, 0f, 0f, 0f, 0f);

        Stretch((RectTransform)slider.fillRect.parent, 2f, 2f, 2f, 2f);
        var fill = slider.fillRect.GetComponent<Image>();
        PanelImage(fill);
        fill.color = Accent;
        fill.raycastTarget = false;
        slider.fillRect.offsetMin = Vector2.zero;
        slider.fillRect.offsetMax = Vector2.zero;
    }

    static void PanelImage(Image image)
    {
        image.sprite = RoundedSprite();
        image.type = Image.Type.Sliced;
        image.color = Panel;
    }

    static RectTransform AddPanel(Transform parent, string name, int siblingIndex)
    {
        var go = new GameObject(name, typeof(RectTransform), typeof(Image));
        go.layer = parent.gameObject.layer;
        go.transform.SetParent(parent, false);
        go.transform.SetSiblingIndex(siblingIndex);
        var image = go.GetComponent<Image>();
        PanelImage(image);
        image.raycastTarget = false;
        return (RectTransform)go.transform;
    }

    static void AddDim(Transform canvas, float alpha)
    {
        RectTransform dim = AddPanel(canvas, "Dim", 0);
        var image = dim.GetComponent<Image>();
        image.sprite = null;
        image.color = new Color(Ink.r, Ink.g, Ink.b, alpha);
        Stretch(dim, 0f, 0f, 0f, 0f);
    }

    static void AddAccentBar(Transform panel)
    {
        RectTransform bar = AddPanel(panel, "Accent", 0);
        bar.GetComponent<Image>().sprite = null;
        bar.GetComponent<Image>().color = Accent;
        bar.anchorMin = new Vector2(0f, 0.18f);
        bar.anchorMax = new Vector2(0f, 0.82f);
        bar.pivot = new Vector2(0f, 0.5f);
        bar.anchoredPosition = new Vector2(8f, 0f);
        bar.sizeDelta = new Vector2(3f, 0f);
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size)
    {
        Place(rt, anchor, position, size, new Vector2(0.5f, 0.5f));
    }

    static void Place(RectTransform rt, Vector2 anchor, Vector2 position, Vector2 size, Vector2 pivot)
    {
        rt.anchorMin = anchor;
        rt.anchorMax = anchor;
        rt.pivot = pivot;
        rt.anchoredPosition = position;
        rt.sizeDelta = size;
    }

    static void Stretch(RectTransform rt, float left, float top, float right, float bottom)
    {
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = new Vector2(left, bottom);
        rt.offsetMax = new Vector2(-right, -top);
    }

    static Sprite RoundedSprite()
    {
        if (roundedSprite != null) return roundedSprite;
        const int size = 48;
        const float radius = 20f;
        var texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float px = x + 0.5f, py = y + 0.5f;
                float dx = px - Mathf.Clamp(px, radius, size - radius);
                float dy = py - Mathf.Clamp(py, radius, size - radius);
                float alpha = Mathf.Clamp01(radius - Mathf.Sqrt(dx * dx + dy * dy) + 0.5f);
                pixels[y * size + x] = new Color32(255, 255, 255, (byte)(alpha * 255f));
            }
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        // 200ppuにして、角の丸みを画面上で約10に収める
        roundedSprite = Sprite.Create(texture, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 200f, 0,
            SpriteMeshType.FullRect, Vector4.one * 22f);
        return roundedSprite;
    }
}
