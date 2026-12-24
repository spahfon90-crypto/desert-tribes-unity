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
                sky.SetFloat("_AtmosphereThickness", 1.5f);
                // Deeper dusk mauve so the crescent and stars read clearly
                // against the sky while the horizon stays golden.
                sky.SetColor("_SkyTint", new Color(0.88f, 0.52f, 0.46f));
                sky.SetColor("_GroundColor", new Color(0.72f, 0.52f, 0.34f));
                sky.SetFloat("_Exposure", 1.05f);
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

            BuildMoonAndStars();
        }

        /// <summary>
        /// A clear crescent moon with a soft halo and scattered stars in the
        /// dusk sky. Built from two tiny procedural meshes (one crescent strip,
        /// one combined star-quad mesh) with the existing emissive/transparent
        /// Standard materials from MaterialFactory — no new shaders, no
        /// textures, a few hundred triangles total, so it costs nothing on a
        /// Redmi 9. Placed high beyond the village in the direction the
        /// opening camera looks, inside the 400 m far plane.
        /// </summary>
        private static void BuildMoonAndStars()
        {
            GameObject sky = new GameObject("MoonAndStars");

            // --- Crescent moon ---
            Mesh crescent = BuildCrescentMesh(9f);
            Vector3 moonPos = new Vector3(82f, 64f, 104f);
            Material moonMat = MaterialFactory.Emissive("MoonCrescent",
                new Color(1.0f, 0.93f, 0.78f), 2.6f);
            AddSkyMesh(sky.transform, "CrescentMoon", crescent, moonMat, moonPos, 1f);

            // Soft halo: two larger, faint copies stepped slightly behind.
            Vector3 away = moonPos.normalized;
            AddSkyMesh(sky.transform, "MoonHaloInner", crescent,
                MaterialFactory.Transparent("MoonHaloInner",
                    new Color(1.0f, 0.90f, 0.70f, 0.16f)),
                moonPos + away * 1.5f, 1.22f);
            AddSkyMesh(sky.transform, "MoonHaloOuter", crescent,
                MaterialFactory.Transparent("MoonHaloOuter",
                    new Color(1.0f, 0.88f, 0.68f, 0.07f)),
                moonPos + away * 3f, 1.5f);

            // --- Stars: one combined mesh of small quads on a high dome ---
            System.Random rng = new System.Random(7);
            const int starCount = 150;
            Vector3[] verts = new Vector3[starCount * 4];
            Vector3[] normals = new Vector3[starCount * 4];
            int[] tris = new int[starCount * 6];
            for (int i = 0; i < starCount; i++)
            {
                float azimuth = (float)rng.NextDouble() * Mathf.PI * 2f;
                // Bias toward the upper sky, never near the horizon glow.
                float elevation = Mathf.Lerp(0.45f, 1.35f, (float)rng.NextDouble());
                Vector3 dir = new Vector3(
                    Mathf.Cos(azimuth) * Mathf.Cos(elevation),
                    Mathf.Sin(elevation),
                    Mathf.Sin(azimuth) * Mathf.Cos(elevation));
                Vector3 center = dir * 175f;
                Vector3 right = Vector3.Cross(Vector3.up, dir).normalized;
                if (right.sqrMagnitude < 0.01f) right = Vector3.right;
                Vector3 up = Vector3.Cross(dir, right);
                float s = 0.45f + (float)rng.NextDouble() * 0.75f;
                int v = i * 4;
                verts[v] = center - right * s - up * s;
                verts[v + 1] = center + right * s - up * s;
                verts[v + 2] = center + right * s + up * s;
                verts[v + 3] = center - right * s + up * s;
                for (int k = 0; k < 4; k++) normals[v + k] = -dir;
                int t = i * 6;
                tris[t] = v; tris[t + 1] = v + 2; tris[t + 2] = v + 1;
                tris[t + 3] = v; tris[t + 4] = v + 3; tris[t + 5] = v + 2;
            }
            Mesh stars = new Mesh { name = "Stars" };
            stars.vertices = verts;
            stars.normals = normals;
            stars.triangles = tris;
            stars.RecalculateBounds();
            GameObject starGo = new GameObject("Stars");
            starGo.transform.SetParent(sky.transform, false);
            starGo.AddComponent<MeshFilter>().sharedMesh = stars;
            MeshRenderer starRenderer = starGo.AddComponent<MeshRenderer>();
            starRenderer.sharedMaterial = MaterialFactory.Emissive("Stars",
                new Color(1.0f, 0.96f, 0.88f), 2.2f);
            starRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            starRenderer.receiveShadows = false;
        }

        private static void AddSkyMesh(Transform parent, string name, Mesh mesh,
            Material material, Vector3 position, float scale)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.position = position;
            go.transform.localScale = Vector3.one * scale;
            // Face the village (and the opening camera) with a gentle tilt,
            // like a crescent resting in the evening sky.
            go.transform.LookAt(Vector3.zero);
            go.transform.Rotate(0f, 0f, -18f, Space.Self);
            go.AddComponent<MeshFilter>().sharedMesh = mesh;
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = material;
            renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            renderer.receiveShadows = false;
        }

        /// <summary>
        /// Crescent as a triangle strip between an outer arc and an offset
        /// inner arc that meet at the two horns. Slim and elegant: the waist
        /// is about a fifth of the radius.
        /// </summary>
        private static Mesh BuildCrescentMesh(float radius)
        {
            const int segments = 48;
            Vector3[] verts = new Vector3[(segments + 1) * 2];
            Vector3[] normals = new Vector3[(segments + 1) * 2];
            int[] tris = new int[segments * 6];
            float innerCx = 0.15f * radius;
            float innerR = 0.934f * radius;
            for (int i = 0; i <= segments; i++)
            {
                float s = i / (float)segments;
                float outerAngle = Mathf.Lerp(60f, 300f, s) * Mathf.Deg2Rad;
                float innerAngle = Mathf.Lerp(68f, 292f, s) * Mathf.Deg2Rad;
                verts[i * 2] = new Vector3(
                    Mathf.Cos(outerAngle) * radius, Mathf.Sin(outerAngle) * radius, 0f);
                verts[i * 2 + 1] = new Vector3(
                    innerCx + Mathf.Cos(innerAngle) * innerR,
                    Mathf.Sin(innerAngle) * innerR, 0f);
                normals[i * 2] = Vector3.forward;
                normals[i * 2 + 1] = Vector3.forward;
                if (i < segments)
                {
                    int v = i * 2, t = i * 6;
                    // Wound so the front face is +Z, toward the village.
                    tris[t] = v; tris[t + 1] = v + 2; tris[t + 2] = v + 1;
                    tris[t + 3] = v + 1; tris[t + 4] = v + 2; tris[t + 5] = v + 3;
                }
            }
            Mesh mesh = new Mesh { name = "CrescentMoon" };
            mesh.vertices = verts;
            mesh.normals = normals;
            mesh.triangles = tris;
            mesh.RecalculateBounds();
            return mesh;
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
