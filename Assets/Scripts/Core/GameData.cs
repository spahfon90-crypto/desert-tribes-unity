using System;
using System.Collections.Generic;

namespace DesertTribes
{
    public enum BuildingType { Diwan, House, Well, GoldMine, Barracks, Tower, Wall, Market }
    public enum TroopType { Spearman, Archer, CamelRider, Giant }

    [Serializable]
    public class BuildingData
    {
        public int type;
        public float x;
        public float z;
        public int level = 1;
    }

    [Serializable]
    public class SaveData
    {
        public int water = 500;
        public int gold = 500;
        public int pearls = 20;
        public int spearmen;
        public int archers;
        public int camelRiders;
        public int giants;
        public int raidsWon;
        public List<BuildingData> buildings = new List<BuildingData>();
    }

    public static class Balance
    {
        public static int BuildingGoldCost(BuildingType t)
        {
            switch (t)
            {
                case BuildingType.House: return 80;
                case BuildingType.Well: return 100;
                case BuildingType.GoldMine: return 120;
                case BuildingType.Barracks: return 150;
                case BuildingType.Tower: return 180;
                case BuildingType.Wall: return 20;
                case BuildingType.Market: return 140;
                default: return 0;
            }
        }

        public static int BuildingHealth(BuildingType t)
        {
            switch (t)
            {
                case BuildingType.Diwan: return 1200;
                case BuildingType.Tower: return 650;
                case BuildingType.Wall: return 500;
                case BuildingType.Barracks: return 550;
                default: return 420;
            }
        }

        public static int TroopWaterCost(TroopType t)
        {
            switch (t)
            {
                case TroopType.Archer: return 14;
                case TroopType.CamelRider: return 30;
                case TroopType.Giant: return 60;
                default: return 10;
            }
        }

        public static int TroopHealth(TroopType t)
        {
            switch (t)
            {
                case TroopType.Archer: return 55;
                case TroopType.CamelRider: return 150;
                case TroopType.Giant: return 520;
                default: return 95;
            }
        }

        public static int TroopDamage(TroopType t)
        {
            switch (t)
            {
                case TroopType.Archer: return 13;
                case TroopType.CamelRider: return 24;
                case TroopType.Giant: return 42;
                default: return 16;
            }
        }

        public static float TroopSpeed(TroopType t)
        {
            switch (t)
            {
                case TroopType.Archer: return 2.5f;
                case TroopType.CamelRider: return 4.2f;
                case TroopType.Giant: return 1.7f;
                default: return 2.8f;
            }
        }

        public static string BuildingNameAr(BuildingType t)
        {
            switch (t)
            {
                case BuildingType.Diwan: return "الديوان";
                case BuildingType.House: return "بيت طيني";
                case BuildingType.Well: return "بئر ماء";
                case BuildingType.GoldMine: return "منجم ذهب";
                case BuildingType.Barracks: return "معسكر تدريب";
                case BuildingType.Tower: return "برج دفاع";
                case BuildingType.Wall: return "سور";
                case BuildingType.Market: return "سوق";
                default: return t.ToString();
            }
        }

        public static string TroopNameAr(TroopType t)
        {
            switch (t)
            {
                case TroopType.Archer: return "رامي سهام";
                case TroopType.CamelRider: return "فارس جمل";
                case TroopType.Giant: return "عملاق";
                default: return "حامل رمح";
            }
        }
    }
}
