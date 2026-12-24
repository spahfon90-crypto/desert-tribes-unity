using System.Collections.Generic;
using UnityEngine;

namespace DesertTribes
{
    /// <summary>
    /// A raid on a rival village east of home. Deploy waves from the south,
    /// towers shoot back, destroying the diwan wins loot.
    /// </summary>
    public class RaidSystem : MonoBehaviour
    {
        public static RaidSystem Instance { get; private set; }
        public static readonly Vector3 EnemyCenter = new Vector3(95f, 0f, 0f);

        private readonly List<UnitCombat> _deployed = new List<UnitCombat>();
        private readonly Dictionary<Building, float> _towerTimers = new Dictionary<Building, float>();
        private bool _raidFinished;
        private CameraController _camera;

        private void Awake() { Instance = this; }

        public void Init(CameraController camera) { _camera = camera; }

        public void StartRaid()
        {
            if (GameManager.Instance.TotalTroops <= 0)
            {
                GameManager.Instance.ShowMessage("درّب قوات أولًا من زر التدريب");
                return;
            }
            BuildEnemyVillage();
            GameManager.Instance.InRaid = true;
            _raidFinished = false;
            _deployed.Clear();
            _camera.FocusOn(EnemyCenter, 38f);
            GameManager.Instance.ShowMessage("قرية الخصم أمامك — انشر موجة من الجنوب");
            HudUI.Instance?.RefreshPanels();
        }

        public void ReturnHome()
        {
            foreach (UnitCombat unit in _deployed)
                if (unit != null) Destroy(unit.gameObject);
            _deployed.Clear();
            GameManager.Instance.InRaid = false;
            _camera.FocusOn(Vector3.zero, 34f);
            HudUI.Instance?.RefreshPanels();
        }

        public void DeployWave()
        {
            if (!GameManager.Instance.InRaid || _raidFinished) return;
            GameManager gm = GameManager.Instance;
            int budget = 10;
            int spawned = 0;
            // Mixed wave: giants first as a shield, then riders, spears, archers.
            TroopType[] order = { TroopType.Giant, TroopType.CamelRider, TroopType.Spearman, TroopType.Archer };
            foreach (TroopType type in order)
            {
                while (budget > 0 && gm.TroopCount(type) > 0)
                {
                    int slotCost = type == TroopType.Giant ? 4 : type == TroopType.CamelRider ? 2 : 1;
                    if (slotCost > budget && spawned > 0) break;
                    budget -= slotCost;
                    gm.AddTroop(type, -1);
                    SpawnUnit(type, spawned);
                    spawned++;
                    if (budget <= 0) break;
                }
                if (budget <= 0) break;
            }

            if (spawned == 0)
                gm.ShowMessage("لا قوات متبقية للنشر");
            else
                gm.ShowMessage("انطلقت موجة من " + spawned + " مقاتلًا");
            gm.Save();
            HudUI.Instance?.RefreshPanels();
        }

        private void SpawnUnit(TroopType type, int index)
        {
            float x = EnemyCenter.x - 9f + (index % 7) * 3f;
            float z = EnemyCenter.z - 19f - (index / 7) * 2.4f;
            Vector3 pos = new Vector3(x, 0f, z);
            GameObject go = UnitFactory.CreateTroop(type, pos, GameManager.Instance.UnitsRoot);
            UnitCombat combat = go.AddComponent<UnitCombat>();
            combat.Init(type);
            _deployed.Add(combat);
        }

        private void BuildEnemyVillage()
        {
            GameManager gm = GameManager.Instance;
            // Clear the whole enemy root (buildings and palms) so repeated
            // raids never stack duplicate scenery.
            for (int i = gm.EnemyRoot.childCount - 1; i >= 0; i--)
                Destroy(gm.EnemyRoot.GetChild(i).gameObject);
            gm.EnemyBuildings.Clear();
            _towerTimers.Clear();

            Transform root = gm.EnemyRoot;
            void Add(BuildingType type, float x, float z, float yaw = 0f)
            {
                Building b = BuildingFactory.Create(type, EnemyCenter + new Vector3(x, 0f, z), root, isEnemy: true, yaw: yaw);
                gm.EnemyBuildings.Add(b);
            }

            Add(BuildingType.Diwan, 0f, 4f, 180f);
            Add(BuildingType.House, -8f, 2f, 90f);
            Add(BuildingType.House, 8f, 2f, -90f);
            Add(BuildingType.House, -7f, -7f, 20f);
            Add(BuildingType.House, 7f, -7f, -20f);
            Add(BuildingType.Well, -4f, -3f);
            Add(BuildingType.GoldMine, 5f, -3f);
            Add(BuildingType.Market, 0f, -9f);
            Add(BuildingType.Barracks, -11f, 8f, 45f);
            Add(BuildingType.Tower, -6f, 9f);
            Add(BuildingType.Tower, 6f, 9f);
            Add(BuildingType.Tower, 0f, -13f);

            // Rival wall ring with a southern gap to funnel the attack.
            for (int i = -4; i <= 4; i++)
            {
                if (Mathf.Abs(i) > 1) Add(BuildingType.Wall, i * 3.3f, -15f);
                Add(BuildingType.Wall, i * 3.3f, 14f);
                if (Mathf.Abs(i) < 4)
                {
                    Add(BuildingType.Wall, -14.5f, i * 3.3f, 90f);
                    Add(BuildingType.Wall, 14.5f, i * 3.3f, 90f);
                }
            }

            // Palms around the rival village.
            for (int i = 0; i < 7; i++)
            {
                float a = i / 7f * Mathf.PI * 2f;
                EnvironmentBuilder.BuildPalm(root,
                    EnemyCenter + new Vector3(Mathf.Cos(a) * 21f, 0f, Mathf.Sin(a) * 21f),
                    5.5f + (i % 3), a);
            }
        }

