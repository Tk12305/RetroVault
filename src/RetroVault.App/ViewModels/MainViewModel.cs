using System.Collections.Generic;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RetroVault.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    private readonly Dictionary<string, ViewModelBase> _pages = new();

    [ObservableProperty]
    private string currentPage = "Dashboard";

    [ObservableProperty]
    private ViewModelBase currentPageViewModel;

    public MainViewModel()
    {
        _pages["Dashboard"] = new DashboardViewModel(Navigate);
        _pages["Music"] = new MusicViewModel();
        _pages["Films & TV"] = new SectionViewModel("Films & TV");
        _pages["Games"] = new SectionViewModel("Games");
        _pages["Books"] = new SectionViewModel("Books");
        _pages["Wishlist"] = new SectionViewModel("Wishlist");
        _pages["Settings"] = new SectionViewModel("Settings");

        currentPageViewModel = _pages["Dashboard"];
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

        if (!_pages.TryGetValue(page, out var viewModel))
            return;

        CurrentPage = page;
        CurrentPageViewModel = viewModel;
    }
}
