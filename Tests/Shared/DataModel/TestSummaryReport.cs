using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class TestSummaryReport
    {
        public string? TestName { get; set; }
        public string? Status { get; set; }
        public string? Message { get; set; }
        public DateTime? ExecutionTime { get; set; }
    }
}
