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
    private async Task LoadSavedImageAsync()
    {
        var savedPath = await _storageService.LoadCustomImagePathAsync();
        ProfileImage.Source = !string.IsNullOrWhiteSpace(savedPath)
            ? ImageSource.FromFile(savedPath)
            : null;
    }

    private async void OnPickImageClicked(object sender, EventArgs e)
    {
        try
        {
            var result = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select an image",
                FileTypes = FilePickerFileType.Images
            });

            if (result is null)
                return;

            await using var sourceStream = await result.OpenReadAsync();
            var extension = Path.GetExtension(result.FileName);
            if (string.IsNullOrWhiteSpace(extension))
                extension = ".png";

            var destPath = Path.Combine(FileSystem.AppDataDirectory, $"explorer_avatar{extension}");
            await using var destStream = File.Create(destPath);
            await sourceStream.CopyToAsync(destStream);

            await _storageService.SaveCustomImagePathAsync(destPath);
            ProfileImage.Source = ImageSource.FromFile(destPath);
        }
        catch (Exception ex)
        {
            await DisplayAlertAsync("Image Error", $"Could not load image: {ex.Message}", "OK");
        }
    }

    private async void OnClearImageClicked(object sender, EventArgs e)
    {
        await _storageService.SaveCustomImagePathAsync(null);
        ProfileImage.Source = null;
    }
}