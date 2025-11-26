using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Configs.ConfigModels;

namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class MetaDataModel
    {
        public string ProcessName { get; set; } = string.Empty;
        public List<StageModel> Stages { get; set; } = new();
    }

    public class StageModel
    {
        public string StageName { get; set; } = string.Empty;
        public List<VariationModelForTestReport> Variations { get; set; } = new();
    }

    public class VariationModelForTestReport
    {
        public string VariationName { get; set; } = string.Empty;
        public string VariationDescription { get; set; } = string.Empty;
        public string VariationSteps { get; set; } = string.Empty;
        public string ExpectedOutcome { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Severity { get; set; } = string.Empty;
        public string BugOrDefectStatus { get; set; } = string.Empty;
        public string ImagePathOrNote { get; set; } = string.Empty;
        public string? TestStatus { get; set; }

        // ------------------- NEW FIELDS -------------------
        public string? ProcessName { get; set; }
        public bool? GeneralApiSuccess { get; set; }
        public bool? CoreApiSuccess { get; set; }
        public string? ApiLogs { get; set; }
        public bool? IsMandatoryConditionSuccess { get; set; }
    }

    public class ProcessCollection
    {
        public List<MetaDataModel> Processes { get; set; } = new();
    }
}
