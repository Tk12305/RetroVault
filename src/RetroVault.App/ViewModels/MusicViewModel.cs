
using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;

namespace RetroVault.App.ViewModels;

public partial class MusicViewModel : ViewModelBase
{
    public ObservableCollection<AlbumItem> Albums { get; } = new()
    {
        new AlbumItem("The Dark Side of the Moon", "Pink Floyd", 1973, "Progressive Rock", "CD"),
        new AlbumItem("Back in Black", "AC/DC", 1980, "Hard Rock", "CD"),
        new AlbumItem("Nevermind", "Nirvana", 1991, "Grunge", "CD"),
        new AlbumItem("Master of Puppets", "Metallica", 1986, "Thrash Metal", "CD"),
        new AlbumItem("Appetite for Destruction", "Guns N' Roses", 1987, "Hard Rock", "CD"),
        new AlbumItem("The Black Album", "Metallica", 1991, "Heavy Metal", "CD"),
        new AlbumItem("Hybrid Theory", "Linkin Park", 2000, "Alternative Rock", "CD"),
        new AlbumItem("American Idiot", "Green Day", 2004, "Punk Rock", "CD"),
        new AlbumItem("Californication", "Red Hot Chili Peppers", 1999, "Alternative Rock", "CD"),
        new AlbumItem("Ten", "Pearl Jam", 1991, "Grunge", "CD"),
        new AlbumItem("Dirt", "Alice in Chains", 1992, "Grunge", "CD"),
        new AlbumItem("Toxicity", "System of a Down", 2001, "Alternative Metal", "CD")
    };

    public ObservableCollection<AlbumItem> FilteredAlbums { get; } = new();

    public string[] SortOptions { get; } =
    {
        "Artist",
        "Title",
        "Year",
        "Genre"
    };

    [ObservableProperty]
    private string searchText = "";

    [ObservableProperty]
    private string sortOption = "Artist";

    [ObservableProperty]
    private bool isGridView = true;

    public bool IsTableView => !IsGridView;

    public int TotalAlbums => Albums.Count;

    public string AlbumCountText => $"{FilteredAlbums.Count} albums";

    public MusicViewModel()
    {
        RefreshAlbums();
    }

    partial void OnSearchTextChanged(string value)
    {
        RefreshAlbums();
    }

    partial void OnSortOptionChanged(string value)
    {
        RefreshAlbums();
    }

    partial void OnIsGridViewChanged(bool value)
    {
        OnPropertyChanged(nameof(IsTableView));
    }

    private void RefreshAlbums()
    {
        var filtered = Albums.AsEnumerable();

        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            filtered = filtered.Where(album =>
                album.Title.Contains(
                    SearchText,
                    System.StringComparison.OrdinalIgnoreCase) ||

                album.Artist.Contains(
                    SearchText,
                    System.StringComparison.OrdinalIgnoreCase) ||

                album.Genre.Contains(
                    SearchText,
                    System.StringComparison.OrdinalIgnoreCase));
        }

        filtered = SortOption switch
        {
            "Title" => filtered.OrderBy(album => album.Title),
            "Year" => filtered.OrderBy(album => album.Year),
            "Genre" => filtered.OrderBy(album => album.Genre),
            _ => filtered.OrderBy(album => album.Artist)
        };

        FilteredAlbums.Clear();

        foreach (var album in filtered)
        {
            FilteredAlbums.Add(album);
        }

        OnPropertyChanged(nameof(AlbumCountText));
        OnPropertyChanged(nameof(TotalAlbums));
    }
}

public class AlbumItem
{
    public string Title { get; }
    public string Artist { get; }
    public int Year { get; }
    public string Genre { get; }
    public string Format { get; }

    public AlbumItem(
        string title,
        string artist,
        int year,
        string genre,
        string format)
    {
        Title = title;
        Artist = artist;
        Year = year;
        Genre = genre;
        Format = format;
    }
}