using System.Globalization;
using System.Resources;

namespace NszDesktop.Localization;

public static class UiText
{
    private static readonly ResourceManager Resources = new("NszDesktop.Localization.UiText", typeof(UiText).Assembly);
    private static string _language = "es";

    public static string Language => _language;

    public static void SetLanguage(string? language) => _language = language == "en" ? "en" : "es";

    public static string Get(string key)
    {
        var culture = CultureInfo.GetCultureInfo(_language);
        return Resources.GetString(key, culture) ?? key;
    }

    public static string Format(string key, params object[] args) => string.Format(CultureInfo.CurrentCulture, Get(key), args);
}
