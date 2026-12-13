namespace CsvTextEditor.Services
{
    using System;
    using System.Collections.Generic;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Reflection;
    using System.Text.Json;
    using Catel.Services;

    public class LanguageFileModel
    {
        public string LanguageCode { get; set; }
        public string LanguageName { get; set; }
        public Dictionary<string, string> Strings { get; set; } = new();
    }

    public class JsonLanguageSource : ILanguageSource
    {
        private readonly Dictionary<string, LanguageFileModel> _languages;

        public JsonLanguageSource(Dictionary<string, LanguageFileModel> languages)
        {
            _languages = languages;
        }

        public string GetString(string resourceName, CultureInfo cultureInfo)
        {
            if (cultureInfo is not null && _languages.TryGetValue(cultureInfo.Name, out var lang))
            {
                if (lang.Strings.TryGetValue(resourceName, out var value))
                {
                    return value;
                }
            }

            // Fallback to en-US
            if (_languages.TryGetValue("en-US", out var fallback) &&
                fallback.Strings.TryGetValue(resourceName, out var fallbackValue))
            {
                return fallbackValue;
            }

            return null;
        }
    }

    public class JsonLanguageService
    {
        private readonly Dictionary<string, LanguageFileModel> _languages = new(StringComparer.OrdinalIgnoreCase);

        public string CustomLanguagesDirectory { get; }

        public JsonLanguageService()
        {
            var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
            CustomLanguagesDirectory = Path.Combine(appData, "CsvTextEditor-CE", "Languages");
            Directory.CreateDirectory(CustomLanguagesDirectory);

#if DEBUG
            ExtractEmbeddedLanguagesToAppData();
#endif

            ReloadLanguages();
        }

        private void ExtractEmbeddedLanguagesToAppData()
        {
            var assembly = Assembly.GetExecutingAssembly();
            var resourceNames = assembly.GetManifestResourceNames()
                .Where(r => r.Contains(".Languages.") && r.EndsWith(".json", StringComparison.OrdinalIgnoreCase));

            foreach (var resName in resourceNames)
            {
                var parts = resName.Split('.');
                if (parts.Length < 3) continue;

                var fileName = $"{parts[parts.Length - 2]}.{parts[parts.Length - 1]}";
                var targetPath = Path.Combine(CustomLanguagesDirectory, fileName);

                if (!File.Exists(targetPath))
                {
                    using var stream = assembly.GetManifestResourceStream(resName);
                    if (stream is null) continue;

                    using var fileStream = File.Create(targetPath);
                    stream.CopyTo(fileStream);
                }
            }
        }

        public IReadOnlyList<LanguageFileModel> AvailableLanguages =>
            _languages.Values.OrderBy(l => l.LanguageName).ToList();

        public void ReloadLanguages()
        {
            _languages.Clear();

            // 1. Load languages inside .exe
            var assembly = Assembly.GetExecutingAssembly();
            var resourceNames = assembly.GetManifestResourceNames()
                .Where(r => r.Contains(".Languages.") && r.EndsWith(".json", StringComparison.OrdinalIgnoreCase));

            foreach (var resName in resourceNames)
            {
                using var stream = assembly.GetManifestResourceStream(resName);
                if (stream is null) continue;

                using var reader = new StreamReader(stream);
                TryRegisterJson(reader.ReadToEnd());
            }

            // 2. Load external/imported languages from %AppData%
            if (Directory.Exists(CustomLanguagesDirectory))
            {
                foreach (var file in Directory.GetFiles(CustomLanguagesDirectory, "*.json"))
                {
                    TryRegisterJson(File.ReadAllText(file));
                }
            }
        }

        public LanguageFileModel ImportLanguageFile(string sourceFilePath)
        {
            var json = File.ReadAllText(sourceFilePath);
            var model = JsonSerializer.Deserialize<LanguageFileModel>(json, new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

            if (model is null || string.IsNullOrWhiteSpace(model.LanguageCode) || model.Strings is null || model.Strings.Count == 0)
            {
                throw new InvalidDataException("Invalid language JSON file.");
            }

            // Check whether LanguageCode is a valid culture (e.g., en-US, de-DE, fr-FR, it-IT)
            _ = new CultureInfo(model.LanguageCode);

            var targetPath = Path.Combine(CustomLanguagesDirectory, $"{model.LanguageCode}.json");
            File.Copy(sourceFilePath, targetPath, overwrite: true);

            ReloadLanguages();
            return _languages[model.LanguageCode];
        }

        public void RegisterWithCatel(ILanguageService languageService)
        {
            languageService.RegisterLanguageSource(new JsonLanguageSource(_languages));
        }

        private void TryRegisterJson(string json)
        {
            try
            {
                var model = JsonSerializer.Deserialize<LanguageFileModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (model is not null && !string.IsNullOrWhiteSpace(model.LanguageCode) && model.Strings is not null)
                {
                    if (string.IsNullOrWhiteSpace(model.LanguageName))
                    {
                        model.LanguageName = model.LanguageCode;
                    }

                    _languages[model.LanguageCode] = model;
                }
            }
            catch
            {
                // ignores false or unsupported JSON files
            }
        }
    }
}
