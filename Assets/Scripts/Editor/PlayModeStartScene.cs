using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Personal.Simulation.Editor
{
    /// <summary>
    /// Makes Play Mode always start from the first enabled scene in Build Settings (the Bootstrap scene),
    /// whichever scene is open. Stopping Play Mode returns to the scene that was being edited.
    /// </summary>
    [InitializeOnLoad]
    public static class PlayModeStartScene
    {
        private const string MenuPath = "Tools/Simulation/Always Start From Bootstrap";
        private const string EnabledPrefKey = "Personal.Simulation.AlwaysStartFromBootstrap";

        private static bool IsEnabled
        {
            get { return EditorPrefs.GetBool(EnabledPrefKey, true); }
            set { EditorPrefs.SetBool(EnabledPrefKey, value); }
        }

        static PlayModeStartScene()
        {
            // Wait until the Editor has finished loading so the asset database is ready.
            EditorApplication.delayCall += Apply;
            EditorBuildSettings.sceneListChanged += Apply;
        }

        [MenuItem(MenuPath)]
        private static void ToggleEnabled()
        {
            IsEnabled = !IsEnabled;
            Apply();
        }

        [MenuItem(MenuPath, true)]
        private static bool ValidateToggleEnabled()
        {
            Menu.SetChecked(MenuPath, IsEnabled);
            return true;
        }

        private static void Apply()
        {
            EditorSceneManager.playModeStartScene = IsEnabled ? FindStartScene() : null;
        }

        private static SceneAsset FindStartScene()
        {
            foreach (var buildScene in EditorBuildSettings.scenes)
            {
                if (!buildScene.enabled)
                {
                    continue;
                }

                var sceneAsset = AssetDatabase.LoadAssetAtPath<SceneAsset>(buildScene.path);
                if (sceneAsset == null)
                {
                    Debug.LogWarning($"Build Settings scene '{buildScene.path}' could not be found. Play Mode will start from the open scene.");
                }
                return sceneAsset;
            }

            Debug.LogWarning("Build Settings has no enabled scenes. Play Mode will start from the open scene.");
            return null;
        }
    }
}
