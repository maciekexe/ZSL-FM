using System;
using System.Collections.Generic;
using System.Linq;
using LacznoscFM.Core.Models;

namespace LacznoscFM.Core.Squad
{
    /// <summary>
    /// Zarządzanie składem: operacje na kadrze klubu (ClubSquad), wyjściowej jedenastce (StartingXI) i lawce rezerwowych (Bench)
    /// Kazdy zaowdnik moze byc tylko 1 jednej z list. Zawodnicy nei wybrani do zadnej z 3 ale bedacy w skladzie to rezerwa
    /// Oblusga kontuzji i zawieszen
    /// Po każdej zmianie wywoływane jest zdarzenie SquadChanged, pod które podpina się UI.
    /// </summary>
    public class SquadManager
    {
        private readonly ClubSquad _squad;
        private readonly StartingXI _startingXI;
        private readonly Bench _bench = new Bench();

        public event Action SquadChanged;

        public Formation CurrentFormation => _startingXI.CurrentFormation;

        public SquadManager(ClubSquad squad, Formation formation = null)
        {
            _squad = squad ?? throw new ArgumentNullException(nameof(squad));
            _startingXI = new StartingXI(squad, formation ?? Formation.FourFourTwo);
        }

        /// <summary>Cała kadra klubu, posortowana.</summary>
        public IReadOnlyList<Player> GetAllPlayers(
            SquadSortCriterion sortBy = SquadSortCriterion.Name, bool descending = false)
            => _squad.GetSorted(sortBy, descending);

        /// <summary>Jedenastka w kolejności formacji: pozycja, zawodnik i informacja, czy gra na swojej pozycji.</summary>
        public IReadOnlyList<StartingXISlot> GetStartingXI() => _startingXI.GetSlots();

        /// <summary>Zawodnicy z jedenastki jako zwykła lista, posortowana.</summary>
        public IReadOnlyList<Player> GetStartingPlayers(
            SquadSortCriterion sortBy = SquadSortCriterion.Name, bool descending = false)
            => ClubSquad.Sort(_squad.Resolve(_startingXI.PlayerIds), sortBy, descending);

        /// <summary>Zawodnicy na ławce, posortowani.</summary>
        public IReadOnlyList<Player> GetBench(
            SquadSortCriterion sortBy = SquadSortCriterion.Position, bool descending = false)
            => ClubSquad.Sort(_squad.Resolve(_bench.PlayerIds), sortBy, descending);

        /// <summary>Zawodnicy spoza jedenastki i ławki, posortowani.</summary>
        public IReadOnlyList<Player> GetReserves(
            SquadSortCriterion sortBy = SquadSortCriterion.Name, bool descending = false)
            => ClubSquad.Sort(
                _squad.Players.Where(p => !_startingXI.Contains(p.Id) && !_bench.Contains(p.Id)),
                sortBy, descending);

        public bool IsInStartingXI(int playerId) => _startingXI.Contains(playerId);

        public bool IsOnBench(int playerId) => _bench.Contains(playerId);

        /// <summary>
        /// Wstawia zawodnika na wybrany slot jedenastki. Zawodnik z innego slotu zamienia się miejscami,
        /// zawodnik z ławki oddaje tam swoje miejsce nowo wstawionemu zawodnikowi, zawodnik z rezerwy wypiera obecnego do rezerwy.
        /// Jeśli zawodnik gra poza swoją pozycją, wynik ma IsOutOfPosition i Warning.
        /// </summary>
        public SquadActionResult AssignToSlot(int playerId, int slotIndex)
        {
            if (!_startingXI.IsValidSlot(slotIndex))
                return SquadActionResult.Fail("Nieprawidłowy slot.");

            var player = CheckSelectable(playerId, out var failure);
            if (failure != null) return failure;

            if (_startingXI.SlotOf(playerId) == slotIndex)
                return SquadActionResult.Fail($"{FullName(player)} już gra na tej pozycji.");

            bool wasOnBench = _bench.Contains(playerId);
            int? displaced = _startingXI.Assign(slotIndex, playerId);

            if (wasOnBench)
            {
                if (displaced.HasValue) _bench.Replace(playerId, displaced.Value);
                else _bench.Remove(playerId);
            }

            SquadChanged?.Invoke();
            return BuildPlacementResult(player, slotIndex);
        }

        /// <summary>
        /// Dodaje zawodnika do jedenastki w wolnym slocie, najpierw na jego pozycję.
        /// Jeśli wolne są tylko sloty na inne pozycje, zawodnik trafia tam z ostrzeżeniem o grze poza pozycją.
        /// </summary>
        public SquadActionResult AddToStartingXI(int playerId)
        {
            var player = CheckSelectable(playerId, out var failure);
            if (failure != null) return failure;

            if (_startingXI.Contains(playerId))
                return SquadActionResult.Fail($"{FullName(player)} już jest w wyjściowej jedenastce.");

            int slotIndex = _startingXI.FindEmptySlot(player.Position);
            if (slotIndex < 0)
                return SquadActionResult.Fail($"Jedenastka jest pełna ({Formation.SlotCount} zawodników).");

            _bench.Remove(playerId);
            _startingXI.Assign(slotIndex, playerId);

            SquadChanged?.Invoke();
            return BuildPlacementResult(player, slotIndex);
        }

