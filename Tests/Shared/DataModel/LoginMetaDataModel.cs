using System;
using System.Collections.Generic;

namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class LoginMetaDataModel
    {
        public List<LoginProcess>? Processes { get; set; }
    }

    public class LoginProcess
    {
        public string? ProcessName { get; set; }
        public List<LoginStage>? Stages { get; set; }
    }

    public class LoginStage
    {
        public string? StageName { get; set; }
        public List<LoginVariation>? Variations { get; set; }
    }

    public class LoginVariation
    {
        public string? VariationName { get; set; }
        public string? VariationDescription { get; set; }
        public string? VariationSteps { get; set; }
        public string? ExpectedOutcome { get; set; }
        public string? Priority { get; set; }
        public string? Severity { get; set; }
        public string? BugOrDefectStatus { get; set; }
        public string? ImagePathOrNote { get; set; }
    }
}
