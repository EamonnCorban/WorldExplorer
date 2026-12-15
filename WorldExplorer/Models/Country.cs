using System.Text.Json.Serialization;

namespace WorldExplorer.Models;

public class Country
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = "Unknown Country";

    [JsonPropertyName("capital")]
    public string Capital { get; set; } = "N/A";

    [JsonPropertyName("region")]
    public string Region { get; set; } = "Other";

    [JsonPropertyName("subregion")]
    public string Subregion { get; set; } = "N/A";

    [JsonPropertyName("population")]
    public long Population { get; set; }

    [JsonPropertyName("area")]
    public double Area { get; set; }

    [JsonPropertyName("flag")]
    public string FlagUrl { get; set; } = string.Empty;

    public bool IsFavourite { get; set; }

    public string DisplayCapital => string.IsNullOrWhiteSpace(Capital) ? "N/A" : Capital;
    public string DisplayRegion => string.IsNullOrWhiteSpace(Region) ? "Other" : Region;
    public bool HasFlag => !string.IsNullOrWhiteSpace(FlagUrl);
}