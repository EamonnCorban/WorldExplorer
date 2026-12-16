using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Pages;

public partial class FavouritesPage : ContentPage
{
    private readonly CountryService _countryService;
    private readonly StorageService _storageService;

    public FavouritesPage(CountryService countryService, StorageService storageService)
    {
        InitializeComponent();
        _countryService = countryService;
        _storageService = storageService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await LoadFavouritesAsync();
    }

    private async Task LoadFavouritesAsync()
    {
        var savedNames = await _storageService.LoadFavouritesAsync();
        var (allCountries, _) = await _countryService.GetCountriesAsync(forceRefresh: false);

        var favouriteCountries = allCountries
            .Where(c => savedNames.Contains(c.Name, StringComparer.OrdinalIgnoreCase))
            .OrderBy(c => c.Name)
            .ToList();

        FavouritesView.ItemsSource = favouriteCountries;
        SummaryLabel.Text = $"Saved Favourites ({favouriteCountries.Count})";
    }

    private async void OnFavouriteSelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Country selected)
            return;

        FavouritesView.SelectedItem = null;

        var details =
            $"Region: {selected.Region ?? "N/A"}\n" +
            $"Capital: {selected.Capital}\n" +
            $"Population: {selected.Population:N0}";

        var action = await DisplayActionSheetAsync(
            selected.Name,
            "Close",
            "Remove from Favourites",
            "View Full Details");

        if (action == "Remove from Favourites")
        {
            var savedNames = await _storageService.LoadFavouritesAsync();
            savedNames.RemoveAll(n => string.Equals(n, selected.Name, StringComparison.OrdinalIgnoreCase));
            await _storageService.SaveFavouritesAsync(savedNames);
            await LoadFavouritesAsync();
        }
        else if (action == "View Full Details")
        {
            await DisplayAlertAsync(selected.Name, details, "OK");
        }
    }
}