using UnityEngine;

namespace DesertTribes
{
    /// <summary>Small helpers for building the whole world from primitives.</summary>
    public static class PrimitiveBuilder
    {
        public static GameObject Box(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat, float yaw = 0f)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.transform.localRotation = Quaternion.Euler(0f, yaw, 0f);
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        public static GameObject Cylinder(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        public static GameObject Sphere(Transform parent, string name, Vector3 localPos, Vector3 scale, Material mat)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        public static GameObject Cone(Transform parent, string name, Vector3 localPos, float radius, float height, Material mat, int segments = 10)
        {
            // A tapered cylinder reads as a cone/tent from gameplay distance.
            GameObject go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            MeshFilter filter = go.AddComponent<MeshFilter>();
            filter.sharedMesh = BuildConeMesh(radius, height, segments);
            MeshRenderer renderer = go.AddComponent<MeshRenderer>();
            renderer.sharedMaterial = mat;
            return go;
        }

        private static Mesh BuildConeMesh(float radius, float height, int segments)
        {
            Vector3[] vertices = new Vector3[segments + 2];
            vertices[0] = new Vector3(0f, height, 0f);
            vertices[segments + 1] = Vector3.zero;
            for (int i = 0; i < segments; i++)
            {
                float a = i / (float)segments * Mathf.PI * 2f;
                vertices[i + 1] = new Vector3(Mathf.Cos(a) * radius, 0f, Mathf.Sin(a) * radius);
            }

            int[] triangles = new int[segments * 6];
            for (int i = 0; i < segments; i++)
            {
                int next = (i + 1) % segments;
                triangles[i * 6 + 0] = 0;
                triangles[i * 6 + 1] = next + 1;
                triangles[i * 6 + 2] = i + 1;
                triangles[i * 6 + 3] = segments + 1;
                triangles[i * 6 + 4] = i + 1;
                triangles[i * 6 + 5] = next + 1;
            }

            Mesh mesh = new Mesh { vertices = vertices, triangles = triangles };
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            return mesh;
        }

        public static void RemoveCollider(GameObject go)
        {
            Collider col = go.GetComponent<Collider>();
            if (col != null) Object.Destroy(col);
        }

        public static void RemoveCollidersRecursive(GameObject root)
        {
            foreach (Collider col in root.GetComponentsInChildren<Collider>())
                Object.Destroy(col);
        }
    }
}
