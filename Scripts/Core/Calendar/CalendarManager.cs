using System;
using System.Collections.Generic;
using System.Linq;
using LacznoscFM.Core.Events;
using LacznoscFM.Core.Models;

namespace LacznoscFM.Core.Calendar
{
    /// <summary>
    /// Zarządza kalendarzem sezonu, upływem czasu, terminarzem ligowym oraz wydarzeniami w grze.
    /// Przydział: Karol.
    /// </summary>
    public class CalendarManager
    {
        /// <summary>Aktualna data w świecie gry.</summary>
        public DateTime CurrentDate { get; private set; }

        /// <summary>Obecnie rozgrywany sezon wraz z terminarzem i listą wydarzeń.</summary>
        public Season CurrentSeason { get; private set; }

        /// <summary>
        /// Inicjalizuje menedżer kalendarza z domyślną datą startową.
        /// </summary>
        public CalendarManager()
        {
            CurrentSeason = new Season();
            CurrentDate = new DateTime(2026, 7, 1);
        }

        /// <summary>
        /// Rozpoczyna nowy sezon, generuje pełny terminarz ligowy oraz harmonogram kluczowych wydarzeń.
        /// </summary>
        /// <param name="seasonId">Unikalny identyfikator sezonu.</param>
        /// <param name="seasonName">Nazwa sezonu (np. "2026/2027").</param>
        /// <param name="startDate">Data rozpoczęcia sezonu.</param>
        /// <param name="leagueClubs">Lista klubów uczestniczących w rozgrywkach.</param>
        public void StartNewSeason(int seasonId, string seasonName, DateTime startDate, IReadOnlyList<Club> leagueClubs)
        {
            CurrentDate = startDate.Date;

            // Pierwsza kolejka startuje w pierwszą sobotę po 14 dniach przygotowań
            DateTime firstMatchDate = GetNextSaturday(startDate.AddDays(14));
            var fixtures = LeagueScheduleGenerator.GenerateDoubleRoundRobin(leagueClubs, firstMatchDate);

            DateTime lastMatchDate = fixtures.Count > 0
                ? fixtures.Max(m => m.Date)
                : startDate.AddMonths(10);

            CurrentSeason = new Season
            {
                Id = seasonId,
                Name = seasonName,
                StartDate = startDate.Date,
                EndDate = lastMatchDate.AddDays(7),
                CurrentRound = 1,
                IsFinished = false,
                Fixtures = fixtures,
                Events = GenerateSeasonEvents(startDate.Date, lastMatchDate.AddDays(7), fixtures)
            };
        }

        /// <summary>
        /// Przesuwa kalendarz o jeden dzień do przodu, aktywuje wydarzenia z tego dnia
        /// i powiadamia subskrybentów poprzez GameEvents.DayAdvanced.
        /// </summary>
        public void AdvanceDay()
        {
            if (CurrentSeason.IsFinished) return;

            CurrentDate = CurrentDate.AddDays(1);

            var matchesToday = GetMatchesForDate(CurrentDate);
            var eventsToday = CurrentSeason.Events
                .Where(e => e.Date.Date == CurrentDate.Date && !e.IsTriggered)
                .ToList();

            foreach (var ev in eventsToday)
            {
                ev.IsTriggered = true;
                if (ev.Type == CalendarEventType.SeasonEnd)
                {
                    CurrentSeason.IsFinished = true;
                }
            }

            if (matchesToday.Count > 0)
            {
                CurrentSeason.CurrentRound = matchesToday.Max(m => m.Round);
            }

            GameEvents.RaiseDayAdvanced(this, new DayAdvancedEventArgs(CurrentDate, matchesToday, eventsToday));
        }

        /// <summary>
        /// Przewija czas dzień po dniu aż do wystąpienia najbliższego meczu lub ważnego wydarzenia.
        /// </summary>
        /// <param name="maxDaysToSkip">Maksymalna liczba dni do przeskoczenia w jednym wywołaniu.</param>
        public void AdvanceToNextEvent(int maxDaysToSkip = 30)
        {
            for (int i = 0; i < maxDaysToSkip; i++)
            {
                if (CurrentSeason.IsFinished) break;

                AdvanceDay();

                bool hasUnplayedMatches = GetMatchesForDate(CurrentDate).Any(m => !m.IsPlayed);
                bool hasImportantEvent = CurrentSeason.Events.Any(e => e.Date.Date == CurrentDate.Date);

                if (hasUnplayedMatches || hasImportantEvent)
                {
                    break;
                }
            }
        }

