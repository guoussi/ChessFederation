using Avalonia.Controls;
using Avalonia.Interactivity;
using ChessFederation.App.ViewModels;
using ChessFederation.Core.Models;

namespace ChessFederation.App.Views;

public partial class GamesView : UserControl
{
    public GamesView()
    {
        InitializeComponent();
    }

    private void OnCompSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is GamesViewModel vm && sender is ListBox lb)
            vm.SelectCompetitionCommand.Execute(lb.SelectedItem as Competition);
    }

    private void OnRoundSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is GamesViewModel vm && sender is ListBox lb)
            vm.SelectRoundCommand.Execute(lb.SelectedItem as Round);
    }
}
