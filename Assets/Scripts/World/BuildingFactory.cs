using UnityEngine;

namespace DesertTribes
{
    /// <summary>Procedural Najdi mud-brick buildings. No external models.</summary>
    public static class BuildingFactory
    {
        public static Building Create(BuildingType type, Vector3 position, Transform parent, bool isEnemy = false, float yaw = 0f)
        {
            GameObject root = new GameObject((isEnemy ? "Enemy_" : "") + type);
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);

            switch (type)
            {
                case BuildingType.Diwan: BuildDiwan(root.transform, isEnemy); break;
                case BuildingType.House: BuildHouse(root.transform, isEnemy, 1f); break;
                case BuildingType.Well: BuildWell(root.transform); break;
                case BuildingType.GoldMine: BuildGoldMine(root.transform); break;
                case BuildingType.Barracks: BuildBarracks(root.transform, isEnemy); break;
                case BuildingType.Tower: BuildTower(root.transform, isEnemy); break;
                case BuildingType.Wall: BuildWall(root.transform, isEnemy); break;
                case BuildingType.Market: BuildMarket(root.transform); break;
            }

            PrimitiveBuilder.RemoveCollidersRecursive(root);
            BoxCollider col = root.AddComponent<BoxCollider>();
            col.center = new Vector3(0f, 1.6f, 0f);
            col.size = type == BuildingType.Diwan ? new Vector3(7f, 4.5f, 6f)
                : type == BuildingType.Wall ? new Vector3(3.2f, 3f, 1.2f)
                : new Vector3(4f, 3.6f, 4f);

            Building building = root.AddComponent<Building>();
            building.Init(type, isEnemy);
            return building;
        }

        private static Material WallMat(bool enemy) => enemy ? MaterialFactory.EnemyMud : MaterialFactory.Mud;

