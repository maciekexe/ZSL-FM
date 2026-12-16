using System;
using System.Collections.Generic;
using LacznoscFM.Core.Calendar;
using LacznoscFM.Core.Models;

namespace LacznoscFM.Core.Events
{
    public class DayAdvancedEventArgs : CoreEventArgs
    {
        public DateTime CurrentDate { get; }
        public IReadOnlyList<Match> MatchesToday { get; }
        public IReadOnlyList<CalendarEvent> EventsToday { get; }

        public DayAdvancedEventArgs(
            DateTime currentDate,
            IReadOnlyList<Match> matchesToday,
            IReadOnlyList<CalendarEvent> eventsToday)
        {
            CurrentDate = currentDate;
            MatchesToday = matchesToday;
            EventsToday = eventsToday;
        }
    }
}