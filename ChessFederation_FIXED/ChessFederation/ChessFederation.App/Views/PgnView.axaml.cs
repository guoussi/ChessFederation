using Avalonia.Controls;
using Avalonia.Interactivity;
using ChessFederation.App.ViewModels;
using ChessFederation.Core.Models;

namespace ChessFederation.App.Views;

public partial class PgnView : UserControl
{
    public PgnView()
    {
        InitializeComponent();
    }

    private void OnCompSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is PgnViewModel vm && sender is ListBox lb)
            vm.SelectCompetitionCommand.Execute(lb.SelectedItem as Competition);
    }

    private void OnGameSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is PgnViewModel vm && sender is ListBox lb)
            vm.SelectGameCommand.Execute(lb.SelectedItem as Game);
    }
}
