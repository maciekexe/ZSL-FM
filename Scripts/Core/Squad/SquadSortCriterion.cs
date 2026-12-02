namespace LacznoscFM.Core.Squad
{
    /// <summary>
    /// Kryteria sortowania list zawodników: nazwisko (potem imię), pozycja, overall, kontuzja.
    /// Przy kontuzji sortowanie malejące stawia kontuzjowanych na górze.
    /// </summary>
    public enum SquadSortCriterion
    {
        Name,
        Position,
        Overall,
        Injury
    }
}
