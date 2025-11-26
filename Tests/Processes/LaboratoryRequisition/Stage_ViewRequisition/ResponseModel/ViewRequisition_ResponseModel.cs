using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Shared.DataModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.ResponseModel.ReviewRequisition_ResponseModel;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ViewRequisition.ResponseModel
{
    public class ViewRequisition_ResponseModel
    {
        public SearchByAccessionNo? searchByAccessionNo { get; set; } = new();

        public class SearchByAccessionNo : APIAndUIValidationResultDataModel
        {
            public TimeSpan? TestDuration { get; set; }
            public List<int>? ListOfResponseCodesOnSearchByAccessionNoEvent {get; set; }
            public bool IsSuccessfulRecordSearch{ get; set; }
            public bool IsSuccessfulReqSummaryDataMatchWithViewReqTableData{ get; set; }
            public bool IsRequistiionStatusShowingProcessingState { get; set; }

        }
    }
}
