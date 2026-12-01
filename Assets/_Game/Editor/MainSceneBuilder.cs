using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using ZWD.App;

namespace ZWD.EditorTools
{
    /// <summary>Creates the main scene through the Unity API instead of hand-written scene YAML.</summary>
    public static class MainSceneBuilder
    {
        private const string SceneFolder = "Assets/_Game/Scenes";
        private const string ScenePath = SceneFolder + "/Main.unity";

        [MenuItem("ZWD/Setup/Create Main Scene")]
        public static void CreateMainScene()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
            {
                Debug.LogWarning("[ZWD] Exit Play Mode first.");
                return;
            }

            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            if (File.Exists(ScenePath))
            {
                // Never overwrite an existing scene; later work lives inside it.
                EditorSceneManager.OpenScene(ScenePath);
                SetAsBuildScene();
                Debug.Log($"[ZWD] {ScenePath} already exists, opened it.");
                return;
            }

            Directory.CreateDirectory(SceneFolder);
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateCamera();
            new GameObject("GameLifetimeScope").AddComponent<GameLifetimeScope>();

            if (!EditorSceneManager.SaveScene(scene, ScenePath))
            {
                Debug.LogError($"[ZWD] Could not save {ScenePath}.");
                return;
            }

            SetAsBuildScene();
            Debug.Log($"[ZWD] Created {ScenePath}. Press Play to test.");
        }

        private static void CreateCamera()
        {
            var cameraObject = new GameObject("Main Camera") { tag = "MainCamera" };
            cameraObject.transform.position = new Vector3(0f, 0f, -10f);

            var camera = cameraObject.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 9.6f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.07f, 0.08f, 0.11f);

            cameraObject.AddComponent<AudioListener>();
        }

        private static void SetAsBuildScene()
        {
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
        }
    }
}
