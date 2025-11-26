using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrueMedLIS.Tests.Configs.ConfigModels
{
    public class ProcessMappingModel
    {
        public string ProcessName { get; set; } = string.Empty;
        public bool Enabled { get; set; }
        public List<StageConfigModel> Stages { get; set; } = new();
        public class StageConfigModel
        {
            public string StageName { get; set; } = string.Empty;
            public bool Enabled { get; set; }
            public List<VariationConfigModel> Variations { get; set; } = new();
        }
        public class VariationConfigModel
        {
            public string Name { get; set; } = string.Empty;
            public bool Enabled { get; set; }
            public string Description { get; set; } = string.Empty;

            // Optional login info for this variation
            public string? LoginRole { get; set; }
            public string? LoginUserType { get; set; }
        }
    }
}
