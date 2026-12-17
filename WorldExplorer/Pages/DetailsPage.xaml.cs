using WorldExplorer.Models;

namespace WorldExplorer.Pages;

[QueryProperty(nameof(Country), "Country")]
public partial class DetailsPage : ContentPage
{
    private Country? _country;

    public Country? Country
    {
        get => _country;
        set
        {
            _country = value;
            if (_country is null) return;

            NameLabel.Text = _country.Name;
            RegionLabel.Text = $"Region: {_country.Region}";
            PopulationLabel.Text = $"Population: {_country.Population:N0}";
        }
    }

    public DetailsPage()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("..");
    }
}