using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 昼の空・かすみ・日差しの色をまとめる。空の下半分を地平線のかすみの色にして、町の端をなじませる。
/// 色を変えるだけなので、描画の負荷は変わらない。夜の色はMission5が決め、終わるとここで決めた昼に戻す。
/// </summary>
public static class Atmosphere
{
    static Material sky;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        Apply();
        SceneManager.sceneLoaded += (scene, mode) => Apply();
    }

    static void Apply()
    {
        if (sky == null)
        {
            sky = new Material(RenderSettings.skybox);
            sky.SetColor("_GroundColor", new Color(0.5f, 0.66f, 0.8f));
            sky.SetColor("_SkyTint", new Color(0.4f, 0.5f, 0.6f));
            sky.SetFloat("_AtmosphereThickness", 0.7f);
            sky.SetFloat("_Exposure", 1.4f);
        }
        RenderSettings.skybox = sky;

        RenderSettings.fogColor = new Color(0.66f, 0.8f, 0.92f);
        RenderSettings.fogStartDistance = 120f;
        RenderSettings.fogEndDistance = 500f;

        Light sun = RenderSettings.sun;
        if (sun == null) return;
        sun.color = new Color(1f, 0.95f, 0.86f);
        sun.intensity = 1.15f;
        sun.shadowStrength = 0.75f;
    }
}
