using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class Variation_BaseDataModel    // Tracks execution results of test steps at runtime
    {
        public List<StepExecutionResult> StepResults { get; init; } = new();
        public List<int> AggregateResponseCodes { get; init; } = new();
        public TimeSpan? TotalDuration { get; set; }
        public bool AllStepsSuccessful => StepResults.All(r => r.IsSuccess);
        public IEnumerable<string> FailedStepNames => StepResults.Where(r => !r.IsSuccess).Select(r => r.StepName);
    }

    public class StepExecutionResult    // Runtime test report for a variation
    {
        public string StepName { get; init; } = string.Empty;
        public bool IsSuccess { get; init; }
        public string? FailureMessage { get; init; }

        // UI validation errors
        public List<string>? UIValidationErrors { get; init; }

        public List<int>? ResponseCodes { get; init; }
        public TimeSpan? Duration { get; init; }

        // API reporting
        public bool? CoreApiSuccess { get; init; }
        public bool? GeneralApiSuccess { get; init; }
        public object? ApiLogs { get; init; }

        // Optional general condition success
        public bool? IsGeneralConditionSuccess { get; init; }

        // ✅ New field for mandatory condition success
        public bool IsMandatoryConditionSuccess { get; init; } = false;
    }
}
