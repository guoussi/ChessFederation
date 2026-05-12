using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace ChessFederation.App.ViewModels;

public partial class MainWindowViewModel : ObservableObject
{
    private readonly PlayersViewModel _players;
    private readonly CompetitionsViewModel _competitions;
    private readonly GamesViewModel _games;
    private readonly RankingViewModel _ranking;
    private readonly PgnViewModel _pgn;

    [ObservableProperty]
    private ObservableObject _currentView = null!;

    [ObservableProperty]
    private string _activeTab = "Joueurs";

    public MainWindowViewModel(
        PlayersViewModel players,
        CompetitionsViewModel competitions,
        GamesViewModel games,
        RankingViewModel ranking,
        PgnViewModel pgn)
    {
        _players = players;
        _competitions = competitions;
        _games = games;
        _ranking = ranking;
        _pgn = pgn;

        // vue par défaut
        CurrentView = _players;
        _ = _players.LoadAsync();
    }

    [RelayCommand]
    private async Task GoToPlayers()
    {
        ActiveTab = "Joueurs";
        CurrentView = _players;
        await _players.LoadAsync();
    }

    [RelayCommand]
    private async Task GoToCompetitions()
    {
        ActiveTab = "Compétitions";
        CurrentView = _competitions;
        await _competitions.LoadAsync();
    }

    [RelayCommand]
    private async Task GoToGames()
    {
        ActiveTab = "Parties";
        CurrentView = _games;
        await _games.LoadAsync();
    }

    [RelayCommand]
    private async Task GoToRanking()
    {
        ActiveTab = "Classement";
        CurrentView = _ranking;
        await _ranking.LoadAsync();
    }

    [RelayCommand]
    private async Task GoToPgn()
    {
        ActiveTab = "PGN";
        CurrentView = _pgn;
        await _pgn.LoadAsync();
    }
}
