using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class TestCaseModel
    {
        public string? TestData { get; set; }
        public bool CaseStatus { get; set; }                 // True = Pass, False = Fail
        public string? FailureMessage { get; set; }
        public TimeSpan? TestDuration { get; set; }
        public string? MethodName { get; set; }

        // ------------------- NEW FIELDS -------------------
        public string? ProcessName { get; set; }
        public bool? GeneralApiSuccess { get; set; }
        public bool? CoreApiSuccess { get; set; }
        public string? ApiLogs { get; set; }
        public bool? IsMandatoryConditionSuccess { get; set; }
    }
}
