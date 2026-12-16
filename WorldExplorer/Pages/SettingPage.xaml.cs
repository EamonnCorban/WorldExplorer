using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Pages;

public partial class SettingsPage : ContentPage
{
    private readonly StorageService _storageService;

    public SettingsPage(StorageService storageService)
    {
        InitializeComponent();
        _storageService = storageService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var settings = await _storageService.LoadSettingsAsync();
        RegionPicker.SelectedItem = settings.DefaultRegion;
        SortPicker.SelectedItem = settings.DefaultSort;
        DarkModeSwitch.IsToggled = settings.DarkMode;
    }

    private void OnDarkModeToggled(object sender, ToggledEventArgs e)
    {
        if (Application.Current is not null)
        {
            Application.Current.UserAppTheme = e.Value ? AppTheme.Dark : AppTheme.Light;
        }
    }

    private async void OnSaveClicked(object sender, EventArgs e)
    {
        var settings = new UserSettings
        {
            DefaultRegion = RegionPicker.SelectedItem?.ToString() ?? "All",
            DefaultSort = SortPicker.SelectedItem?.ToString() ?? "Name (A-Z)",
            DarkMode = DarkModeSwitch.IsToggled
        };

        await _storageService.SaveSettingsAsync(settings);
        await DisplayAlertAsync("Saved", "Your settings have been saved.", "OK");
    }
}