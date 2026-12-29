using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

public static class BuildGameAudit
{
    // Separate product name keeps all test PlayerPrefs outside the game's save slot.
    public static void Run() => Build("LD58-GameAudit", "Builds/GameAudit/Audit.exe", "LD58_GAME_AUDIT");

    public static void ScalesPreview() =>
        Build("LD58-Lantern", "Builds/Lantern/LD58.exe", "LD58_SCALES_PREVIEW");

    public static void BuildLantern()
    {
        Run();
        ScalesPreview();
    }

    public static void SurfaceBuild()
    {
        Run();
        Build("LD58-Courtyard", "Builds/Courtyard/LD58.exe", "LD58_SURFACE_PREVIEW");
    }

    static void Build(string product, string path, string define)
    {
        var original = PlayerSettings.productName;
        try
        {
            PlayerSettings.productName = product;
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                locationPathName = path,
                scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray(),
                target = BuildTarget.StandaloneWindows64,
                extraScriptingDefines = new[] { define }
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
