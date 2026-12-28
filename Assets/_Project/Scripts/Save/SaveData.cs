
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
        public const int CurrentVersion = 2;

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
        // Added in version 2. Old version 1 saves simply keep these defaults.
        public int clockDay = 1;
        public float clockMinutesOfDay = 480f; // 08:00
        public string activeJobId = string.Empty;
        public float activeJobElapsedMinutes;
        public int completedJobs;
        public long totalEarnedFromJobs;
        public int currentAreaId; // CityAreaId value; 0 = Maninagar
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

        /// <summary>
        /// Repairs values from older or hand-edited saves instead of rejecting
        /// them: clamps the clock, drops negative counters, migrates version.
        /// </summary>
        public void Normalize()
        {
            if (version > CurrentVersion)
            {
                return; // From a newer game version: IsValid() will reject it.
            }

            if (clockDay < 1)
            {
                clockDay = 1;
            }

            if (clockMinutesOfDay < 0f || clockMinutesOfDay >= 1440f)
            {
                clockMinutesOfDay = 480f;
            }

            if (activeJobId == null)
            {
                activeJobId = string.Empty;
            }

            if (activeJobElapsedMinutes < 0f)
            {
                activeJobElapsedMinutes = 0f;
            }

            if (completedJobs < 0)
            {
                completedJobs = 0;
            }

            if (totalEarnedFromJobs < 0)
            {
                totalEarnedFromJobs = 0;
            }

            if (currentAreaId < 0)
            {
                currentAreaId = 0;
            }

            if (money < 0)
            {
                money = 0;
            }

            version = CurrentVersion;
        }
    }
}
