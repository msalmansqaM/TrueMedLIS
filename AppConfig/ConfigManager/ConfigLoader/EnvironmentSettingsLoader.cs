using Newtonsoft.Json;
using TrueMedLIS.Tests.Configs.ConfigModels;

namespace TrueMedLIS.AppConfig.ConfigManager.ConfigLoader
{
    public class EnvironmentSettingsLoader
    {
        private static EnvironmentSettingsModel? _envSettings;

        public static EnvironmentSettingsModel GetSettings()
        {
            if (_envSettings != null)
                return _envSettings;

            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string settingsPath = Path.GetFullPath(
                Path.Combine(baseDir, @"..\..\..\Tests\Configs\EnvironmentSettings.json"));

            if (!File.Exists(settingsPath))
                throw new FileNotFoundException($"EnvironmentSettingsModel.json not found at: {settingsPath}");

            string json = File.ReadAllText(settingsPath);
            _envSettings = JsonConvert.DeserializeObject<EnvironmentSettingsModel>(json)
                        ?? throw new Exception("Failed to deserialize EnvironmentSettingsModel.json");

            ApplyRuntimeOverrides(_envSettings);
            return _envSettings;
        }

        private static void ApplyRuntimeOverrides(EnvironmentSettingsModel settings)
        {
            // Check if an environment variable BASE_URL is provided
            string? overrideBaseUrl = Environment.GetEnvironmentVariable("BASE_URL");

            if (!string.IsNullOrWhiteSpace(overrideBaseUrl))
            {
                // Apply the override to all environments in the settings
                foreach (var envKey in settings.Keys)
                {
                    settings[envKey].AppBaseURL = overrideBaseUrl.Trim();
                    Console.WriteLine($"🌍 Overridden BaseURL for '{envKey}': {settings[envKey].AppBaseURL}");
                }
            }
            else
            {
                // No override, keep existing BaseURLs from JSON
                foreach (var envKey in settings.Keys)
                {
                    Console.WriteLine($"🌍 Using BaseURL for '{envKey}': {settings[envKey].AppBaseURL}");
                }
            }
        }
    }
}
