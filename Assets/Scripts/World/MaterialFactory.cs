using System.Collections.Generic;
using UnityEngine;

namespace DesertTribes
{
    /// <summary>Creates and caches plain coloured materials. No external assets.</summary>
    public static class MaterialFactory
    {
        private static readonly Dictionary<string, Material> Cache = new Dictionary<string, Material>();

        // The reference material lives in Assets/Resources, so Unity always
        // includes it (and its Standard shader) in the build. Without it,
        // Shader.Find("Standard") returns null in a player build because no
        // scene material references the shader, and everything renders magenta.
        private static Material _reference;
        private static bool _referenceLoaded;

        private static Material CreateBase(string name, Color color)
        {
            if (!_referenceLoaded)
            {
                _referenceLoaded = true;
                _reference = Resources.Load<Material>("ShaderKeepAlive");
            }
            Material mat;
            if (_reference != null && _reference.shader != null)
            {
                mat = new Material(_reference) { name = name };
            }
            else
            {
                Shader shader = Shader.Find("Standard")
                    ?? Shader.Find("Legacy Shaders/Diffuse")
                    ?? Shader.Find("Mobile/Diffuse")
                    ?? Shader.Find("Unlit/Color")
                    ?? Shader.Find("Sprites/Default")
                    ?? Shader.Find("UI/Default");
                if (shader == null)
                {
                    Debug.LogError("DesertTribes: no usable shader found; check GraphicsSettings Always Included Shaders.");
                    shader = Shader.Find("Hidden/InternalErrorShader");
                }
                mat = new Material(shader) { name = name };
            }
            if (mat.HasProperty("_Color")) mat.SetColor("_Color", color);
            mat.color = color;
            return mat;
        }

        public static Material Get(string name, Color color, float smoothness = 0.05f)
        {
            if (Cache.TryGetValue(name, out Material existing)) return existing;
            Material mat = CreateBase(name, color);
            if (mat.HasProperty("_Glossiness")) mat.SetFloat("_Glossiness", smoothness);
            Cache[name] = mat;
            return mat;
        }

        public static Material Transparent(string name, Color color)
        {
            Material mat = CreateBase(name, color);
            if (mat.HasProperty("_Mode")) mat.SetFloat("_Mode", 3f);
            mat.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
            mat.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
            mat.SetInt("_ZWrite", 0);
            mat.DisableKeyword("_ALPHATEST_ON");
            mat.EnableKeyword("_ALPHABLEND_ON");
            mat.DisableKeyword("_ALPHAPREMULTIPLY_ON");
            mat.renderQueue = 3000;
            return mat;
        }

        public static Material Emissive(string name, Color color, float intensity = 1.6f)
        {
            if (Cache.TryGetValue(name, out Material existing)) return existing;
            Material mat = CreateBase(name, color);
            mat.EnableKeyword("_EMISSION");
            if (mat.HasProperty("_EmissionColor"))
                mat.SetColor("_EmissionColor", color * intensity);
            Cache[name] = mat;
            return mat;
        }

        // Palette rooted in a Najdi desert village at golden hour.
        public static Material Sand => Get("Sand", new Color(0.87f, 0.68f, 0.42f));
        public static Material SandDark => Get("SandDark", new Color(0.76f, 0.56f, 0.33f));
        public static Material Mud => Get("Mud", new Color(0.62f, 0.44f, 0.28f));
        public static Material MudLight => Get("MudLight", new Color(0.72f, 0.54f, 0.35f));
        public static Material MudDark => Get("MudDark", new Color(0.47f, 0.32f, 0.19f));
        public static Material Whitewash => Get("Whitewash", new Color(0.96f, 0.93f, 0.85f));
        public static Material Wood => Get("Wood", new Color(0.38f, 0.25f, 0.14f));
        public static Material WoodDark => Get("WoodDark", new Color(0.25f, 0.16f, 0.09f));
        public static Material PalmTrunk => Get("PalmTrunk", new Color(0.45f, 0.33f, 0.20f));
        public static Material PalmLeaf => Get("PalmLeaf", new Color(0.20f, 0.45f, 0.22f));
        public static Material PalmLeafDry => Get("PalmLeafDry", new Color(0.55f, 0.58f, 0.28f));
        public static Material SaduRed => Get("SaduRed", new Color(0.62f, 0.14f, 0.16f));
        public static Material SaduBlack => Get("SaduBlack", new Color(0.13f, 0.11f, 0.11f));
        public static Material SaduOrange => Get("SaduOrange", new Color(0.85f, 0.45f, 0.16f));
        public static Material Water => Get("Water", new Color(0.15f, 0.45f, 0.62f), 0.85f);
        public static Material Rock => Get("Rock", new Color(0.52f, 0.46f, 0.40f));
        public static Material TentCloth => Get("TentCloth", new Color(0.30f, 0.24f, 0.20f));
        public static Material Skin => Get("Skin", new Color(0.72f, 0.50f, 0.34f));
        public static Material Thobe => Get("Thobe", new Color(0.95f, 0.93f, 0.88f));
        public static Material Camel => Get("Camel", new Color(0.72f, 0.55f, 0.36f));
        public static Material Gold => Get("Gold", new Color(0.95f, 0.75f, 0.25f), 0.7f);
        public static Material EnemyMud => Get("EnemyMud", new Color(0.50f, 0.36f, 0.30f));
        public static Material WindowLit => Emissive("WindowLit", new Color(1.0f, 0.72f, 0.30f));
        public static Material Fire => Emissive("Fire", new Color(1.0f, 0.45f, 0.10f), 2.2f);
        public static Material Lantern => Emissive("Lantern", new Color(1.0f, 0.80f, 0.40f), 2.0f);
    }
}
