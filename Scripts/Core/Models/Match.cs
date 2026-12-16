using System;
namespace LacznoscFM.Core.Models
{
    public enum CompetitionType
    {
        League,
        Cup,
        Friendly
    }

    public class Match
    {
        public int Id { get; set; }
        public int Round { get; set; }
        public DateTime Date { get; set; }
        public CompetitionType Competition { get; set; } = CompetitionType.League;

        public int HomeClubId { get; set; }
        public int AwayClubId { get; set; }

        /// <summary>Wynik gospodarzy. Null oznacza brak ustalonego wyniku.</summary>
        public int? HomeScore { get; set; }

        /// <summary>Wynik gości. Null oznacza brak ustalonego wyniku.</summary>
        public int? AwayScore { get; set; }

        /// <summary>Czy mecz został już rozegrany.</summary>
        public bool IsPlayed { get; set; }
    }

}
