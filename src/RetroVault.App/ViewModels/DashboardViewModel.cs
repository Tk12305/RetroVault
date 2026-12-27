
using RetroVault.App.ViewModels;

namespace RetroVault.App.ViewModels;

public class DashboardViewModel : ViewModelBase
{
    public int MusicCount => 42;
    public int FilmsCount => 28;
    public int GamesCount => 16;
    public int BooksCount => 35;

    public int TotalItems =>
        MusicCount + FilmsCount + GamesCount + BooksCount;
}