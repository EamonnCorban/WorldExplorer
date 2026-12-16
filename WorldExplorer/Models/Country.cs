using System.Text.Json.Serialization;

namespace WorldExplorer.Models;

public class Country
{
    [JsonPropertyName("name")]
    public CountryName? NameInfo { get; set; }

    [JsonIgnore]
    public string Name => NameInfo?.Common ?? "Unknown";

    [JsonPropertyName("region")]
    public string? Region { get; set; }

    [JsonPropertyName("capital")]
    public List<string>? Capitals { get; set; }

    [JsonIgnore]
    public string Capital => Capitals is { Count: > 0 } ? string.Join(", ", Capitals) : "N/A";

    [JsonPropertyName("population")]
    public long Population { get; set; }
}

public class CountryName
{
    [JsonPropertyName("common")]
    public string? Common { get; set; }

    [JsonPropertyName("official")]
    public string? Official { get; set; }
}