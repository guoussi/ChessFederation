using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using ChessFederation.Core.Interfaces;
using ChessFederation.Core.Models;
using System.Collections.ObjectModel;
using System;
using System.Globalization;
using System.Threading.Tasks;

namespace ChessFederation.App.ViewModels;

public partial class PlayersViewModel : ObservableObject
{
    private readonly IPlayerRepository _playerRepo;

    [ObservableProperty] private ObservableCollection<Player> _players = new();
    [ObservableProperty] private Player? _selectedPlayer;
    [ObservableProperty] private bool _isEditing = false;
    [ObservableProperty] private string _status = "";

    // Tous les champs du formulaire en string pour éviter les problèmes de type
    [ObservableProperty] private string _editFirstName = "";
    [ObservableProperty] private string _editLastName = "";
    [ObservableProperty] private string _editEmail = "";
    [ObservableProperty] private string _editPhone = "";
    [ObservableProperty] private string _editNationality = "";
    [ObservableProperty] private string _editEloText = "1200";
    [ObservableProperty] private string _editBirthText = "";
    [ObservableProperty] private string _editError = "";

    private bool _isNew = false;

    public PlayersViewModel(IPlayerRepository playerRepo)
    {
        _playerRepo = playerRepo;
    }

    public async Task LoadAsync()
    {
        var list = await _playerRepo.GetAllAsync();
        Players = new ObservableCollection<Player>(list);
        Status = $"{Players.Count} joueur(s) enregistré(s).";
    }

    [RelayCommand]
    public void AddNew()
    {
        _isNew          = true;
        EditFirstName   = "";
        EditLastName    = "";
        EditEmail       = "";
        EditPhone       = "";
        EditNationality = "";
        EditEloText     = "1200";
        EditBirthText   = "";
        EditError       = "";
        IsEditing       = true;
    }

    // Éditer le joueur actuellement sélectionné dans la DataGrid
    [RelayCommand]
    public void EditSelected()
    {
        if (SelectedPlayer == null) return;
        EditPlayer(SelectedPlayer);
    }

    // Méthode interne partagée
    private void EditPlayer(Player player)
    {
        _isNew          = false;
        SelectedPlayer  = player;
        EditFirstName   = player.FirstName;
        EditLastName    = player.LastName;
        EditEmail       = player.Email;
        EditPhone       = player.Phone;
        EditNationality = player.Nationality;
        EditEloText     = player.EloRating.ToString();
        EditBirthText   = player.DateOfBirth == DateTime.MinValue
            ? ""
            : player.DateOfBirth.ToString("dd/MM/yyyy");
        EditError       = "";
        IsEditing       = true;
    }

    [RelayCommand]
    public async Task Save()
    {
        EditError = "";

        if (string.IsNullOrWhiteSpace(EditFirstName) || string.IsNullOrWhiteSpace(EditLastName))
        {
            EditError = "Le prénom et le nom sont obligatoires.";
            return;
        }

        // Validation ELO
        if (!int.TryParse(EditEloText.Trim(), out int elo) || elo < 0 || elo > 3500)
        {
            EditError = "ELO invalide (nombre entier entre 0 et 3500).";
            return;
        }

        // Validation date de naissance (optionnelle)
        DateTime birthDate = DateTime.Now.AddYears(-20);
        if (!string.IsNullOrWhiteSpace(EditBirthText))
        {
            if (!DateTime.TryParseExact(EditBirthText.Trim(), "dd/MM/yyyy",
                System.Globalization.CultureInfo.InvariantCulture,
                System.Globalization.DateTimeStyles.None, out birthDate))
            {
                EditError = "Format date invalide (JJ/MM/AAAA), ou laissez vide.";
                return;
            }
        }

        try
        {
            Player p = _isNew ? new Player() : SelectedPlayer!;

            p.FirstName   = EditFirstName.Trim();
            p.LastName    = EditLastName.Trim();
            p.Email       = EditEmail.Trim();
            p.Phone       = EditPhone.Trim();
            p.Nationality = EditNationality.Trim();
            p.EloRating   = elo;
            p.DateOfBirth = birthDate;

            if (_isNew)
                await _playerRepo.AddAsync(p);
            else
                await _playerRepo.UpdateAsync(p);

            IsEditing = false;
            EditError = "";
            await LoadAsync();
            Status = _isNew ? "Joueur ajouté avec succès." : "Joueur mis à jour.";
        }
        catch (Exception ex)
        {
            EditError = "Erreur lors de la sauvegarde : " + ex.Message;
        }
    }

    [RelayCommand]
    public void Cancel()
    {
        IsEditing = false;
        EditError = "";
    }
}
