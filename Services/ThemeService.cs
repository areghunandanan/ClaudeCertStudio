using System.Windows;

namespace ClaudeCertStudio.Services;

public static class ThemeService
{
    public const string Lavender = "Lavender";
    public const string Azure = "Azure";

    public static string CurrentTheme { get; private set; } = Lavender;

    public static void ApplyTheme(string themeName)
    {
        var target = string.Equals(themeName, Azure, StringComparison.OrdinalIgnoreCase) ? Azure : Lavender;
        var dicts = Application.Current.Resources.MergedDictionaries;
        var existing = dicts.FirstOrDefault(d => d.Source?.OriginalString.Contains("/Tokens/Colors.") == true);
        var next = new ResourceDictionary
        {
            Source = new Uri($"/Themes/Tokens/Colors.{target}.xaml", UriKind.Relative)
        };

        if (existing is null)
            dicts.Insert(0, next);
        else
            dicts[dicts.IndexOf(existing)] = next;

        CurrentTheme = target;
    }
}
