using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if !UNITY_EDITOR
using UnityEngine.Networking;
#endif

/// <summary>
/// ミッション用BGMを、起動後に裏で読み込む。
/// 最初の読み込みを軽くするため、曲は本体に含めず StreamingAssets/bgm に置く（ビルド時に BgmBundleBuilder が作る）。
/// 曲を増やすときは Names と、各ミッションの missionBGMName に同じ名前（Soundsフォルダのファイル名）を書く。
/// </summary>
public class BgmLoader : MonoBehaviour
{
    public const string Folder = "bgm";
    public const string SoundsPath = "Assets/MyAsset/Sounds/";
    public static readonly string[] Names = { "Sky_High", "Rage_Out_of_Control_Area03" };

    static readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
    static string pendingName;
    static AudioSource pendingSource;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        var go = new GameObject("BgmLoader");
        DontDestroyOnLoad(go);
        go.AddComponent<BgmLoader>();
    }

    /// <summary>
    /// 曲を流す。まだ読み込み中なら今の曲を続け、終わりしだい切り替える。
    /// </summary>
    public static void Play(string name, AudioSource source)
    {
        pendingName = name;
        pendingSource = source;
        TryPlayPending();
    }

    public static void Cancel()
    {
        pendingName = null;
        pendingSource = null;
    }

    static void TryPlayPending()
    {
        AudioClip clip;
        if (pendingName == null || !clips.TryGetValue(pendingName, out clip)) return;

        // やり直しで音源が消えた場合と、ゲームオーバーで止めた場合は流さない
        if (pendingSource != null && !VirtualInput.GameOver)
        {
            pendingSource.clip = clip;
            pendingSource.Play();
        }
        Cancel();
    }

    IEnumerator Start()
    {
        foreach (string name in Names)
        {
            for (int attempt = 0; attempt < 3 && !clips.ContainsKey(name); attempt++)
            {
                if (attempt > 0) yield return new WaitForSecondsRealtime(5f);
                yield return Load(name);
            }
            TryPlayPending();
        }
        Destroy(gameObject);
    }

#if UNITY_EDITOR
    IEnumerator Load(string name)
    {
        var clip = UnityEditor.AssetDatabase.LoadAssetAtPath<AudioClip>(SoundsPath + name + ".mp3");
        if (clip != null) clips[name] = clip;
        yield break;
    }
#else
    IEnumerator Load(string name)
    {
        string url = Application.streamingAssetsPath + "/" + Folder + "/" + name.ToLowerInvariant();
        if (!url.Contains("://")) url = new System.Uri(url).AbsoluteUri;

        using (UnityWebRequest request = UnityWebRequestAssetBundle.GetAssetBundle(url))
        {
            yield return request.SendWebRequest();
            if (request.result != UnityWebRequest.Result.Success)
            {
                Debug.LogWarning("BGMを読み込めませんでした: " + name + " " + request.error);
                yield break;
            }

            // 再生中も中身を参照するので、バンドルは閉じない
            AssetBundle bundle = DownloadHandlerAssetBundle.GetContent(request);
            if (bundle == null) yield break;
            AssetBundleRequest load = bundle.LoadAllAssetsAsync<AudioClip>();
            yield return load;
            if (load.allAssets.Length > 0) clips[name] = (AudioClip)load.allAssets[0];
            else bundle.Unload(true);
        }
    }
#endif
}