        private static void Merlons(Transform p, float width, float y, float z, Material mat)
        {
            int count = Mathf.Max(3, Mathf.RoundToInt(width / 0.55f));
            for (int i = 0; i < count; i++)
            {
                float x = -width / 2f + (i + 0.5f) * (width / count);
                GameObject tooth = PrimitiveBuilder.Box(p, "Merlon", new Vector3(x, y, z),
                    new Vector3(0.34f, 0.34f, 0.18f), mat);
                tooth.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
        }

        private static void WhiteTriangles(Transform p, float width, float y, float z)
        {
            int count = Mathf.Max(3, Mathf.RoundToInt(width / 0.8f));
            for (int i = 0; i < count; i++)
            {
                float x = -width / 2f + (i + 0.5f) * (width / count);
                GameObject tri = PrimitiveBuilder.Box(p, "WhiteTriangle", new Vector3(x, y, z),
                    new Vector3(0.30f, 0.30f, 0.05f), MaterialFactory.Whitewash);
                tri.transform.localRotation = Quaternion.Euler(0f, 0f, 45f);
            }
        }

        private static void SaduBand(Transform p, float width, float y, float z)
        {
            PrimitiveBuilder.Box(p, "SaduRed", new Vector3(0f, y, z), new Vector3(width, 0.16f, 0.05f), MaterialFactory.SaduRed);
            PrimitiveBuilder.Box(p, "SaduBlack", new Vector3(0f, y - 0.18f, z), new Vector3(width, 0.10f, 0.05f), MaterialFactory.SaduBlack);
            PrimitiveBuilder.Box(p, "SaduOrange", new Vector3(0f, y + 0.18f, z), new Vector3(width, 0.08f, 0.05f), MaterialFactory.SaduOrange);
        }

        private static void Beams(Transform p, float width, float y, float z)
        {
            int count = Mathf.Max(3, Mathf.RoundToInt(width / 0.9f));
            for (int i = 0; i < count; i++)
            {
                float x = -width / 2f + (i + 0.5f) * (width / count);
                GameObject beam = PrimitiveBuilder.Cylinder(p, "Beam", new Vector3(x, y, z),
                    new Vector3(0.11f, 0.45f, 0.11f), MaterialFactory.WoodDark);
                beam.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }
        }

        private static void DoorAndWindows(Transform p, float frontZ, float doorHeight = 1.5f)
        {
            PrimitiveBuilder.Box(p, "Door", new Vector3(0f, doorHeight / 2f, frontZ),
                new Vector3(0.85f, doorHeight, 0.08f), MaterialFactory.WoodDark);
            // Studded door: small gold dots.
            for (int r = 0; r < 3; r++)
                for (int c = -1; c <= 1; c++)
                    PrimitiveBuilder.Sphere(p, "Stud", new Vector3(c * 0.26f, 0.4f + r * 0.45f, frontZ + 0.06f),
                        Vector3.one * 0.07f, MaterialFactory.Gold);
            PrimitiveBuilder.Box(p, "WindowL", new Vector3(-1.15f, 1.75f, frontZ),
                new Vector3(0.45f, 0.55f, 0.06f), MaterialFactory.WindowLit);
            PrimitiveBuilder.Box(p, "WindowR", new Vector3(1.15f, 1.75f, frontZ),
                new Vector3(0.45f, 0.55f, 0.06f), MaterialFactory.WindowLit);
        }

        private static void Banner(Transform p, Vector3 pos, Material cloth)
        {
            PrimitiveBuilder.Cylinder(p, "BannerPole", pos + new Vector3(0f, 1.1f, 0f),
                new Vector3(0.06f, 1.2f, 0.06f), MaterialFactory.WoodDark);
            GameObject flag = PrimitiveBuilder.Box(p, "Banner", pos + new Vector3(0.55f, 1.95f, 0f),
                new Vector3(1.1f, 0.65f, 0.04f), cloth);
            flag.AddComponent<BannerWave>();
            PrimitiveBuilder.Box(p, "BannerStripe", pos + new Vector3(0.55f, 1.95f, 0.035f),
                new Vector3(1.1f, 0.14f, 0.02f), MaterialFactory.Whitewash);
        }

        private static void BuildHouse(Transform p, bool enemy, float s)
        {
            Material wall = WallMat(enemy);
            PrimitiveBuilder.Box(p, "Body", new Vector3(0f, 1.25f * s, 0f), new Vector3(3.6f * s, 2.5f * s, 3.2f * s), wall);
            PrimitiveBuilder.Box(p, "Parapet", new Vector3(0f, 2.65f * s, 0f), new Vector3(3.85f * s, 0.35f * s, 3.45f * s), MaterialFactory.MudLight);
            Merlons(p, 3.7f * s, 3.0f * s, 1.68f * s, wall);
            Merlons(p, 3.7f * s, 3.0f * s, -1.68f * s, wall);
            WhiteTriangles(p, 3.4f * s, 2.25f * s, 1.63f * s);
            SaduBand(p, 3.6f * s, 0.55f * s, 1.63f * s);
            Beams(p, 3.4f * s, 2.05f * s, 1.75f * s);
            DoorAndWindows(p, 1.63f * s, 1.5f * s);
            // Lantern by the door.
            PrimitiveBuilder.Sphere(p, "Lantern", new Vector3(0.75f * s, 1.9f * s, 1.85f * s), Vector3.one * 0.20f, MaterialFactory.Lantern);
        }

        private static void BuildDiwan(Transform p, bool enemy)
        {
            Material wall = WallMat(enemy);
            PrimitiveBuilder.Box(p, "Body", new Vector3(0f, 1.7f, 0f), new Vector3(6.4f, 3.4f, 5.2f), wall);
            PrimitiveBuilder.Box(p, "Upper", new Vector3(0f, 4.0f, -0.4f), new Vector3(4.6f, 1.6f, 3.8f), MaterialFactory.MudLight);
            PrimitiveBuilder.Box(p, "Parapet", new Vector3(0f, 4.95f, -0.4f), new Vector3(4.9f, 0.35f, 4.1f), wall);
            Merlons(p, 4.8f, 5.35f, 1.6f, wall);
            Merlons(p, 6.4f, 3.65f, 2.65f, wall);
            WhiteTriangles(p, 6.0f, 3.0f, 2.63f);
            WhiteTriangles(p, 4.2f, 4.55f, 1.53f);
            SaduBand(p, 6.4f, 0.7f, 2.63f);
            Beams(p, 6.0f, 2.7f, 2.78f);
            DoorAndWindows(p, 2.63f, 2.0f);
            PrimitiveBuilder.Box(p, "UpperWindow", new Vector3(0f, 4.15f, 1.53f),
                new Vector3(0.7f, 0.8f, 0.06f), MaterialFactory.WindowLit);
            Banner(p, new Vector3(0f, 5.1f, -0.4f), MaterialFactory.SaduRed);
            // Majlis fire in front: stones, logs, flame, coffee pot silhouette.
            GameObject fire = new GameObject("MajlisFire");
            fire.transform.SetParent(p, false);
            fire.transform.localPosition = new Vector3(0f, 0f, 4.3f);
            for (int i = 0; i < 8; i++)
            {
                float a = i / 8f * Mathf.PI * 2f;
                PrimitiveBuilder.Sphere(fire.transform, "Stone",
                    new Vector3(Mathf.Cos(a) * 0.65f, 0.14f, Mathf.Sin(a) * 0.65f),
                    Vector3.one * 0.30f, MaterialFactory.Rock);
            }
            PrimitiveBuilder.Cone(fire.transform, "Flame", new Vector3(0f, 0.1f, 0f), 0.42f, 1.0f, MaterialFactory.Fire, 8);
            Light light = fire.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = new Color(1f, 0.55f, 0.22f);
            light.intensity = 1.4f;
            light.range = 9f;
            light.transform.localPosition = new Vector3(0f, 1.1f, 0f);
            fire.AddComponent<FireFlicker>();
            // Sadu rug.
            PrimitiveBuilder.Box(p, "Rug", new Vector3(0f, 0.04f, 4.3f), new Vector3(3.4f, 0.06f, 2.2f), MaterialFactory.SaduRed);
            PrimitiveBuilder.Box(p, "RugStripe", new Vector3(0f, 0.08f, 4.3f), new Vector3(3.4f, 0.03f, 0.35f), MaterialFactory.SaduBlack);
        }

        private static void BuildWell(Transform p)
        {
            PrimitiveBuilder.Cylinder(p, "Ring", new Vector3(0f, 0.45f, 0f), new Vector3(1.7f, 0.45f, 1.7f), MaterialFactory.MudDark);
            PrimitiveBuilder.Cylinder(p, "WaterDisc", new Vector3(0f, 0.82f, 0f), new Vector3(1.35f, 0.06f, 1.35f), MaterialFactory.Water);
            PrimitiveBuilder.Cylinder(p, "PostL", new Vector3(-1.0f, 1.2f, 0f), new Vector3(0.12f, 1.2f, 0.12f), MaterialFactory.Wood);
            PrimitiveBuilder.Cylinder(p, "PostR", new Vector3(1.0f, 1.2f, 0f), new Vector3(0.12f, 1.2f, 0.12f), MaterialFactory.Wood);
            GameObject bar = PrimitiveBuilder.Cylinder(p, "Bar", new Vector3(0f, 2.35f, 0f), new Vector3(0.10f, 1.1f, 0.10f), MaterialFactory.WoodDark);
            bar.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            PrimitiveBuilder.Cylinder(p, "Rope", new Vector3(0f, 1.7f, 0f), new Vector3(0.03f, 0.65f, 0.03f), MaterialFactory.TentCloth);
            PrimitiveBuilder.Cylinder(p, "Bucket", new Vector3(0f, 1.0f, 0f), new Vector3(0.42f, 0.28f, 0.42f), MaterialFactory.Wood);
            PrimitiveBuilder.Box(p, "Trough", new Vector3(1.7f, 0.25f, 0.6f), new Vector3(1.4f, 0.5f, 0.6f), MaterialFactory.Mud);
            PrimitiveBuilder.Box(p, "TroughWater", new Vector3(1.7f, 0.52f, 0.6f), new Vector3(1.25f, 0.06f, 0.45f), MaterialFactory.Water);
        }

        private static void BuildGoldMine(Transform p)
        {
            PrimitiveBuilder.Sphere(p, "Mound", new Vector3(0f, 0.4f, -0.4f), new Vector3(3.6f, 2.2f, 3.2f), MaterialFactory.Rock);
            PrimitiveBuilder.Box(p, "Entrance", new Vector3(0f, 0.85f, 1.25f), new Vector3(1.2f, 1.7f, 0.3f), MaterialFactory.SaduBlack);
            PrimitiveBuilder.Box(p, "Lintel", new Vector3(0f, 1.85f, 1.3f), new Vector3(1.7f, 0.28f, 0.35f), MaterialFactory.WoodDark);
            PrimitiveBuilder.Cylinder(p, "PostL", new Vector3(-0.8f, 0.9f, 1.3f), new Vector3(0.13f, 0.9f, 0.13f), MaterialFactory.Wood);
            PrimitiveBuilder.Cylinder(p, "PostR", new Vector3(0.8f, 0.9f, 1.3f), new Vector3(0.13f, 0.9f, 0.13f), MaterialFactory.Wood);
            System.Random rng = new System.Random(7);
            for (int i = 0; i < 9; i++)
            {
                float x = (float)(rng.NextDouble() * 2.6 - 1.3);
                float y = 0.5f + (float)rng.NextDouble() * 1.3f;
                PrimitiveBuilder.Sphere(p, "GoldNugget", new Vector3(x, y, 1.05f),
                    Vector3.one * (0.16f + (float)rng.NextDouble() * 0.14f), MaterialFactory.Gold);
            }
            PrimitiveBuilder.Box(p, "Cart", new Vector3(1.6f, 0.4f, 1.5f), new Vector3(0.9f, 0.55f, 0.7f), MaterialFactory.Wood);
            PrimitiveBuilder.Sphere(p, "CartGold", new Vector3(1.6f, 0.75f, 1.5f), new Vector3(0.8f, 0.35f, 0.6f), MaterialFactory.Gold);
        }

        private static void BuildBarracks(Transform p, bool enemy)
        {
            PrimitiveBuilder.Cone(p, "Tent", new Vector3(-0.7f, 0f, -0.4f), 2.1f, 2.6f, MaterialFactory.TentCloth, 8);
            PrimitiveBuilder.Box(p, "TentDoor", new Vector3(-0.7f, 0.75f, 1.45f), new Vector3(0.8f, 1.5f, 0.08f), MaterialFactory.SaduBlack);
            SaduBand(p, 1.6f, 1.75f, 1.30f);
            Banner(p, new Vector3(1.5f, 0f, 0.6f), enemy ? MaterialFactory.SaduBlack : MaterialFactory.SaduRed);
            // Training dummies.
            for (int i = 0; i < 2; i++)
            {
                float x = 1.1f + i * 0.9f;
                PrimitiveBuilder.Cylinder(p, "DummyPost", new Vector3(x, 0.7f, -1.2f), new Vector3(0.09f, 0.7f, 0.09f), MaterialFactory.WoodDark);
                PrimitiveBuilder.Sphere(p, "DummyHead", new Vector3(x, 1.55f, -1.2f), Vector3.one * 0.34f, MaterialFactory.SandDark);
                GameObject arms = PrimitiveBuilder.Cylinder(p, "DummyArms", new Vector3(x, 1.15f, -1.2f), new Vector3(0.07f, 0.55f, 0.07f), MaterialFactory.Wood);
                arms.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            }
        }

        private static void BuildTower(Transform p, bool enemy)
        {
            Material wall = WallMat(enemy);
            PrimitiveBuilder.Cylinder(p, "Shaft", new Vector3(0f, 2.4f, 0f), new Vector3(1.9f, 2.4f, 1.9f), wall);
            PrimitiveBuilder.Cylinder(p, "Collar", new Vector3(0f, 4.85f, 0f), new Vector3(2.3f, 0.28f, 2.3f), MaterialFactory.MudLight);
            for (int i = 0; i < 10; i++)
            {
                float a = i / 10f * Mathf.PI * 2f;
                GameObject tooth = PrimitiveBuilder.Box(p, "Merlon",
                    new Vector3(Mathf.Cos(a) * 1.05f, 5.25f, Mathf.Sin(a) * 1.05f),
                    new Vector3(0.32f, 0.32f, 0.16f), wall);
                tooth.transform.localRotation = Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 45f);
            }
            PrimitiveBuilder.Box(p, "Door", new Vector3(0f, 0.75f, 0.98f), new Vector3(0.7f, 1.5f, 0.08f), MaterialFactory.WoodDark);
            PrimitiveBuilder.Box(p, "Window", new Vector3(0f, 3.6f, 0.98f), new Vector3(0.4f, 0.6f, 0.06f), MaterialFactory.WindowLit);
            WhiteTriangles(p, 1.6f, 4.35f, 1.0f);
            Banner(p, new Vector3(0f, 5.0f, 0f), enemy ? MaterialFactory.SaduBlack : MaterialFactory.SaduOrange);
        }

