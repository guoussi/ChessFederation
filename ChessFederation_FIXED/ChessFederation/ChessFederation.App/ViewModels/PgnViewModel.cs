using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ChessFederation.Core.Interfaces;
using ChessFederation.Core.Models;
using ChessFederation.Core.Services;
using System;
using System.Collections.ObjectModel;
using System.IO;                        // Fix #10 : File, Path
using System.Linq;
using System.Threading.Tasks;

namespace ChessFederation.App.ViewModels;

public record MoveRow(int Num, string White, string Black);

public partial class PgnViewModel : ObservableObject
{
    private readonly ICompetitionRepository _compRepo;
    private readonly IGameRepository _gameRepo;
    private readonly PgnService _pgn;

    [ObservableProperty] private ObservableCollection<Competition> _competitions = new();
    [ObservableProperty] private Competition? _selectedCompetition;
    [ObservableProperty] private ObservableCollection<Game> _games = new();
    [ObservableProperty] private Game? _selectedGame;
    [ObservableProperty] private ObservableCollection<MoveRow> _moves = new();
    [ObservableProperty] private string _pgnText = "";
    [ObservableProperty] private string _status = "";

    public PgnViewModel(ICompetitionRepository compRepo, IGameRepository gameRepo, PgnService pgn)
    {
        _compRepo = compRepo;
        _gameRepo = gameRepo;
        _pgn      = pgn;
    }

    public async Task LoadAsync()
    {
        var list = await _compRepo.GetAllWithRegistrationsAsync();
        Competitions = new ObservableCollection<Competition>(list);
    }

    [RelayCommand]
    private async Task SelectCompetition(Competition? comp)
    {
        SelectedCompetition = comp;
        Moves   = new ObservableCollection<MoveRow>();
        PgnText = "";
        Games.Clear();
        if (comp == null) return;

        var full = await _compRepo.GetWithDetailsAsync(comp.Id);
        if (full == null) return;

        var allGames = full.Rounds
            .SelectMany(r => r.Games)
            .Where(g => g.Result != GameResult.NotPlayed)
            .ToList();

        Games   = new ObservableCollection<Game>(allGames);
        PgnText = _pgn.ExportAll(allGames);
        Status  = $"{allGames.Count} partie(s) dans cette compétition.";
    }

    [RelayCommand]
    private async Task SelectGame(Game? game)
    {
        if (game == null) return;
        var full = await _gameRepo.GetWithPlayersAsync(game.Id);
        if (full == null) return;

        SelectedGame = full;
        PgnText = _pgn.Export(full);

        var moveList = _pgn.GetMoveList(full.Moves);
        Moves = new ObservableCollection<MoveRow>(
            moveList.Select(m => new MoveRow(m.num, m.white, m.black)));

        Status = $"{full.WhitePlayer?.FullName} vs {full.BlackPlayer?.FullName} – {full.ResultLabel}";
    }

    [RelayCommand]
    private async Task ExportFile()
    {
        if (string.IsNullOrWhiteSpace(PgnText)) return;
        try
        {
            string desktop  = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            string filename = $"export_{DateTime.Now:yyyyMMdd_HHmm}.pgn";
            string path     = Path.Combine(desktop, filename);
            await File.WriteAllTextAsync(path, PgnText);
            Status = $"Fichier exporté : {path}";
        }
        catch (Exception ex)
        {
            Status = $"Erreur export : {ex.Message}";
        }
    }
}
