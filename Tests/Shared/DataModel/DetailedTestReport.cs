using System;

namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class DetailedTestReport
    {
        // Existing 19 fields
        public string? VariationName { get; set; }
        public string? CaseExecutionDate { get; set; }
        public string? TestData { get; set; }
        public string? Description { get; set; }
        public string? TestStepsToReproduce { get; set; }
        public string? ExpectedOutcome { get; set; }
        public string? ActualResult { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Severity { get; set; }
        public string? AssignedTo { get; set; }
        public string? BugOrDefectStatus { get; set; }
        public string? DeveloperComments { get; set; }
        public string? QAReTestingFeedback { get; set; }
        public string? ImagePathOrNote { get; set; }
        public TimeSpan? Duration { get; set; }

        // ✅ Newly added fields (as requested)
        public string? ProcessName { get; set; }
        public bool? GeneralApiSuccess { get; set; }
        public bool? CoreApiSuccess { get; set; }
        public string? ApiLogs { get; set; }
        public bool? IsMandatoryConditionSuccess { get; set; }
    }
}
