namespace ChessFederation.Core.Models;

// table de liaison entre joueur et compétition
public class CompetitionRegistration
{
    public int Id { get; set; }
    public int CompetitionId { get; set; }
    public int PlayerId { get; set; }
    public int EloAtRegistration { get; set; }
    public DateTime RegisteredOn { get; set; } = DateTime.Now;

    public Competition Competition { get; set; } = null!;
    public Player Player { get; set; } = null!;
}

public class Round
{
    public int Id { get; set; }
    public int CompetitionId { get; set; }
    public int Number { get; set; }
    public DateTime? Date { get; set; }
    public bool IsComplete { get; set; } = false;

    public Competition Competition { get; set; } = null!;
    public ICollection<Game> Games { get; set; } = new List<Game>();
}

public enum GameResult { NotPlayed, WhiteWins, BlackWins, Draw }

public class Game
{
    public int Id { get; set; }
    public int RoundId { get; set; }
    public int WhitePlayerId { get; set; }
    public int BlackPlayerId { get; set; }
    public GameResult Result { get; set; } = GameResult.NotPlayed;

    // les coups en notation algébrique, séparés par des espaces
    // ex: "e4 e5 Nf3 Nc6"
    public string Moves { get; set; } = "";
    public string? Notes { get; set; }
    public bool EloProcessed { get; set; } = false;

    public Round Round { get; set; } = null!;
    public Player WhitePlayer { get; set; } = null!;
    public Player BlackPlayer { get; set; } = null!;

    public string ResultLabel => Result switch
    {
        GameResult.WhiteWins => "1-0",
        GameResult.BlackWins => "0-1",
        GameResult.Draw      => "½-½",
        _                    => "*"
    };
}

// pour garder l'historique des changements ELO
public class EloChange
{
    public int Id { get; set; }
    public int PlayerId { get; set; }
    public int GameId { get; set; }
    public int RatingBefore { get; set; }
    public int RatingAfter { get; set; }
    public DateTime Date { get; set; } = DateTime.Now;

    public Player Player { get; set; } = null!;
    public Game Game { get; set; } = null!;

    public int Delta => RatingAfter - RatingBefore;
}
