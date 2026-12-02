using System;
using System.Collections.Generic;
using System.Linq;
using LacznoscFM.Core.Models;

namespace LacznoscFM.Core.Squad
{
    /// <summary>
    /// Wyjściowa jedenastka: aktualna formacja i zawodnik (Id) przypisany do każdego z 11 slotów.
    /// Klasa nie sprawdza dostępności zawodników ani limitów, to robi SquadManager.
    /// </summary>
    public class StartingXI
    {
        private readonly ClubSquad _squad;
        private int?[] _playerIds;

        public Formation CurrentFormation { get; private set; }

        public StartingXI(ClubSquad squad, Formation formation)
        {
            _squad = squad ?? throw new ArgumentNullException(nameof(squad));
            CurrentFormation = formation ?? throw new ArgumentNullException(nameof(formation));
            _playerIds = new int?[formation.Slots.Count];
        }

        /// <summary>Id zawodników aktualnie w jedenastce.</summary>
        public IReadOnlyList<int> PlayerIds
            => _playerIds.Where(x => x.HasValue).Select(x => x.Value).ToList();

        public bool IsComplete => _playerIds.All(x => x.HasValue);

        public bool IsValidSlot(int slotIndex) => slotIndex >= 0 && slotIndex < _playerIds.Length;

        /// <summary>Zwraca wszystkie 11 slotów w kolejności formacji (pozycja, zawodnik, czy na swojej pozycji).</summary>
        public IReadOnlyList<StartingXISlot> GetSlots()
        {
            var result = new List<StartingXISlot>();
            foreach (var slot in CurrentFormation.Slots)
            {
                var id = _playerIds[slot.Index];
                result.Add(new StartingXISlot(slot, id.HasValue ? _squad.GetById(id.Value) : null));
            }
            return result;
        }

        /// <summary>Zwraca Id zawodnika na danym slocie albo null, jeśli slot jest pusty.</summary>
        public int? GetPlayerId(int slotIndex) => _playerIds[slotIndex];

        /// <summary>Zwraca numer slotu zawodnika albo -1, jeśli nie ma go w jedenastce.</summary>
        public int SlotOf(int playerId)
        {
            for (int i = 0; i < _playerIds.Length; i++)
                if (_playerIds[i] == playerId) return i;
            return -1;
        }

        public bool Contains(int playerId) => SlotOf(playerId) >= 0;

        /// <summary>
        /// Zwraca numer wolnego slotu: najpierw takiego na pozycję zawodnika, w przeciwnym razie
        /// pierwszego wolnego. Zwraca -1, gdy jedenastka jest pełna.
        /// </summary>
        public int FindEmptySlot(Position preferred)
        {
            int fallback = -1;
            foreach (var slot in CurrentFormation.Slots)
            {
                if (_playerIds[slot.Index].HasValue) continue;
                if (slot.Position == preferred) return slot.Index;
                if (fallback < 0) fallback = slot.Index;
            }
            return fallback;
        }

        /// <summary>
        /// Wstawia zawodnika na slot. Jeśli był już na innym slocie, zamienia się miejscami z zawodnikiem
        /// z docelowego slotu. Zwraca zawodnika wypartego z jedenastki albo null.
        /// </summary>
        public int? Assign(int slotIndex, int playerId)
        {
            int previousSlot = SlotOf(playerId);
            int? occupant = _playerIds[slotIndex];

            if (previousSlot >= 0) _playerIds[previousSlot] = occupant;
            _playerIds[slotIndex] = playerId;

            return previousSlot >= 0 ? null : occupant;
        }

        /// <summary>Usuwa zawodnika z jedenastki. Zwraca false, jeśli go tam nie było.</summary>
        public bool Remove(int playerId)
        {
            int slot = SlotOf(playerId);
            if (slot < 0) return false;
            _playerIds[slot] = null;
            return true;
        }

        /// <summary>Zwalnia slot. Zwraca false, jeśli był już pusty.</summary>
        public bool ClearSlot(int slotIndex)
        {
            if (!_playerIds[slotIndex].HasValue) return false;
            _playerIds[slotIndex] = null;
            return true;
        }

        public void Clear() => _playerIds = new int?[_playerIds.Length];

        /// <summary>
        /// Zmienia formację i rozmieszcza zawodników od nowa: najpierw według pozycji,
        /// pozostali zajmują wolne sloty po kolei.
        /// </summary>
        public void ChangeFormation(Formation formation)
        {
            var toPlace = PlayerIds.ToList();
            var newIds = new int?[formation.Slots.Count];

            foreach (var slot in formation.Slots)
            {
                int index = toPlace.FindIndex(id => _squad.GetById(id)?.Position == slot.Position);
                if (index < 0) continue;
                newIds[slot.Index] = toPlace[index];
                toPlace.RemoveAt(index);
            }

            foreach (var id in toPlace)
            {
                int free = Array.FindIndex(newIds, x => !x.HasValue);
                if (free >= 0) newIds[free] = id;
            }

            CurrentFormation = formation;
            _playerIds = newIds;
        }
    }
}
