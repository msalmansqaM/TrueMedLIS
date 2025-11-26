using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrueMedLIS.Tests.Configs.ConfigModels
{
    public class ClientConfigSettingsModel
    {
        public List<RoleModel> Roles { get; set; } = new();
    }
    public class RoleModel
    {
        public string RoleName { get; set; } = string.Empty;
        public List<UserTypeModel> UserTypes { get; set; } = new();
    }
    public class UserTypeModel
    {
        public string TypeName { get; set; } = string.Empty;
        public string Username { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
    }
}
