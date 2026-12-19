using System;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEditor.Toolbars;
using UnityEngine;

namespace Evbishop.Editor
{
    [InitializeOnLoad]
    public static class ToolbarExtensions
    {
        private const string PlayStartScenePath = "Evbishop/Play Start Scene";
        private const string PreviousSceneSetupKey = "Evbishop.ToolbarExtensions.PreviousSceneSetup";

        [Serializable]
        private class SceneSetupList
        {
            public SceneSetup[] scenes;
        }

        static ToolbarExtensions()
        {
            EditorApplication.playModeStateChanged -= HandlePlayModeStateChanged;
            EditorApplication.playModeStateChanged += HandlePlayModeStateChanged;
        }

        [MainToolbarElement(PlayStartScenePath, defaultDockPosition = MainToolbarDockPosition.Left)]
        public static MainToolbarElement ButtonPlayStartScene()
        {
            string scenePath = GetStartScenePath();
            string sceneName = string.IsNullOrEmpty(scenePath)
                ? "Start Scene"
                : System.IO.Path.GetFileNameWithoutExtension(scenePath);

            var content = new MainToolbarContent($"Play {sceneName}", "Enter Play mode from the first enabled build scene");
            return new MainToolbarButton(content, PlayStartScene)
            {
                displayed = !EditorApplication.isPlayingOrWillChangePlaymode,
                enabled = !string.IsNullOrEmpty(scenePath)
            };
        }

        private static string GetStartScenePath()
            => EditorBuildSettings.scenes.FirstOrDefault(scene => scene.enabled)?.path;

        private static void PlayStartScene()
        {
            PlayScene(GetStartScenePath());
        }

        public static void PlayScene(string path)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            SceneAsset scene = string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(path);
            if (scene == null)
            {
                Debug.LogError($"Can't find start scene: {path}");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
                return;

            var previousSetup = new SceneSetupList { scenes = EditorSceneManager.GetSceneManagerSetup() };
            SessionState.SetString(PreviousSceneSetupKey, JsonUtility.ToJson(previousSetup));

            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
            EditorApplication.isPlaying = true;
        }

        private static void HandlePlayModeStateChanged(PlayModeStateChange stateChange)
        {
            if (stateChange == PlayModeStateChange.EnteredEditMode)
                RestoreSceneSetup();

            MainToolbar.Refresh(PlayStartScenePath);
        }

        private static void RestoreSceneSetup()
        {
            string json = SessionState.GetString(PreviousSceneSetupKey, string.Empty);
            if (string.IsNullOrEmpty(json))
                return;

            SessionState.EraseString(PreviousSceneSetupKey);

            var scenes = JsonUtility.FromJson<SceneSetupList>(json)?.scenes?
                .Where(scene => !string.IsNullOrEmpty(scene.path))
                .ToArray();
            if (scenes == null || scenes.Length == 0)
                return;

            if (!scenes.Any(scene => scene.isActive))
                scenes[0].isActive = true;

            EditorSceneManager.RestoreSceneManagerSetup(scenes);
        }
    }
}
