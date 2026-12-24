using UnityEngine;

namespace DesertTribes
{
    /// <summary>Golden-hour desert: sand, dunes, palms, oasis, sky, light, fog.</summary>
    public static class EnvironmentBuilder
    {
        public static void BuildLighting()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.96f, 0.72f, 0.47f);
            RenderSettings.fogDensity = 0.0035f;
            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor = new Color(0.55f, 0.62f, 0.85f);
            RenderSettings.ambientEquatorColor = new Color(0.95f, 0.72f, 0.48f);
            RenderSettings.ambientGroundColor = new Color(0.55f, 0.40f, 0.26f);

            Material skyReference = Resources.Load<Material>("SkyKeepAlive");
            Shader skyShader = skyReference != null ? skyReference.shader
                : Shader.Find("Skybox/Procedural");
            if (skyShader != null)
            {
                Material sky = skyReference != null
                    ? new Material(skyReference) : new Material(skyShader);
                sky.SetFloat("_SunSize", 0.06f);
                sky.SetFloat("_AtmosphereThickness", 1.35f);
                sky.SetColor("_SkyTint", new Color(0.98f, 0.62f, 0.38f));
                sky.SetColor("_GroundColor", new Color(0.72f, 0.52f, 0.34f));
                sky.SetFloat("_Exposure", 1.15f);
                RenderSettings.skybox = sky;
            }
            else
            {
                // Never leave an error-shader skybox: fall back to the
                // camera's solid sunset background colour.
                RenderSettings.skybox = null;
            }

