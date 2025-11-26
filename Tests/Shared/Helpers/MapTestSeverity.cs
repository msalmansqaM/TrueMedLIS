using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Shared.Enums;

namespace TrueMedLIS.Tests.Shared.Helpers
{
    public class MapTestSeverity
    {
        public static FeatureSeverity Severity(string? severity)
        {
            return severity switch
            {
                "Critical" => FeatureSeverity.Critical,
                "Blocker" => FeatureSeverity.Blocker,
                "Major" => FeatureSeverity.Major,
                "Minor" => FeatureSeverity.Minor,
                _ => FeatureSeverity.Unknown
            };
        }
    }
}
