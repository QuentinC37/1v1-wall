// One-time project setup, run automatically when the project opens in the Unity editor:
// - mobile settings (portrait, names, bundle id)
// - installs URP if needed and makes it the active render pipeline
// - creates the template materials in Resources/Materials (so their shaders ship in builds)
// - creates Assets/Scenes/Main.unity and adds it to the build
// Menu: 1V1 WALL > Refaire la configuration
using System;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.PackageManager;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Wall1v1.EditorTools
{
    [InitializeOnLoad]
    public static class ProjectSetup
    {
        const string URP_PKG = "com.unity.render-pipelines.universal";
        const string URP_ASSET_TYPE = "UnityEngine.Rendering.Universal.UniversalRenderPipelineAsset, Unity.RenderPipelines.Universal.Runtime";
        const string URP_RENDERER_TYPE = "UnityEngine.Rendering.Universal.UniversalRendererData, Unity.RenderPipelines.Universal.Runtime";
        static UnityEditor.PackageManager.Requests.AddRequest addReq;

        static ProjectSetup() { EditorApplication.delayCall += () => Run(false); }

        [MenuItem("1V1 WALL/Refaire la configuration")]
        static void Force() => Run(true);

        static void Run(bool force)
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode) return;
            try { Mobile(); } catch (Exception e) { Debug.LogWarning("[1V1 WALL] Réglages mobile : " + e.Message); }

            var urpType = Type.GetType(URP_ASSET_TYPE);
            if (urpType == null)
            {
                if (addReq == null && !SessionState.GetBool("wall1v1.urpAsked", false))
                {
                    SessionState.SetBool("wall1v1.urpAsked", true);
                    Debug.Log("[1V1 WALL] Installation de l'Universal Render Pipeline (URP)…");
                    addReq = Client.Add(URP_PKG);
                    EditorApplication.update += WaitAdd;
                }
            }
            else
            {
                try { SetupURP(urpType); } catch (Exception e) { Debug.LogWarning("[1V1 WALL] URP : " + e.Message + ". Le jeu reste en pipeline intégré."); }
            }
            try { Materials(force); } catch (Exception e) { Debug.LogWarning("[1V1 WALL] Matériaux : " + e.Message); }
            try { Scene(); } catch (Exception e) { Debug.LogWarning("[1V1 WALL] Scène : " + e.Message); }
        }

        static void WaitAdd()
        {
            if (addReq == null || !addReq.IsCompleted) return;
            EditorApplication.update -= WaitAdd;
            if (addReq.Status == StatusCode.Success) Debug.Log("[1V1 WALL] URP installé. Configuration au rechargement des scripts.");
            else Debug.LogWarning("[1V1 WALL] URP non installé : " + addReq.Error?.message + ". Le jeu reste en pipeline intégré.");
            addReq = null;
        }

        static void Mobile()
        {
            PlayerSettings.companyName = "Wall1v1";
            PlayerSettings.productName = "1V1 WALL";
            PlayerSettings.defaultInterfaceOrientation = UIOrientation.Portrait;
            PlayerSettings.allowedAutorotateToLandscapeLeft = false;
            PlayerSettings.allowedAutorotateToLandscapeRight = false;
            PlayerSettings.allowedAutorotateToPortraitUpsideDown = false;
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.Android, "com.wall1v1.game");
            PlayerSettings.SetApplicationIdentifier(NamedBuildTarget.iOS, "com.wall1v1.game");
        }

        static void SetupURP(Type urpType)
        {
            if (GraphicsSettings.defaultRenderPipeline != null && urpType.IsInstanceOfType(GraphicsSettings.defaultRenderPipeline)) return;
            Directory.CreateDirectory("Assets/Settings");
            var rendererType = Type.GetType(URP_RENDERER_TYPE);
            var data = (ScriptableObject)ScriptableObject.CreateInstance(rendererType);
            AssetDatabase.CreateAsset(data, "Assets/Settings/URP_Renderer.asset");
            var create = urpType.GetMethod("Create", new[] { rendererType.BaseType });
            var asset = (RenderPipelineAsset)create.Invoke(null, new object[] { data });
            AssetDatabase.CreateAsset(asset, "Assets/Settings/URP_Mobile.asset");
            AssetDatabase.SaveAssets();
            GraphicsSettings.defaultRenderPipeline = asset;
            for (int i = 0; i < QualitySettings.names.Length; i++)
            {
                QualitySettings.SetQualityLevel(i, false);
                QualitySettings.renderPipeline = null; // use the default pipeline everywhere
            }
            Debug.Log("[1V1 WALL] URP activé.");
        }

        static void Materials(bool force)
        {
            Directory.CreateDirectory("Assets/Resources/Materials");
            bool urp = GraphicsSettings.defaultRenderPipeline != null;
            Make("Lit", urp ? "Universal Render Pipeline/Lit" : "Standard", false, false, force);
            Make("LitCutout", urp ? "Universal Render Pipeline/Lit" : "Standard", false, true, force);
            Make("Unlit", urp ? "Universal Render Pipeline/Unlit" : "Unlit/Color", false, false, force);
            Make("UnlitFade", urp ? "Universal Render Pipeline/Unlit" : "Unlit/Transparent", true, false, force);
            AssetDatabase.SaveAssets();
        }

        static void Make(string name, string shaderName, bool transparent, bool clip, bool force)
        {
            string path = "Assets/Resources/Materials/" + name + ".mat";
            var existing = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (existing != null && existing.shader != null && existing.shader.name == shaderName && !force) return;
            var sh = Shader.Find(shaderName);
            if (sh == null) { Debug.LogWarning("[1V1 WALL] Shader introuvable : " + shaderName); return; }
            if (existing != null) AssetDatabase.DeleteAsset(path);
            var m = new Material(sh);
            Mats.Configure(m, transparent, clip);
            AssetDatabase.CreateAsset(m, path);
        }

        static void Scene()
        {
            const string path = "Assets/Scenes/Main.unity";
            if (!File.Exists(path))
            {
                if (EditorSceneManager.GetActiveScene().isDirty) return; // never discard the user's work
                Directory.CreateDirectory("Assets/Scenes");
                var s = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
                EditorSceneManager.SaveScene(s, path);
            }
            if (EditorBuildSettings.scenes.Length == 0 || EditorBuildSettings.scenes[0].path != path)
                EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(path, true) };
            if (string.IsNullOrEmpty(EditorSceneManager.GetActiveScene().path) && !EditorSceneManager.GetActiveScene().isDirty)
                EditorSceneManager.OpenScene(path);
        }
    }
}
