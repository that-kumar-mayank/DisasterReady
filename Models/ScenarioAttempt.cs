
using System.ComponentModel.DataAnnotations;

namespace DisasterReady.Models;

public class ScenarioAttempt
{
    public int Id { get; set; }

    [Required, MaxLength(450)]
    public string UserId { get; set; } = "";

    [Required, MaxLength(100)]
    public string Category { get; set; } = "";

    public int TotalStages { get; set; }

    public int CorrectDecisions { get; set; }

    public int Points { get; set; }

    public int Accuracy { get; set; }

    public DateTime CompletedAtUtc { get; set; }
        = DateTime.UtcNow;

    public Guid AttemptKey { get; set; }
}
