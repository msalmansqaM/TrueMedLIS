using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrueMedLIS.Tests.Shared.Helpers
{
    public class TestReportConfig
    {
        public static string GetReportPath()
        {
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            return Environment.GetEnvironmentVariable("REPORT_PATH")
                ?? Path.GetFullPath(Path.Combine(baseDirectory, @"..\..\..\ProjectResources\TestResults\test_results.csv"));
        }
    }
}
