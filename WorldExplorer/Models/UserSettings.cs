namespace WorldExplorer.Models;

public class UserSettings
{
    public string DefaultRegion { get; set; } = "All";
    public string DefaultSort { get; set; } = "Name (A-Z)";
    public bool DarkMode { get; set; } = false;
}