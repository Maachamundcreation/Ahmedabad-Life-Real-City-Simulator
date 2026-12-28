
using System;
using AhmedabadLife.Player;

namespace AhmedabadLife.Save
{
    /// <summary>
    /// Versioned, JSON-serializable snapshot of one player's life.
    /// Only plain fields are used so Unity's JsonUtility can handle it.
    /// When the shape changes, raise CurrentVersion and migrate in SaveSystem.
    /// </summary>
    [Serializable]
    public class SaveData
    {
        public const int CurrentVersion = 1;

        public int version = CurrentVersion;
        public string playerName = "Player";
        public int professionId = (int)ProfessionType.Unemployed;
        public long money = 500;
        public float health = 100f;
        public float hunger = 100f;
        public float energy = 100f;
        public SerializableVector3 playerPosition = new SerializableVector3(0f, 0.1f, 0f);
        public float playerYaw;
        public double playTimeSeconds;
        public string createdUtc = string.Empty;
        public string lastSavedUtc = string.Empty;

        public ProfessionType Profession
        {
            get { return (ProfessionType)professionId; }
            set { professionId = (int)value; }
        }

        public static SaveData CreateNew(string playerName, ProfessionType profession)
        {
            string now = DateTime.UtcNow.ToString("o");
            return new SaveData
            {
                playerName = string.IsNullOrWhiteSpace(playerName) ? "Player" : playerName.Trim(),
                professionId = (int)profession,
                createdUtc = now,
                lastSavedUtc = now
            };
        }

        public bool IsValid()
        {
            return version > 0 && version <= CurrentVersion && !string.IsNullOrEmpty(playerName);
        }
    }
}
