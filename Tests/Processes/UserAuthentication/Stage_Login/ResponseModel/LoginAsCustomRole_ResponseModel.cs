using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Shared.DataModel;

namespace TrueMedLIS.Tests.Processes.UserAuthentication.Stage_Login.ResponseModel
{
    public class LoginAsCustomRole_ResponseModel
    {
        public ReachOntoLoginPage reachOntoLoginPage { get; set; } = new();

        public class ReachOntoLoginPage : APIAndUIValidationResultDataModel
        {
            public TimeSpan? TestDuration { get; set; }
            public List<int>? ListOfResponseCodesOnRedirectionEvent { get; set; }
            public bool IsSuccessfulRedirectionToLoginPage { get; set; }
        }
    }
}
