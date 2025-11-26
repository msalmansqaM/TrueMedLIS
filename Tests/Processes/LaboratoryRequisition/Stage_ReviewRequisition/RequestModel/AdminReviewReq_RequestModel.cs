using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.RequestModel
{
    public class AdminReviewReq_RequestModel
    {
        public static RequisitionSummaryDetailsRequestModel_RequisitionSummaryPage? RequisitionSummaryDetailsRequest { get; set; }

        public class RequisitionSummaryDetailsRequestModel_RequisitionSummaryPage
        {
            public string? OrderNo { get; set; }
            public string? AccessionNo { get; set; }
        }
    }
}
