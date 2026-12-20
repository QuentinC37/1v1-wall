// Screen "look": post-processing for the bright cartoon style (bloom on glows, more saturation and contrast,
// soft vignette, anti-aliasing). URP types are reached by reflection so the project still compiles before
// URP is installed (Editor/ProjectSetup.cs installs it). Without URP, this does nothing.
using System;
using UnityEngine;

namespace Wall1v1
{
    public static class Look
    {
        const string CORE = ", Unity.RenderPipelines.Core.Runtime", URP = ", Unity.RenderPipelines.Universal.Runtime";

        public static void Apply(Camera cam)
        {
            if (!Mats.IsURP) return;
            try
            {
                var camData = Type.GetType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData" + URP);
                if (camData != null)
                {
                    var cd = cam.GetComponent(camData) ?? cam.gameObject.AddComponent(camData);
                    camData.GetProperty("renderPostProcessing")?.SetValue(cd, true);
                    var aa = camData.GetProperty("antialiasing");
                    if (aa != null) aa.SetValue(cd, Enum.Parse(aa.PropertyType, "FastApproximateAntialiasing"));
                }

                var volType = Type.GetType("UnityEngine.Rendering.Volume" + CORE);
                var profType = Type.GetType("UnityEngine.Rendering.VolumeProfile" + CORE);
                if (volType == null || profType == null) return;
                var go = new GameObject("Look");
                var vol = go.AddComponent(volType);
                volType.GetField("isGlobal")?.SetValue(vol, true);
                var profile = ScriptableObject.CreateInstance(profType);
                volType.GetProperty("profile")?.SetValue(vol, profile);
                var add = profType.GetMethod("Add", new[] { typeof(Type), typeof(bool) });

                object Comp(string name) { var t = Type.GetType("UnityEngine.Rendering.Universal." + name + URP); return t == null ? null : add.Invoke(profile, new object[] { t, true }); }
                void Set(object comp, string field, object value)
                {
                    if (comp == null) return;
                    var p = comp.GetType().GetField(field)?.GetValue(comp);
                    var prop = p?.GetType().GetProperty("value");
                    if (prop == null) return;
                    if (prop.PropertyType.IsEnum) value = Enum.Parse(prop.PropertyType, (string)value);
                    prop.SetValue(p, value);
                }

                var bloom = Comp("Bloom");
                Set(bloom, "intensity", .7f); Set(bloom, "threshold", .95f); Set(bloom, "scatter", .6f);
                var color = Comp("ColorAdjustments");
                Set(color, "saturation", 22f); Set(color, "contrast", 14f); Set(color, "postExposure", .15f);
                var tone = Comp("Tonemapping");
                Set(tone, "mode", "Neutral");
                var vig = Comp("Vignette");
                Set(vig, "intensity", .22f); Set(vig, "smoothness", .45f);
            }
            catch (Exception e) { Debug.LogWarning("[1V1 WALL] Post-traitement non appliqué : " + e.Message); }
        }
    }
}
