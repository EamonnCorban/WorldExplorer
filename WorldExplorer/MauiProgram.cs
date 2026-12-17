using WorldExplorer.Pages;
using WorldExplorer.Services;

namespace WorldExplorer;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        // Services
        builder.Services.AddSingleton<CountryService>();
        builder.Services.AddSingleton<StorageService>();

        // Pages
        builder.Services.AddTransient<FavouritesPage>();
        builder.Services.AddTransient<SettingsPage>();
        builder.Services.AddTransient<ChallengePage>();
        builder.Services.AddTransient<DetailsPage>();

        return builder.Build();
    }
}