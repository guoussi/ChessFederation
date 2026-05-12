using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ChessFederation.Core.Interfaces;
using ChessFederation.Core.Models;
using ChessFederation.Core.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace ChessFederation.App.ViewModels;

public partial class GamesViewModel : ObservableObject
{
    private readonly ICompetitionRepository _compRepo;
    private readonly IRoundRepository _roundRepo;
    private readonly IGameRepository _gameRepo;
    private readonly IRegistrationRepository _regRepo;
    private readonly EloService _eloService;

    [ObservableProperty] private ObservableCollection<Competition> _competitions = new();
    [ObservableProperty] private Competition? _selectedCompetition;
    [ObservableProperty] private ObservableCollection<Round> _rounds = new();
    [ObservableProperty] private Round? _selectedRound;
    [ObservableProperty] private ObservableCollection<Game> _games = new();
    [ObservableProperty] private Game? _selectedGame;
    [ObservableProperty] private ObservableCollection<Player> _players = new();
    [ObservableProperty] private bool _isEditing = false;
    [ObservableProperty] private string _status = "";

    [ObservableProperty] private Player? _editWhite;
    [ObservableProperty] private Player? _editBlack;
    [ObservableProperty] private GameResult _editResult = GameResult.NotPlayed;
    [ObservableProperty] private string _editMoves = "";
    [ObservableProperty] private string _editNotes = "";
    [ObservableProperty] private string _eloPreview = "";

    public IEnumerable<GameResult> Results => Enum.GetValues<GameResult>();
    private bool _isNew = false;

    public GamesViewModel(
        ICompetitionRepository compRepo,
        IRoundRepository roundRepo,
        IGameRepository gameRepo,
        IRegistrationRepository regRepo,
        EloService eloService)
    {
        _compRepo   = compRepo;
        _roundRepo  = roundRepo;
        _gameRepo   = gameRepo;
        _regRepo    = regRepo;
        _eloService = eloService;
    }

    public async Task LoadAsync()
    {
        var list = await _compRepo.GetAllWithRegistrationsAsync();
        Competitions = new ObservableCollection<Competition>(list);
        Status = "Sélectionnez une compétition.";
    }

    [RelayCommand]
    public async Task SelectCompetition(Competition? comp)
    {
        SelectedCompetition = comp;
        Games.Clear();
        Rounds.Clear();
        Players.Clear();
        if (comp == null) return;

        var rounds = await _roundRepo.GetByCompetitionAsync(comp.Id);
        Rounds = new ObservableCollection<Round>(rounds);

        var regs = await _regRepo.GetByCompetitionAsync(comp.Id);
        Players = new ObservableCollection<Player>(regs.Select(r => r.Player).OrderBy(p => p.LastName));

        Status = $"{Rounds.Count} ronde(s) dans {comp.Name}.";
    }

    [RelayCommand]
    public async Task SelectRound(Round? round)
    {
        SelectedRound = round;
        if (round == null) { Games.Clear(); return; }

        var games = await _gameRepo.GetByRoundAsync(round.Id);
        Games = new ObservableCollection<Game>(games);
        Status = $"Ronde {round.Number} – {Games.Count} partie(s).";
    }

    [RelayCommand]
    private void AddNew()
    {
        if (SelectedRound == null) return;
        _isNew     = true;
        IsEditing  = true;
        EditWhite  = null;
        EditBlack  = null;
        EditResult = GameResult.NotPlayed;
        EditMoves  = "";
        EditNotes  = "";
        EloPreview = "";
    }

    // Bouton toolbar "Modifier" agit sur SelectedGame
    [RelayCommand]
    private void EditSelected()
    {
        if (SelectedGame == null) return;
        var game   = SelectedGame;
        _isNew     = false;
        IsEditing  = true;
        EditWhite  = Players.FirstOrDefault(p => p.Id == game.WhitePlayerId) ?? game.WhitePlayer;
        EditBlack  = Players.FirstOrDefault(p => p.Id == game.BlackPlayerId) ?? game.BlackPlayer;
        EditResult = game.Result;
        EditMoves  = game.Moves ?? "";
        EditNotes  = game.Notes ?? "";
        EloPreview = "";
    }

    [RelayCommand]
    private async Task Save()
    {
        if (EditWhite == null || EditBlack == null)
        {
            Status = "Sélectionnez les deux joueurs.";
            return;
        }
        if (EditWhite.Id == EditBlack.Id)
        {
            Status = "Les joueurs doivent être différents.";
            return;
        }

        try
        {
            if (_isNew)
            {
                var game = new Game
                {
                    RoundId       = SelectedRound!.Id,
                    WhitePlayerId = EditWhite.Id,
                    BlackPlayerId = EditBlack.Id,
                    Result        = EditResult,
                    Moves         = EditMoves ?? "",
                    Notes         = EditNotes ?? ""
                };
                await _gameRepo.AddAsync(game);
            }
            else if (SelectedGame != null)
            {
                SelectedGame.WhitePlayerId = EditWhite.Id;
                SelectedGame.BlackPlayerId = EditBlack.Id;
                SelectedGame.Result        = EditResult;
                SelectedGame.Moves         = EditMoves ?? "";
                SelectedGame.Notes         = EditNotes ?? "";
                SelectedGame.EloProcessed  = false;
                await _gameRepo.UpdateAsync(SelectedGame);
            }

            try { await _eloService.ProcessPendingAsync(); } catch { /* intentionnel */ }

            Status    = "Partie enregistrée.";
            IsEditing = false;
            await SelectRound(SelectedRound);
        }
        catch (Exception ex)
        {
            Status = $"Erreur : {ex.Message}";
        }
    }

    [RelayCommand]
    private void Cancel() => IsEditing = false;

    [RelayCommand]
    private void PreviewElo()
    {
        if (EditWhite == null || EditBlack == null || EditResult == GameResult.NotPlayed) return;
        var (nW, dW, nB, dB) = EloService.Preview(
            EditWhite.EloRating, EditBlack.EloRating, EditResult, 20, 20);
        EloPreview = $"Blancs : {nW} ({dW:+#;-#;0}) | Noirs : {nB} ({dB:+#;-#;0})";
    }

    // Bouton toolbar "Supprimer" agit sur SelectedGame
    [RelayCommand]
    private async Task DeleteSelected()
    {
        if (SelectedGame == null) return;
        _gameRepo.Delete(SelectedGame);
        await _gameRepo.SaveAsync();
        SelectedGame = null;
        await SelectRound(SelectedRound);
    }
}
