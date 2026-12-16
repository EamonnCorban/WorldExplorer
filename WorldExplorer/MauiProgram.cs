using Microsoft.Extensions.Logging;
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

        builder.Services.AddSingleton<StorageService>();
        builder.Services.AddSingleton<CountryService>();
        builder.Services.AddTransient<FavouritesPage>();
        builder.Services.AddTransient<ChallengePage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}