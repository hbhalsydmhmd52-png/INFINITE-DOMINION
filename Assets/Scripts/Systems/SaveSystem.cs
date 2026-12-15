using System;
using System.IO;
using UnityEngine;
using InfiniteDominion.Player;

namespace InfiniteDominion.Systems
{
    /// <summary>
    /// Basic local JSON persistence for the prototype.
    /// A schema version is included to support future save migrations.
    /// </summary>
    public static class SaveSystem
    {
        private const int CurrentSchemaVersion = 1;
        private const string SaveFileName = "player_save.json";

        [Serializable]
        private class SaveEnvelope
        {
            public int schemaVersion = CurrentSchemaVersion;
            public PlayerStats player = new PlayerStats();
        }

        private static string SavePath =>
            Path.Combine(Application.persistentDataPath, SaveFileName);

        public static bool Save(PlayerStats stats)
        {
            if (stats == null)
                return false;

            try
            {
                stats.ClampValues();
                var envelope = new SaveEnvelope { player = stats };
                string json = JsonUtility.ToJson(envelope, true);
                File.WriteAllText(SavePath, json);
                return true;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Save failed: {exception.Message}");
                return false;
            }
        }

        public static PlayerStats Load()
        {
            if (!File.Exists(SavePath))
                return new PlayerStats();

            try
            {
                string json = File.ReadAllText(SavePath);
                SaveEnvelope envelope = JsonUtility.FromJson<SaveEnvelope>(json);

                if (envelope == null || envelope.player == null)
                    return new PlayerStats();

                if (envelope.schemaVersion > CurrentSchemaVersion)
                {
                    Debug.LogWarning("Save was created by a newer game version.");
                    return new PlayerStats();
                }

                envelope.player.ClampValues();
                return envelope.player;
            }
            catch (Exception exception)
            {
                Debug.LogError($"Load failed: {exception.Message}");
                return new PlayerStats();
            }
        }
    }
}
