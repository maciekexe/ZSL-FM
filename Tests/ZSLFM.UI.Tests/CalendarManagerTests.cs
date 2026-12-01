using System;
using System.Linq;
using LacznoscFM.Core.Calendar;
using LacznoscFM.Core.Events;
using LacznoscFM.Core.Models;
using Xunit;

namespace ZSLFM.UI.Tests
{
    /// <summary>
    /// Testy jednostkowe weryfikujące generator terminarza oraz upływ czasu w CalendarManager.
    /// </summary>
    public class CalendarManagerTests
    {
        /// <summary>
        /// Sprawdza, czy dla 10 klubów generowane jest 18 kolejek i łącznie 90 meczów (mecz + rewanż).
        /// </summary>
        [Fact]
        public void StartNewSeason_GeneratesDoubleRoundRobinSchedule_ForTenClubs()
        {
            var clubs = Enumerable.Range(1, 10)
                .Select(id => new Club { Id = id, Name = $"Klub {id}" })
                .ToList();

            var calendar = new CalendarManager();
            var startDate = new DateTime(2026, 7, 1);

            calendar.StartNewSeason(1, "2026/2027", startDate, clubs);

            Assert.Equal(90, calendar.CurrentSeason.Fixtures.Count);
            Assert.Equal(18, calendar.CurrentSeason.Fixtures.Max(m => m.Round));
        }

        /// <summary>
        /// Sprawdza, czy przewijanie czasu do następnego wydarzenia przesuwa datę i wywołuje zdarzenie DayAdvanced.
        /// </summary>
        [Fact]
        public void AdvanceToNextEvent_StopsOnImportantEventOrMatchDay()
        {
            var clubs = Enumerable.Range(1, 4)
                .Select(id => new Club { Id = id, Name = $"Klub {id}" })
                .ToList();

            var calendar = new CalendarManager();
            calendar.StartNewSeason(1, "2026/2027", new DateTime(2026, 7, 1), clubs);

            bool eventRaised = false;
            GameEvents.DayAdvanced += (_, _) => eventRaised = true;

            calendar.AdvanceToNextEvent();

            Assert.True(eventRaised);
            Assert.True(calendar.CurrentDate > new DateTime(2026, 7, 1));
        }
    }
}