using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;

namespace Game.PreAlpha.Editor
{
    public static class ReleaseBuild
    {
        // Batch mode: -executeMethod Game.PreAlpha.Editor.ReleaseBuild.Run -releasePath <exe>
        public static void Run()
        {
            var args = Environment.GetCommandLineArgs();
            int index = Array.IndexOf(args, "-releasePath");
            if (index < 0 || index + 1 == args.Length)
                throw new ArgumentException("Expected -releasePath <destination.exe>");

            string path = Path.GetFullPath(args[index + 1]);
            string directory = Path.GetDirectoryName(path);
            if (Directory.Exists(directory) && Directory.EnumerateFileSystemEntries(directory).Any())
                throw new IOException("Use an empty output directory: " + directory);

            var scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            if (scenes.Length == 0 || Path.GetFileNameWithoutExtension(scenes[0]) != "MainMenu")
                throw new InvalidOperationException("The startup scene must be MainMenu.");

            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = path,
                target = BuildTarget.StandaloneWindows64,
                options = BuildOptions.None
            });
            var summary = report.summary;
            if (summary.result != BuildResult.Succeeded || (summary.options & BuildOptions.Development) != 0)
                throw new InvalidOperationException("Release build failed: " + summary.result);

            UnityEngine.Debug.Log($"RELEASE_BUILD;{summary.guid};{summary.totalSize};{summary.options};{summary.totalErrors};{summary.totalWarnings}");
        }
    }
}