        private static void BuildWall(Transform p, bool enemy)
        {
            Material wall = WallMat(enemy);
            PrimitiveBuilder.Box(p, "WallBody", new Vector3(0f, 1.35f, 0f), new Vector3(3.2f, 2.7f, 0.9f), wall);
            PrimitiveBuilder.Box(p, "WallTop", new Vector3(0f, 2.85f, 0f), new Vector3(3.4f, 0.3f, 1.1f), MaterialFactory.MudLight);
            Merlons(p, 3.2f, 3.25f, 0.45f, wall);
            WhiteTriangles(p, 3.0f, 2.2f, 0.48f);
        }

        private static void BuildMarket(Transform p)
        {
            for (int stall = -1; stall <= 1; stall += 2)
            {
                float x = stall * 1.25f;
                PrimitiveBuilder.Box(p, "Counter", new Vector3(x, 0.5f, 0.4f), new Vector3(2.0f, 1.0f, 1.1f), MaterialFactory.Wood);
                for (int i = 0; i < 4; i++)
                {
                    float px = x + (i % 2 == 0 ? -0.9f : 0.9f);
                    float pz = i < 2 ? -0.2f : 1.0f;
                    PrimitiveBuilder.Cylinder(p, "StallPost", new Vector3(px, 1.1f, pz), new Vector3(0.07f, 1.1f, 0.07f), MaterialFactory.WoodDark);
                }
                GameObject canopy = PrimitiveBuilder.Box(p, "Canopy", new Vector3(x, 2.3f, 0.4f),
                    new Vector3(2.3f, 0.10f, 1.7f), stall < 0 ? MaterialFactory.SaduRed : MaterialFactory.SaduOrange);
                canopy.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);
                // Goods: dates, pots, cloth.
                PrimitiveBuilder.Sphere(p, "Dates", new Vector3(x - 0.5f, 1.15f, 0.4f), new Vector3(0.7f, 0.35f, 0.7f), MaterialFactory.SaduOrange);
                PrimitiveBuilder.Cylinder(p, "Pot", new Vector3(x + 0.45f, 1.25f, 0.4f), new Vector3(0.45f, 0.35f, 0.45f), MaterialFactory.MudDark);
                PrimitiveBuilder.Box(p, "Cloth", new Vector3(x, 1.1f, 0.85f), new Vector3(0.8f, 0.18f, 0.4f), MaterialFactory.SaduRed);
            }
        }

        public static void BuildGate(Transform parent, Vector3 position, float yaw)
        {
            GameObject gate = new GameObject("Gate");
            gate.transform.SetParent(parent, false);
            gate.transform.position = position;
            gate.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            Transform p = gate.transform;
            PrimitiveBuilder.Box(p, "PillarL", new Vector3(-2.2f, 2.0f, 0f), new Vector3(1.2f, 4.0f, 1.4f), MaterialFactory.Mud);
            PrimitiveBuilder.Box(p, "PillarR", new Vector3(2.2f, 2.0f, 0f), new Vector3(1.2f, 4.0f, 1.4f), MaterialFactory.Mud);
            PrimitiveBuilder.Box(p, "Lintel", new Vector3(0f, 4.35f, 0f), new Vector3(5.8f, 0.8f, 1.5f), MaterialFactory.MudLight);
            Merlons(p, 5.8f, 5.0f, 0.7f, MaterialFactory.Mud);
            WhiteTriangles(p, 5.2f, 4.35f, 0.78f);
            PrimitiveBuilder.Box(p, "DoorL", new Vector3(-0.85f, 1.5f, 0.25f), new Vector3(1.6f, 3.0f, 0.14f), MaterialFactory.WoodDark);
            PrimitiveBuilder.Box(p, "DoorR", new Vector3(0.85f, 1.5f, 0.25f), new Vector3(1.6f, 3.0f, 0.14f), MaterialFactory.WoodDark);
            Banner(p, new Vector3(0f, 4.7f, 0f), MaterialFactory.SaduRed);
            PrimitiveBuilder.Sphere(p, "LanternL", new Vector3(-2.2f, 3.4f, 0.95f), Vector3.one * 0.26f, MaterialFactory.Lantern);
            PrimitiveBuilder.Sphere(p, "LanternR", new Vector3(2.2f, 3.4f, 0.95f), Vector3.one * 0.26f, MaterialFactory.Lantern);
            PrimitiveBuilder.RemoveCollidersRecursive(gate);
        }
    }

    public class BannerWave : MonoBehaviour
    {
        private float _phase;
        private void Start() { _phase = Random.value * 6.28f; }
        private void Update()
        {
            transform.localRotation = Quaternion.Euler(0f, Mathf.Sin(Time.time * 2.4f + _phase) * 14f, 0f);
        }
    }

    public class FireFlicker : MonoBehaviour
    {
        private Light _light;
        private void Start() { _light = GetComponentInChildren<Light>(); }
        private void Update()
        {
            if (_light != null)
                _light.intensity = 1.25f + Mathf.PerlinNoise(Time.time * 6f, 0f) * 0.55f;
        }
    }
}
