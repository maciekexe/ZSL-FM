using System;
using System.Collections.Generic;
using LacznoscFM.Core.Models;

namespace LacznoscFM.Core.Squad
{
    /// <summary>
    // To jest roboczy plik poniewaz formacja jest wymagana do dzialania na wyjsciowej jedynastce - potem trzeba zamienic na wyciaganie formacji z pliku w folderze taktyka
    /// Jedna pozycja na boisku w formacji: numer slotu i pozycja, którą ma tam zajmować zawodnik.
    /// </summary>
    public class FormationSlot
    {
        public int Index { get; }
        public Position Position { get; }

        public FormationSlot(int index, Position position)
        {
            Index = index;
            Position = position;
        }
    }

    /// <summary>
    /// Formacja: nazwa i dokładnie 11 slotów (bramkarz, obrońcy, pomocnicy, napastnicy).
    /// Obiekt jest niezmienny. Gotowe presety: FourFourTwo, FourThreeThree, ThreeFiveTwo.
    /// </summary>
    public class Formation
    {
        public const int SlotCount = 11;

        public string Name { get; }
        public IReadOnlyList<FormationSlot> Slots { get; }

        /// <summary>
        /// Tworzy formację z liczby obrońców, pomocników i napastników (bramkarz dodawany automatycznie).
        /// Suma musi wynosić 10.
        /// </summary>
        public Formation(string name, int defenders, int midfielders, int forwards)
        {
            if (1 + defenders + midfielders + forwards != SlotCount)
                throw new ArgumentException($"Formacja musi mieć dokładnie {SlotCount} pozycji.");

            Name = name;

            var slots = new List<FormationSlot>();
            slots.Add(new FormationSlot(slots.Count, Position.Goalkeeper));
            for (int i = 0; i < defenders; i++) slots.Add(new FormationSlot(slots.Count, Position.Defender));
            for (int i = 0; i < midfielders; i++) slots.Add(new FormationSlot(slots.Count, Position.Midfielder));
            for (int i = 0; i < forwards; i++) slots.Add(new FormationSlot(slots.Count, Position.Forward));
            Slots = slots;
        }

        public static readonly Formation FourFourTwo = new Formation("4-4-2", 4, 4, 2);
        public static readonly Formation FourThreeThree = new Formation("4-3-3", 4, 3, 3);
        public static readonly Formation ThreeFiveTwo = new Formation("3-5-2", 3, 5, 2);
    }
}
