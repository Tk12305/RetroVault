
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RetroVault.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private string currentPage = "Dashboard";

    [ObservableProperty]
    private ViewModelBase currentPageViewModel;

    public MainViewModel()
    {
        currentPageViewModel = new DashboardViewModel();
    }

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
        if (string.IsNullOrWhiteSpace(page))
            return;

        if (CurrentPage == page)
            return;

        CurrentPage = page;

        CurrentPageViewModel = page switch
        {
            "Dashboard" => new DashboardViewModel(),
            "Music" => new MusicViewModel(),
            "Films & TV" => new SectionViewModel("Films & TV"),
            "Games" => new SectionViewModel("Games"),
            "Books" => new SectionViewModel("Books"),
            "Wishlist" => new SectionViewModel("Wishlist"),
            "Settings" => new SectionViewModel("Settings"),
            _ => new DashboardViewModel()
        };
    }
}