using System;
using System.Collections.Generic;
using System.Linq;
using LacznoscFM.Core.Models;

namespace LacznoscFM.Core.Calendar
{
    /// <summary>
    /// Generator terminarza rozgrywek ligowych oparty na systemie kołowym (Round-Robin).
    /// </summary>
    public static class LeagueScheduleGenerator
    {
        /// <summary>
        /// Generuje pełny terminarz ligowy (runda jesienna oraz rewanżowa) dla podanej listy klubów.
        /// W przypadku nieparzystej liczby drużyn automatycznie dodaje pauzę w każdej kolejce.
        /// </summary>
        /// <param name="clubs">Lista klubów biorących udział w lidze (minimum 2).</param>
        /// <param name="firstMatchDate">Data rozegrania pierwszej kolejki ligowej.</param>
        /// <param name="daysBetweenRounds">Odstęp w dniach między kolejnymi kolejkami (domyślnie 7 dni).</param>
        /// <returns>Posortowana lista wygenerowanych meczów na cały sezon.</returns>
        public static List<Match> GenerateDoubleRoundRobin(
            IReadOnlyList<Club> clubs,
            DateTime firstMatchDate,
            int daysBetweenRounds = 7)
        {
            if (clubs == null || clubs.Count < 2)
                throw new ArgumentException("Do wygenerowania terminarza potrzeba minimum 2 klubów.");

            var clubIds = clubs.Select(c => c.Id).ToList();

            // Jeśli liczba drużyn jest nieparzysta, dodajemy -1 jako wirtualną pauzę (BYE)
            if (clubIds.Count % 2 != 0)
            {
                clubIds.Add(-1);
            }

            int numTeams = clubIds.Count;
            int roundsPerHalf = numTeams - 1;
            int matchesPerRound = numTeams / 2;

            var matches = new List<Match>();
            int matchIdCounter = 1;

            // Generowanie pierwszej rundy (jesiennej)
            for (int round = 0; round < roundsPerHalf; round++)
            {
                DateTime roundDate = firstMatchDate.AddDays(round * daysBetweenRounds);

                for (int match = 0; match < matchesPerRound; match++)
                {
                    int home = clubIds[match];
                    int away = clubIds[numTeams - 1 - match];

                    // Pomijamy spotkania z drużyną pauzującą
                    if (home == -1 || away == -1) continue;

                    // Naprzemienność gospodarza i gościa dla zakotwiczonego zespołu
                    if (match == 0 && round % 2 == 1)
                    {
                        (home, away) = (away, home);
                    }

                    matches.Add(new Match
                    {
                        Id = matchIdCounter++,
                        Round = round + 1,
                        Date = roundDate,
                        Competition = CompetitionType.League,
                        HomeClubId = home,
                        AwayClubId = away,
                        IsPlayed = false
                    });
                }

                // Rotacja drużyn wokół pierwszego elementu listy
                int last = clubIds[numTeams - 1];
                clubIds.RemoveAt(numTeams - 1);
                clubIds.Insert(1, last);
            }

            // Generowanie rundy rewanżowej (zamiana gospodarzy i gości)
            int firstHalfCount = matches.Count;
            DateTime secondHalfStart = firstMatchDate.AddDays(roundsPerHalf * daysBetweenRounds);

            for (int i = 0; i < firstHalfCount; i++)
            {
                var original = matches[i];
                int secondHalfRound = original.Round + roundsPerHalf;
                DateTime roundDate = secondHalfStart.AddDays((original.Round - 1) * daysBetweenRounds);

                matches.Add(new Match
                {
                    Id = matchIdCounter++,
                    Round = secondHalfRound,
                    Date = roundDate,
                    Competition = CompetitionType.League,
                    HomeClubId = original.AwayClubId,
                    AwayClubId = original.HomeClubId,
                    IsPlayed = false
                });
            }

            return matches;
        }
    }
}