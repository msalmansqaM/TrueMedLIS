using Microsoft.Playwright;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.IO;
using TrueMedLIS.Tests.Configs.ConfigModels;

namespace TrueMedLIS.AppConfig.ConfigManager.ConfigLoader
{
    public class StageVariationDataLoader
    {
        private readonly List<StageVariationDataModel> _allProcessVariations = new();

        public void Initialize(string environment = "QA")
        {
            string baseDir = AppDomain.CurrentDomain.BaseDirectory;
            string clientsDir = Path.GetFullPath(Path.Combine(baseDir, @"..\..\..\Tests\Configs\Clients\"));

            if (!Directory.Exists(clientsDir))
                throw new DirectoryNotFoundException($"Clients directory not found at: {clientsDir}");

            string[] jsonFiles = Directory.GetFiles(clientsDir, "StageVariationData.json", SearchOption.AllDirectories);

            if (jsonFiles.Length == 0)
                throw new FileNotFoundException($"No StageVariationData.json files found under: {clientsDir}");

            var envSettings = EnvironmentSettingsLoader.GetSettings();

            if (!envSettings.ContainsKey(environment))
                throw new Exception($"Environment '{environment}' not found in EnvironmentSettings.json");

            var env = envSettings[environment];
            string baseUrl = env.AppBaseURL ?? throw new Exception($"BaseURL for environment '{environment}' is empty.");
            string apiBaseUrl = env.APIBaseURL ?? throw new Exception($"APIBaseURL for environment '{environment}' is empty.");

            foreach (string jsonPath in jsonFiles)
            {
                try
                {
                    string json = File.ReadAllText(jsonPath);
                    var model = JsonConvert.DeserializeObject<StageVariationDataModel>(json);
                    if (model == null) continue;

                    foreach (var stage in model.Stages)
                    {
                        foreach (var variation in stage.Variations)
                        {
                            if (variation.PageUrls != null)
                            {
                                foreach (var key in variation.PageUrls.Keys)
                                {
                                    string val = variation.PageUrls[key];
                                    if (!string.IsNullOrWhiteSpace(val) &&
                                        !val.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                                    {
                                        variation.PageUrls[key] = CombineUrl(baseUrl, val);
                                    }
                                }
                            }

                            if (variation.APIUrls != null)
                            {
                                foreach (var key in variation.APIUrls.Keys)
                                {
                                    string val = variation.APIUrls[key];
                                    if (!string.IsNullOrWhiteSpace(val) &&
                                        !val.StartsWith("http", StringComparison.OrdinalIgnoreCase))
                                    {
                                        variation.APIUrls[key] = CombineUrl(apiBaseUrl, val);
                                    }
                                }
                            }
                        }
                    }

                    _allProcessVariations.Add(model);
                }
                catch
                {
                    continue;
                }
            }

            if (_allProcessVariations.Count == 0)
                throw new Exception("No valid StageVariationData models were loaded.");
        }

        private static string CombineUrl(string baseUrl, string relativePath)
        {
            if (!baseUrl.EndsWith("/")) baseUrl += "/";
            return new Uri(new Uri(baseUrl), relativePath.TrimStart('/')).ToString();
        }

        public VariationModel? GetVariation(string processName, string stageName, string variationName)
        {
            var process = _allProcessVariations.Find(p => p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase));
            if (process == null) return null;

            var stage = process.Stages.Find(s => s.StageName.Equals(stageName, StringComparison.OrdinalIgnoreCase));
            if (stage == null) return null;

            return stage.Variations.Find(v => v.VariationName.Equals(variationName, StringComparison.OrdinalIgnoreCase));
        }

        public IEnumerable<StageModel> GetProcessStages(string processName)
        {
            var process = _allProcessVariations.Find(p => p.ProcessName.Equals(processName, StringComparison.OrdinalIgnoreCase));
            if (process == null) throw new KeyNotFoundException($"Process '{processName}' not found.");
            return process.Stages;
        }

        public IReadOnlyList<StageVariationDataModel> GetAllVariations() => _allProcessVariations;
    }
}