            GameObject sunGo = new GameObject("GoldenSun");
            Light sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1.0f, 0.72f, 0.45f);
            sun.intensity = 1.35f;
            sun.shadows = LightShadows.Soft;
            sun.shadowStrength = 0.75f;
            sunGo.transform.rotation = Quaternion.Euler(24f, -128f, 0f);
        }

        public static void BuildGround(Transform parent)
        {
            GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
            ground.name = "SandGround";
            ground.transform.SetParent(parent, false);
            ground.transform.localScale = new Vector3(30f, 1f, 30f); // 300 x 300 m
            ground.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Sand;
            // Keep the MeshCollider: build/raid raycasts hit the ground.

            System.Random rng = new System.Random(42);

            // Village plaza: packed darker earth.
            GameObject plaza = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            plaza.name = "Plaza";
            plaza.transform.SetParent(parent, false);
            plaza.transform.position = new Vector3(0f, 0.03f, 0f);
            plaza.transform.localScale = new Vector3(38f, 0.03f, 38f);
            plaza.GetComponent<Renderer>().sharedMaterial = MaterialFactory.SandDark;
            PrimitiveBuilder.RemoveCollider(plaza);

            // Paths from gate to diwan.
            GameObject path = PrimitiveBuilder.Box(parent, "Path", new Vector3(0f, 0.05f, 10f),
                new Vector3(3.2f, 0.06f, 22f), MaterialFactory.SandDark);
            PrimitiveBuilder.RemoveCollider(path);

            // Dunes ring (flattened spheres) with warm/cool sides from the sun.
            for (int i = 0; i < 26; i++)
            {
                float angle = i / 26f * Mathf.PI * 2f + (float)rng.NextDouble() * 0.2f;
                float dist = 78f + (float)rng.NextDouble() * 55f;
                Vector3 pos = new Vector3(Mathf.Cos(angle) * dist, -1.5f, Mathf.Sin(angle) * dist);
                float w = 34f + (float)rng.NextDouble() * 40f;
                float h = 7f + (float)rng.NextDouble() * 9f;
                GameObject dune = PrimitiveBuilder.Sphere(parent, "Dune", pos,
                    new Vector3(w, h, w * 0.55f), i % 2 == 0 ? MaterialFactory.Sand : MaterialFactory.SandDark);
                dune.transform.rotation = Quaternion.Euler(0f, (float)rng.NextDouble() * 180f, 0f);
                PrimitiveBuilder.RemoveCollider(dune);
            }

            // Rocks and dry grass tufts scattered outside the plaza.
            for (int i = 0; i < 70; i++)
            {
                float angle = (float)rng.NextDouble() * Mathf.PI * 2f;
                float dist = 24f + (float)rng.NextDouble() * 55f;
                Vector3 pos = new Vector3(Mathf.Cos(angle) * dist, 0f, Mathf.Sin(angle) * dist);
                if (i % 3 == 0)
                {
                    float s = 0.5f + (float)rng.NextDouble() * 1.3f;
                    GameObject rock = PrimitiveBuilder.Sphere(parent, "Rock",
                        pos + new Vector3(0f, s * 0.3f, 0f), new Vector3(s, s * 0.7f, s), MaterialFactory.Rock);
                    PrimitiveBuilder.RemoveCollider(rock);
                }
                else
                {
                    GameObject tuft = PrimitiveBuilder.Cone(parent, "DryGrass", pos,
                        0.45f, 0.8f + (float)rng.NextDouble() * 0.5f, MaterialFactory.PalmLeafDry, 6);
                    PrimitiveBuilder.RemoveCollider(tuft);
                }
            }

            BuildOasis(parent, new Vector3(-30f, 0f, 26f));
            BuildPalmGrove(parent, rng);
        }

        private static void BuildOasis(Transform parent, Vector3 center)
        {
            GameObject pond = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            pond.name = "OasisPond";
            pond.transform.SetParent(parent, false);
            pond.transform.position = center + new Vector3(0f, 0.06f, 0f);
            pond.transform.localScale = new Vector3(13f, 0.06f, 10f);
            pond.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Water;
            PrimitiveBuilder.RemoveCollider(pond);

            for (int i = 0; i < 9; i++)
            {
                float a = i / 9f * Mathf.PI * 2f;
                Vector3 pos = center + new Vector3(Mathf.Cos(a) * 8.5f, 0f, Mathf.Sin(a) * 6.8f);
                BuildPalm(parent, pos, 5.5f + (i % 3), a);
            }
        }

        private static void BuildPalmGrove(Transform parent, System.Random rng)
        {
            Vector3[] spots =
            {
                new Vector3(-13f, 0f, -11f), new Vector3(14f, 0f, -12f),
                new Vector3(-16f, 0f, 6f), new Vector3(16f, 0f, 8f),
                new Vector3(-9f, 0f, 16f), new Vector3(10f, 0f, 17f),
                new Vector3(22f, 0f, -4f), new Vector3(-22f, 0f, -5f),
                new Vector3(6f, 0f, -18f), new Vector3(-6f, 0f, -19f),
            };
            foreach (Vector3 spot in spots)
                BuildPalm(parent, spot, 5f + (float)rng.NextDouble() * 2.2f, (float)rng.NextDouble() * 6.28f);
        }

        public static void BuildPalm(Transform parent, Vector3 position, float height, float leanPhase)
        {
            GameObject palm = new GameObject("Palm");
            palm.transform.SetParent(parent, false);
            palm.transform.position = position;
            Transform p = palm.transform;

            // Segmented, gently leaning trunk.
            int segments = 6;
            Vector3 cursor = Vector3.zero;
            Vector3 lean = new Vector3(Mathf.Cos(leanPhase) * 0.16f, 0f, Mathf.Sin(leanPhase) * 0.16f);
            for (int i = 0; i < segments; i++)
            {
                float segH = height / segments;
                GameObject seg = PrimitiveBuilder.Cylinder(p, "TrunkSeg",
                    cursor + new Vector3(0f, segH / 2f, 0f),
                    new Vector3(0.42f - i * 0.035f, segH / 2f, 0.42f - i * 0.035f),
                    MaterialFactory.PalmTrunk);
                seg.transform.localRotation = Quaternion.Euler(lean.z * 40f, 0f, -lean.x * 40f);
                cursor += lean + new Vector3(0f, segH, 0f);
            }

            // Fronds: flattened, drooping blades.
            for (int i = 0; i < 11; i++)
            {
                float a = i / 11f * Mathf.PI * 2f;
                GameObject frond = PrimitiveBuilder.Box(p, "Frond",
                    cursor + new Vector3(Mathf.Cos(a) * 1.35f, 0.55f, Mathf.Sin(a) * 1.35f),
                    new Vector3(2.9f, 0.06f, 0.55f),
                    i % 3 == 0 ? MaterialFactory.PalmLeafDry : MaterialFactory.PalmLeaf);
                frond.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 26f);
                frond.AddComponent<PalmSway>().Phase = leanPhase + i * 0.4f;
            }

            // Date clusters.
            for (int i = 0; i < 3; i++)
            {
                float a = i / 3f * Mathf.PI * 2f + 0.5f;
                PrimitiveBuilder.Sphere(p, "Dates",
                    cursor + new Vector3(Mathf.Cos(a) * 0.55f, -0.45f, Mathf.Sin(a) * 0.55f),
                    new Vector3(0.5f, 0.8f, 0.5f), MaterialFactory.SaduOrange);
            }

            PrimitiveBuilder.RemoveCollidersRecursive(palm);
        }
    }

    public class PalmSway : MonoBehaviour
    {
        public float Phase;
        private Quaternion _baseRotation;
        private void Start() { _baseRotation = transform.localRotation; }
        private void Update()
        {
            float sway = Mathf.Sin(Time.time * 1.1f + Phase) * 2.2f;
            transform.localRotation = _baseRotation * Quaternion.Euler(0f, 0f, sway);
        }
    }
}
