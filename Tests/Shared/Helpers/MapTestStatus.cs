using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Shared.Enums;

namespace TrueMedLIS.Tests.Shared.Helpers
{
    public class MapTestStatus
    {
        public static FeatureStatus TestStatus(string? status)
        {
            return status switch
            {
                "Pass" => FeatureStatus.Pass,
                "Fail" => FeatureStatus.Fail,
                _ => FeatureStatus.Unknown // default fallback
            };
        }
    }
}
