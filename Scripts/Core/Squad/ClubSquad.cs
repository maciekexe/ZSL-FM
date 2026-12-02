using System.Collections.Generic;
using System.Linq;
using LacznoscFM.Core.Models;

namespace LacznoscFM.Core.Squad
{
    /// <summary>
    /// Pełna kadra klubu: lista wszystkich zawodników danego klubu.
    /// Tworzy liste wszystkich zawodnikow klubu na podstawie listy wyciaganej z bazy danych.
    /// Odpowiada za wyszukiwanie zawodników po Id i za sortowanie list.
    /// </summary>
    public class ClubSquad
    {
        private readonly List<Player> _players;

        public IReadOnlyList<Player> Players => _players;

        public ClubSquad(IEnumerable<Player> clubPlayers)
        {
            _players = clubPlayers.ToList();
        }

        /// <summary>Zwraca zawodnika o podanym Id albo null, jeśli go nie ma w kadrze.</summary>
        public Player GetById(int id) => _players.FirstOrDefault(p => p.Id == id);

        public bool Contains(int id) => GetById(id) != null;

        /// <summary>Zamienia listę Id na listę zawodników z kadry.</summary>
        public List<Player> Resolve(IEnumerable<int> ids)
            => ids.Select(GetById).Where(p => p != null).ToList();

        /// <summary>Zwraca całą kadrę posortowaną według wybranego kryterium.</summary>
        public IReadOnlyList<Player> GetSorted(SquadSortCriterion sortBy, bool descending)
            => Sort(_players, sortBy, descending);

        /// <summary>Sortuje dowolną listę zawodników według wybranego kryterium.</summary>
        public static IReadOnlyList<Player> Sort(
            IEnumerable<Player> players, SquadSortCriterion sortBy, bool descending)
        {
            IOrderedEnumerable<Player> ordered;
            switch (sortBy)
            {
                case SquadSortCriterion.Position:
                    ordered = descending ? players.OrderByDescending(p => p.Position)
                                         : players.OrderBy(p => p.Position);
                    break;
                case SquadSortCriterion.Overall:
                    ordered = descending ? players.OrderByDescending(p => p.Overall)
                                         : players.OrderBy(p => p.Overall);
                    break;
                case SquadSortCriterion.Injury:
                    ordered = descending ? players.OrderByDescending(p => p.IsInjured)
                                         : players.OrderBy(p => p.IsInjured);
                    break;
                default:
                    ordered = descending ? players.OrderByDescending(p => p.Surname).ThenByDescending(p => p.Name)
                                         : players.OrderBy(p => p.Surname).ThenBy(p => p.Name);
                    break;
            }
            return ordered.ThenBy(p => p.Surname).ThenBy(p => p.Name).ToList();
        }
    }
}