        /// <summary>Dodaje zawodnika na ławkę (zwalnia jego slot w jedenastce, jeśli tam był).</summary>
        public SquadActionResult AddToBench(int playerId)
        {
            var player = CheckSelectable(playerId, out var failure);
            if (failure != null) return failure;

            if (_bench.Contains(playerId))
                return SquadActionResult.Fail($"{FullName(player)} już jest na ławce.");

            if (_bench.IsFull)
                return SquadActionResult.Fail($"Ławka jest pełna ({Bench.MaxSize} zawodników).");

            _startingXI.Remove(playerId);
            _bench.Add(playerId);

            SquadChanged?.Invoke();
            return SquadActionResult.Ok();
        }

        /// <summary>Cofa zawodnika do rezerwy (usuwa z jedenastki i z ławki).</summary>
        public bool MoveToReserves(int playerId)
        {
            bool removed = _startingXI.Remove(playerId) | _bench.Remove(playerId);
            if (removed) SquadChanged?.Invoke();
            return removed;
        }

        /// <summary>Zdejmuje zawodnika z wybranego slotu jedenastki do rezerwy.</summary>
        public bool ClearSlot(int slotIndex)
        {
            if (!_startingXI.IsValidSlot(slotIndex) || !_startingXI.ClearSlot(slotIndex)) return false;
            SquadChanged?.Invoke();
            return true;
        }

        /// <summary>Czyści jedenastkę i ławkę, wszyscy wracają do rezerwy.</summary>
        public void ClearLineup()
        {
            if (_startingXI.PlayerIds.Count == 0 && _bench.Count == 0) return;
            _startingXI.Clear();
            _bench.Clear();
            SquadChanged?.Invoke();
        }

        /// <summary>Zmienia formację i rozmieszcza zawodników z jedenastki na nowych slotach.</summary>
        public void SetFormation(Formation formation)
        {
            if (formation == null) throw new ArgumentNullException(nameof(formation));
            if (formation == CurrentFormation) return;

            _startingXI.ChangeFormation(formation);
            SquadChanged?.Invoke();
        }

        /// <summary>
        /// Usuwa z jedenastki i ławki zawodników, którzy są kontuzjowani lub zawieszeni.
        /// Zwraca listę usuniętych, żeby UI mogło ją wyświetlić.
        /// </summary>
        public IReadOnlyList<Player> RemoveUnavailablePlayers()
        {
            var ids = _startingXI.PlayerIds.Concat(_bench.PlayerIds);
            var unavailable = _squad.Resolve(ids).Where(p => p.IsInjured || p.IsSuspended).ToList();

            foreach (var player in unavailable)
            {
                _startingXI.Remove(player.Id);
                _bench.Remove(player.Id);
            }

            if (unavailable.Count > 0) SquadChanged?.Invoke();
            return unavailable;
        }

        /// <summary>Sprawdza, czy skład nadaje się do meczu: 11 zawodników i dokładnie jeden bramkarz.</summary>
        public bool IsLineupValid(out string error)
        {
            if (!_startingXI.IsComplete)
            {
                error = $"W jedenastce musi być {Formation.SlotCount} zawodników (jest {_startingXI.PlayerIds.Count}).";
                return false;
            }

            int goalkeepers = _squad.Resolve(_startingXI.PlayerIds).Count(p => p.Position == Position.Goalkeeper);
            if (goalkeepers != 1)
            {
                error = $"W jedenastce musi być dokładnie 1 bramkarz (jest {goalkeepers}).";
                return false;
            }

            error = null;
            return true;
        }

        private Player CheckSelectable(int playerId, out SquadActionResult failure)
        {
            failure = null;
            var player = _squad.GetById(playerId);

            if (player == null)
                failure = SquadActionResult.Fail("Nie ma takiego zawodnika w kadrze.");
            else if (player.IsInjured)
                failure = SquadActionResult.Fail($"{FullName(player)} jest kontuzjowany.");
            else if (player.IsSuspended)
                failure = SquadActionResult.Fail($"{FullName(player)} jest zawieszony.");

            return player;
        }

        private SquadActionResult BuildPlacementResult(Player player, int slotIndex)
        {
            var slotPosition = CurrentFormation.Slots[slotIndex].Position;
            if (player.Position == slotPosition) return SquadActionResult.Ok();

            return SquadActionResult.OkOutOfPosition(
                $"{FullName(player)} gra poza pozycją ({player.Position} na pozycji: {slotPosition}).");
        }

        private static string FullName(Player player) => $"{player.Name} {player.Surname}";
    }
}
