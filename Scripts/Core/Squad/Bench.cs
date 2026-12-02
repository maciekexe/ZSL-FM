using System.Collections.Generic;

namespace LacznoscFM.Core.Squad
{
    /// <summary>
    /// Ławka rezerwowych: lista Id zawodników z limitem MaxSize.
    /// </summary>
    public class Bench
    {
        public const int MaxSize = 7;

        private readonly List<int> _playerIds = new List<int>();

        public IReadOnlyList<int> PlayerIds => _playerIds;
        public int Count => _playerIds.Count;
        public bool IsFull => _playerIds.Count >= MaxSize;

        public bool Contains(int playerId) => _playerIds.Contains(playerId);

        /// <summary>Dodaje zawodnika na ławkę. Zwraca false, gdy ławka jest pełna lub zawodnik już tam jest.</summary>
        public bool Add(int playerId)
        {
            if (IsFull || Contains(playerId)) return false;
            _playerIds.Add(playerId);
            return true;
        }

        public bool Remove(int playerId) => _playerIds.Remove(playerId);

        /// <summary>Podmienia jednego zawodnika na drugiego, zachowując miejsce na liście.</summary>
        public bool Replace(int oldPlayerId, int newPlayerId)
        {
            int index = _playerIds.IndexOf(oldPlayerId);
            if (index < 0) return false;
            _playerIds[index] = newPlayerId;
            return true;
        }

        public void Clear() => _playerIds.Clear();
    }
}
