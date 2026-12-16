using WorldExplorer.Models;
using WorldExplorer.Services;

namespace WorldExplorer.Pages;

public partial class ChallengePage : ContentPage
{
    private readonly CountryService _countryService;
    private readonly StorageService _storageService;
    private readonly Random _random = new();

    private List<QuizQuestion> _questions = new();
    private int _currentIndex;
    private int _score;
    private bool _answeringLocked;

    public ChallengePage(CountryService countryService, StorageService storageService)
    {
        InitializeComponent();
        _countryService = countryService;
        _storageService = storageService;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await RefreshStatsAsync();
    }

    private async Task RefreshStatsAsync()
    {
        var results = await _storageService.LoadQuizResultsAsync();
        if (results.Count == 0)
        {
            StatsLabel.Text = "Best: 0% | Average: 0% | Games: 0";
            HistoryLabel.Text = "No quiz results saved yet.";
            return;
        }

        var best = results.Max(r => r.Percentage);
        var avg = results.Average(r => r.Percentage);
        StatsLabel.Text = $"Best: {best:F0}% | Average: {avg:F0}% | Games: {results.Count}";

        var recentLines = results.Take(5).Select(r =>
            $"{r.CompletedAt.ToLocalTime():MMM dd HH:mm} — {r.Score}/{r.TotalQuestions} ({r.Percentage:F0}%)");
        HistoryLabel.Text = string.Join("\n", recentLines);
    }

    private async void OnStartClicked(object sender, EventArgs e)
    {
        var (countries, _) = await _countryService.GetCountriesAsync(forceRefresh: false);
        var validCountries = countries
            .Where(c => !string.IsNullOrWhiteSpace(c.Name) && c.Name != "Unknown" && !string.IsNullOrWhiteSpace(c.Region))
            .ToList();

        if (validCountries.Count < 4)
        {
            FeedbackLabel.Text = "Need at least 4 countries loaded to start a quiz.";
            return;
        }

        _questions = BuildQuestions(validCountries, count: 5);
        _currentIndex = 0;
        _score = 0;
        _answeringLocked = false;

        StartButton.IsVisible = false;
        FeedbackLabel.Text = string.Empty;
        ShowCurrentQuestion();
    }

    private List<QuizQuestion> BuildQuestions(List<Country> pool, int count)
    {
        var list = new List<QuizQuestion>();
        var shuffled = pool.OrderBy(_ => _random.Next()).Take(count).ToList();

        foreach (var target in shuffled)
        {
            bool askCapital = !string.IsNullOrWhiteSpace(target.Capital) && target.Capital != "N/A" && _random.Next(2) == 0;

            if (askCapital)
            {
                var distractors = pool
                    .Where(c => c.Name != target.Name && !string.IsNullOrWhiteSpace(c.Capital) && c.Capital != "N/A")
                    .Select(c => c.Capital)
                    .Distinct()
                    .OrderBy(_ => _random.Next())
                    .Take(3)
                    .ToList();

                if (distractors.Count == 3)
                {
                    var options = distractors.Append(target.Capital).OrderBy(_ => _random.Next()).ToList();
                    list.Add(new QuizQuestion
                    {
                        Prompt = $"What is the capital of {target.Name}?",
                        CorrectAnswer = target.Capital,
                        Options = options
                    });
                    continue;
                }
            }

            var regionDistractors = pool
                .Where(c => !string.Equals(c.Region, target.Region, StringComparison.OrdinalIgnoreCase))
                .Select(c => c.Region!)
                .Distinct()
                .OrderBy(_ => _random.Next())
                .Take(3)
                .ToList();

            var regionOptions = regionDistractors.Append(target.Region!).OrderBy(_ => _random.Next()).ToList();
            list.Add(new QuizQuestion
            {
                Prompt = $"Which region is {target.Name} in?",
                CorrectAnswer = target.Region!,
                Options = regionOptions
            });
        }

        return list;
    }

    private void ShowCurrentQuestion()
    {
        var q = _questions[_currentIndex];
        ProgressLabel.Text = $"Question {_currentIndex + 1} of {_questions.Count} | Score: {_score}";
        QuestionLabel.Text = q.Prompt;

        var buttons = new[] { Option0Button, Option1Button, Option2Button, Option3Button };
        for (int i = 0; i < buttons.Length; i++)
        {
            if (i < q.Options.Count)
            {
                buttons[i].Text = q.Options[i];
                buttons[i].IsVisible = true;
                buttons[i].IsEnabled = true;
            }
            else
            {
                buttons[i].IsVisible = false;
            }
        }
    }

    private async void OnOptionClicked(object sender, EventArgs e)
    {
        if (_answeringLocked || sender is not Button btn)
            return;

        _answeringLocked = true;
        foreach (var b in new[] { Option0Button, Option1Button, Option2Button, Option3Button })
            b.IsEnabled = false;

        var q = _questions[_currentIndex];
        if (btn.Text == q.CorrectAnswer)
        {
            _score++;
            FeedbackLabel.Text = $"Correct! ({q.CorrectAnswer})";
        }
        else
        {
            FeedbackLabel.Text = $"Not quite — answer: {q.CorrectAnswer}";
        }

        await Task.Delay(900);
        _currentIndex++;

        if (_currentIndex < _questions.Count)
        {
            _answeringLocked = false;
            ShowCurrentQuestion();
        }
        else
        {
            foreach (var b in new[] { Option0Button, Option1Button, Option2Button, Option3Button })
                b.IsVisible = false;

            await _storageService.SaveQuizResultAsync(new QuizRecord
            {
                CompletedAt = DateTime.UtcNow,
                Score = _score,
                TotalQuestions = _questions.Count
            });

            await RefreshStatsAsync();
            QuestionLabel.Text = $"Quiz Complete! You scored {_score} / {_questions.Count}.";
            StartButton.Text = "Play Again";
            StartButton.IsVisible = true;
            _answeringLocked = false;
        }
    }
}