using System;
using CommunityToolkit.Mvvm.Input;

namespace RetroVault.App.ViewModels;

public partial class DashboardViewModel : ViewModelBase
{
    private readonly Action<string> _navigate;

    public DashboardViewModel(Action<string> navigate)
    {
        _navigate = navigate;
    }

    public int MusicCount => 12;
    public int FilmsCount => 0;
    public int GamesCount => 0;
    public int BooksCount => 0;

    public int TotalItems =>
        MusicCount + FilmsCount + GamesCount + BooksCount;

    [RelayCommand]
    private void Navigate(string page)
    {
        _navigate(page);
    }
}