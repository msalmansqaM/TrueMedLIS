using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Shared.DataModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.ResponseModel.ReviewRequisition_ResponseModel;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_RequisitionSummary.ResponseModel
{
    public class AdminRequisitionSummary_ResponseModel
    {
        public ReachOntoViewRequisitionPage reachOntoViewRequisitionPage { get; set; } = new();

        public class ReachOntoViewRequisitionPage : APIAndUIValidationResultDataModel
        {
            public TimeSpan? TestDuration { get; set; }
            public bool IsSuccessfulRedirectionToViewRequisitionPage { get; set; }
            public List<int>? ListOfResponseCodesOnPageLoadEvent { get; set; }

        }
    }
}
