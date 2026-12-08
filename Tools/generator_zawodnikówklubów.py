import sqlite3
import random
from pathlib import Path

# Ścieżka docelowa (Zawsze znajdzie folder Data/Database i zrobi w nim baze danych)
DB_PATH = Path(__file__).resolve().parent.parent / 'Data' / 'Database' / 'zsl_fm.db'

# Mapowanie szczegółowej pozycji na 4 grupy zgodne z enumem Position w C# (Formation.cs)
POSITION_TO_GROUP = {
    'GK': 'Goalkeeper',   # Bramkarze
    'CB': 'Defender',     # Defensywa
    'LB': 'Defender',     # Defensywa
    'RB': 'Defender',     # Defensywa
    'CDM': 'Midfielder',  # Pomocnicy
    'CM': 'Midfielder',   # Pomocnicy
    'CAM': 'Midfielder',  # Pomocnicy
    'LM': 'Midfielder',   # Pomocnicy
    'RM': 'Midfielder',   # Pomocnicy
    'LW': 'Forward',      # Ofensywa
    'RW': 'Forward',      # Ofensywa
    'ST': 'Forward',      # Ofensywa
}

POSITIONS_BY_GROUP = {
    'Goalkeeper': ['GK'],
    'Defender': ['CB', 'LB', 'RB'],
    'Midfielder': ['CDM', 'CM', 'CAM', 'LM', 'RM'],
    'Forward': ['LW', 'RW', 'ST'],
}

INJURIES = [
    'Stłuczenie mięśnia',
    'Skręcenie stawu skokowego',
    'Naciągnięcie mięśnia dwugłowego',
    'Naderwanie mięśnia łydki',
    'Przeciążenie kolana',
    'Złamanie kości śródstopia',
    'Zerwanie więzadła krzyżowego (ACL)',
    'Niedosłuch'
]


def roll_injury(injury_chance: float = 0.15) -> str:
    #Losuje rodzaj kontuzji lub zwraca 'Brak'
    if random.random() < injury_chance:
        return random.choice(INJURIES)
    return 'Brak'


def create_massive_database():
    DB_PATH.parent.mkdir(parents=True, exist_ok=True)
    conn = sqlite3.connect(DB_PATH)
    cursor = conn.cursor()

    # Odtworzenie tabel od zera, aby zaktualizować schemat o nowe kolumny
    cursor.execute('DROP TABLE IF EXISTS Players')
    cursor.execute('DROP TABLE IF EXISTS Clubs')

    cursor.execute('''
        CREATE TABLE Clubs (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            Name TEXT NOT NULL,
            Budget REAL,
            Reputation INTEGER
        )
    ''')

    cursor.execute('''
        CREATE TABLE Players (
            Id INTEGER PRIMARY KEY AUTOINCREMENT,
            FirstName TEXT NOT NULL,
            LastName TEXT NOT NULL,
            Position TEXT NOT NULL,
            PositionGroup TEXT NOT NULL,
            OverallSkill INTEGER NOT NULL,
            Injury TEXT NOT NULL DEFAULT 'Brak',
            ClubId INTEGER,
            FOREIGN KEY(ClubId) REFERENCES Clubs(Id)
        )
    ''')

    # 1. Generowanie 10 klubów
    clubs_data = [
        ('ZSŁ Gdańsk', 150000.0, 50),
        ('PSG', 5000000.0, 95),
        ('Lechia Gdańsk', 300000.0, 60),
        ('Arka Gdynia', 250000.0, 55),
        ('Real Madryt', 8000000.0, 98),
        ('FC Barcelona', 7500000.0, 96),
        ('Bayern Monachium', 6000000.0, 94),
        ('Manchester City', 9000000.0, 97),
        ('Juventus', 4000000.0, 88),
        ('AC Milan', 3500000.0, 85),
    ]
    cursor.executemany('INSERT INTO Clubs (Name, Budget, Reputation) VALUES (?, ?, ?)', clubs_data)
    cursor.execute('SELECT Id FROM Clubs')
    club_ids = [row[0] for row in cursor.fetchall()]

    # 2. Generowanie zawodników
    first_names = [
        'Jan', 'Piotr', 'Michał', 'Kacper', 'Jakub', 'Mateusz', 'Tomasz', 'Szymon',
        'Filip', 'Maciej', 'Dawid', 'Kamil', 'Oskar', 'Igor', 'Mikołaj', 'Bartosz', 
        'Wojciech', 'Bożydar', 'Bogumił', 'Artur', 'Leon', 'Paweł', 'Bolesław'
    ]
    last_names = [
        'Kowalski', 'Nowak', 'Wiśniewski', 'Wójcik', 'Kowalczyk', 'Kamiński',
        'Lewandowski', 'Zieliński', 'Szymański', 'Woźniak', 'Dąbrowski',
        'Kozłowski', 'Mazur', 'Krawczyk', 'Kaczmarek', 'Piotrowski', 'Grabowski'
    ]

    players_data = []

    # Kolejność kolumn: (FirstName, LastName, Position, PositionGroup, OverallSkill, Injury, ClubId)
    players_data.extend([
        ('Karol', 'Stolc', 'CB', POSITION_TO_GROUP['CB'], 67, 'Brak', 1),
        ('Nataniel', 'Żbikowski', 'ST', POSITION_TO_GROUP['ST'], 96, 'Brak', 1),
        ('Maciej', 'Kamiński', 'CM', POSITION_TO_GROUP['CM'], 96, 'Niedosłuch', 1),
        ('Hubert', 'Miłuch', 'RB', POSITION_TO_GROUP['RB'], 99, 'Brak', 1),
    ])

    # Zbalansowany rozkład 22 zawodników na klub (3 GK, 7 DEF, 7 MID, 5 FWD)
    squad_template = (
        ['Goalkeeper'] * 3 +
        ['Defender'] * 7 +
        ['Midfielder'] * 7 +
        ['Forward'] * 5
    )

    for club_id in club_ids:
        existing_in_club = [p for p in players_data if p[6] == club_id]
        groups_to_fill = list(squad_template)

        for p in existing_in_club:
            if p[3] in groups_to_fill:
                groups_to_fill.remove(p[3])

        for group in groups_to_fill:
            fname = random.choice(first_names)
            lname = random.choice(last_names)
            pos = random.choice(POSITIONS_BY_GROUP[group])
            skill = random.randint(75, 95) if club_id in [2, 5, 6, 7, 8] else random.randint(50, 90)
            injury = roll_injury()

            players_data.append((fname, lname, pos, group, skill, injury, club_id))

    cursor.executemany('''
        INSERT INTO Players (FirstName, LastName, Position, PositionGroup, OverallSkill, Injury, ClubId)
        VALUES (?, ?, ?, ?, ?, ?, ?)
    ''', players_data)

    conn.commit()
    conn.close()

    injured_count = sum(1 for p in players_data if p[5] != 'Brak')
    print(f'Wygenerowano bazę danych w: {DB_PATH}')
    print(f'Kluby: {len(club_ids)} | Zawodnicy: {len(players_data)} (w tym kontuzjowani: {injured_count})')


if __name__ == '__main__':
    create_massive_database()