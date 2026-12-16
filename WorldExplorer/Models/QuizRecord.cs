namespace WorldExplorer.Models;

public class QuizRecord
{
    public DateTime CompletedAt { get; set; } = DateTime.UtcNow;
    public int Score { get; set; }
    public int TotalQuestions { get; set; }
    public double Percentage => TotalQuestions > 0 ? (double)Score / TotalQuestions * 100 : 0;
}

public class QuizQuestion
{
    public string Prompt { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public List<string> Options { get; set; } = new();
}