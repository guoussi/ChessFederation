using ChessFederation.Core.Interfaces;
using ChessFederation.Core.Models;

namespace ChessFederation.Core.Services;

public class EloService
{
    private readonly IGameRepository _gameRepo;
    private readonly IPlayerRepository _playerRepo;
    private readonly IEloChangeRepository _eloChangeRepo;

    public EloService(IGameRepository gameRepo, IPlayerRepository playerRepo, IEloChangeRepository eloChangeRepo)
    {
        _gameRepo      = gameRepo;
        _playerRepo    = playerRepo;
        _eloChangeRepo = eloChangeRepo;
    }

    public static double ExpectedScore(int eloA, int eloB)
        => 1.0 / (1.0 + Math.Pow(10, (eloB - eloA) / 400.0));

    public static int GetK(int elo, int totalGames)
    {
        if (totalGames < 30) return 40;
        if (elo >= 2400)     return 10;
        return 20;
    }

    public static int ComputeNewRating(int currentElo, double expected, double actual, int k)
        => (int)Math.Round(currentElo + k * (actual - expected));

    public async Task ProcessPendingAsync()
    {
        var games = await _gameRepo.GetNotProcessedAsync();

        foreach (var game in games)
        {
            if (game.Result == GameResult.NotPlayed) continue;
            var white = game.WhitePlayer;
            var black = game.BlackPlayer;
            if (white == null || black == null) continue;

            double actualWhite = game.Result switch
            {
                GameResult.WhiteWins => 1.0,
                GameResult.BlackWins => 0.0,
                GameResult.Draw      => 0.5,
                _                    => 0.0
            };
            double actualBlack  = 1.0 - actualWhite;
            double expectedWhite = ExpectedScore(white.EloRating, black.EloRating);
            double expectedBlack = ExpectedScore(black.EloRating, white.EloRating);

            var whiteGames = await _gameRepo.GetByPlayerAsync(white.Id);
            var blackGames = await _gameRepo.GetByPlayerAsync(black.Id);

            int kW = GetK(white.EloRating, whiteGames.Count);
            int kB = GetK(black.EloRating, blackGames.Count);

            int newWhite = ComputeNewRating(white.EloRating, expectedWhite, actualWhite, kW);
            int newBlack = ComputeNewRating(black.EloRating, expectedBlack, actualBlack, kB);

            // Enregistrer l'historique
            _eloChangeRepo.Track(new EloChange
            {
                PlayerId     = white.Id,
                GameId       = game.Id,
                RatingBefore = white.EloRating,
                RatingAfter  = newWhite,
                Date         = DateTime.Now
            });
            _eloChangeRepo.Track(new EloChange
            {
                PlayerId     = black.Id,
                GameId       = game.Id,
                RatingBefore = black.EloRating,
                RatingAfter  = newBlack,
                Date         = DateTime.Now
            });

            // Mettre à jour les joueurs avec les nouveaux ELO
            // Les entités viennent de AsNoTracking → on crée des copies légères avec Update()
            white.EloRating = newWhite;
            black.EloRating = newBlack;
            _playerRepo.Update(white);
            _playerRepo.Update(black);

            // Marquer la partie comme traitée
            game.EloProcessed = true;
            _gameRepo.Update(game);
        }

        // Un seul SaveChanges atomique pour tout persister
        await _gameRepo.SaveAsync();
    }

    public static (int newW, int deltaW, int newB, int deltaB) Preview(
        int eloW, int eloB, GameResult result, int gamesW, int gamesB)
    {
        double actualW = result switch
        {
            GameResult.WhiteWins => 1.0,
            GameResult.BlackWins => 0.0,
            GameResult.Draw      => 0.5,
            _                    => 0.5
        };
        int kW = GetK(eloW, gamesW);
        int kB = GetK(eloB, gamesB);
        int nW = ComputeNewRating(eloW, ExpectedScore(eloW, eloB), actualW, kW);
        int nB = ComputeNewRating(eloB, ExpectedScore(eloB, eloW), 1 - actualW, kB);
        return (nW, nW - eloW, nB, nB - eloB);
    }
}
