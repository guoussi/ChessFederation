using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ChessFederation.Core.Interfaces;
using ChessFederation.Core.Models;
using System.Collections.ObjectModel;
using System;
using System.Globalization;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ChessFederation.App.ViewModels;

public partial class CompetitionsViewModel : ObservableObject
{
    private readonly ICompetitionRepository _compRepo;
    private readonly IPlayerRepository _playerRepo;
    private readonly IRegistrationRepository _regRepo;
    private readonly IRoundRepository _roundRepo;

    [ObservableProperty] private ObservableCollection<Competition> _competitions = new();
    [ObservableProperty] private Competition? _selectedCompetition;
    [ObservableProperty] private ObservableCollection<CompetitionRegistration> _registrations = new();
    [ObservableProperty] private CompetitionRegistration? _selectedRegistration;
    [ObservableProperty] private ObservableCollection<Player> _availablePlayers = new();
    [ObservableProperty] private Player? _selectedAvailable;
    [ObservableProperty] private bool _isEditing = false;
    [ObservableProperty] private string _status = "";
    [ObservableProperty] private string _editError = "";

    [ObservableProperty] private string _editName = "";
    [ObservableProperty] private string _editLocation = "";
    [ObservableProperty] private string _editStartText = "";
    [ObservableProperty] private string _editEndText = "";
    [ObservableProperty] private string _editRoundsText = "5";
    [ObservableProperty] private CompetitionFormat _editFormat = CompetitionFormat.Swiss;
    [ObservableProperty] private string _editDescription = "";

    public IEnumerable<CompetitionFormat> Formats => Enum.GetValues<CompetitionFormat>();

    private bool _isNew = false;

    public CompetitionsViewModel(
        ICompetitionRepository compRepo,
        IPlayerRepository playerRepo,
        IRegistrationRepository regRepo,
        IRoundRepository roundRepo)
    {
        _compRepo   = compRepo;
        _playerRepo = playerRepo;
        _regRepo    = regRepo;
        _roundRepo  = roundRepo;
    }

    public async Task LoadAsync()
    {
        var list = await _compRepo.GetAllWithRegistrationsAsync();
        Competitions = new ObservableCollection<Competition>(list);
        Status = $"{Competitions.Count} compétition(s).";
    }

    [RelayCommand]
    public async Task SelectCompetition(Competition? comp)
    {
        SelectedCompetition  = comp;
        SelectedRegistration = null;
        Registrations        = new ObservableCollection<CompetitionRegistration>();
        AvailablePlayers     = new ObservableCollection<Player>();
        SelectedAvailable    = null;
        if (comp == null) return;

        var regs = await _regRepo.GetByCompetitionAsync(comp.Id);
        Registrations = new ObservableCollection<CompetitionRegistration>(regs);

        var available = await _regRepo.GetAvailablePlayersAsync(comp.Id);
        AvailablePlayers = new ObservableCollection<Player>(available);
    }

    [RelayCommand]
    public void AddNew()
    {
        _isNew          = true;
        EditName        = "";
        EditLocation    = "";
        EditStartText   = DateTime.Now.ToString("dd/MM/yyyy");
        EditEndText     = DateTime.Now.AddDays(2).ToString("dd/MM/yyyy");
        EditRoundsText  = "5";
        EditFormat      = CompetitionFormat.Swiss;
        EditDescription = "";
        EditError       = "";
        IsEditing       = true;
    }

    [RelayCommand]
    public void EditSelected()
    {
        if (SelectedCompetition == null) return;
        var comp        = SelectedCompetition;
        _isNew          = false;
        EditName        = comp.Name;
        EditLocation    = comp.Location;
        EditStartText   = comp.StartDate.ToString("dd/MM/yyyy");
        EditEndText     = comp.EndDate == DateTime.MinValue
            ? comp.StartDate.AddDays(2).ToString("dd/MM/yyyy")
            : comp.EndDate.ToString("dd/MM/yyyy");
        EditRoundsText  = comp.NumberOfRounds.ToString();
        EditFormat      = comp.Format;
        EditDescription = comp.Description ?? "";
        EditError       = "";
        IsEditing       = true;
    }

