using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Shared.Enums;

namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class FeatureModel
    {
        public FeatureStatus Status { get; set; }
        public FeatureSeverity Severity { get; set; }
        public FeaturePriority Priority { get; set; }
        public FeatureBugOrDefectStatus BugOrDefectStatus { get; set; }

        public string GetStatus()
        {
            switch (Status)
            {
                case FeatureStatus.Pass:
                    return "Pass";
                case FeatureStatus.Fail:
                    return "Fail";
                case FeatureStatus.Unknown:
                    return "Unknown";
                default:
                    return "Unknown";
            }
        }
        public string GetSeverity()
        {
            switch (Severity)
            {
                case FeatureSeverity.Blocker:
                    return "Blocker";
                case FeatureSeverity.Critical:
                    return "Critical";
                case FeatureSeverity.Major:
                    return "Major";
                case FeatureSeverity.Minor:
                    return "Minor";
                case FeatureSeverity.Unknown:
                    return "Unknown";
                default:
                    return "Unknown";
            }
        }
        public string GetPriority()
        {
            switch (Priority)
            {
                case FeaturePriority.High:
                    return "High";
                case FeaturePriority.Medium:
                    return "Medium";
                case FeaturePriority.Low:
                    return "Low";
                case FeaturePriority.Unknown:
                    return "Unknown";
                default:
                    return "Unknown";
            }
        }
        public string GetBugOrDefectStatus()
        {
            switch (BugOrDefectStatus)
            {
                case FeatureBugOrDefectStatus.New:
                    return "High";
                case FeatureBugOrDefectStatus.Closed:
                    return "Medium";
                case FeatureBugOrDefectStatus.Recurring:
                    return "Low";
                case FeatureBugOrDefectStatus.Retest:
                    return "Low";
                case FeatureBugOrDefectStatus.Unknown:
                    return "Unknown";
                default:
                    return "Unknown";
            }
        }


    }

}
