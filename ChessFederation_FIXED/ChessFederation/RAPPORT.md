# Rapport – Application de gestion des matchs
### Fédération d'Échecs | Projet C# Avalonia UI

---

## Table des matières

1. [Introduction](#1-introduction)
2. [Fonctionnalité supplémentaire : historique PGN et rejeu des parties](#2-fonctionnalité-supplémentaire)
3. [Diagramme de classes](#3-diagramme-de-classes)
4. [Diagramme de séquences](#4-diagramme-de-séquences)
5. [Diagramme d'activité](#5-diagramme-dactivité)
6. [Adaptabilité à une autre fédération](#6-adaptabilité-à-une-autre-fédération)
7. [Principes SOLID utilisés](#7-principes-solid)
8. [Conclusion](#8-conclusion)

---

## 1. Introduction

Ce projet a été réalisé dans le cadre du cours de développement orienté objet. L'objectif était de créer une application de bureau pour le personnel administratif d'une fédération d'échecs. Ce personnel gère les joueurs, les compétitions et les parties sans être lui-même joueur : il encode les informations après contact téléphonique ou par mail avec les participants.

L'application permet de :
- gérer les informations personnelles des joueurs (ajout, modification, suppression)
- créer et gérer des compétitions (avec inscription des joueurs et création automatique des rondes)
- encoder les parties jouées avec leurs coups et résultats
- calculer automatiquement le classement ELO après chaque partie
- consulter l'historique des parties en format PGN (fonctionnalité bonus)

Nous avons utilisé **C# avec Avalonia UI** pour l'interface graphique, **Entity Framework Core** avec une base **SQLite** pour la persistance des données, et le pattern **MVVM** via CommunityToolkit.Mvvm.

L'une des contraintes importantes était de rendre le code facilement adaptable à d'autres fédérations (tennis, go, jeu de dames...), ce qui a influencé nos choix d'architecture.

---

## 2. Fonctionnalité supplémentaire

### Historique PGN et rejeu des parties

Nous avons choisi d'implémenter l'export et le rejeu des parties en notation **PGN** (Portable Game Notation), qui est le format standard dans le monde des échecs pour sauvegarder et partager des parties.

**Ce que ça fait concrètement :**

Quand on encode une partie, on peut saisir les coups dans un champ texte sous forme de notation algébrique courte (ex : `e4 e5 Nf3 Nc6 Bb5`). L'application génère ensuite un fichier PGN standard avec toutes les métadonnées (nom de la compétition, joueurs, date, résultat, etc.).

Dans l'onglet "PGN / Rejeu", l'utilisateur peut :
- sélectionner une compétition pour voir toutes ses parties en PGN
- cliquer sur une partie pour voir les coups affichés coup par coup dans un tableau (numéro, coup des blancs, coup des noirs)
- exporter l'ensemble des parties en un seul fichier `.pgn` sur le bureau

**Exemple de PGN généré :**

```
[Event "Tournoi de Bruxelles 2024"]
[Site "Bruxelles"]
[Date "2024.11.15"]
[Round "1"]
[White "Dupont Jean"]
[Black "Martin Sophie"]
[Result "1-0"]

1. e4 e5 2. Nf3 Nc6 3. Bb5 a6 4. Ba4 Nf6 1-0
```

Ce format est compatible avec tous les logiciels d'échecs (Lichess, Chess.com, Stockfish...), ce qui permet aux joueurs de retrouver et analyser leurs parties facilement.

**Pourquoi ce choix ?** C'est une fonctionnalité qui apporte une vraie valeur ajoutée pour une fédération : les joueurs peuvent récupérer leurs parties dans un format reconnu partout, et la fédération peut archiver l'historique complet de ses compétitions.

---

## 3. Diagramme de classes

```mermaid
classDiagram
    class Player {
        +int Id
        +string FirstName
        +string LastName
        +string Email
        +string Phone
        +DateTime DateOfBirth
        +string Nationality
        +int EloRating
        +DateTime RegistrationDate
        +bool IsActive
        +string FullName
        +int TotalGames
    }

    class Competition {
        +int Id
        +string Name
        +string Location
        +DateTime StartDate
        +DateTime EndDate
        +int NumberOfRounds
        +CompetitionStatus Status
        +CompetitionFormat Format
        +string Description
    }

    class CompetitionRegistration {
        +int Id
        +int CompetitionId
        +int PlayerId
        +int EloAtRegistration
        +DateTime RegisteredOn
    }

    class Round {
        +int Id
        +int CompetitionId
        +int Number
        +DateTime Date
        +bool IsComplete
    }

    class Game {
        +int Id
        +int RoundId
        +int WhitePlayerId
        +int BlackPlayerId
        +GameResult Result
        +string Moves
        +string Notes
        +bool EloProcessed
        +string ResultLabel
    }

    class EloChange {
        +int Id
        +int PlayerId
        +int GameId
        +int RatingBefore
        +int RatingAfter
        +DateTime Date
        +int Delta
    }

    class EloService {
        +ExpectedScore(eloA, eloB) double
        +GetK(elo, totalGames) int
        +ComputeNewRating(current, expected, actual, k) int
        +ProcessPendingAsync()
        +Preview(eloW, eloB, result, gW, gB)
    }

    class PgnService {
        +Export(game) string
        +ExportAll(games) string
        +GetMoveList(moves) List
    }

    class IRepository~T~ {
        <<interface>>
        +GetAllAsync() List~T~
        +GetByIdAsync(id) T
        +AddAsync(entity)
        +Update(entity)
        +Delete(entity)
        +SaveAsync()
    }

    Player "1" --> "*" CompetitionRegistration
    Player "1" --> "*" Game : joue blancs
    Player "1" --> "*" Game : joue noirs
    Player "1" --> "*" EloChange

    Competition "1" --> "*" CompetitionRegistration
    Competition "1" --> "*" Round

    Round "1" --> "*" Game
    Game "1" --> "*" EloChange

    EloService ..> IRepository~Player~ : utilise
    EloService ..> IRepository~Game~ : utilise
    EloService ..> IRepository~EloChange~ : utilise
    PgnService ..> Game : utilise
```

---

## 4. Diagramme de séquences

Le scénario choisi est l'encodage d'une partie avec calcul automatique de l'ELO.

```mermaid
sequenceDiagram
    actor Admin
    participant GamesView
    participant GamesViewModel
    participant GameRepository
    participant EloService
    participant PlayerRepository
    participant EloChangeRepository

    Admin->>GamesView: sélectionne compétition + ronde
    GamesView->>GamesViewModel: SelectRoundCommand
    GamesViewModel->>GameRepository: GetByRoundAsync(roundId)
    GameRepository-->>GamesViewModel: liste des parties

    Admin->>GamesView: clique "Nouvelle partie"
    GamesView->>GamesViewModel: AddNewCommand
    GamesViewModel-->>GamesView: formulaire visible

    Admin->>GamesView: choisit blancs, noirs, résultat, coups
    Admin->>GamesView: clique "Aperçu ELO"
    GamesView->>GamesViewModel: PreviewEloCommand
    GamesViewModel->>EloService: Preview(eloW, eloB, result, ...)
    EloService-->>GamesViewModel: (newW, deltaW, newB, deltaB)
    GamesViewModel-->>GamesView: affiche aperçu

    Admin->>GamesView: clique "Sauvegarder"
    GamesView->>GamesViewModel: SaveCommand
    GamesViewModel->>GameRepository: AddAsync(game)
    GamesViewModel->>GameRepository: SaveAsync()

    GamesViewModel->>EloService: ProcessPendingAsync()
    EloService->>GameRepository: GetNotProcessedAsync()
    GameRepository-->>EloService: [game]

    EloService->>PlayerRepository: GetByPlayerAsync(whiteId)
    EloService->>PlayerRepository: GetByPlayerAsync(blackId)

    EloService->>EloService: calcule nouveaux ratings
    EloService->>EloChangeRepository: AddAsync(changeWhite)
    EloService->>EloChangeRepository: AddAsync(changeBlack)
    EloService->>PlayerRepository: Update(white)
    EloService->>PlayerRepository: Update(black)
    EloService->>GameRepository: Update(game.EloProcessed = true)
    EloService->>GameRepository: SaveAsync()

    EloService-->>GamesViewModel: terminé
    GamesViewModel-->>GamesView: status "Partie enregistrée"
```

---

## 5. Diagramme d'activité

Ce diagramme montre le flux complet d'une compétition, de sa création jusqu'à la fin.

```mermaid
flowchart TD
    A([Début]) --> B[Créer une compétition]
    B --> C[Définir nom, lieu, dates, format, rondes]
    C --> D[Les rondes sont créées automatiquement]
    D --> E[Inscrire des joueurs]
    E --> F{Assez de joueurs ?}
    F -- Non --> E
    F -- Oui --> G[Démarrer la compétition]
    G --> H[Sélectionner la ronde courante]
    H --> I[Créer une partie dans la ronde]
    I --> J[Choisir blancs et noirs]
    J --> K[Saisir les coups et le résultat]
    K --> L[Sauvegarder la partie]
    L --> M[Calcul ELO automatique]
    M --> N{Encore des parties\ndans cette ronde ?}
    N -- Oui --> I
    N -- Non --> O{Encore des rondes ?}
    O -- Oui --> H
    O -- Non --> P[Terminer la compétition]
    P --> Q[Consulter le classement final]
    Q --> R[Exporter les parties en PGN]
    R --> S([Fin])
```

---

## 6. Adaptabilité à une autre fédération

Dès le départ, on a voulu que le code soit réutilisable pour d'autres fédérations (tennis, jeu de go, dames, etc.). Pour ça, on a fait quelques choix importants.

### Ce qui est générique par design

**Le pattern Repository avec une interface générique**

```csharp
public interface IRepository<T> where T : class
{
    Task<List<T>> GetAllAsync();
    Task<T?> GetByIdAsync(int id);
    Task AddAsync(T entity);
    void Update(T entity);
    void Delete(T entity);
    Task SaveAsync();
}
```

Cette interface fonctionne pour n'importe quelle entité. Si demain on fait une fédération de tennis, on crée des entités `TennisPlayer`, `TennisMatch`, etc. et on leur applique les mêmes interfaces. La couche de persistance est identique.

**L'injection de dépendances**

Dans `Program.cs`, tout est enregistré via `IServiceCollection`. Si on adapte l'application pour une autre fédération, on change uniquement les implémentations enregistrées, pas le reste du code :

```csharp
// pour les échecs :
services.AddTransient<IPlayerRepository, PlayerRepository>();

// pour le tennis, on remplacerait juste par :
services.AddTransient<IPlayerRepository, TennisPlayerRepository>();
```

**Le système de classement**

`EloService` est complètement isolé dans sa propre classe. Pour une fédération de tennis qui utilise le classement ATP (points directs), on crée une classe `AtpRankingService` qui implémente la même logique de calcul. Rien d'autre ne change dans l'application.

```csharp
// Pour les échecs
services.AddTransient<EloService>();

// Pour le tennis, on remplacerait par
services.AddTransient<AtpRankingService>();
```

**Les formats de compétition**

On a prévu un enum `CompetitionFormat` avec Swiss, RoundRobin et Knockout. Ces formats se retrouvent dans de nombreux sports. Il suffit d'ajouter des valeurs à l'enum pour en supporter d'autres.

### Ce qu'il faudrait adapter

Honnêtement, ce qui changerait vraiment d'une fédération à l'autre c'est surtout :
- les modèles de domaine (un match de tennis a des sets et des jeux, pas des coups PGN)
- l'interface graphique (les colonnes des tableaux, les formulaires)
- la logique de calcul du classement

Mais la structure en couches (Core / Data / App), les interfaces, l'injection de dépendances et le pattern MVVM resteraient exactement pareils. C'est le but : capitaliser sur cette architecture de base.

---

## 7. Principes SOLID

### Principe 1 : Single Responsibility (SRP)

Chaque classe a une seule responsabilité clairement définie.

Par exemple, `EloService` s'occupe uniquement du calcul ELO. Il ne sait pas comment afficher les données, ni comment les sauvegarder dans la base. Il reçoit les repositories dont il a besoin via le constructeur et fait ses calculs.

```csharp
public class EloService
{
    private readonly IGameRepository _gameRepo;
    private readonly IPlayerRepository _playerRepo;
    private readonly IEloChangeRepository _eloChangeRepo;

    // seule responsabilité : calculer et enregistrer les changements ELO
    public async Task ProcessPendingAsync() { ... }
    public static double ExpectedScore(int eloA, int eloB) { ... }
    public static int GetK(int elo, int totalGames) { ... }
}
```

De même, `PgnService` s'occupe uniquement de la conversion en format PGN. Il ne calcule pas de classement et n'accède pas à la base de données directement.

Si on doit modifier l'algorithme ELO (passer à Glicko-2 par exemple), on touche uniquement `EloService`. Si on veut supporter un autre format d'export (CSV, JSON), on crée un nouveau service sans toucher aux autres.

### Principe 2 : Dependency Inversion (DIP)

Les classes de haut niveau ne dépendent pas des implémentations concrètes, mais des interfaces.

```csharp
// EloService dépend des interfaces, pas des classes concrètes
public class EloService
{
    public EloService(
        IGameRepository gameRepo,       // interface
        IPlayerRepository playerRepo,   // interface
        IEloChangeRepository eloRepo)   // interface
    { ... }
}
```

En pratique, ça veut dire qu'on peut très facilement changer `PlayerRepository` (qui utilise SQLite) par une autre implémentation (PostgreSQL, API REST, fichier JSON...) sans changer une seule ligne dans `EloService` ou dans les ViewModels.

Les ViewModels suivent la même logique :

```csharp
public class GamesViewModel : ObservableObject
{
    // dépend uniquement des interfaces
    private readonly IGameRepository _gameRepo;
    private readonly ICompetitionRepository _compRepo;
    private readonly EloService _eloService;
    ...
}
```

C'est aussi ce qui permet les tests unitaires : on peut passer des repositories "faux" (mocks) pour tester la logique sans base de données réelle.

---

## 8. Conclusion

L'application couvre l'ensemble des fonctionnalités demandées : gestion des joueurs, des compétitions, inscription, encodage des parties avec coups, calcul ELO automatique et persistance SQLite. La fonctionnalité bonus (export PGN) apporte une réelle utilité pratique pour les joueurs et la fédération.

Ce qui nous a pris le plus de temps, c'est la gestion des relations entre entités dans Entity Framework Core (notamment les contraintes de suppression entre `Game` et `Player`), et la synchronisation entre les sélections dans l'interface (quand on change de compétition, il faut recharger les rondes, puis les parties).

Pour améliorer l'application, on pourrait ajouter :
- une validation plus poussée des coups PGN saisis (vérifier que ce sont de vrais coups légaux)
- une gestion des appariements automatiques pour le système suisse
- un vrai moteur de rejeu avec un échiquier graphique

L'architecture en trois couches (Core, Data, App) avec les interfaces et l'injection de dépendances rend le code facilement réutilisable pour d'autres fédérations, comme expliqué dans la section 6. C'est selon nous l'aspect le plus important du projet sur le long terme.
