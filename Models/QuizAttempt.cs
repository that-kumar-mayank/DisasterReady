
using System.ComponentModel.DataAnnotations;

namespace DisasterReady.Models;

public class QuizAttempt
{
    public int Id { get; set; }

    [Required, MaxLength(450)]
    public string UserId { get; set; } = "";

    [Required, MaxLength(100)]
    public string Category { get; set; } = "";

    public int TotalQuestions { get; set; }

    public int CorrectAnswers { get; set; }

    public int IncorrectAnswers { get; set; }

    public int Accuracy { get; set; }

    public DateTime CompletedAtUtc { get; set; }
        = DateTime.UtcNow;

    // Nullable to preserve existing records from Phase 9.
    public Guid? AttemptKey { get; set; }

    public string CategoryBreakdownJson { get; set; } = "";
}

public record TrainingCategoryScore(
    string Category,
    int Correct,
    int Total
);
