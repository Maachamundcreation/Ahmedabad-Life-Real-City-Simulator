using System;
using AhmedabadLife.Player;

namespace AhmedabadLife.Jobs
{
    /// <summary>
    /// One kind of work the player can accept at a job board. Plain data:
    /// the catalog is code-defined for now and can move to ScriptableObjects
    /// or a server later without changing JobManager.
    /// A profession of Unemployed means the job is open to everyone.
    /// </summary>
    [Serializable]
    public class JobDefinition
    {
        public string id = string.Empty;
        public string title = string.Empty;
        public string description = string.Empty;
        public ProfessionType profession = ProfessionType.Unemployed;
        public long rewardRupees;
        public float durationGameMinutes = 60f;
        public float energyCost;
        public float hungerCost;

        public JobDefinition()
        {
        }

        public JobDefinition(string id, string title, string description,
            ProfessionType profession, long rewardRupees, float durationGameMinutes,
            float energyCost, float hungerCost)
        {
            this.id = id;
            this.title = title;
            this.description = description;
            this.profession = profession;
            this.rewardRupees = rewardRupees;
            this.durationGameMinutes = durationGameMinutes;
            this.energyCost = energyCost;
            this.hungerCost = hungerCost;
        }

        public bool IsValid
        {
            get
            {
                return !string.IsNullOrEmpty(id)
                       && !string.IsNullOrEmpty(title)
                       && rewardRupees > 0
                       && durationGameMinutes > 0f;
            }
        }
    }
}
