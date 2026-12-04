using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Сборка Windows-версии: меню -> Tools -> Build Windows.
public static class BuildGame
{
    [MenuItem("Tools/Build Windows")]
    public static void Run()
    {
        PlayerSettings.productName = "Книга пути";
        PlayerSettings.companyName = "Dartorr";
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;

        var options = new BuildPlayerOptions
        {
            scenes = new[]
            {
                "Assets/Scenes/MainMenu.unity",
                "Assets/Scenes/Level_01.unity",
                "Assets/Scenes/Level_02.unity"
            },
            locationPathName = "Build/KnigaPuti.exe",
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        var report = BuildPipeline.BuildPlayer(options);
        var summary = report.summary;

        Debug.Log("BUILD " + summary.result + " size=" + (summary.totalSize / (1024 * 1024)) + "MB errors=" + summary.totalErrors);
    }
}
