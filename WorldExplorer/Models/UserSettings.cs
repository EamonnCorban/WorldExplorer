namespace WorldExplorer.Models;

public class UserSettings
{
    // Setting 1: Light/Dark theme preference
    public bool IsDarkMode { get; set; }

    // Setting 2: Default region filter ("All" or a specific region)
    public string DefaultRegion { get; set; } = "All";

    // Setting 3: Default sort order ("Name" or "Population")
    public string DefaultSortBy { get; set; } = "Name";

    // Setting 4: Quiz question count (e.g., 5, 10, or 15)
    public int QuizQuestionCount { get; set; } = 5;

    // Custom image path saved from FilePicker (Section 5.4)
    public string CustomAvatarPath { get; set; } = string.Empty;
}