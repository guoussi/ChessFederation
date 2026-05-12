using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ChessFederation.Core.Interfaces;
using ChessFederation.Core.Models;
using System.Collections.Generic;      // Fix #6 : List<T>
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ChessFederation.App.ViewModels;

public record RankRow(int Rank, string Name, string Country, int Elo, int Games, int Wins, int Draws, int Losses);

public partial class RankingViewModel : ObservableObject
{
    private readonly IPlayerRepository _playerRepo;
    private readonly IEloChangeRepository _eloRepo;

    [ObservableProperty] private ObservableCollection<RankRow> _rows = new();
    [ObservableProperty] private ObservableCollection<Player> _allPlayers = new();
    [ObservableProperty] private ObservableCollection<EloChange> _history = new();
    [ObservableProperty] private string _status = "";

    public RankingViewModel(IPlayerRepository playerRepo, IEloChangeRepository eloRepo)
    {
        _playerRepo = playerRepo;
        _eloRepo    = eloRepo;
    }

    public async Task LoadAsync()
    {
        var players = await _playerRepo.GetAllWithGamesAsync();
        var sorted  = players.OrderByDescending(p => p.EloRating).ToList();

        var liste = new List<RankRow>();
        int rang  = 1;
        foreach (var p in sorted)
        {
            var allGames = p.GamesAsWhite.Concat(p.GamesAsBlack).ToList();
            int wins   = allGames.Count(g =>
                (g.WhitePlayerId == p.Id && g.Result == GameResult.WhiteWins) ||
                (g.BlackPlayerId == p.Id && g.Result == GameResult.BlackWins));
            int draws  = allGames.Count(g => g.Result == GameResult.Draw);
            int losses = allGames.Count(g =>
                (g.WhitePlayerId == p.Id && g.Result == GameResult.BlackWins) ||
                (g.BlackPlayerId == p.Id && g.Result == GameResult.WhiteWins));

            liste.Add(new RankRow(rang++, p.FullName, p.Nationality,
                p.EloRating, allGames.Count, wins, draws, losses));
        }

        Rows       = new ObservableCollection<RankRow>(liste);
        AllPlayers = new ObservableCollection<Player>(sorted);
        Status     = $"Classement de {Rows.Count} joueur(s).";
    }

    [RelayCommand]
    private async Task ShowHistory(Player? player)
    {
        if (player == null) return;
        var hist = await _eloRepo.GetByPlayerAsync(player.Id);
        History = new ObservableCollection<EloChange>(hist);
    }
}
