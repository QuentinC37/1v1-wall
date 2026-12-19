// Materials. The editor setup (Editor/ProjectSetup.cs) saves template materials in Resources/Materials so that
// their shaders ship in mobile builds. At runtime we clone them; if they are missing we build them from shader names.
using System.Collections.Generic;
using UnityEngine;

namespace Wall1v1
{
    public static class Mats
    {
        static Material lit, cutout, unlit, fade;
        static readonly Dictionary<Color, Material> litCache = new Dictionary<Color, Material>();
        static readonly Dictionary<Color, Material> unlitCache = new Dictionary<Color, Material>();

        public static bool IsURP => UnityEngine.Rendering.GraphicsSettings.currentRenderPipeline != null;

        static Shader Find(params string[] names)
        {
            foreach (var n in names) { var s = Shader.Find(n); if (s != null) return s; }
            return null;
        }

        static Material Template(ref Material slot, string res, bool transparent, bool clip, bool unlitShader)
        {
            if (slot != null) return slot;
            slot = Resources.Load<Material>("Materials/" + res);
            if (slot == null)
            {
                Shader sh = unlitShader
                    ? Find("Universal Render Pipeline/Unlit", transparent ? "Unlit/Transparent" : "Unlit/Color", "Sprites/Default")
                    : Find("Universal Render Pipeline/Lit", "Standard", "Diffuse");
                slot = new Material(sh);
                Configure(slot, transparent, clip);
            }
            return slot;
        }

        // Same settings as the editor setup, for the fallback path.
        public static void Configure(Material m, bool transparent, bool clip)
        {
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", .15f);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", .15f);
            if (clip)
            {
                if (m.HasProperty("_AlphaClip")) m.SetFloat("_AlphaClip", 1);
                if (m.HasProperty("_Mode")) m.SetFloat("_Mode", 1);
                if (m.HasProperty("_Cutoff")) m.SetFloat("_Cutoff", .5f);
                m.EnableKeyword("_ALPHATEST_ON");
                m.renderQueue = 2450;
            }
            if (transparent)
            {
                if (m.HasProperty("_Surface")) m.SetFloat("_Surface", 1);
                if (m.HasProperty("_Blend")) m.SetFloat("_Blend", 0);
                if (m.HasProperty("_SrcBlend")) m.SetFloat("_SrcBlend", (float)UnityEngine.Rendering.BlendMode.SrcAlpha);
                if (m.HasProperty("_DstBlend")) m.SetFloat("_DstBlend", (float)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                if (m.HasProperty("_ZWrite")) m.SetFloat("_ZWrite", 0);
                m.EnableKeyword("_SURFACE_TYPE_TRANSPARENT");
                m.SetOverrideTag("RenderType", "Transparent");
                m.renderQueue = 3000;
            }
        }

        public static Material Lit(Color c)
        {
            if (litCache.TryGetValue(c, out var m) && m != null) return m;
            m = new Material(Template(ref lit, "Lit", false, false, false)) { color = c };
            litCache[c] = m; return m;
        }

        public static Material Unlit(Color c)
        {
            if (unlitCache.TryGetValue(c, out var m) && m != null) return m;
            m = new Material(Template(ref unlit, "Unlit", false, false, true)) { color = c };
            unlitCache[c] = m; return m;
        }

        // Own instance, so color/alpha can be animated.
        public static Material Fade(Color c) => new Material(Template(ref fade, "UnlitFade", true, false, true)) { color = c };

        public static Material Cutout(Texture2D tex)
        {
            var m = new Material(Template(ref cutout, "LitCutout", false, true, false)) { color = Color.white, mainTexture = tex };
            return m;
        }

        public static Material UnlitTex(Texture2D tex)
        {
            var m = new Material(Template(ref unlit, "Unlit", false, false, true)) { color = Color.white, mainTexture = tex };
            return m;
        }
    }
}