        /// <summary>
        /// Zwraca wszystkie mecze zaplanowane na konkretną datę.
        /// </summary>
        public IReadOnlyList<Match> GetMatchesForDate(DateTime date)
        {
            return CurrentSeason.Fixtures
                .Where(m => m.Date.Date == date.Date)
                .ToList();
        }

        /// <summary>
        /// Zwraca wszystkie mecze przypisane do wskazanego numeru kolejki ligowej.
        /// </summary>
        public IReadOnlyList<Match> GetMatchesForRound(int round)
        {
            return CurrentSeason.Fixtures
                .Where(m => m.Round == round)
                .ToList();
        }

        /// <summary>
        /// Zwraca pełny terminarz wybranego klubu posortowany chronologicznie.
        /// </summary>
        public IReadOnlyList<Match> GetClubFixtures(int clubId)
        {
            return CurrentSeason.Fixtures
                .Where(m => m.HomeClubId == clubId || m.AwayClubId == clubId)
                .OrderBy(m => m.Date)
                .ToList();
        }

        /// <summary>
        /// Zwraca najbliższy nierozegrany mecz wybranego klubu lub null, jeśli sezon się zakończył.
        /// </summary>
        public Match? GetNextMatchForClub(int clubId)
        {
            return CurrentSeason.Fixtures
                .Where(m => (m.HomeClubId == clubId || m.AwayClubId == clubId) && !m.IsPlayed && m.Date.Date >= CurrentDate.Date)
                .OrderBy(m => m.Date)
                .FirstOrDefault();
        }

        /// <summary>
        /// Tworzy listę wydarzeń sezonowych (start/koniec sezonu, okna transferowe, wypłaty pensji, kolejki).
        /// </summary>
        private List<CalendarEvent> GenerateSeasonEvents(DateTime start, DateTime end, List<Match> fixtures)
        {
            var events = new List<CalendarEvent>
            {
                new CalendarEvent
                {
                    Date = start,
                    Type = CalendarEventType.SeasonStart,
                    Title = $"Początek sezonu {CurrentSeason.Name}",
                    Description = "Rozpoczęcie przygotowań do nowego sezonu."
                },
                new CalendarEvent
                {
                    Date = start,
                    Type = CalendarEventType.TransferWindowOpen,
                    Title = "Otwarcie letniego okna transferowego",
                    Description = "Kluby mogą rejestrować nowych zawodników."
                },
                new CalendarEvent
                {
                    Date = new DateTime(start.Year, 8, 31),
                    Type = CalendarEventType.TransferWindowClose,
                    Title = "Zamknięcie letniego okna transferowego",
                    Description = "Ostatni dzień na przeprowadzenie transferów."
                },
                new CalendarEvent
                {
                    Date = end,
                    Type = CalendarEventType.SeasonEnd,
                    Title = $"Koniec sezonu {CurrentSeason.Name}",
                    Description = "Podsumowanie rozgrywek ligowych."
                }
            };

            DateTime monthCursor = new DateTime(start.Year, start.Month, 1).AddMonths(1);
            while (monthCursor <= end)
            {
                events.Add(new CalendarEvent
                {
                    Date = monthCursor,
                    Type = CalendarEventType.MonthlySalaryPayment,
                    Title = "Rozliczenie miesięcznych wynagrodzeń",
                    Description = "Wypłata pensji dla zawodników i sztabu."
                });
                monthCursor = monthCursor.AddMonths(1);
            }

            var matchDates = fixtures.Select(f => f.Date.Date).Distinct();
            foreach (var date in matchDates)
            {
                int round = fixtures.First(f => f.Date.Date == date).Round;
                events.Add(new CalendarEvent
                {
                    Date = date,
                    Type = CalendarEventType.MatchDay,
                    Title = $"Kolejka {round}.",
                    Description = "Dzień meczowy rozgrywek ligowych."
                });
            }

            return events.OrderBy(e => e.Date).ToList();
        }

        /// <summary>
        /// Oblicza datę najbliższej soboty przypadającej w podanym dniu lub po nim.
        /// </summary>
        private static DateTime GetNextSaturday(DateTime date)
        {
            int daysUntilSaturday = ((int)DayOfWeek.Saturday - (int)date.DayOfWeek + 7) % 7;
            return date.AddDays(daysUntilSaturday).Date;
        }
    }
}