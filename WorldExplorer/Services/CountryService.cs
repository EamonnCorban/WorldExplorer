using System.Net.Http.Json;
using System.Text.Json;
using WorldExplorer.Models;

namespace WorldExplorer.Services;

public class CountryService
{
    private const string DatasetUrl =
        "https://raw.githubusercontent.com/DonH-ITS/jsonfiles/main/countries-2026.json";
    private const string CacheFileName = "countries_cache.json";

    private static readonly HttpClient _httpClient = new();
    private readonly string _cachePath =
        Path.Combine(FileSystem.AppDataDirectory, CacheFileName);

    public async Task<(List<Country> Countries, string StatusMessage)> GetCountriesAsync(
        bool forceRefresh = false)
    {
        if (!forceRefresh && File.Exists(_cachePath))
        {
            var cached = await TryReadCacheAsync();
            if (cached is { Count: > 0 })
            {
                return (cached, "Loaded from saved cache.");
            }
        }

        try
        {
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            var downloaded = await _httpClient.GetFromJsonAsync<List<Country>>(DatasetUrl, options);

            if (downloaded is { Count: > 0 })
            {
                var json = JsonSerializer.Serialize(downloaded);
                await File.WriteAllTextAsync(_cachePath, json);
                return (downloaded, "Downloaded and saved country data.");
            }

            return (new List<Country>(), "No country data found.");
        }
        catch
        {
            var fallback = await TryReadCacheAsync();
            if (fallback is { Count: > 0 })
            {
                return (fallback, "Offline: using saved country data.");
            }

            return (new List<Country>(), "Could not load country data. Check your internet.");
        }
    }

    private async Task<List<Country>?> TryReadCacheAsync()
    {
        try
        {
            if (!File.Exists(_cachePath))
                return null;

            var json = await File.ReadAllTextAsync(_cachePath);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<List<Country>>(json, options);
        }
        catch
        {
            return null;
        }
    }
}