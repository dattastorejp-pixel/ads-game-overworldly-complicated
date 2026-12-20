#if UNITY_EDITOR
using System;
using System.IO;
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Overworldly.EditorTools
{
    /// <summary>
    /// GameCI entry point. Generates and validates the prototype scene, then builds
    /// an unsigned development APK from the enabled Editor Build Settings scenes.
    /// </summary>
    public static class BridgeRunCIBuilder
    {
        private const string PrototypeScenePath = "Assets/_Project/Scenes/BridgeRun_Prototype.unity";
        private const string OutputPath = "build/Overworldly-Android.apk";

        public static void BuildAndroid()
        {
            try
            {
                if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.Android)
                    throw new InvalidOperationException(
                        "The CI Editor must be launched with the Android build target. " +
                        "Configure GameCI targetPlatform: Android.");

                // The project is generated from the Universal 3D template, but this
                // repository intentionally does not commit fabricated Unity project
                // settings or package lock files.
                BridgeRunPrototypeBuilder.BuildForAutomation();

                if (!BridgeRunPrototypeValidator.ValidateForCI())
                    throw new InvalidOperationException("Bridge Run prototype scene validation reported one or more errors.");

                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                if (!File.Exists(PrototypeScenePath))
                    throw new FileNotFoundException(
                        "Prototype scene generation did not produce the expected scene.",
                        PrototypeScenePath);

                List<string> enabledScenes = new List<string>();
                EditorBuildSettingsScene[] buildScenes = EditorBuildSettings.scenes;
                for (int i = 0; i < buildScenes.Length; i++)
                {
                    if (buildScenes[i].enabled && !string.IsNullOrEmpty(buildScenes[i].path))
                        enabledScenes.Add(buildScenes[i].path);
                }

                if (enabledScenes.Count == 0)
                    throw new InvalidOperationException("No enabled scenes are present in Editor Build Settings.");

                Directory.CreateDirectory("build");
                EditorUserBuildSettings.buildAppBundle = false;

                BuildPlayerOptions options = new BuildPlayerOptions
                {
                    scenes = enabledScenes.ToArray(),
                    locationPathName = OutputPath,
                    target = BuildTarget.Android,
                    options = BuildOptions.None
                };

                BuildReport report = BuildPipeline.BuildPlayer(options);
                if (report == null || report.summary.result != BuildResult.Succeeded)
                {
                    string result = report == null ? "no build report" : report.summary.result.ToString();
                    throw new InvalidOperationException("Android APK build failed: " + result);
                }

                Debug.Log("Bridge Run Android APK created at " + OutputPath);
            }
            catch (Exception exception)
            {
                Debug.LogException(exception);
                EditorApplication.Exit(1);
            }
        }
    }
}
#endif
