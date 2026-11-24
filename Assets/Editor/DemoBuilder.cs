using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace BoxPusher.Editor
{
    public static class DemoBuilder
    {
        private const string Prefabs = "Assets/Prefabs/Generated";
        private const string Scenes = "Assets/Scenes/Generated";
        private const string SourceScenes = "Assets/Scenes";

        [MenuItem("Tools/Box Pusher/Generate Demo Scenes and Prefabs")]
        public static void GenerateFromMenu()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            EditorSceneManager.OpenScene(ScenePath(SourceScenes, -1), OpenSceneMode.Single);
            Generate();
            EditorSceneManager.OpenScene(ScenePath(Scenes, -1));
        }

        public static void Generate()
        {
            EnsureFolder("Assets/Prefabs");
            EnsureFolder(Prefabs);
            EnsureFolder(Scenes);
            Scene original = SceneManager.GetActiveScene();

            try
            {
                EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                Scene work = SceneManager.GetSceneAt(SceneManager.sceneCount - 1);
                SceneManager.SetActiveScene(work);
                try
                {
                    foreach (string name in SceneFactory.PrefabNames)
                    {
                        var actor = SceneFactory.CreateActor(name);
                        var prefab = PrefabUtility.SaveAsPrefabAsset(actor, Prefabs + "/" + name + ".prefab");
                        UnityEngine.Object.DestroyImmediate(actor);

                        if (!prefab)
                            throw new InvalidOperationException("Could not save prefab " + name);
                    }
                }
                finally
                {
                    EditorSceneManager.CloseScene(work, true);
                }

                for (int index = -1; index < LevelCatalog.Count; index++)
                {
                    Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
                    SceneManager.SetActiveScene(scene);
                    try
                    {
                        var root = new GameObject("Box Pusher Adventure").AddComponent<DemoScene>();
                        root.Configure(index, true);
                        root.Assemble(Instantiate);
                        if (!EditorSceneManager.SaveScene(scene, ScenePath(Scenes, index)))
                            throw new InvalidOperationException("Could not save scene " + index);
                    }
                    finally
                    {
                        EditorSceneManager.CloseScene(scene, true);
                    }
                }

                ConfigureBuild(Scenes);
                AssetDatabase.SaveAssets();
                Debug.Log("Box Pusher: generated seven scenes and nine prefabs.");
            }
            finally
            {
                if (original.IsValid() && original.isLoaded)
                    SceneManager.SetActiveScene(original);
            }
        }

        [MenuItem("Tools/Box Pusher/Build Windows x64")]
        public static void BuildWindows()
        {
            if (EditorUserBuildSettings.activeBuildTarget != BuildTarget.StandaloneWindows64)
                throw new InvalidOperationException("Activate Windows x64 in File > Build Profiles first.");

            string root = ExistsComplete(Scenes) ? Scenes : SourceScenes;
            ConfigureBuild(root);
            PlayerSettings.productName = "Box Pusher Adventure";
            Directory.CreateDirectory("Builds/Windows");
            var options = new BuildPlayerOptions
            {
                scenes = EditorBuildSettings.scenes.Select(scene => scene.path).ToArray(),
                target = BuildTarget.StandaloneWindows64,
                locationPathName = "Builds/Windows/BoxPusherAdventure.exe"
            };

            BuildReport report = BuildPipeline.BuildPlayer(options);
            if (report.summary.result != BuildResult.Succeeded)
                throw new InvalidOperationException("Windows build failed: " + report.summary.result);

            Debug.Log("Box Pusher: Windows build succeeded at " + options.locationPathName);
        }

        private static void ConfigureBuild(string root)
        {
            EditorBuildSettings.scenes = Enumerable.Range(-1, LevelCatalog.Count + 1)
                .Select(index => new EditorBuildSettingsScene(ScenePath(root, index), true)).ToArray();
        }

        private static bool ExistsComplete(string root)
        {
            return Enumerable.Range(-1, LevelCatalog.Count + 1)
                .All(index => AssetDatabase.LoadAssetAtPath<SceneAsset>(ScenePath(root, index)));
        }

        private static string ScenePath(string root, int index)
        {
            return root + "/" + (index < 0 ? "MainMenu" : LevelCatalog.SceneName(index)) + ".unity";
        }

        private static GameObject Instantiate(string name, Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Prefabs + "/" + name + ".prefab");
            if (!prefab)
                throw new InvalidOperationException("Missing prefab " + name);

            return (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        }

        private static void EnsureFolder(string folder)
        {
            if (!AssetDatabase.IsValidFolder(folder))
                AssetDatabase.CreateFolder(Path.GetDirectoryName(folder).Replace('\\', '/'), Path.GetFileName(folder));
        }
    }
}
