
using Avalonia.Controls;
using Avalonia.Interactivity;

namespace RetroVault.App.Views;

public partial class MusicView : UserControl
{
    public MusicView()
    {
        InitializeComponent();
    }

    private void ShowGrid_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is RetroVault.App.ViewModels.MusicViewModel viewModel)
        {
            viewModel.IsGridView = true;
        }
    }

    private void ShowTable_Click(object? sender, RoutedEventArgs e)
    {
        if (DataContext is RetroVault.App.ViewModels.MusicViewModel viewModel)
        {
            viewModel.IsGridView = false;
        }
    }
}