
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RetroVault.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string currentPage = "Dashboard";

    public string PageDescription => CurrentPage switch
    {
        "Dashboard" => "Your personal media collection, all in one place.",
        "Music" => "Manage your physical music collection.",
        "Films & TV" => "Manage your films and television collection.",
        "Games" => "Manage your video game collection.",
        "Books" => "Manage your books and printed media.",
        "Wishlist" => "Keep track of media you want to acquire.",
        "Settings" => "Configure your RetroVault experience.",
        _ => "Welcome to RetroVault."
    };

    public bool IsDashboardSelected => CurrentPage == "Dashboard";
    public bool IsMusicSelected => CurrentPage == "Music";
    public bool IsFilmsSelected => CurrentPage == "Films & TV";
    public bool IsGamesSelected => CurrentPage == "Games";
    public bool IsBooksSelected => CurrentPage == "Books";
    public bool IsWishlistSelected => CurrentPage == "Wishlist";
    public bool IsSettingsSelected => CurrentPage == "Settings";

    // Sample collection statistics
    public int TotalItems => MusicCount + FilmsCount + GamesCount + BooksCount;

    public int MusicCount => 42;
    public int FilmsCount => 28;
    public int GamesCount => 16;
    public int BooksCount => 35;

    partial void OnCurrentPageChanged(string value)
    {
        OnPropertyChanged(nameof(PageDescription));

        OnPropertyChanged(nameof(IsDashboardSelected));
        OnPropertyChanged(nameof(IsMusicSelected));
        OnPropertyChanged(nameof(IsFilmsSelected));
        OnPropertyChanged(nameof(IsGamesSelected));
        OnPropertyChanged(nameof(IsBooksSelected));
        OnPropertyChanged(nameof(IsWishlistSelected));
        OnPropertyChanged(nameof(IsSettingsSelected));
    }

    [RelayCommand]
    private void Navigate(string page)
    {
        CurrentPage = page;
    }
}