        private void Update()
        {
            if (!GameManager.Instance.InRaid || _raidFinished) return;
            UpdateTowers();
            CheckEnd();
        }

        private void UpdateTowers()
        {
            foreach (Building tower in GameManager.Instance.EnemyBuildings)
            {
                if (tower == null || tower.IsDestroyed || tower.Type != BuildingType.Tower) continue;
                float timer = _towerTimers.TryGetValue(tower, out float t) ? t : 0f;
                timer -= Time.deltaTime;
                if (timer <= 0f)
                {
                    UnitCombat nearest = null;
                    float best = 12f;
                    foreach (UnitCombat unit in _deployed)
                    {
                        if (unit == null || unit.IsDead) continue;
                        float d = Vector3.Distance(tower.transform.position, unit.transform.position);
                        if (d < best) { best = d; nearest = unit; }
                    }
                    if (nearest != null)
                    {
                        timer = 1.1f;
                        nearest.TakeDamage(26);
                        SpawnTowerShot(tower.transform.position + Vector3.up * 5.2f,
                            nearest.transform.position + Vector3.up * 0.8f);
                    }
                }
                _towerTimers[tower] = timer;
            }
        }

        private void SpawnTowerShot(Vector3 from, Vector3 to)
        {
            GameObject shot = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            shot.name = "TowerShot";
            shot.transform.position = from;
            shot.transform.localScale = Vector3.one * 0.22f;
            shot.GetComponent<Renderer>().sharedMaterial = MaterialFactory.Fire;
            PrimitiveBuilder.RemoveCollider(shot);
            shot.AddComponent<ArrowFlight>().Target = to;
        }

        private void CheckEnd()
        {
            GameManager gm = GameManager.Instance;
            Building diwan = gm.EnemyBuildings.Find(b => b != null && b.Type == BuildingType.Diwan);
            bool diwanDown = diwan == null || diwan.IsDestroyed;
            int alive = 0;
            foreach (UnitCombat u in _deployed)
                if (u != null && !u.IsDead) alive++;

            if (diwanDown)
            {
                _raidFinished = true;
                int goldLoot = 260;
                int waterLoot = 220;
                int pearlLoot = 6;
                gm.Data.gold += goldLoot;
                gm.Data.water += waterLoot;
                gm.Data.pearls += pearlLoot;
                gm.Data.raidsWon++;
                gm.Save();
                gm.ShowMessage("سقط ديوان الخصم! الغنائم: " + goldLoot + " ذهب، " +
                               waterLoot + " ماء، " + pearlLoot + " لؤلؤة");
                HudUI.Instance?.RefreshPanels();
            }
            else if (alive == 0 && gm.TotalTroops <= 0 && _deployed.Count > 0)
            {
                _raidFinished = true;
                gm.ShowMessage("انتهت قواتك قبل سقوط الديوان — درّب جيشًا أكبر وعد");
                HudUI.Instance?.RefreshPanels();
            }
        }

        public string StatusText()
        {
            GameManager gm = GameManager.Instance;
            int alive = 0;
            foreach (UnitCombat u in _deployed)
                if (u != null && !u.IsDead) alive++;
            int standing = 0;
            foreach (Building b in gm.EnemyBuildings)
                if (b != null && !b.IsDestroyed) standing++;
            return "مقاتلون في الميدان: " + alive + " | مباني الخصم القائمة: " + standing +
                   " | قوات بانتظار النشر: " + gm.TotalTroops;
        }
    }
}
