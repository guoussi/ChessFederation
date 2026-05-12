using Avalonia.Controls;
using Avalonia.Interactivity;
using ChessFederation.App.ViewModels;
using ChessFederation.Core.Models;

namespace ChessFederation.App.Views;

public partial class RankingView : UserControl
{
    public RankingView()
    {
        InitializeComponent();
    }

    private void OnPlayerSelected(object? sender, SelectionChangedEventArgs e)
    {
        if (DataContext is RankingViewModel vm && sender is ComboBox cb)
            vm.ShowHistoryCommand.Execute(cb.SelectedItem as Player);
    }
}
