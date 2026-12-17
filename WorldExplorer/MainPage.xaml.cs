using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer;

public partial class MainPage : ContentPage
{
    private readonly CountryService _countryService;
    private readonly StorageService _storageService;
    private List<Country> _allCountries = new();
    private bool _isInitialized;

    public MainPage(CountryService countryService, StorageService storageService)
    {
        InitializeComponent();
        _countryService = countryService;
        _storageService = storageService;

        RegionPicker.ItemsSource = new List<string>
        {
            "All", "Africa", "Americas", "Asia", "Europe", "Oceania"
        };
        RegionPicker.SelectedIndex = 0;

        SortPicker.ItemsSource = new List<string>
        {
            "Name (A-Z)", "Name (Z-A)", "Population (High-Low)"
        };
        SortPicker.SelectedIndex = 0;

        _isInitialized = true;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (_allCountries.Count == 0)
        {
            await LoadCountriesAsync(forceRefresh: false);
        }
    }

    private async Task LoadCountriesAsync(bool forceRefresh)
    {
        StatusLabel.Text = forceRefresh ? "Refreshing countries..." : "Loading countries...";
        var (countries, status) = await _countryService.GetCountriesAsync(forceRefresh);
        _allCountries = countries ?? new List<Country>();
        StatusLabel.Text = $"{status} ({_allCountries.Count} countries)";
        ApplyFiltersAndSort();
    }

    private async void OnRefreshClicked(object sender, EventArgs e)
    {
        await LoadCountriesAsync(forceRefresh: true);
    }

    private void OnFilterChanged(object sender, EventArgs e)
    {
        if (!_isInitialized)
            return;

        ApplyFiltersAndSort();
    }

    private void ApplyFiltersAndSort()
    {
        IEnumerable<Country> query = _allCountries;

        var searchText = SearchInput.Text?.Trim();
        if (!string.IsNullOrWhiteSpace(searchText))
        {
            query = query.Where(c =>
                !string.IsNullOrEmpty(c.Name) &&
                c.Name.Contains(searchText, StringComparison.OrdinalIgnoreCase));
        }

        var selectedRegion = RegionPicker.SelectedItem as string;
        if (!string.IsNullOrEmpty(selectedRegion) && selectedRegion != "All")
        {
            query = query.Where(c =>
                string.Equals(c.Region, selectedRegion, StringComparison.OrdinalIgnoreCase));
        }

        var sortOption = SortPicker.SelectedItem as string;
        query = sortOption switch
        {
            "Name (Z-A)" => query.OrderByDescending(c => c.Name),
            "Population (High-Low)" => query.OrderByDescending(c => c.Population),
            _ => query.OrderBy(c => c.Name)
        };

        CountriesView.ItemsSource = query.ToList();
    }
    private async void OnCountrySelected(object sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Country selected)
            return;

        CountriesView.SelectedItem = null;

        var details =
            $"Region: {selected.Region ?? "N/A"}\n" +
            $"Capital: {selected.Capital ?? "N/A"}\n" +
            $"Population: {selected.Population:N0}";

        var action = await DisplayActionSheetAsync(
            selected.Name ?? "Country Details",
            "Close",
            null,
            "View Full Details",
            "Save to Favourites");

        if (action == "Save to Favourites" && !string.IsNullOrWhiteSpace(selected.Name))
        {
            var favourites = await _storageService.LoadFavouritesAsync();
            if (!favourites.Contains(selected.Name, StringComparer.OrdinalIgnoreCase))
            {
                favourites.Add(selected.Name);
                await _storageService.SaveFavouritesAsync(favourites);
                await DisplayAlertAsync("Saved", $"{selected.Name} added to favourites.", "OK");
            }
            else
            {
                await DisplayAlertAsync("Already Saved", $"{selected.Name} is already in your favourites.", "OK");
            }
        }
        else if (action == "View Full Details")
        {
            await DisplayAlertAsync(selected.Name ?? "Country Details", details, "OK");
        }
        await Shell.Current.GoToAsync(nameof(Pages.DetailsPage), new Dictionary<string, object>
        {
            ["Country"] = selected
        });
    }

}
