using System;
using System.Collections.Generic;
using UnityEngine;

namespace DesertTribes
{
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        public SaveData Data { get; private set; }
        public List<Building> PlayerBuildings { get; } = new List<Building>();
        public List<Building> EnemyBuildings { get; } = new List<Building>();
        public Transform VillageRoot;
        public Transform EnemyRoot;
        public Transform UnitsRoot;
        public bool InRaid;

        public event Action OnResourcesChanged;
        public event Action<string> OnMessage;

        private float _productionTimer;

        private void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
            Data = SaveSystem.Load() ?? new SaveData();
        }

        public void NotifyResources() => OnResourcesChanged?.Invoke();
        public void ShowMessage(string message) => OnMessage?.Invoke(message);

        public int TroopCount(TroopType type)
        {
            switch (type)
            {
                case TroopType.Archer: return Data.archers;
                case TroopType.CamelRider: return Data.camelRiders;
                case TroopType.Giant: return Data.giants;
                default: return Data.spearmen;
            }
        }

        public int TotalTroops => Data.spearmen + Data.archers + Data.camelRiders + Data.giants;

        public void AddTroop(TroopType type, int amount)
        {
            switch (type)
            {
                case TroopType.Archer: Data.archers += amount; break;
                case TroopType.CamelRider: Data.camelRiders += amount; break;
                case TroopType.Giant: Data.giants += amount; break;
                default: Data.spearmen += amount; break;
            }
            NotifyResources();
        }

        public bool Train(TroopType type)
        {
            int cost = Balance.TroopWaterCost(type);
            if (Data.water < cost)
            {
                ShowMessage("الماء لا يكفي للتدريب، ابنِ بئرًا أو انتظر الإنتاج");
                return false;
            }
            Data.water -= cost;
            AddTroop(type, 1);
            ShowMessage("تم تدريب " + Balance.TroopNameAr(type));
            Save();
            return true;
        }

        public bool TrySpendGold(int amount)
        {
            if (Data.gold < amount)
            {
                ShowMessage("الذهب لا يكفي، ابنِ منجمًا أو اغزُ قرية");
                return false;
            }
            Data.gold -= amount;
            NotifyResources();
            return true;
        }

        public void RegisterPlayerBuilding(Building building, bool addToSave)
        {
            PlayerBuildings.Add(building);
            if (addToSave)
            {
                Data.buildings.Add(new BuildingData
                {
                    type = (int)building.Type,
                    x = building.transform.position.x,
                    z = building.transform.position.z,
                    level = building.Level
                });
            }
        }

        public void Save()
        {
            // Rebuild saved building list from live player buildings that belong to the save.
            // Decorative perimeter walls/gate are not in PlayerBuildings, so they never duplicate.
            Data.buildings.Clear();
            foreach (Building b in PlayerBuildings)
            {
                if (b == null) continue;
                Data.buildings.Add(new BuildingData
                {
                    type = (int)b.Type,
                    x = b.transform.position.x,
                    z = b.transform.position.z,
                    level = b.Level
                });
            }
            SaveSystem.Save(Data);
            NotifyResources();
        }

        private void Update()
        {
            // Gentle production so the village economy moves without waiting timers.
            _productionTimer += Time.deltaTime;
            if (_productionTimer < 6f) return;
            _productionTimer = 0f;
            int waterGain = 0, goldGain = 0;
            foreach (Building b in PlayerBuildings)
            {
                if (b == null || b.IsDestroyed) continue;
                if (b.Type == BuildingType.Well) waterGain += 3;
                if (b.Type == BuildingType.GoldMine) goldGain += 3;
                if (b.Type == BuildingType.Market) goldGain += 2;
            }
            if (waterGain > 0 || goldGain > 0)
            {
                Data.water += waterGain;
                Data.gold += goldGain;
                NotifyResources();
            }
        }
    }
}
