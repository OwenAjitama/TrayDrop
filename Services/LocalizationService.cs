using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text.Json;
using Windows.System.UserProfile;

namespace TrayDrop.Services
{
    public static class LocalizationService
    {
        public const string SystemLanguage = "system";
        private const string DefaultLanguage = "zh-Hans";

        public static IReadOnlyList<(string Tag, string Name)> Languages { get; } = Array.AsReadOnly(new[]
        {
            (SystemLanguage, "跟随 Windows"),
            ("zh-Hans", "简体中文"),
            ("zh-Hant", "繁體中文"),
            ("en", "English"),
            ("de", "Deutsch"),
            ("fr", "Français"),
            ("es", "Español"),
            ("ru", "Русский"),
            ("uk", "Українська"),
            ("ko", "한국어"),
            ("ja", "日本語"),
            ("pt-BR", "Português (Brasil)"),
            ("it", "Italiano"),
            ("nl", "Nederlands"),
            ("pl", "Polski"),
            ("tr", "Türkçe"),
            ("id", "Bahasa Indonesia"),
            ("vi", "Tiếng Việt"),
            ("th", "ไทย"),
            ("ar", "العربية"),
            ("hi", "हिन्दी"),
            ("bn", "বাংলা")
        });

        private static IReadOnlyDictionary<string, string> _translations = new Dictionary<string, string>();
        private static CultureInfo _formatCulture = CultureInfo.CurrentCulture;
        public static string Preference { get; private set; } = SystemLanguage;
        public static string LanguageTag { get; private set; } = DefaultLanguage;
        public static bool IsRightToLeft => CultureInfo.GetCultureInfo(LanguageTag).TextInfo.IsRightToLeft;
        public static string AppDisplayName { get; private set; } = "TrayDrop";

        public static string NormalizePreference(string? tag)
        {
            foreach (var language in Languages)
            {
                if (string.Equals(language.Tag, tag, StringComparison.OrdinalIgnoreCase))
                {
                    return language.Tag;
                }
            }

            return SystemLanguage;
        }

        public static void Initialize(string? preference)
        {
            AppDisplayName = GetDisplayName(GlobalizationPreferences.HomeGeographicRegion);
            Preference = NormalizePreference(preference);
            LanguageTag = Preference == SystemLanguage ? ResolveWindowsLanguage(CultureInfo.CurrentUICulture) : Preference;
            _formatCulture = Preference == SystemLanguage
                ? CultureInfo.CurrentCulture
                : CultureInfo.GetCultureInfo(LanguageTag);

            using var stream = typeof(LocalizationService).Assembly
                .GetManifestResourceStream($"TrayDrop.Localization.{LanguageTag}.json");
            _translations = stream is null
                ? new Dictionary<string, string>()
                : JsonSerializer.Deserialize<Dictionary<string, string>>(stream) ?? new Dictionary<string, string>();
        }

        private static string ResolveWindowsLanguage(CultureInfo culture)
        {
            for (var current = culture; current.Name.Length > 0; current = current.Parent)
            {
                var supported = NormalizePreference(current.Name);
                if (supported != SystemLanguage)
                {
                    return supported;
                }
                if (current.Name == "pt")
                {
                    return "pt-BR";
                }
            }

            return DefaultLanguage;
        }

        public static string T(string text) => _translations.TryGetValue(text, out var translated) ? translated : text;

        public static string F(string format, params object[] values) => string.Format(_formatCulture, T(format), values);

        internal static string GetDisplayName(string region) =>
            string.Equals(region, "CN", StringComparison.OrdinalIgnoreCase) ? "TrayDrop 暂寄" : "TrayDrop";

        public static string FormatLocalDateTime(DateTimeOffset value) => value.ToLocalTime().ToString("g", _formatCulture);
    }
}
