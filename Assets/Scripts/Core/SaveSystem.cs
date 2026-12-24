using UnityEngine;

namespace DesertTribes
{
    public static class SaveSystem
    {
        private const string Key = "DesertTribes.Save.v1";

        public static SaveData Load()
        {
            if (!PlayerPrefs.HasKey(Key)) return null;
            try
            {
                return JsonUtility.FromJson<SaveData>(PlayerPrefs.GetString(Key));
            }
            catch
            {
                return null;
            }
        }

        public static void Save(SaveData data)
        {
            PlayerPrefs.SetString(Key, JsonUtility.ToJson(data));
            PlayerPrefs.Save();
        }

        public static void Delete()
        {
            PlayerPrefs.DeleteKey(Key);
            PlayerPrefs.Save();
        }
    }
}
