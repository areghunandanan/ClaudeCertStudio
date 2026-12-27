using System.IO;
using System.Text.Json;
using ClaudeCertStudio.Models;

namespace ClaudeCertStudio.Services;

public sealed class DataService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = true
    };

    private readonly string _dataDir;
    private readonly string _statePath;

    public DataService()
    {
        _dataDir = Path.Combine(AppContext.BaseDirectory, "Data");
        var appData = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "ClaudeCertStudio");
        Directory.CreateDirectory(appData);
        _statePath = Path.Combine(appData, "user-state.json");
    }

    public List<ExamBlueprint> LoadBlueprints()
    {
        var path = Path.Combine(_dataDir, "exam-blueprints.json");
        if (!File.Exists(path)) return new List<ExamBlueprint>();
        var json = File.ReadAllText(path);
        return JsonSerializer.Deserialize<List<ExamBlueprint>>(json, JsonOptions) ?? new List<ExamBlueprint>();
    }

    public List<Question> LoadBuiltInQuestions()
    {
        var all = new List<Question>();
        foreach (var file in new[] { "ccao-f-questions.json", "ccdv-f-questions.json" })
        {
            var path = Path.Combine(_dataDir, file);
            if (!File.Exists(path)) continue;
            var json = File.ReadAllText(path);
            var list = JsonSerializer.Deserialize<List<Question>>(json, JsonOptions);
            if (list != null) all.AddRange(list);
        }
        return all;
    }

    public UserState LoadUserState()
    {
        try
        {
            if (!File.Exists(_statePath)) return new UserState();
            var json = File.ReadAllText(_statePath);
            return JsonSerializer.Deserialize<UserState>(json, JsonOptions) ?? new UserState();
        }
        catch
        {
            return new UserState();
        }
    }

    public void SaveUserState(UserState state)
    {
        try
        {
            var dir = Path.GetDirectoryName(_statePath);
            if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);
            var json = JsonSerializer.Serialize(state, JsonOptions);
            File.WriteAllText(_statePath, json);
        }
        catch
        {
            // Keep app responsive even if disk write fails transiently.
        }
    }

    public (List<Question> Questions, List<string> Errors) ParseImportedQuestionFile(string filePath)
    {
        var errors = new List<string>();
        var parsed = new List<Question>();
        try
        {
            var json = File.ReadAllText(filePath);
            var list = JsonSerializer.Deserialize<List<Question>>(json, JsonOptions);
            if (list == null || list.Count == 0)
            {
                errors.Add("The selected JSON file does not contain a non-empty array of questions.");
                return (parsed, errors);
            }

            foreach (var q in list)
            {
                if (string.IsNullOrWhiteSpace(q.Id) || string.IsNullOrWhiteSpace(q.Stem) || q.Options.Count < 2 || q.CorrectOptionIds.Count == 0)
                {
                    errors.Add($"Skipped invalid question (ID: '{q.Id}'). Requires id, stem, at least 2 options, and correctOptionIds.");
                    continue;
                }
                if (string.IsNullOrWhiteSpace(q.ExamCode)) q.ExamCode = "CCAO-F";
                if (string.IsNullOrWhiteSpace(q.DomainId)) q.DomainId = "D1";
                if (string.IsNullOrWhiteSpace(q.SourceType)) q.SourceType = "Imported Pack";
                if (q.SelectCount <= 0) q.SelectCount = Math.Max(1, q.CorrectOptionIds.Count);
                parsed.Add(q);
            }
        }
        catch (Exception ex)
        {
            errors.Add($"Failed to parse JSON: {ex.Message}");
        }
        return (parsed, errors);
    }

    public static string StateFileLocation => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "ClaudeCertStudio",
        "user-state.json");
}
