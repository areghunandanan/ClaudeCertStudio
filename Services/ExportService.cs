using System.IO;
using System.Net;
using System.Text;
using System.Text.Json;
using ClaudeCertStudio.Models;

namespace ClaudeCertStudio.Services;

public static class ExportService
{
    private static readonly JsonSerializerOptions PrettyJson = new() { WriteIndented = true };

    public static void ExportJson(string path, IEnumerable<Question> questions)
    {
        File.WriteAllText(path, JsonSerializer.Serialize(questions.ToList(), PrettyJson), Encoding.UTF8);
    }

    public static void ExportCsv(string path, IEnumerable<Question> questions)
    {
        var sb = new StringBuilder();
        sb.AppendLine("Id,ExamCode,DomainId,DomainName,Difficulty,QuestionType,SelectCount,ScenarioTitle,ScenarioContext,Stem,Options,CorrectAnswers,Rationale,Tags,SourceType,ReferenceNote");
        foreach (var q in questions)
        {
            var opts = string.Join(" | ", q.Options.Select(o => $"{o.Id}: {o.Text}"));
            sb.AppendLine(string.Join(",",
                Csv(q.Id), Csv(q.ExamCode), Csv(q.DomainId), Csv(q.DomainName),
                Csv(q.Difficulty), Csv(q.QuestionType), q.SelectCount,
                Csv(q.ScenarioTitle), Csv(q.ScenarioContext), Csv(q.Stem),
                Csv(opts), Csv(q.CorrectDisplay), Csv(q.Rationale),
                Csv(string.Join("; ", q.Tags)), Csv(q.SourceType), Csv(q.ReferenceNote)));
        }
        File.WriteAllText(path, sb.ToString(), new UTF8Encoding(true));
    }

    public static void ExportMarkdown(string path, IEnumerable<Question> questions, string title)
    {
        var list = questions.ToList();
        var sb = new StringBuilder();
        sb.AppendLine($"# {title}");
        sb.AppendLine();
        sb.AppendLine($"> Exported from Claude Cert Studio · {list.Count} questions · {DateTime.Now:yyyy-MM-dd HH:mm}");
        sb.AppendLine();
        foreach (var group in list.GroupBy(q => $"{q.ExamCode} — {q.DomainId}: {q.DomainName}").OrderBy(g => g.Key))
        {
            sb.AppendLine($"## {group.Key}");
            sb.AppendLine();
            foreach (var q in group)
            {
                sb.AppendLine($"### {q.Id} · {q.ScenarioTitle}");
                sb.AppendLine($"*Difficulty:* {q.Difficulty} · *Type:* {q.TypeBadge} · *Source:* {q.SourceType}");
                sb.AppendLine();
                sb.AppendLine(q.ScenarioContext);
                sb.AppendLine();
                if (q.HasCodeSnippet)
                {
                    sb.AppendLine("```");
                    sb.AppendLine(q.CodeSnippet);
                    sb.AppendLine("```");
                    sb.AppendLine();
                }
                sb.AppendLine($"**{q.Stem}**");
                sb.AppendLine();
                foreach (var o in q.Options)
                    sb.AppendLine($"- **{o.Id}.** {o.Text}");
                sb.AppendLine();
                sb.AppendLine($"> **Answer:** {q.CorrectDisplay}  ");
                sb.AppendLine($"> {q.Rationale}");
                sb.AppendLine();
                foreach (var kv in q.OptionExplanations)
                    sb.AppendLine($"  - **{kv.Key}:** {kv.Value}");
                sb.AppendLine();
                sb.AppendLine("---");
                sb.AppendLine();
            }
        }
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }

