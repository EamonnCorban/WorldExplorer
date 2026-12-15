using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services;

public class StorageService
{
    private const string SettingsFileName = "settings.json";
    private const string FavouritesFileName = "favourites.json";

    private readonly string _settingsPath =
        Path.Combine(FileSystem.AppDataDirectory, SettingsFileName);
    private readonly string _favouritesPath =
        Path.Combine(FileSystem.AppDataDirectory, FavouritesFileName);

    public async Task<UserSettings> LoadSettingsAsync()
    {
        return await LoadJsonOrDefaultAsync(_settingsPath, () => new UserSettings());
    }

    public async Task SaveSettingsAsync(UserSettings settings)
    {
        await SaveJsonAsync(_settingsPath, settings);
    }

    public async Task<List<string>> LoadFavouritesAsync()
    {
        return await LoadJsonOrDefaultAsync(_favouritesPath, () => new List<string>());
    }

    public async Task SaveFavouritesAsync(List<string> favouriteNames)
    {
        await SaveJsonAsync(_favouritesPath, favouriteNames);
    }

    private static async Task<T> LoadJsonOrDefaultAsync<T>(string filePath, Func<T> defaultFactory)
    {
        try
        {
            if (!File.Exists(filePath))
            {
                return defaultFactory();
            }

            string json = await File.ReadAllTextAsync(filePath);
            if (string.IsNullOrWhiteSpace(json))
            {
                return defaultFactory();
            }

            var loaded = JsonSerializer.Deserialize<T>(json);
            return loaded ?? defaultFactory();
        }
        catch
        {
            // If file is corrupted/invalid JSON, recover safely instead of crashing
            return defaultFactory();
        }
    }

    private static async Task SaveJsonAsync<T>(string filePath, T data)
    {
        try
        {
            string? directory = Path.GetDirectoryName(filePath);
            if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
            {
                Directory.CreateDirectory(directory);
            }

            var options = new JsonSerializerOptions { WriteIndented = true };
            string json = JsonSerializer.Serialize(data, options);
            await File.WriteAllTextAsync(filePath, json);
        }
        catch
        {
            // Avoid crashing if a write fails; caller can handle status if needed
        }
    }
}