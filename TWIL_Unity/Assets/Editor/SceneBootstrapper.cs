using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using System.IO;

namespace TWIL.Editor
{
    /// <summary>Creates and registers a minimal scene before a CI build.</summary>
    public sealed class SceneBootstrapper : IPreprocessBuildWithReport
    {
        public int callbackOrder => 0;
        private const string ScenePath = "Assets/Scenes/Havenwood.unity";

        public void OnPreprocessBuild(BuildReport report) => EnsureScene();

        [MenuItem("TWIL/Generate Havenwood Scene")]
        public static void EnsureScene()
        {
            Directory.CreateDirectory("Assets/Scenes");
            if (!File.Exists(ScenePath))
            {
                var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
                var root = new GameObject("TWIL Project Bootstrap");
                root.AddComponent<TWIL.ProjectBootstrap>();
                EditorSceneManager.SaveScene(scene, ScenePath);
            }

            var scenes = new System.Collections.Generic.List<EditorBuildSettingsScene>(EditorBuildSettings.scenes);
            bool found = false;
            foreach (var s in scenes) if (s.path == ScenePath) found = true;
            if (!found) scenes.Insert(0, new EditorBuildSettingsScene(ScenePath, true));
            EditorBuildSettings.scenes = scenes.ToArray();
        }
    }
}
