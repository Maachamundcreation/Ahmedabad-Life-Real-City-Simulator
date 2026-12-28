using System;
using AhmedabadLife.Core;
using AhmedabadLife.Save;
using UnityEngine;

namespace AhmedabadLife.World
{
    /// <summary>
    /// The in-game calendar and clock. One full day lasts
    /// <see cref="dayLengthSeconds"/> real seconds while the game is in the
    /// Playing state, so pausing, menus and loading freeze game time.
    /// Systems that consume game time (needs, jobs) subscribe to
    /// <see cref="TimeAdvanced"/>; UI subscribes to the minute/day events.
    /// </summary>
    public class GameClock : SingletonMonoBehaviour<GameClock>
    {
        public const int MinutesPerDay = 24 * 60;
        public const float DefaultStartMinutes = 8f * 60f; // 08:00 on day 1

        [SerializeField] private float dayLengthSeconds = 720f; // 12 real minutes = 1 game day
        [SerializeField] private int startDay = 1;
        [SerializeField] private float startMinutesOfDay = DefaultStartMinutes;

        public int Day { get; private set; } = 1;
        public float MinutesOfDay { get; private set; } = DefaultStartMinutes;
        public int Hour { get { return Mathf.FloorToInt(MinutesOfDay / 60f) % 24; } }
        public int Minute { get { return Mathf.FloorToInt(MinutesOfDay) % 60; } }
        public float TimeOfDay01 { get { return MinutesOfDay / MinutesPerDay; } }
        public bool IsNight { get { return Hour < 6 || Hour >= 19; } }

        /// <summary>Game minutes that pass per real second at the current day length.</summary>
        public float GameMinutesPerRealSecond
        {
            get { return dayLengthSeconds > 0f ? MinutesPerDay / dayLengthSeconds : 0f; }
        }

        /// <summary>Fired for every advancement, with the elapsed game minutes.</summary>
        public event Action<float> TimeAdvanced;
        /// <summary>Fired when the displayed minute changes: (day, hour, minute).</summary>
        public event Action<int, int, int> MinuteChanged;
        public event Action<int> DayChanged;
        /// <summary>Fired whenever time moves, with TimeOfDay01 (0 = midnight, 0.5 = noon).</summary>
        public event Action<float> TimeOfDayChanged;

        private int _lastAnnouncedMinute = -1;

        protected override void OnSingletonAwake()
        {
            Day = Mathf.Max(1, startDay);
            MinutesOfDay = Mathf.Clamp(startMinutesOfDay, 0f, MinutesPerDay - 0.01f);
            _lastAnnouncedMinute = Mathf.FloorToInt(MinutesOfDay);
        }

        private void Update()
        {
            if (GameManager.Instance == null || GameManager.Instance.CurrentState != GameState.Playing)
            {
                return;
            }

            AdvanceByGameMinutes(GameMinutesPerRealSecond * Time.deltaTime);
        }

        public string FormattedTime
        {
            get { return string.Format("{0:00}:{1:00}", Hour, Minute); }
        }

        public string FormattedDayAndTime
        {
            get { return "Day " + Day + "  " + FormattedTime; }
        }

        /// <summary>Moves game time forward. Negative amounts are ignored.</summary>
        public void AdvanceByGameMinutes(float gameMinutes)
        {
            if (gameMinutes <= 0f)
            {
                return;
            }

            int previousDay = Day;
            float total = MinutesOfDay + gameMinutes;
            int wholeDays = Mathf.FloorToInt(total / MinutesPerDay);
            Day += wholeDays;
            MinutesOfDay = total - wholeDays * MinutesPerDay;

            TimeAdvanced?.Invoke(gameMinutes);
            TimeOfDayChanged?.Invoke(TimeOfDay01);

            int currentMinute = Mathf.FloorToInt(MinutesOfDay);
            if (currentMinute != _lastAnnouncedMinute)
            {
                _lastAnnouncedMinute = currentMinute;
                MinuteChanged?.Invoke(Day, Hour, Minute);
            }

            if (Day != previousDay)
            {
                DayChanged?.Invoke(Day);
            }
        }

        /// <summary>
        /// Advances to the next occurrence of the given hour (used for sleep).
        /// Returns the game minutes that passed.
        /// </summary>
        public float AdvanceToNextHour(float targetHour)
        {
            float targetMinutes = Mathf.Clamp(targetHour, 0f, 23.99f) * 60f;
            float delta = targetMinutes - MinutesOfDay;
            if (delta <= 0f)
            {
                delta += MinutesPerDay;
            }

            AdvanceByGameMinutes(delta);
            return delta;
        }

        public void SetTime(int day, float minutesOfDay)
        {
            Day = Mathf.Max(1, day);
            MinutesOfDay = Mathf.Clamp(minutesOfDay, 0f, MinutesPerDay - 0.01f);
            _lastAnnouncedMinute = Mathf.FloorToInt(MinutesOfDay);
            TimeOfDayChanged?.Invoke(TimeOfDay01);
            MinuteChanged?.Invoke(Day, Hour, Minute);
        }

        public void ApplySaveData(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            SetTime(data.clockDay, data.clockMinutesOfDay);
        }

        public void WriteToSaveData(SaveData data)
        {
            if (data == null)
            {
                return;
            }

            data.clockDay = Day;
            data.clockMinutesOfDay = MinutesOfDay;
        }
    }
}
