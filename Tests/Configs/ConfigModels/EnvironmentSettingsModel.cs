using System.Collections.Generic;

namespace TrueMedLIS.Tests.Configs.ConfigModels
{
    public class EnvironmentSettingsModel : Dictionary<string, EnvironmentConfig>
    {
    }
    public class EnvironmentConfig
    {
        public string AppBaseURL { get; set; } = string.Empty;
        public string APIBaseURL { get; set; } = string.Empty;

    }
}