    [RelayCommand]
    public async Task Save()
    {
        EditError = "";
        if (string.IsNullOrWhiteSpace(EditName))
        {
            EditError = "Le nom de la compétition est obligatoire."; return;
        }
        if (!DateTime.TryParseExact(EditStartText.Trim(), "dd/MM/yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime startDate))
        {
            EditError = "Format date début invalide (JJ/MM/AAAA)."; return;
        }
        if (!DateTime.TryParseExact(EditEndText.Trim(), "dd/MM/yyyy",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime endDate))
        {
            EditError = "Format date fin invalide (JJ/MM/AAAA)."; return;
        }
        if (endDate < startDate)
        {
            EditError = "La date de fin doit être après la date de début."; return;
        }
        if (!int.TryParse(EditRoundsText.Trim(), out int rounds) || rounds < 1 || rounds > 20)
        {
            EditError = "Nombre de rondes invalide (entier entre 1 et 20)."; return;
        }

        try
        {
            Competition c = _isNew ? new Competition() : SelectedCompetition!;
            c.Name           = EditName.Trim();
            c.Location       = EditLocation.Trim();
            c.StartDate      = startDate;
            c.EndDate        = endDate;
            c.NumberOfRounds = rounds;
            c.Format         = EditFormat;
            c.Description    = EditDescription.Trim();

            if (_isNew) await _compRepo.AddAsync(c);
            else        await _compRepo.UpdateAsync(c);

            IsEditing = false;
            await LoadAsync();
            Status = _isNew ? "Compétition créée." : "Compétition mise à jour.";
        }
        catch (Exception ex)
        {
            EditError = "Erreur : " + ex.Message;
        }
    }

    [RelayCommand]
    public void Cancel() { IsEditing = false; EditError = ""; }

    [RelayCommand]
    public async Task SetInProgress()
    {
        if (SelectedCompetition == null) return;
        SelectedCompetition.Status = CompetitionStatus.InProgress;
        await _compRepo.UpdateAsync(SelectedCompetition);
        await LoadAsync();
        Status = "Compétition démarrée.";
    }

    [RelayCommand]
    public async Task SetFinished()
    {
        if (SelectedCompetition == null) return;
        SelectedCompetition.Status = CompetitionStatus.Finished;
        await _compRepo.UpdateAsync(SelectedCompetition);
        await LoadAsync();
        Status = "Compétition terminée.";
    }

    [RelayCommand]
    public async Task Register()
    {
        if (SelectedCompetition == null || SelectedAvailable == null) return;

        // Capturer les références AVANT tout appel async qui réinitialise les collections
        int competitionId     = SelectedCompetition.Id;
        int playerId          = SelectedAvailable.Id;
        int eloAtRegistration = SelectedAvailable.EloRating;
        string playerName     = SelectedAvailable.FullName;
        var competition       = SelectedCompetition;

        try
        {
            bool exists = await _regRepo.ExistsAsync(competitionId, playerId);
            if (exists) { Status = "Ce joueur est déjà inscrit."; return; }

            // Créer l'entité avec uniquement les FK (pas de nav properties)
            // EF n'a besoin que des IDs pour insérer
            var reg = new CompetitionRegistration
            {
                CompetitionId     = competitionId,
                PlayerId          = playerId,
                EloAtRegistration = eloAtRegistration,
                RegisteredOn      = DateTime.Now
            };

            await _regRepo.AddAsync(reg);

            // Recharger APRÈS la sauvegarde, en utilisant la référence capturée
            await SelectCompetition(competition);
            Status = $"{playerName} inscrit(e) avec succès.";
        }
        catch (Exception ex)
        {
            Status = $"Erreur lors de l'inscription : {ex.Message}";
        }
    }

    [RelayCommand]
    public async Task UnregisterSelected()
    {
        if (SelectedRegistration == null) return;
        var competition = SelectedCompetition;
        try
        {
            _regRepo.Delete(SelectedRegistration);
            await _regRepo.SaveAsync();
            await SelectCompetition(competition);
            Status = "Joueur retiré de la compétition.";
        }
        catch (Exception ex)
        {
            Status = $"Erreur : {ex.Message}";
        }
    }
}
