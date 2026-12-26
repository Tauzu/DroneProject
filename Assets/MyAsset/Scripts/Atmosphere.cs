using System.Globalization;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// 昼の空・かすみ・日差しの色をまとめる。空の下半分を地平線のかすみの色にして、町の端をなじませる。
/// 色を変えるだけなので、描画の負荷は変わらない。夜の色はMission5が決める。
/// </summary>
public class Atmosphere : MonoBehaviour
{
    static Material sky;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        var go = new GameObject("Atmosphere");
        DontDestroyOnLoad(go);
        go.AddComponent<Atmosphere>();
        Apply();
        SceneManager.sceneLoaded += (scene, mode) => Apply();
    }

    static void Apply()
    {
        if (sky == null) sky = new Material(RenderSettings.skybox);
        RenderSettings.skybox = sky;
        Set(new float[] { 0.62f, 0.75f, 0.84f, 0.45f, 0.5f, 0.55f, 0.85f, 1.3f, 0.7f, 0.82f, 0.9f, 90f, 420f, 1f, 0.94f, 0.82f, 1.1f, 0.8f });
    }

    // 試作用: ブラウザから色を変えて見比べる
    void Tune(string values)
    {
        string[] parts = values.Split(' ');
        var v = new float[parts.Length];
        for (int i = 0; i < v.Length; i++) v[i] = float.Parse(parts[i], CultureInfo.InvariantCulture);
        Set(v);
    }

    static void Set(float[] v)
    {
        sky.SetColor("_GroundColor", new Color(v[0], v[1], v[2]));
        sky.SetColor("_SkyTint", new Color(v[3], v[4], v[5]));
        sky.SetFloat("_AtmosphereThickness", v[6]);
        sky.SetFloat("_Exposure", v[7]);
        RenderSettings.fogColor = new Color(v[8], v[9], v[10]);
        RenderSettings.fogStartDistance = v[11];
        RenderSettings.fogEndDistance = v[12];
        Light sun = RenderSettings.sun;
        if (sun == null) return;
        sun.color = new Color(v[13], v[14], v[15]);
        sun.intensity = v[16];
        sun.shadowStrength = v[17];
    }
}
