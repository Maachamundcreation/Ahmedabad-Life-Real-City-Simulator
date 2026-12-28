using System;
using System.Collections.Generic;
using AhmedabadLife.Core;
using AhmedabadLife.Economy;
using AhmedabadLife.Player;
using AhmedabadLife.Save;
using AhmedabadLife.World;
using UnityEngine;

namespace AhmedabadLife.Jobs
{
    /// <summary>
    /// Owns the player's current job. Accept at a job board, progress runs on
    /// GameClock, completion pays through EconomyManager and applies the
    /// effort cost to PlayerNeeds. One active job at a time for now; the
    /// event surface is ready for richer job loops later.
    /// </summary>
    public class JobManager : SingletonMonoBehaviour<JobManager>
    {
        private PlayerStats _stats;
        private PlayerNeeds _needs;
        private bool _subscribed;

        public JobDefinition ActiveJob { get; private set; }
        public float ActiveJobElapsedMinutes { get; private set; }
        public int CompletedJobs { get; private set; }
        public long TotalEarnedFromJobs { get; private set; }
        public bool HasActiveJob { get { return ActiveJob != null; } }

        public float ActiveJobProgress01
        {
            get
            {
                if (ActiveJob == null || ActiveJob.durationGameMinutes <= 0f)
                {
                    return 0f;
                }

                return Mathf.Clamp01(ActiveJobElapsedMinutes / ActiveJob.durationGameMinutes);
            }
        }

        public float ActiveJobRemainingMinutes
        {
            get
            {
                return ActiveJob == null
                    ? 0f
                    : Mathf.Max(0f, ActiveJob.durationGameMinutes - ActiveJobElapsedMinutes);
            }
        }

        public event Action<JobDefinition> JobAccepted;
        public event Action<JobDefinition, long> JobCompleted;
        public event Action<JobDefinition> JobCancelled;
        public event Action<float> ActiveJobProgressChanged;

        protected override void OnSingletonAwake()
        {
            if (GameClock.Instance != null)
            {
                GameClock.Instance.TimeAdvanced += OnTimeAdvanced;
                _subscribed = true;
            }
        }

        protected override void OnDestroy()
        {
            if (_subscribed && GameClock.Instance != null)
            {
                GameClock.Instance.TimeAdvanced -= OnTimeAdvanced;
            }

            base.OnDestroy();
        }

        public void RegisterPlayer(PlayerStats stats, PlayerNeeds needs)
        {
            _stats = stats;
            _needs = needs;
        }

        public List<JobDefinition> AvailableJobs()
        {
            ProfessionType profession = _stats != null ? _stats.Profession : ProfessionType.Unemployed;
            return JobCatalog.AvailableFor(profession);
        }

        public bool AcceptJob(string jobId)
        {
            if (HasActiveJob)
            {
                return false;
            }

            JobDefinition job = JobCatalog.FindById(jobId);
            if (job == null || !AvailableJobs().Contains(job))
            {
                return false;
            }

            ActiveJob = job;
            ActiveJobElapsedMinutes = 0f;
            JobAccepted?.Invoke(job);
            ActiveJobProgressChanged?.Invoke(0f);
            return true;
        }

        public bool CancelActiveJob()
        {
            if (!HasActiveJob)
            {
                return false;
            }

            JobDefinition cancelled = ActiveJob;
            ActiveJob = null;
            ActiveJobElapsedMinutes = 0f;
            JobCancelled?.Invoke(cancelled);
            return true;
        }

        private void OnTimeAdvanced(float gameMinutes)
        {
            AdvanceActiveJob(gameMinutes);
        }

        /// <summary>Progresses the active job. Public so tests and sleep can drive it.</summary>
        public void AdvanceActiveJob(float gameMinutes)
        {
            if (!HasActiveJob || gameMinutes <= 0f)
            {
                return;
            }

            ActiveJobElapsedMinutes += gameMinutes;
            if (ActiveJobElapsedMinutes >= ActiveJob.durationGameMinutes)
            {
                CompleteActiveJob();
                return;
            }

            ActiveJobProgressChanged?.Invoke(ActiveJobProgress01);
        }

        private void CompleteActiveJob()
        {
            JobDefinition finished = ActiveJob;
            ActiveJob = null;
            ActiveJobElapsedMinutes = 0f;
            CompletedJobs++;
            TotalEarnedFromJobs += finished.rewardRupees;

            if (_needs != null)
            {
                _needs.ApplyEffortCost(finished.energyCost, finished.hungerCost);
            }
            else if (_stats != null)
            {
                _stats.ModifyEnergy(-finished.energyCost);
                _stats.ModifyHunger(-finished.hungerCost);
            }

            if (EconomyManager.Instance != null)
            {
                EconomyManager.Instance.Earn(finished.rewardRupees, finished.title);
            }
            else if (_stats != null)
            {
                _stats.AddMoney(finished.rewardRupees);
            }

            JobCompleted?.Invoke(finished, finished.rewardRupees);
        }

        public void ApplySaveData(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            CompletedJobs = Mathf.Max(0, data.completedJobs);
            TotalEarnedFromJobs = Math.Max(0L, data.totalEarnedFromJobs);
            ActiveJob = JobCatalog.FindById(data.activeJobId);
            ActiveJobElapsedMinutes = ActiveJob != null
                ? Mathf.Clamp(data.activeJobElapsedMinutes, 0f, ActiveJob.durationGameMinutes)
                : 0f;
        }

        public void WriteToSaveData(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            data.activeJobId = ActiveJob != null ? ActiveJob.id : string.Empty;
            data.activeJobElapsedMinutes = ActiveJobElapsedMinutes;
            data.completedJobs = CompletedJobs;
            data.totalEarnedFromJobs = TotalEarnedFromJobs;
        }
    }
}
