using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.ResponseModels;
using TrueMedLIS.Tests.Shared.DataModel;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.ResponseModel
{
    public class ReviewRequisition_ResponseModel
    {
        public ReachOntoRequisitionSummaryPage reachOntoRequisitionSummaryPage { get; set; } = new();

        public class ReachOntoRequisitionSummaryPage : APIAndUIValidationResultDataModel
        {
            public TimeSpan? TestDuration { get; set; }
            public List<int>? ListOfResponseCodesOnSaveReviewReqEvent{ get; set; }
            public bool IsSuccessfulRedirectionToRequisitionSummaryPage { get; set; }
            public bool IsSuccessfulReqDataMatchWithReqSummaryFormData { get; set; }

            //Return ReqSummaryPage Info From This Model To Further Consume for Assertion Purposes
            public ReqSummaryDetailsResponseModel? ReqSummaryDetailsResponse { get; set; }
        }

        public class ReqSummaryDetailsResponseModel
        {
            public string? OrderNo { get; set; }
            public string? AccessionNo { get; set; }
        }
    }
}
