using UnityEngine;
using UnityEngine.EventSystems;

namespace DesertTribes
{
    /// <summary>
    /// قبائل الصحراء — إعداد: عوض شامي — صاحب الفكرة
    /// Builds the entire game from code at startup, so the project needs no
    /// complex binary scenes or external assets. Open Assets/Scenes/Main.unity
    /// (or any empty scene) and press Play.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        private static bool _started;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoStart()
        {
            if (_started) return;
            _started = true;
            GameObject go = new GameObject("قبائل الصحراء");
            DontDestroyOnLoad(go);
            go.AddComponent<GameBootstrap>();
        }

        private void Start()
        {
            Application.targetFrameRate = 60;
            Screen.orientation = ScreenOrientation.LandscapeLeft;

            GameObject systems = new GameObject("Systems");
            systems.transform.SetParent(transform, false);
            GameManager gm = systems.AddComponent<GameManager>();
            systems.AddComponent<BuildSystem>();
            RaidSystem raid = systems.AddComponent<RaidSystem>();

            if (FindObjectOfType<EventSystem>() == null)
            {
                GameObject eventSystem = new GameObject("EventSystem");
                eventSystem.transform.SetParent(transform, false);
                eventSystem.AddComponent<EventSystem>();
                eventSystem.AddComponent<StandaloneInputModule>();
            }

            // Camera (reuse the scene camera if one exists).
            Camera cam = Camera.main;
            GameObject camGo;
            if (cam == null)
            {
                camGo = new GameObject("Main Camera");
                camGo.tag = "MainCamera";
                cam = camGo.AddComponent<Camera>();
                camGo.AddComponent<AudioListener>();
            }
            else
            {
                camGo = cam.gameObject;
            }
            cam.farClipPlane = 400f;
            cam.fieldOfView = 50f;
            cam.clearFlags = CameraClearFlags.Skybox;
            cam.backgroundColor = new Color(0.98f, 0.62f, 0.38f);
            CameraController cameraController = camGo.GetComponent<CameraController>()
                ?? camGo.AddComponent<CameraController>();
            cameraController.Target = Vector3.zero;
            cameraController.Yaw = 32f;
            cameraController.Pitch = 42f;
            cameraController.Distance = 36f;
            raid.Init(cameraController);

            EnvironmentBuilder.BuildLighting();

            GameObject world = new GameObject("World");
            world.transform.SetParent(transform, false);
            EnvironmentBuilder.BuildGround(world.transform);

            gm.VillageRoot = MakeRoot("Village");
            gm.EnemyRoot = MakeRoot("EnemyVillage");
            gm.UnitsRoot = MakeRoot("Units");

            BuildVillage(gm);
            BuildPerimeter(gm.VillageRoot);
            SpawnLife(gm.VillageRoot);

            GameObject hud = new GameObject("HudUI");
            hud.transform.SetParent(transform, false);
            hud.AddComponent<HudUI>();

            gm.NotifyResources();
            gm.ShowMessage("أهلًا بك في قبائل الصحراء يا شيخ القبيلة");
        }

        private Transform MakeRoot(string name)
        {
            GameObject go = new GameObject(name);
            go.transform.SetParent(transform, false);
            return go.transform;
        }

        private void BuildVillage(GameManager gm)
        {
            if (gm.Data.buildings.Count > 0)
            {
                foreach (BuildingData data in gm.Data.buildings)
                {
                    BuildingType type = (BuildingType)Mathf.Clamp(data.type, 0, 7);
                    Building b = BuildingFactory.Create(type,
                        new Vector3(data.x, 0f, data.z), gm.VillageRoot);
                    b.Level = Mathf.Max(1, data.level);
                    gm.RegisterPlayerBuilding(b, addToSave: false);
                }
                if (!gm.PlayerBuildings.Exists(b => b.Type == BuildingType.Diwan))
                    AddDefault(gm, BuildingType.Diwan, 0f, -6f, 0f);
                return;
            }

            // Starting village.
            AddDefault(gm, BuildingType.Diwan, 0f, -7f, 0f);
            AddDefault(gm, BuildingType.House, -8f, -5f, 90f);
            AddDefault(gm, BuildingType.House, 8f, -5f, -90f);
            AddDefault(gm, BuildingType.House, -8f, 4f, 90f);
            AddDefault(gm, BuildingType.House, 8f, 4f, -90f);
            AddDefault(gm, BuildingType.Well, -4f, 1f, 0f);
            AddDefault(gm, BuildingType.GoldMine, 12f, -11f, -30f);
            AddDefault(gm, BuildingType.Barracks, -12f, -11f, 30f);
            AddDefault(gm, BuildingType.Market, 4f, 6f, 180f);
            AddDefault(gm, BuildingType.Tower, -13f, 10f, 0f);
            AddDefault(gm, BuildingType.Tower, 13f, 10f, 0f);
            gm.Save();
        }

        private void AddDefault(GameManager gm, BuildingType type, float x, float z, float yaw)
        {
            Building b = BuildingFactory.Create(type, new Vector3(x, 0f, z), gm.VillageRoot, yaw: yaw);
            gm.RegisterPlayerBuilding(b, addToSave: false);
        }

        private void BuildPerimeter(Transform parent)
        {
            // Decorative mud walls + southern gate (not part of the save data).
            const float half = 20f;
            for (float x = -half + 1.65f; x <= half - 1.6f; x += 3.3f)
            {
                if (Mathf.Abs(x) > 3.4f)
                    BuildingFactory.Create(BuildingType.Wall, new Vector3(x, 0f, half), parent);
                BuildingFactory.Create(BuildingType.Wall, new Vector3(x, 0f, -half), parent);
            }
            for (float z = -half + 4.95f; z <= half - 4.9f; z += 3.3f)
            {
                BuildingFactory.Create(BuildingType.Wall, new Vector3(-half, 0f, z), parent, yaw: 90f);
                BuildingFactory.Create(BuildingType.Wall, new Vector3(half, 0f, z), parent, yaw: 90f);
            }
            BuildingFactory.BuildGate(parent, new Vector3(0f, 0f, half), 180f);
            // Corner towers.
            BuildingFactory.Create(BuildingType.Tower, new Vector3(-half, 0f, -half), parent);
            BuildingFactory.Create(BuildingType.Tower, new Vector3(half, 0f, -half), parent);
        }

        private void SpawnLife(Transform parent)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = i / 7f * Mathf.PI * 2f;
                UnitFactory.CreateVillager(
                    new Vector3(Mathf.Cos(a) * 7f, 0f, Mathf.Sin(a) * 7f), parent);
            }
            UnitFactory.CreateCamel(new Vector3(-15f, 0f, 14f), parent, 40f);
            UnitFactory.CreateCamel(new Vector3(15f, 0f, 13f), parent, -60f);
            UnitFactory.CreateCamel(new Vector3(24f, 0f, 20f), parent, 120f);
        }
    }
}
