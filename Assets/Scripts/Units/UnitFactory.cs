using UnityEngine;

namespace DesertTribes
{
    /// <summary>Small troops relative to buildings, as in classic village raids.</summary>
    public static class UnitFactory
    {
        public static GameObject CreateTroop(TroopType type, Vector3 position, Transform parent, bool enemy = false)
        {
            GameObject root = new GameObject((enemy ? "Enemy_" : "") + type);
            root.transform.SetParent(parent, false);
            root.transform.position = position;

            Material cloth = enemy ? MaterialFactory.SaduBlack : MaterialFactory.Thobe;
            Material accent = enemy ? MaterialFactory.SaduOrange : MaterialFactory.SaduRed;

            switch (type)
            {
                case TroopType.Giant: BuildGiant(root.transform, cloth, accent); break;
                case TroopType.CamelRider: BuildCamelRider(root.transform, cloth, accent); break;
                case TroopType.Archer: BuildMan(root.transform, cloth, accent, true); break;
                default: BuildMan(root.transform, cloth, accent, false); break;
            }

            PrimitiveBuilder.RemoveCollidersRecursive(root);
            return root;
        }

        private static void BuildMan(Transform p, Material cloth, Material accent, bool archer)
        {
            // ~0.95 m tall: deliberately small beside 3 m houses.
            PrimitiveBuilder.Cylinder(p, "Body", new Vector3(0f, 0.42f, 0f),
                new Vector3(0.34f, 0.42f, 0.34f), cloth);
            PrimitiveBuilder.Sphere(p, "Head", new Vector3(0f, 0.98f, 0f),
                Vector3.one * 0.30f, MaterialFactory.Skin);
            PrimitiveBuilder.Cylinder(p, "Headcloth", new Vector3(0f, 1.08f, 0f),
                new Vector3(0.36f, 0.10f, 0.36f), MaterialFactory.Whitewash);
            PrimitiveBuilder.Cylinder(p, "Agal", new Vector3(0f, 1.16f, 0f),
                new Vector3(0.34f, 0.045f, 0.34f), MaterialFactory.SaduBlack);
            PrimitiveBuilder.Box(p, "Sash", new Vector3(0f, 0.58f, 0.16f),
                new Vector3(0.36f, 0.14f, 0.05f), accent);

            if (archer)
            {
                GameObject bow = PrimitiveBuilder.Cylinder(p, "Bow", new Vector3(0.30f, 0.72f, 0.18f),
                    new Vector3(0.035f, 0.42f, 0.035f), MaterialFactory.WoodDark);
                bow.transform.localRotation = Quaternion.Euler(0f, 0f, 18f);
                PrimitiveBuilder.Box(p, "Quiver", new Vector3(-0.22f, 0.72f, -0.16f),
                    new Vector3(0.14f, 0.45f, 0.14f), MaterialFactory.Wood);
            }
            else
            {
                GameObject spear = PrimitiveBuilder.Cylinder(p, "Spear", new Vector3(0.30f, 0.85f, 0.10f),
                    new Vector3(0.03f, 0.85f, 0.03f), MaterialFactory.WoodDark);
                spear.transform.localRotation = Quaternion.Euler(14f, 0f, -8f);
                PrimitiveBuilder.Cone(p, "SpearTip", new Vector3(0.42f, 1.62f, 0.30f),
                    0.07f, 0.28f, MaterialFactory.Rock, 6);
                PrimitiveBuilder.Cylinder(p, "Shield", new Vector3(-0.30f, 0.55f, 0.14f),
                    new Vector3(0.42f, 0.05f, 0.42f), accent)
                    .transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }
        }

        private static void BuildGiant(Transform p, Material cloth, Material accent)
        {
            PrimitiveBuilder.Cylinder(p, "Body", new Vector3(0f, 0.95f, 0f),
                new Vector3(0.85f, 0.95f, 0.85f), cloth);
            PrimitiveBuilder.Sphere(p, "Head", new Vector3(0f, 2.15f, 0f),
                Vector3.one * 0.62f, MaterialFactory.Skin);
            PrimitiveBuilder.Cylinder(p, "Headcloth", new Vector3(0f, 2.38f, 0f),
                new Vector3(0.72f, 0.20f, 0.72f), accent);
            PrimitiveBuilder.Box(p, "Belt", new Vector3(0f, 1.15f, 0.40f),
                new Vector3(0.9f, 0.28f, 0.08f), MaterialFactory.WoodDark);
            GameObject club = PrimitiveBuilder.Cylinder(p, "Club", new Vector3(0.75f, 1.25f, 0.25f),
                new Vector3(0.14f, 0.85f, 0.14f), MaterialFactory.WoodDark);
            club.transform.localRotation = Quaternion.Euler(20f, 0f, -24f);
        }

