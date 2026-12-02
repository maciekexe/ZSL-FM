namespace LacznoscFM.Core.Squad
{
    /// <summary>
    /// Wynik operacji na składzie. Success mówi, czy operacja się udała, Error zawiera powód odmowy.
    /// Przy udanym dodaniu zawodnika na inną pozycję niż jego własna IsOutOfPosition jest true,
    /// a Warning zawiera komunikat do wyświetlenia.
    /// </summary>
    public class SquadActionResult
    {
        public bool Success { get; }
        public string Error { get; }
        public bool IsOutOfPosition { get; }
        public string Warning { get; }

        private SquadActionResult(bool success, string error, bool outOfPosition, string warning)
        {
            Success = success;
            Error = error;
            IsOutOfPosition = outOfPosition;
            Warning = warning;
        }

        public static SquadActionResult Ok() => new SquadActionResult(true, null, false, null);

        public static SquadActionResult OkOutOfPosition(string warning)
            => new SquadActionResult(true, null, true, warning);

        public static SquadActionResult Fail(string error)
            => new SquadActionResult(false, error, false, null);
    }
}
