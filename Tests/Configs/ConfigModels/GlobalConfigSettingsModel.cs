namespace TrueMedLIS.Tests.Configs.ConfigModels
{
    /// <summary>
    /// Represents global framework configuration for environment, browser, and reporting.
    /// </summary>
    public class GlobalConfigSettingsModel
    {
        public string DefaultEnvironment { get; set; } = "QA";
        public List<string> SupportedEnvironments { get; set; } = new();
        public bool EnableParallelExecution { get; set; }
        public BrowserSettings BrowserSettings { get; set; } = new();
        public ReportingSettings Reporting { get; set; } = new();
    }

    public class BrowserSettings
    {
        public string DefaultBrowser { get; set; } = "chromium";
        public List<string> SupportedBrowsers { get; set; } = new();
        public bool Headless { get; set; }
        public int DefaultTimeout { get; set; }
    }

    public class ReportingSettings
    {
        public string ReportsPath { get; set; } = string.Empty;
    }
}
