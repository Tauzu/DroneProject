using UnityEngine;

// タッチUIから書き込まれる仮想入力（S1: 入力の抽象化）
// キーボード入力は各スクリプトが今まで通り読み、ここはタッチ分だけを保持する。
// 押下イベントはフレーム番号で保持し、読み手がそのフレーム内だけ反応する。
public static class VirtualInput
{
    public static float MoveForward;   // -1..1（スティック上下）
    public static float MoveSide;      // -1..1（スティック左右）
    public static float Vertical;      // -1..1（下降/上昇ボタン）
    public static float CameraX;       // カメラ回転（ドラッグのピクセル数、毎フレーム消費）
    public static float CameraY;
    public static bool Boost;
    public static bool Barrier;
    public static bool Shoot;          // 長押し中
    public static Vector2 AimPoint;    // 射撃で狙う画面上の位置

    public static bool TouchMode;      // タッチ操作中（案内文の切り替えに使う）
    public static bool HowTo;          // 操作説明を表示中
    public static bool GameOver;

    static int shootReleasedFrame = -1;
    static int magnetFrame = -1;
    static int hoverFrame = -1;
    static int viewFrame = -1;

    public static void PressShootReleased() { shootReleasedFrame = Time.frameCount; }
    static int shootCanceledFrame = -1;
    public static void PressShootCanceled() { shootCanceledFrame = Time.frameCount; }
    public static void PressMagnet() { magnetFrame = Time.frameCount; }
    public static void PressHover() { hoverFrame = Time.frameCount; }
    public static void PressView() { viewFrame = Time.frameCount; }

    public static bool ShootReleased { get { return shootReleasedFrame == Time.frameCount; } }
    public static bool ShootCanceled { get { return shootCanceledFrame == Time.frameCount; } }   // 撃たずに溜めるのをやめた瞬間
    public static bool MagnetPressed { get { return magnetFrame == Time.frameCount; } }
    public static bool HoverPressed { get { return hoverFrame == Time.frameCount; } }
    public static bool ViewPressed { get { return viewFrame == Time.frameCount; } }
}
