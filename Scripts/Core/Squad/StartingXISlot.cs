using LacznoscFM.Core.Models;

namespace LacznoscFM.Core.Squad
{
    /// <summary>
    /// Jeden wpis wyjściowej jedenastki: slot formacji, zawodnik na tym slocie (null = pusto)
    /// oraz informacja, czy zawodnik gra na swojej pozycji.
    /// </summary>
    public class StartingXISlot
    {
        public FormationSlot Slot { get; }
        public Player Player { get; }

        public StartingXISlot(FormationSlot slot, Player player)
        {
            Slot = slot;
            Player = player;
        }

        public bool IsEmpty => Player == null;

        /// <summary>True, gdy slot jest obsadzony, a pozycja zawodnika zgadza się z pozycją slotu.</summary>
        public bool IsOnPreferredPosition => Player != null && Player.Position == Slot.Position;

        /// <summary>True, gdy slot jest obsadzony, a zawodnik gra na innej pozycji niż jego własna.</summary>
        public bool IsOutOfPosition => Player != null && Player.Position != Slot.Position;
    }
}
