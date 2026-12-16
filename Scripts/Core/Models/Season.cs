using System;
using System.Collections.Generic;
using LacznoscFM.Core.Calendar;
namespace LacznoscFM.Core.Models
{
    /// <summary>
    /// Model sezonu rozgrywkowego.
    /// Terminarz i upływ czasu będą obsługiwane przez moduł Calendar.
    /// </summary>
    public class Season
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int CurrentRound { get; set; } = 1;
        public bool IsFinished { get; set; }

        public List<Match> Fixtures { get; set; } = new List<Match>();
        public List<CalendarEvent> Events { get; set; } = new List<CalendarEvent>();
    }
}
