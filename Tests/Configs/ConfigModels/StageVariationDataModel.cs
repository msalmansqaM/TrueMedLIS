using System;
using System.Collections.Generic;

namespace TrueMedLIS.Tests.Configs.ConfigModels
{
    public class StageVariationDataModel
    {
        public string ProcessName { get; set; } = string.Empty;
        public List<StageModel> Stages { get; set; } = new();
    }

    public class StageModel
    {
        public string StageName { get; set; } = string.Empty;
        public List<VariationModel> Variations { get; set; } = new();
    }

    public class VariationModel
    {
        public string VariationName { get; set; } = string.Empty;
        public Dictionary<string, string> APIUrls { get; set; } = new();
        public Dictionary<string, string>? PageUrls { get; set; }
        public Dictionary<string, string>? TestData { get; set; }
        public Dictionary<string, string> Locators { get; set; } = new();
    }
}
