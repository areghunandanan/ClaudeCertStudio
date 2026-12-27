using System.Text.Json.Serialization;

namespace ClaudeCertStudio.Models;

public sealed class ExamBlueprint
{
    [JsonPropertyName("examCode")] public string ExamCode { get; set; } = "";
    [JsonPropertyName("title")] public string Title { get; set; } = "";
    [JsonPropertyName("shortTitle")] public string ShortTitle { get; set; } = "";
    [JsonPropertyName("blueprintVersion")] public string BlueprintVersion { get; set; } = "v1.1";
    [JsonPropertyName("totalQuestions")] public int TotalQuestions { get; set; } = 70;
    [JsonPropertyName("scoredQuestions")] public int ScoredQuestions { get; set; } = 60;
    [JsonPropertyName("unscoredQuestions")] public int UnscoredQuestions { get; set; } = 10;
    [JsonPropertyName("timeLimitMinutes")] public int TimeLimitMinutes { get; set; } = 120;
    [JsonPropertyName("passingScore")] public int PassingScore { get; set; } = 720;
    [JsonPropertyName("scoreScaleMin")] public int ScoreScaleMin { get; set; } = 100;
    [JsonPropertyName("scoreScaleMax")] public int ScoreScaleMax { get; set; } = 1000;
    [JsonPropertyName("feeUsd")] public int FeeUsd { get; set; }
    [JsonPropertyName("validityMonths")] public int ValidityMonths { get; set; } = 12;
    [JsonPropertyName("deliveryPlatform")] public string DeliveryPlatform { get; set; } = "Pearson VUE (OnVUE / Test Center)";
    [JsonPropertyName("retakePolicy")] public string RetakePolicy { get; set; } = "";
    [JsonPropertyName("targetAudience")] public string TargetAudience { get; set; } = "";
    [JsonPropertyName("domains")] public List<DomainInfo> Domains { get; set; } = new();
}

public sealed class DomainInfo
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("name")] public string Name { get; set; } = "";
    [JsonPropertyName("weightPercent")] public int WeightPercent { get; set; }
    [JsonPropertyName("description")] public string Description { get; set; } = "";
}

public sealed class Question
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("examCode")] public string ExamCode { get; set; } = "";
    [JsonPropertyName("domainId")] public string DomainId { get; set; } = "";
    [JsonPropertyName("domainName")] public string DomainName { get; set; } = "";
    [JsonPropertyName("subObjective")] public string SubObjective { get; set; } = "";
    [JsonPropertyName("difficulty")] public string Difficulty { get; set; } = "Intermediate";
    [JsonPropertyName("questionType")] public string QuestionType { get; set; } = "SingleChoice";
    [JsonPropertyName("selectCount")] public int SelectCount { get; set; } = 1;
    [JsonPropertyName("scenarioTitle")] public string ScenarioTitle { get; set; } = "";
    [JsonPropertyName("scenarioContext")] public string ScenarioContext { get; set; } = "";
    [JsonPropertyName("codeSnippet")] public string? CodeSnippet { get; set; }
    [JsonPropertyName("stem")] public string Stem { get; set; } = "";
    [JsonPropertyName("options")] public List<OptionItem> Options { get; set; } = new();
    [JsonPropertyName("correctOptionIds")] public List<string> CorrectOptionIds { get; set; } = new();
    [JsonPropertyName("rationale")] public string Rationale { get; set; } = "";
    [JsonPropertyName("optionExplanations")] public Dictionary<string, string> OptionExplanations { get; set; } = new();
    [JsonPropertyName("tags")] public List<string> Tags { get; set; } = new();
    [JsonPropertyName("sourceType")] public string SourceType { get; set; } = "Official Blueprint Scenario";
    [JsonPropertyName("referenceNote")] public string ReferenceNote { get; set; } = "";
    [JsonPropertyName("lastUpdated")] public string LastUpdated { get; set; } = "";

    [JsonIgnore] public bool IsMultiSelect => SelectCount > 1 || string.Equals(QuestionType, "MultipleResponse", StringComparison.OrdinalIgnoreCase);
    [JsonIgnore] public bool HasCodeSnippet => !string.IsNullOrWhiteSpace(CodeSnippet);
    [JsonIgnore] public string CorrectDisplay => string.Join(", ", CorrectOptionIds.OrderBy(x => x));
    [JsonIgnore] public string TypeBadge => IsMultiSelect ? $"Select {SelectCount}" : "Single Choice";
    [JsonIgnore] public string TagsDisplay => Tags.Count > 0 ? string.Join(" · ", Tags) : "";

    public bool IsCorrectSelection(IEnumerable<string> selectedIds)
    {
        var chosen = selectedIds.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        var truth = CorrectOptionIds.Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(x => x, StringComparer.OrdinalIgnoreCase).ToList();
        return chosen.Count == truth.Count && chosen.SequenceEqual(truth, StringComparer.OrdinalIgnoreCase);
    }
}

public sealed class OptionItem
{
    [JsonPropertyName("id")] public string Id { get; set; } = "";
    [JsonPropertyName("text")] public string Text { get; set; } = "";
}

public sealed class QuestionProgress
{
    public int Attempts { get; set; }
    public int CorrectCount { get; set; }
    public bool LastWasCorrect { get; set; }
    public DateTime LastAttemptUtc { get; set; }
    public string PersonalNote { get; set; } = "";
    public bool IsBookmarked { get; set; }
    public bool NeedsReview { get; set; }
}

public sealed class DomainScoreSummary
{
    public string DomainId { get; set; } = "";
    public string DomainName { get; set; } = "";
    public int WeightPercent { get; set; }
    public int Correct { get; set; }
    public int Total { get; set; }
    public double Percent => Total == 0 ? 0 : Math.Round(100.0 * Correct / Total, 1);
    public string StatusLabel => Total == 0 ? "No data" : Percent >= 72 ? "Strong" : Percent >= 55 ? "Needs polish" : "Focus area";
    public bool IsStrong => Percent >= 72;
}

public sealed class ExamAttemptRecord
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N")[..8];
    public string ExamCode { get; set; } = "";
    public string ModeLabel { get; set; } = "Full Simulation";
    public DateTime CompletedUtc { get; set; } = DateTime.UtcNow;
    public int TotalQuestions { get; set; }
    public int CorrectCount { get; set; }
    public int ScaledScore { get; set; }
    public bool Passed { get; set; }
    public int DurationSeconds { get; set; }
    public List<DomainScoreSummary> DomainBreakdown { get; set; } = new();

    [JsonIgnore] public string DateDisplay => CompletedUtc.ToLocalTime().ToString("MMM dd, yyyy · HH:mm");
    [JsonIgnore] public string DurationDisplay => TimeSpan.FromSeconds(DurationSeconds).ToString(DurationSeconds >= 3600 ? @"h\:mm\:ss" : @"mm\:ss");
    [JsonIgnore] public string ResultBadge => Passed ? "PASS" : "FAIL";
    [JsonIgnore] public string AccuracyDisplay => TotalQuestions == 0 ? "0%" : $"{Math.Round(100.0 * CorrectCount / TotalQuestions)}%";
}

public sealed class UserState
{
    public string Theme { get; set; } = "Lavender"; // "Lavender" | "Azure"
    public string ActiveExamCode { get; set; } = "CCAO-F";
    public Dictionary<string, QuestionProgress> ProgressByQuestionId { get; set; } = new(StringComparer.OrdinalIgnoreCase);
    public List<ExamAttemptRecord> ExamHistory { get; set; } = new();
    public List<Question> CustomImportedQuestions { get; set; } = new();
}
