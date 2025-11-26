using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Shared.Enums;

namespace TrueMedLIS.Tests.Shared.Helpers
{
    public class MapTestPriority
    {
        public static FeaturePriority TestPriority(string? priority)
        {
            return priority switch
            {
                "High" => FeaturePriority.High,
                "Medium" => FeaturePriority.Medium,
                "Low" => FeaturePriority.Low,
                _ => FeaturePriority.Unknown // default fallback
            };
        }
    }
}
