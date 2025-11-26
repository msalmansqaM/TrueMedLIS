using Microsoft.Playwright;
using TrueMedLIS.AppConfig.ConfigManager.ConfigLoader;
using TrueMedLIS.Tests.Configs.ConfigModels;

namespace RapidLEI.AppConfig
{
    public abstract class Setup
    {     
        internal static IBrowser? Browser; 
        private static GlobalConfigSettingsModel? _settings;
        public static async Task SetupMethod()
        {
            _settings = GlobalConfigSettingsLoader.GetSettings();             // Load configuration once for global test setup
            await InitializeBrowserAsync();
        }
        private static async Task InitializeBrowserAsync()
        {
            if (_settings == null)
                throw new InvalidOperationException("Global settings not loaded. Call SetupMethod() first.");

            var playwright = await Playwright.CreateAsync();

            // 🧭 Pick browser from config (overridden if set via CLI/environment)
            string browserType = _settings.BrowserSettings.DefaultBrowser.ToLower();
            bool headless = _settings.BrowserSettings.Headless;
            int timeout = _settings.BrowserSettings.DefaultTimeout;

            // 🎯 Select appropriate browser launcher
            IBrowserType browserToLaunch = browserType switch
            {
                "chromium" => playwright.Chromium,
                "chrome" => playwright.Chromium, // Chrome uses same engine
                "firefox" => playwright.Firefox,
                "msedge" => playwright.Chromium, // Edge uses Chromium backend
                _ => playwright.Chromium
            };

            Browser = await browserToLaunch.LaunchAsync(new BrowserTypeLaunchOptions
            {
                Headless = headless,
                Args = new[] { "--ignore-certificate-errors" },
                Timeout = timeout
            });

            Console.WriteLine($"🧭 Browser launched: {browserType} | Headless: {headless} | Timeout: {timeout}ms");
        }
    }
}
