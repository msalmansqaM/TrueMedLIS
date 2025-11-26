using Newtonsoft.Json;
using System;
using System.IO;
using static TrueMedLIS.Tests.Shared.DataModel.LoginHelper_DataModel;

namespace TrueMedLIS.AppConfig.ConfigManager.ConfigLoader
{
    /// <summary>
    /// Responsible for loading login page locators, URLs, and API endpoints.
    /// Automatically combines environment-specific base URL with page and API paths.
    /// </summary>
    public static class LoginHelperResourcesLoader
    {
        private static LoginPageWrapper? _loginPageData;

        /// <summary>
        /// Initializes the login page resources.
        /// </summary>
        /// <param name="filePath">Optional path to JSON file. If null, default path is used.</param>
        /// <param name="environment">Environment name (QA, PROD, etc.) for base URL lookup.</param>
        public static void Initialize(string? filePath = null, string environment = "QA")
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string path = filePath ?? Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Tests\Shared\Resources\LoginHelper_LoginPageResources.json"));

            if (!File.Exists(path))
                throw new FileNotFoundException($"Login page JSON file not found: {path}");

            string json = File.ReadAllText(path);
            _loginPageData = JsonConvert.DeserializeObject<LoginPageWrapper>(json)
                             ?? throw new Exception("Failed to deserialize login page JSON.");

            // Get environment-specific URLs
            var envSettings = EnvironmentSettingsLoader.GetSettings();
            if (!envSettings.ContainsKey(environment))
                throw new Exception($"Environment '{environment}' not found in EnvironmentSettings.json");

            string appBaseUrl = envSettings[environment].AppBaseURL;
            string apiBaseUrl = envSettings[environment].APIBaseURL;

            if (string.IsNullOrWhiteSpace(appBaseUrl))
                throw new Exception($"AppBaseURL for environment '{environment}' is empty.");

            if (string.IsNullOrWhiteSpace(apiBaseUrl))
                throw new Exception($"APIBaseURL for environment '{environment}' is empty.");

            // ✅ Combine AppBaseURL with all pages dynamically
            foreach (var property in _loginPageData.PageUrls.GetType().GetProperties())
            {
                string? value = property.GetValue(_loginPageData.PageUrls) as string;
                if (!string.IsNullOrWhiteSpace(value))
                    property.SetValue(_loginPageData.PageUrls, CombineUrl(appBaseUrl, value));
            }

            // ✅ Combine APIBaseURL with all API paths dynamically
            if (_loginPageData.APIUrls != null)
            {
                foreach (var property in _loginPageData.APIUrls.GetType().GetProperties())
                {
                    string? value = property.GetValue(_loginPageData.APIUrls) as string;
                    if (!string.IsNullOrWhiteSpace(value))
                        property.SetValue(_loginPageData.APIUrls, CombineUrl(apiBaseUrl, value));
                }
            }

            Console.WriteLine("✅ Login page and API metadata loaded successfully.");
        }

        /// <summary>
        /// Returns the login page data with fully qualified URLs and API endpoints.
        /// </summary>
        public static LoginPageWrapper GetLoginPageData()
        {
            if (_loginPageData == null)
                throw new Exception("Login page JSON not initialized. Call Initialize() first.");

            return _loginPageData;
        }

        /// <summary>
        /// Combines base URL and relative path safely
        /// </summary>
        private static string CombineUrl(string baseUrl, string relativePath)
        {
            if (!baseUrl.EndsWith("/"))
                baseUrl += "/";

            return new Uri(new Uri(baseUrl), relativePath.TrimStart('/')).ToString();
        }
    }
}