        private static void BuildCamelRider(Transform p, Material cloth, Material accent)
        {
            // Camel body, hump, neck, head, legs, tail.
            PrimitiveBuilder.Sphere(p, "CamelBody", new Vector3(0f, 1.05f, 0f),
                new Vector3(0.75f, 0.85f, 1.65f), MaterialFactory.Camel);
            PrimitiveBuilder.Sphere(p, "Hump", new Vector3(0f, 1.62f, -0.05f),
                new Vector3(0.55f, 0.55f, 0.75f), MaterialFactory.Camel);
            GameObject neck = PrimitiveBuilder.Cylinder(p, "Neck", new Vector3(0f, 1.55f, 0.95f),
                new Vector3(0.26f, 0.62f, 0.26f), MaterialFactory.Camel);
            neck.transform.localRotation = Quaternion.Euler(-38f, 0f, 0f);
            PrimitiveBuilder.Box(p, "CamelHead", new Vector3(0f, 2.12f, 1.38f),
                new Vector3(0.34f, 0.36f, 0.68f), MaterialFactory.Camel);
            for (int i = 0; i < 4; i++)
            {
                float x = i % 2 == 0 ? -0.28f : 0.28f;
                float z = i < 2 ? 0.58f : -0.58f;
                PrimitiveBuilder.Cylinder(p, "Leg", new Vector3(x, 0.48f, z),
                    new Vector3(0.15f, 0.48f, 0.15f), MaterialFactory.Camel);
            }
            PrimitiveBuilder.Cylinder(p, "Tail", new Vector3(0f, 1.0f, -0.92f),
                new Vector3(0.06f, 0.45f, 0.06f), MaterialFactory.WoodDark);
            // Sadu saddle + rider.
            PrimitiveBuilder.Box(p, "Saddle", new Vector3(0f, 1.92f, -0.05f),
                new Vector3(0.85f, 0.16f, 0.95f), MaterialFactory.SaduRed);
            PrimitiveBuilder.Box(p, "SaddleStripe", new Vector3(0f, 1.95f, -0.05f),
                new Vector3(0.87f, 0.08f, 0.30f), MaterialFactory.SaduBlack);
            GameObject rider = new GameObject("Rider");
            rider.transform.SetParent(p, false);
            rider.transform.localPosition = new Vector3(0f, 1.95f, -0.05f);
            BuildMan(rider.transform, cloth, accent, false);
        }

        public static GameObject CreateVillager(Vector3 position, Transform parent)
        {
            GameObject root = CreateTroop(TroopType.Spearman, position, parent);
            root.name = "Villager";
            // Villagers carry a water jar instead of fighting.
            PrimitiveBuilder.Sphere(root.transform, "Jar", new Vector3(0.34f, 0.62f, 0f),
                new Vector3(0.34f, 0.46f, 0.34f), MaterialFactory.MudDark);
            root.AddComponent<VillagerWander>();
            return root;
        }

        public static GameObject CreateCamel(Vector3 position, Transform parent, float yaw)
        {
            GameObject root = new GameObject("Camel");
            root.transform.SetParent(parent, false);
            root.transform.position = position;
            root.transform.rotation = Quaternion.Euler(0f, yaw, 0f);
            BuildCamelRider(root.transform, MaterialFactory.Thobe, MaterialFactory.SaduRed);
            Transform rider = root.transform.Find("Rider");
            if (rider != null) Object.Destroy(rider.gameObject);
            PrimitiveBuilder.RemoveCollidersRecursive(root);
            root.AddComponent<VillagerWander>().Speed = 0.55f;
            return root;
        }
    }

    public class VillagerWander : MonoBehaviour
    {
        public float Speed = 1.1f;
        private Vector3 _target;
        private float _wait;

        private void Start() { PickTarget(); }

        private void PickTarget()
        {
            float a = Random.value * Mathf.PI * 2f;
            float d = 4f + Random.value * 13f;
            _target = new Vector3(Mathf.Cos(a) * d, 0f, Mathf.Sin(a) * d);
        }

        private void Update()
        {
            if (_wait > 0f) { _wait -= Time.deltaTime; return; }
            Vector3 to = _target - transform.position;
            to.y = 0f;
            if (to.magnitude < 0.4f)
            {
                _wait = 1.5f + Random.value * 3f;
                PickTarget();
                return;
            }
            transform.position += to.normalized * Speed * Time.deltaTime;
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(to.normalized), Time.deltaTime * 4f);
            // Gentle bob while walking.
            Vector3 pos = transform.position;
            pos.y = Mathf.Abs(Mathf.Sin(Time.time * 7f)) * 0.05f;
            transform.position = pos;
        }
    }
}
