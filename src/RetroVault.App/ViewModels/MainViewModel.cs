using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace RetroVault.App.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    public string currentPage = "Dashboard";

    public string PageDescription => CurrentPage switch
    {
        "Dashboard" => "Your personal media collection, aal in one place.",
        "Music" => "Manage your physical music collection.",
        "Films & TV" => "Manage your films and television collection.",
        "Games" => "Manage your video game collection.",
        "Books" => "Manage your books and printed media.",
        "Wishlist" => "Keep track of media you want to aquire.",
        "Settings" => "Configure your RetroVault experience.",
        _ => "Welcome to RetroVault."
    };

    partial void OnCurrentPageChanged(string value)
    {
         OnPropertyChanged(nameof(PageDescription));
    }

    [RelayCommand]
    private void Navigate(string page)
    {
         CurrentPage = page;
    }
}
