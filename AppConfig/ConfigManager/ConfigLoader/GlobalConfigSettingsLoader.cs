using Newtonsoft.Json;
using TrueMedLIS.Tests.Configs.ConfigModels;

namespace TrueMedLIS.AppConfig.ConfigManager.ConfigLoader
{
    /// <summary>
    /// Responsible for loading and managing global framework configuration.
    /// Supports JSON-based configuration and runtime overrides via CLI or environment variables.
    /// </summary>
    public static class GlobalConfigSettingsLoader
    {
        private static GlobalConfigSettingsModel? _settings;
        public static GlobalConfigSettingsModel GetSettings()
        {
            if (_settings != null)
                return _settings;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string settingsPath = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Tests\Configs\GlobalConfigSettings.json"));

            if (!File.Exists(settingsPath))
                throw new FileNotFoundException($"GlobalConfigSettings.json not found at: {settingsPath}");

            string json = File.ReadAllText(settingsPath);
            _settings = JsonConvert.DeserializeObject<GlobalConfigSettingsModel>(json)
                        ?? throw new Exception("Failed to deserialize GlobalConfigSettings.json");

            ApplyRuntimeOverrides(_settings);
            return _settings;
        }
        private static void ApplyRuntimeOverrides(GlobalConfigSettingsModel settings)
        {
            string? cliEnv = TestContext.Parameters.Get("Environment")
                             ?? Environment.GetEnvironmentVariable("TEST_ENV");

            if (!string.IsNullOrEmpty(cliEnv) &&
                settings.SupportedEnvironments.Contains(cliEnv, StringComparer.OrdinalIgnoreCase))
            {
                settings.DefaultEnvironment = cliEnv;
                Console.WriteLine($"🌍 Overridden Environment: {cliEnv}");
            }
            else if (string.IsNullOrEmpty(settings.DefaultEnvironment))
            {
                settings.DefaultEnvironment = "QA";
                Console.WriteLine("🌍 Defaulting Environment to QA");
            }

            string? cliBrowser = TestContext.Parameters.Get("Browser")
                                 ?? Environment.GetEnvironmentVariable("TEST_BROWSER");

            if (!string.IsNullOrEmpty(cliBrowser) &&
                settings.BrowserSettings.SupportedBrowsers.Contains(cliBrowser, StringComparer.OrdinalIgnoreCase))
            {
                settings.BrowserSettings.DefaultBrowser = cliBrowser;
                Console.WriteLine($"🧭 Overridden Browser: {cliBrowser}");
            }
        }

    }
}
