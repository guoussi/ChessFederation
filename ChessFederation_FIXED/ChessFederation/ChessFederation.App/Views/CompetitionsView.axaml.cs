using Avalonia.Controls;
using Avalonia.Interactivity;
using ChessFederation.App.ViewModels;
using ChessFederation.Core.Models;

namespace ChessFederation.App.Views;

public partial class CompetitionsView : UserControl
{
    public CompetitionsView()
    {
        InitializeComponent();
    }

    private void OnCompSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is CompetitionsViewModel vm && sender is DataGrid grid)
            vm.SelectCompetitionCommand.Execute(grid.SelectedItem as Competition);
    }
}
