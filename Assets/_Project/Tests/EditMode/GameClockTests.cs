using AhmedabadLife.World;
using NUnit.Framework;
using UnityEngine;

namespace AhmedabadLife.Tests.EditMode
{
    public class GameClockTests
    {
        private GameObject _clockObject;
        private GameClock _clock;

        [SetUp]
        public void SetUp()
        {
            _clockObject = new GameObject("TestClock");
            _clock = _clockObject.AddComponent<GameClock>();
            _clock.SetTime(1, 8f * 60f);
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_clockObject);
        }

        [Test]
        public void Advance_MovesTimeForward()
        {
            _clock.AdvanceByGameMinutes(90f);
            Assert.AreEqual(1, _clock.Day);
            Assert.AreEqual(9, _clock.Hour);
            Assert.AreEqual(30, _clock.Minute);
            Assert.AreEqual("09:30", _clock.FormattedTime);
        }

        [Test]
        public void Advance_RollsOverToNextDay()
        {
            _clock.SetTime(1, 23f * 60f + 30f);
            int announcedDay = 0;
            _clock.DayChanged += day => announcedDay = day;

            _clock.AdvanceByGameMinutes(60f);

            Assert.AreEqual(2, _clock.Day);
            Assert.AreEqual(0, _clock.Hour);
            Assert.AreEqual(30, _clock.Minute);
            Assert.AreEqual(2, announcedDay);
        }

        [Test]
        public void Advance_IgnoresNegativeAmounts()
        {
            _clock.AdvanceByGameMinutes(-120f);
            Assert.AreEqual(8, _clock.Hour);
            Assert.AreEqual(1, _clock.Day);
        }

        [Test]
        public void AdvanceToNextHour_SleepUntilMorning()
        {
            _clock.SetTime(3, 22f * 60f);
            float passed = _clock.AdvanceToNextHour(7f);
            Assert.AreEqual(9f * 60f, passed, 0.01f);
            Assert.AreEqual(4, _clock.Day);
            Assert.AreEqual(7, _clock.Hour);
        }

        [Test]
        public void MinuteChanged_FiresOnMinuteBoundary()
        {
            int events = 0;
            _clock.MinuteChanged += (day, hour, minute) => events++;
            _clock.AdvanceByGameMinutes(0.5f);
            Assert.AreEqual(0, events);
            _clock.AdvanceByGameMinutes(1f);
            Assert.AreEqual(1, events);
        }
    }
}
