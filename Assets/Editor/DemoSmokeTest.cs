using System;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace BoxPusher.Editor
{
    [InitializeOnLoad]
    public static class DemoSmokeTest
    {
        private const string Running = "BoxPusher.Smoke.Running";
        private const string Result = "BoxPusher.Smoke.Result";
        private static double deadline;

        static DemoSmokeTest()
        {
            EditorApplication.playModeStateChanged += OnPlayMode;
        }

        [MenuItem("Tools/Box Pusher/Run Gameplay Smoke Test")]
        public static void Run()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                throw new InvalidOperationException("Stop the current Play session before running the smoke test.");

            if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            string menu = EditorBuildSettings.scenes[0].path;
            EditorSceneManager.OpenScene(menu);
            SessionState.SetInt(Result, 1);
            SessionState.SetBool(Running, true);
            EditorApplication.EnterPlaymode();
        }

        private static void OnPlayMode(PlayModeStateChange change)
        {
            if (!SessionState.GetBool(Running, false))
                return;

            if (change == PlayModeStateChange.EnteredPlayMode)
            {
                var runner = new GameObject("Box Pusher Gameplay Smoke Test");
                UnityEngine.Object.DontDestroyOnLoad(runner);
                deadline = EditorApplication.timeSinceStartup + 180.0;
                EditorApplication.update += CheckTimeout;
                runner.AddComponent<SmokeDriver>().Begin(Finish);
            }
            else if (change == PlayModeStateChange.EnteredEditMode)
            {
                SessionState.EraseBool(Running);
                int status = SessionState.GetInt(Result, 1);
                SessionState.EraseInt(Result);
                if (Application.isBatchMode)
                    EditorApplication.Exit(status);
            }
        }

        private static void CheckTimeout()
        {
            if (EditorApplication.timeSinceStartup > deadline)
                Finish(new TimeoutException("Box Pusher gameplay smoke test exceeded 180 seconds."));
        }

        private static void Finish(Exception failure)
        {
            EditorApplication.update -= CheckTimeout;
            SessionState.SetInt(Result, failure == null ? 0 : 1);
            if (failure == null)
                Debug.Log("Box Pusher gameplay smoke passed all six rooms, Retry, transitions and the final return.");
            else
                Debug.LogException(failure);

            EditorApplication.ExitPlaymode();
        }
    }
}
