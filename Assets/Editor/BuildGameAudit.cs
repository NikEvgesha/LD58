using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildGameAudit
{
    // Separate product name keeps all test PlayerPrefs outside the game's save slot.
    public static void Run()
    {
        var original = PlayerSettings.productName;
        try
        {
            PlayerSettings.productName = "LD58-GameAudit";
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                locationPathName = "Builds/GameAudit/Audit.exe",
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                target = BuildTarget.StandaloneWindows64,
                extraScriptingDefines = new[] { "LD58_GAME_AUDIT" }
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new Exception("Audit player build failed: " + report.summary.result);
        }
        finally
        {
            PlayerSettings.productName = original;
            AssetDatabase.SaveAssets();
        }
    }
}
