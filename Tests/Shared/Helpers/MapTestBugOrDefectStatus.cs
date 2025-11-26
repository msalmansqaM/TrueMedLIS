using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Shared.Enums;

namespace TrueMedLIS.Tests.Shared.Helpers
{
    public class MapTestBugOrDefectStatus
    {
        public static FeatureBugOrDefectStatus TestBugOrDefectStatus(string? bugOrDefectStatus)
        {
            return bugOrDefectStatus switch
            {
                "New" => FeatureBugOrDefectStatus.New,
                "Retest" => FeatureBugOrDefectStatus.Retest,
                "Closed" => FeatureBugOrDefectStatus.Closed,
                "Recurring" => FeatureBugOrDefectStatus.Recurring,
                _ => FeatureBugOrDefectStatus.Unknown // default fallback
            };
        }
    }
}
