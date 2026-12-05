using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

// Build de Windows 64 bits para uso em linha de comando (-batchmode -executeMethod BuildWindows.BuildWin64).
// Usa as cenas habilitadas em File > Build Profiles / Build Settings (EditorBuildSettings).
// Saída: Builds/Cromaria/Cromaria.exe (pasta Builds/ já está no .gitignore).
public static class BuildWindows
{
    public static void BuildWin64()
    {
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string outputDir = Path.Combine(projectRoot, "Builds", "Cromaria");
        string exePath = Path.Combine(outputDir, "Cromaria.exe");

        string[] scenes = EditorBuildSettings.scenes
            .Where(s => s.enabled)
            .Select(s => s.path)
            .ToArray();

        if (scenes.Length == 0)
        {
            throw new Exception("Nenhuma cena habilitada na lista de build.");
        }

        Directory.CreateDirectory(outputDir);

        var options = new BuildPlayerOptions
        {
            scenes = scenes,
            locationPathName = exePath,
            target = BuildTarget.StandaloneWindows64,
            options = BuildOptions.None
        };

        Debug.Log("[BuildWindows] Cenas: " + string.Join(", ", scenes));
        Debug.Log("[BuildWindows] Saída: " + exePath);

        BuildReport report = BuildPipeline.BuildPlayer(options);
        BuildSummary summary = report.summary;

        if (summary.result != BuildResult.Succeeded)
        {
            throw new Exception("Build falhou: " + summary.result + " (erros: " + summary.totalErrors + ")");
        }

        Debug.Log("[BuildWindows] Build concluído: " + summary.totalSize + " bytes em " + summary.totalTime);
    }
}
