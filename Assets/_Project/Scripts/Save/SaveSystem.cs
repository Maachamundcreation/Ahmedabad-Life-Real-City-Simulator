
using System;
using System.IO;
using UnityEngine;

namespace AhmedabadLife.Save
{
    /// <summary>
    /// JSON save files in Application.persistentDataPath (the app-private
    /// folder on Android). Writes are atomic: data goes to a temp file first,
    /// the previous save becomes a .bak backup, then the temp file replaces
    /// the save. A corrupt main file falls back to the backup instead of
    /// crashing or wiping the player's progress.
    /// </summary>
    public static class SaveSystem
    {
        public const int DefaultSlot = 0;

        public static string GetSavePath(int slot)
        {
            return Path.Combine(Application.persistentDataPath, "save_slot_" + slot + ".json");
        }

        public static bool Exists(int slot)
        {
            return File.Exists(GetSavePath(slot));
        }

        public static bool Save(SaveData data, int slot)
        {
            if (data == null)
            {
                Debug.LogError("[SaveSystem] Cannot save null data.");
                return false;
            }

            string path = GetSavePath(slot);
            string tempPath = path + ".tmp";
            string backupPath = path + ".bak";

            try
            {
                data.version = SaveData.CurrentVersion;
                data.lastSavedUtc = DateTime.UtcNow.ToString("o");
                File.WriteAllText(tempPath, JsonUtility.ToJson(data, true));

                if (File.Exists(path))
                {
                    File.Replace(tempPath, path, backupPath);
                }
                else
                {
                    File.Move(tempPath, path);
                }

                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError("[SaveSystem] Save failed for slot " + slot + ": " + exception.Message);
                TryDelete(tempPath);
                return false;
            }
        }

        public static bool Load(int slot, out SaveData data)
        {
            data = null;
            string path = GetSavePath(slot);

            if (TryLoadFile(path, out data))
            {
                return true;
            }

            if (TryLoadFile(path + ".bak", out data))
            {
                Debug.LogWarning("[SaveSystem] Main save was unreadable; loaded backup for slot " + slot + ".");
                return true;
            }

            data = null;
            return false;
        }

        public static bool Delete(int slot)
        {
            string path = GetSavePath(slot);
            bool deleted = TryDelete(path);
            TryDelete(path + ".bak");
            TryDelete(path + ".tmp");
            return deleted;
        }

        private static bool TryLoadFile(string path, out SaveData data)
        {
            data = null;
            try
            {
                if (!File.Exists(path))
                {
                    return false;
                }

                string json = File.ReadAllText(path);
                if (string.IsNullOrWhiteSpace(json))
                {
                    return false;
                }

                SaveData parsed = JsonUtility.FromJson<SaveData>(json);
                if (parsed != null)
                {
                    parsed.Normalize();
                }

                if (parsed == null || !parsed.IsValid())
                {
                    return false;
                }

                data = parsed;
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SaveSystem] Could not read " + path + ": " + exception.Message);
                data = null;
                return false;
            }
        }

        private static bool TryDelete(string path)
        {
            try
            {
                if (!File.Exists(path))
                {
                    return false;
                }

                File.Delete(path);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogWarning("[SaveSystem] Could not delete " + path + ": " + exception.Message);
                return false;
            }
        }
    }
}
