using System;
using System.Linq;
using ZSLFM.Core.Calendar;
using ZSLFM.Core.Events;
using ZSLFM.Core.Models;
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
        /// Sprawdza, czy generator poprawnie obsługuje nieparzystą liczbę drużyn (dodając pauzę w każdej kolejce).
        /// </summary>
        [Fact]
        public void GenerateDoubleRoundRobin_HandlesOddNumberOfClubs_WithByes()
        {
            var clubs = Enumerable.Range(1, 5)
                .Select(id => new Club { Id = id, Name = $"Klub {id}" })
                .ToList();

            var matches = LeagueScheduleGenerator.GenerateDoubleRoundRobin(clubs, new DateTime(2026, 8, 1));

            // 5 klubów -> 5 kolejek w rundzie (po 2 mecze + 1 pauza) -> 10 kolejek w sezonie = 20 meczów
            Assert.Equal(20, matches.Count);
            Assert.Equal(10, matches.Max(m => m.Round));
            Assert.All(matches, m => Assert.NotEqual(m.HomeClubId, m.AwayClubId));
        }

        /// <summary>
        /// Sprawdza, czy w całym sezonie każda para klubów gra ze sobą dokładnie dwa razy (raz u siebie, raz na wyjeździe).
        /// </summary>
        [Fact]
        public void GenerateDoubleRoundRobin_EnsuresEachPairPlaysHomeAndAwayOnce()
        {
            var clubs = Enumerable.Range(1, 6)
                .Select(id => new Club { Id = id, Name = $"Klub {id}" })
                .ToList();

            var matches = LeagueScheduleGenerator.GenerateDoubleRoundRobin(clubs, new DateTime(2026, 8, 1));

            // Każda unikalna para (Home, Away) powinna wystąpić dokładnie 1 raz
            var uniquePairings = matches
                .Select(m => (m.HomeClubId, m.AwayClubId))
                .Distinct()
                .Count();

            Assert.Equal(matches.Count, uniquePairings);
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

        /// <summary>
        /// Sprawdza, czy zapytanie o najbliższy mecz klubu zwraca poprawny nierozegrany mecz chronologicznie.
        /// </summary>
        [Fact]
        public void GetNextMatchForClub_ReturnsEarliestUnplayedMatch()
        {
            var clubs = Enumerable.Range(1, 4)
                .Select(id => new Club { Id = id, Name = $"Klub {id}" })
                .ToList();

            var calendar = new CalendarManager();
            calendar.StartNewSeason(1, "2026/2027", new DateTime(2026, 7, 1), clubs);

            var nextMatch = calendar.GetNextMatchForClub(1);

            Assert.NotNull(nextMatch);
            Assert.Equal(1, nextMatch!.Round);
            Assert.True(nextMatch.HomeClubId == 1 || nextMatch.AwayClubId == 1);
        }

        /// <summary>
        /// Sprawdza, czy po osiągnięciu daty końca sezonu flaga IsFinished zmienia się na true i czas zatrzymuje się.
        /// </summary>
        [Fact]
        public void AdvanceDay_MarksSeasonAsFinished_WhenEndDateIsReached()
        {
            var clubs = Enumerable.Range(1, 2)
                .Select(id => new Club { Id = id, Name = $"Klub {id}" })
                .ToList();

            var calendar = new CalendarManager();
            calendar.StartNewSeason(1, "2026/2027", new DateTime(2026, 7, 1), clubs);

            // Przesuwamy dzień po dniu aż do osiągnięcia EndDate
            while (calendar.CurrentDate < calendar.CurrentSeason.EndDate)
            {
                calendar.AdvanceDay();
            }

            Assert.True(calendar.CurrentSeason.IsFinished);

            DateTime endDate = calendar.CurrentDate;
            calendar.AdvanceDay();

            // Po zakończeniu sezonu data nie powinna dalej rosnąć
            Assert.Equal(endDate, calendar.CurrentDate);
        }
    }
}