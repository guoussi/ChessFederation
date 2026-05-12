using Avalonia.Controls;
using Avalonia.Interactivity;
using ChessFederation.App.ViewModels;
using ChessFederation.Core.Models;

namespace ChessFederation.App.Views;

public partial class PlayersView : UserControl
{
    public PlayersView()
    {
        InitializeComponent();
    }

    private void OnPlayerSelected(object? sender, SelectionChangedEventArgs e)
    {
        // La sélection met à jour SelectedPlayer via binding.
        // L'édition est déclenchée par le bouton "✏ Éditer sélection" dans la toolbar.
    }
}
