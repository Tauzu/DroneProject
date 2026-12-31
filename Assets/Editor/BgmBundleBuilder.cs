using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

/// <summary>
/// ミッション用BGMを1曲ずつ別ファイルにして StreamingAssets/bgm に置き、そのあと本体をビルドする。
/// 圧縮形式と音質は、各曲のインポート設定がそのまま使われる。
/// Unityはビルドの途中で別ファイルを作れないため、必ず本体のビルドより先に行う。
/// </summary>
public class BgmBundleBuilder : IPreprocessBuildWithReport
{
    const string OutputDir = "Assets/StreamingAssets/" + BgmLoader.Folder;
    const string WorkDir = "Library/BgmBundles";
    const string EmbedDir = "Assets/MyAsset/Resources/" + BgmLoader.Folder;

    static bool embedBgm;

    public int callbackOrder { get { return 0; } }

    // エディタの Build ボタンから作るとき
    [InitializeOnLoadMethod]
    static void RegisterBuildButton()
    {
        BuildPlayerWindow.RegisterBuildPlayerHandler(options =>
        {
            try
            {
                CreateBundles(options.target);
                BuildPlayerWindow.DefaultBuildMethods.BuildPlayer(options);
            }
            finally { DeleteBundles(); }
        });
    }

    // GitHub Actions から作るとき（webgl-build.yml の buildMethod）
    public static void BuildFromCommandLine()
    {
        Build();
    }

    // unityroom向け。Buildフォルダの4ファイルしか置けないので、曲も本体に入れる
    public static void BuildForUnityroom()
    {
        embedBgm = true;
        PlayerSettings.WebGL.nameFilesAsHashes = false;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = false;
        Build();
    }

    static void Build()
    {
        int exitCode = 1;
        try
        {
            string version = GetArgument("-buildVersion");
            if (!string.IsNullOrEmpty(version) && version != "none") PlayerSettings.bundleVersion = version;

            BuildTarget target = EditorUserBuildSettings.activeBuildTarget;
            if (embedBgm) CopyIntoResources();
            else CreateBundles(target);
            BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                locationPathName = GetArgument("-customBuildPath"),
                target = target,
                targetGroup = BuildPipeline.GetBuildTargetGroup(target)
            });
            Debug.Log("ビルド結果: " + report.summary.result + " " + report.summary.totalSize + " bytes");
            if (report.summary.result == BuildResult.Succeeded) exitCode = 0;
        }
        catch (Exception e) { Debug.LogException(e); }
        finally { DeleteBundles(); }
        EditorApplication.Exit(exitCode);
    }

    // 上の2つ以外の方法で作ると曲が入らないので、気づけるように止める
    public void OnPreprocessBuild(BuildReport report)
    {
        if (embedBgm) return;
        foreach (string name in BgmLoader.Names)
            if (!File.Exists(OutputDir + "/" + name.ToLowerInvariant() + ".bundle"))
                throw new BuildFailedException("BGMのファイルがありません: " + name + "（BgmBundleBuilder を参照）");
    }

    static void CopyIntoResources()
    {
        Directory.CreateDirectory(EmbedDir);
        AssetDatabase.Refresh();
        foreach (string name in BgmLoader.Names)
            if (!AssetDatabase.CopyAsset(BgmLoader.SoundsPath + name + ".mp3", EmbedDir + "/" + name + ".mp3"))
                throw new BuildFailedException("BGMを本体に入れられませんでした: " + name);
    }

    static void CreateBundles(BuildTarget target)
    {
        AssetBundleBuild[] builds = BgmLoader.Names.Select(name => new AssetBundleBuild
        {
            assetBundleName = name.ToLowerInvariant() + ".bundle",
            assetNames = new[] { BgmLoader.SoundsPath + name + ".mp3" }
        }).ToArray();

        string workDir = WorkDir + "/" + target;
        Directory.CreateDirectory(workDir);
        var manifest = BuildPipeline.BuildAssetBundles(workDir, builds,
            BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.StrictMode, target);
        if (manifest == null) throw new BuildFailedException("BGMのファイルを作れませんでした");

        Directory.CreateDirectory(OutputDir);
        foreach (AssetBundleBuild build in builds)
            File.Copy(workDir + "/" + build.assetBundleName, OutputDir + "/" + build.assetBundleName, true);
        AssetDatabase.Refresh();
    }

    // ここで作ったものだけを片付ける（.gitignore でも除外している）
    static void DeleteBundles()
    {
        FileUtil.DeleteFileOrDirectory(OutputDir);
        FileUtil.DeleteFileOrDirectory(OutputDir + ".meta");
        FileUtil.DeleteFileOrDirectory(EmbedDir);
        FileUtil.DeleteFileOrDirectory(EmbedDir + ".meta");
        AssetDatabase.Refresh();
    }

    static string GetArgument(string name)
    {
        string[] args = Environment.GetCommandLineArgs();
        int i = Array.IndexOf(args, name);
        return i >= 0 && i + 1 < args.Length ? args[i + 1] : null;
    }
}
