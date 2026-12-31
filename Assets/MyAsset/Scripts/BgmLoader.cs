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
    /// 曲を流す。まだ準備中なら今の曲を続け、終わりしだい切り替える（無音の時間を作らない）。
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

        // 再生できる形への変換に数秒かかるので、終わるまで待つ（待つ間はUpdateから呼ばれ続ける）
        if (clip.loadState == AudioDataLoadState.Unloaded) clip.LoadAudioData();
        if (clip.loadState == AudioDataLoadState.Unloaded || clip.loadState == AudioDataLoadState.Loading) return;

        // やり直しで音源が消えた場合と、ゲームオーバーで止めた場合は流さない
        if (pendingSource != null && !VirtualInput.GameOver)
        {
            pendingSource.clip = clip;
            pendingSource.Play();
        }
        Cancel();
    }

    void Update()
    {
        if (pendingName != null) TryPlayPending();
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

            // 最初のミッションの曲は、タイトルの間に準備まで済ませておく
            AudioClip clip;
            if (name == Names[0] && clips.TryGetValue(name, out clip)) clip.LoadAudioData();
        }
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
        // unityroom向けのビルドでは、曲が本体に入っている
        var embedded = Resources.Load<AudioClip>(Folder + "/" + name);
        if (embedded != null)
        {
            clips[name] = embedded;
            yield break;
        }

        string url = Application.streamingAssetsPath + "/" + Folder + "/" + name.ToLowerInvariant() + ".bundle";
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
