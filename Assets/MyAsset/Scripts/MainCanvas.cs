using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MainCanvas : MonoBehaviour
{
    public GameObject mainUI;
    public GameObject howToUI;
    Canvas mainCanvas;

    // Start is called before the first frame update
    void Start()
    {
        mainCanvas = mainUI.GetComponent<Canvas>();
        UiTheme.StyleHud(mainUI.transform, howToUI.transform);
        if (!VirtualInput.TouchMode)
        {
            howToUI.GetComponentInChildren<Text>(true).text = UiTheme.HighlightKeys(
                "[WASD]:移動\n   2回押して長押し:加速\n[Space]:上昇\n   2回押し:ホバリング\n[Shift]:下降\n   2回押し:ホバリング終了\n[E]:磁場発生\n   長押し:周囲破壊(※使用中制御不能)\n[左クリック]長押しして離す:射撃\n   マウスの位置に発射\n[右クリック]:視点切替\n   ドラッグ:カメラ操作\nホイール:ズーム");
            mainUI.transform.Find("HowToKey").GetComponent<Text>().text = "[H]:操作説明";
            return;
        }

        // タッチ操作ではキーボードの説明の代わりに、画面のボタンの説明を出す
        howToUI.GetComponentInChildren<Text>(true).text = UiTheme.HighlightKeys(
            "左下のスティック:移動\nほかの場所をドラッグ:カメラ操作\nタップ:その場所に射撃\n長押しして離す:強い射撃\n\n[上昇][下降]:高度を変える\n[ホバー]:ホバリング切替\n[加速]:加速\n[磁場]:磁場発生\n[バリア]:周囲破壊(※使用中制御不能)\n[視点]:視点切替");
        Transform howToKey = mainUI.transform.Find("HowToKey");
        if (howToKey != null) howToKey.gameObject.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        // 全画面ではEscがブラウザに使われる（全画面の終了）ため、Hでも開閉できる
        if (Input.GetKeyDown(KeyCode.H) || Input.GetKeyDown(KeyCode.Escape)) VirtualInput.HowTo = !VirtualInput.HowTo;
        bool howTo = VirtualInput.HowTo;
        // 表示だけを消す。オブジェクトごと無効にすると、説明を開いたまま次のミッションに進んだとき、
        // ミッション側が指示文の欄を見つけられず止まる
        mainCanvas.enabled = !howTo;
        howToUI.SetActive(howTo);
    }
}
