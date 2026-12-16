using System;

namespace LacznoscFM.Core.Calendar
{
    /// <summary>
    /// Typ wydarzenia w kalendarzu sezonowym.
    /// </summary>
    public enum CalendarEventType
    {
        SeasonStart,
        MatchDay,
        TransferWindowOpen,
        TransferWindowClose,
        MonthlySalaryPayment,
        SeasonEnd
    }

    /// <summary>
    /// Model pojedynczego wydarzenia zaplanowanego w kalendarzu gry.
    /// </summary>
    public class CalendarEvent
    {
        /// <summary>Data wystąpienia wydarzenia.</summary>
        public DateTime Date { get; set; }

        /// <summary>Kategoria wydarzenia (np. dzień meczowy, okno transferowe, wypłata pensji).</summary>
        public CalendarEventType Type { get; set; }

        /// <summary>Krótki tytuł wyświetlany na ekranie kalendarza.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Szczegółowy opis wydarzenia.</summary>
        public string Description { get; set; } = string.Empty;

        /// <summary>Określa, czy wydarzenie zostało już obsłużone wraz z upływem czasu.</summary>
        public bool IsTriggered { get; set; }
    }
}