using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

/// <summary>
/// ビルドの直前に、ミッション用BGMを1曲ずつ別ファイルにして StreamingAssets/bgm に置く。
/// 圧縮形式と音質は、各曲のインポート設定がそのまま使われる。
/// </summary>
public class BgmBundleBuilder : IPreprocessBuildWithReport, IPostprocessBuildWithReport
{
    const string OutputDir = "Assets/StreamingAssets/" + BgmLoader.Folder;
    const string WorkDir = "Temp/BgmBundles";

    public int callbackOrder { get { return 0; } }

    public void OnPreprocessBuild(BuildReport report)
    {
        var builds = new AssetBundleBuild[BgmLoader.Names.Length];
        for (int i = 0; i < builds.Length; i++)
        {
            builds[i].assetBundleName = BgmLoader.Names[i].ToLowerInvariant();
            builds[i].assetNames = new[] { BgmLoader.SoundsPath + BgmLoader.Names[i] + ".mp3" };
        }

        Directory.CreateDirectory(WorkDir);
        var manifest = BuildPipeline.BuildAssetBundles(WorkDir, builds,
            BuildAssetBundleOptions.ChunkBasedCompression | BuildAssetBundleOptions.StrictMode, report.summary.platform);
        if (manifest == null) throw new BuildFailedException("BGMのファイルを作れませんでした");

        Directory.CreateDirectory(OutputDir);
        foreach (var build in builds)
            File.Copy(WorkDir + "/" + build.assetBundleName, OutputDir + "/" + build.assetBundleName, true);
    }

    public void OnPostprocessBuild(BuildReport report)
    {
        // ここで作ったものだけを片付ける（.gitignore でも除外している）
        FileUtil.DeleteFileOrDirectory(OutputDir);
        FileUtil.DeleteFileOrDirectory(OutputDir + ".meta");
    }
}