    public static void ExportHtml(string path, IEnumerable<Question> questions, string title)
    {
        var list = questions.ToList();
        var sb = new StringBuilder();
        sb.AppendLine("<!DOCTYPE html><html lang=\"en\"><head><meta charset=\"utf-8\">");
        sb.AppendLine($"<title>{WebUtility.HtmlEncode(title)}</title>");
        sb.AppendLine("<style>");
        sb.AppendLine("body{font-family:'Inter','Segoe UI',system-ui,sans-serif;background:#f6f3fc;color:#1f1830;max-width:960px;margin:0 auto;padding:32px;line-height:1.5}");
        sb.AppendLine("h1{margin:0 0 6px;font-size:28px}.meta{color:#64587d;margin-bottom:28px;font-size:14px}");
        sb.AppendLine(".card{background:#fff;border:1px solid #e4ddf3;border-radius:14px;padding:22px;margin-bottom:18px;page-break-inside:avoid}");
        sb.AppendLine(".pill{display:inline-block;background:#ede9fe;color:#6d28d9;padding:2px 10px;border-radius:999px;font-size:12px;font-weight:600;margin-right:6px}");
        sb.AppendLine("pre{background:#f1eef8;padding:12px;border-radius:8px;overflow:auto;font-size:12.5px}");
        sb.AppendLine(".ans{background:#ecfdf5;border-left:4px solid #10b981;padding:10px 14px;border-radius:6px;margin-top:12px}");
        sb.AppendLine("@media print{body{background:#fff;padding:0}.card{border-color:#ccc}}");
        sb.AppendLine("</style></head><body>");
        sb.AppendLine($"<h1>{WebUtility.HtmlEncode(title)}</h1>");
        sb.AppendLine($"<div class=\"meta\">{list.Count} questions · Generated {DateTime.Now:MMM dd, yyyy HH:mm} · Claude Cert Studio</div>");
        foreach (var q in list)
        {
            sb.AppendLine("<div class=\"card\">");
            sb.AppendLine($"<div><span class=\"pill\">{WebUtility.HtmlEncode(q.ExamCode)}</span><span class=\"pill\">{WebUtility.HtmlEncode(q.DomainId)}</span><span class=\"pill\">{WebUtility.HtmlEncode(q.Difficulty)}</span><span class=\"pill\">{WebUtility.HtmlEncode(q.TypeBadge)}</span></div>");
            sb.AppendLine($"<h3 style=\"margin:10px 0 6px\">{WebUtility.HtmlEncode(q.Id)} — {WebUtility.HtmlEncode(q.ScenarioTitle)}</h3>");
            sb.AppendLine($"<p>{WebUtility.HtmlEncode(q.ScenarioContext)}</p>");
            if (q.HasCodeSnippet)
                sb.AppendLine($"<pre>{WebUtility.HtmlEncode(q.CodeSnippet)}</pre>");
            sb.AppendLine($"<p><strong>{WebUtility.HtmlEncode(q.Stem)}</strong></p><ul>");
            foreach (var o in q.Options)
                sb.AppendLine($"<li><strong>{WebUtility.HtmlEncode(o.Id)}.</strong> {WebUtility.HtmlEncode(o.Text)}</li>");
            sb.AppendLine("</ul>");
            sb.AppendLine($"<div class=\"ans\"><strong>Correct Answer: {WebUtility.HtmlEncode(q.CorrectDisplay)}</strong><br>{WebUtility.HtmlEncode(q.Rationale)}</div>");
            sb.AppendLine("</div>");
        }
        sb.AppendLine("</body></html>");
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }

    public static void ExportAnkiTsv(string path, IEnumerable<Question> questions)
    {
        var sb = new StringBuilder();
        foreach (var q in questions)
        {
            var front = new StringBuilder();
            front.Append($"<b>[{WebUtility.HtmlEncode(q.ExamCode)} · {WebUtility.HtmlEncode(q.DomainId)}] {WebUtility.HtmlEncode(q.ScenarioTitle)}</b><br><br>");
            front.Append(WebUtility.HtmlEncode(q.ScenarioContext));
            if (q.HasCodeSnippet)
                front.Append($"<pre>{WebUtility.HtmlEncode(q.CodeSnippet)}</pre>");
            front.Append($"<br><br><b>{WebUtility.HtmlEncode(q.Stem)}</b><br>");
            foreach (var o in q.Options)
                front.Append($"<br>{WebUtility.HtmlEncode(o.Id)}. {WebUtility.HtmlEncode(o.Text)}");

            var back = $"<b>Answer: {WebUtility.HtmlEncode(q.CorrectDisplay)}</b><br><br>{WebUtility.HtmlEncode(q.Rationale)}<br><br><small>{WebUtility.HtmlEncode(q.ReferenceNote)}</small>";
            var tags = $"{q.ExamCode} {q.DomainId} {q.Difficulty}";
            sb.AppendLine($"{Tsv(front.ToString())}\t{Tsv(back)}\t{Tsv(tags)}");
        }
        File.WriteAllText(path, sb.ToString(), Encoding.UTF8);
    }

    private static string Csv(string? value)
    {
        var s = value ?? "";
        return "\"" + s.Replace("\"", "\"\"") + "\"";
    }

    private static string Tsv(string? value) => (value ?? "").Replace("\t", " ").Replace("\r", " ").Replace("\n", " ");
}
