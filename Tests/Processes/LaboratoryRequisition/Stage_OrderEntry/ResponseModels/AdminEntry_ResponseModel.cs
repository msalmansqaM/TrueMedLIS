using Microsoft.Playwright;
using TrueMedLIS.Tests.Shared.DataModel;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.ResponseModels
{
    public class AdminEntry_ResponseModel 
    {
        public ReachOntoNewRequisitionPage ReachOntoNewRequisitionPage { get; set; } = new();
        public SelectFacility SelectFacility { get; set; } = new();
        public GetPatientDetails GetPatientDetails { get; set; } = new();
        public SelectPatientDetails SelectPatientDetails { get; set; } = new();
        public SelectBillingInfo SelectBillingInfo { get; set; } = new();
        public PopulatePhysicianAndOrderInfo PopulatePhysicianAndOrderInfo { get; set; } = new();
        public SelectToxRequisitionDetails SelectToxRequisitionDetails { get; set; } = new();
        public GenerateSpecimenInfo GenerateSpecimenInfo { get; set; } = new();
        public GenerateICDCode GenerateICDCode { get; set; } = new();
        public PopulateToxRequisitionDetails PopulateToxRequisitionDetails { get; set; } = new();
        public SubmitRequistionForm SubmitRequistionForm { get; set; } = new();

        public static ReqFormDetailsResponseModel? reqFormDetailsResponseModel { get; set; }

    }
    public class ReachOntoNewRequisitionPage : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnNewRequisitionPageLoadEvent { get; set; }
        public bool IsSuccessfulRedirectionToNewRequisitionPage { get; set; }
    }
    public class SelectFacility : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnSelectFacilityEvent { get; set; }
        public bool IsSuccessfulFacilityValSelect { get; set; }
    }
    public class GetPatientDetails : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnGetPatientDetailsEvent { get; set; }
    }
    public class SelectPatientDetails : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnSelectPatientDetailsEvent { get; set; }
        public bool IsViewPatientDemographicInfoMatchWithReqPagePatientInfo { get; set; }

    }
    public class SelectBillingInfo : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnSelectBillingInfoEvent { get; set; }
        public bool IsSuccessfulBillingInfoSelected { get; set; }
    }
    public class PopulatePhysicianAndOrderInfo: APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public bool IsSuccessfulDataPopulated { get; set; }
    }
    public class SelectToxRequisitionDetails: APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public bool IsSuccessfulCheckboxClicked { get; set; }
    }
    public class GenerateSpecimenInfo : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnGenerateSpecimenInfoEvent { get; set; }
        public bool IsSuccessfulSpecimenInfoPopulated{ get; set; }
    }
    public class GenerateICDCode : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnGenerateICDCodeEvent { get; set; }
        public bool IsSuccessfulDiagnosisCodesDataTableValFill { get; set; }


    }
    public class PopulateToxRequisitionDetails: APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public bool IsSuccessfulDetailsPopulated { get; set; }
    }
    public class SubmitRequistionForm : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnSubmitRequistionFormEvent { get; set; }
        public bool IsSuccessfulIRequistionFormSubmitted { get; set; }
        public bool IsSuccessfulReqDataMatchWithVeiwReqFormData { get; set; }

        //Return Req Info From This Model To Further Consume WIthin Other Pages for Assertion Purposes
        public ReqFormDetailsResponseModel? ReqFormDetailsResponse { get; set; }
    }
    public class ReachOntoPatientDemographicList : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnReachOntoPatientDemographicListEvent { get; set; }
        public bool IsSuccessfulIRedirectionToPatientDemographicPage { get; set; }
        public IPage? NewTab { get; set; }
    }
    public class SearchPatientRecord : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnSearchPatientRecordEvent { get; set; }
        public bool IsSuccessfulISearchPatientRecord { get; set; }
    }
    public class ViewPatientDemographicListPage : APIAndUIValidationResultDataModel
    {
        public TimeSpan? TestDuration { get; set; }
        public List<int>? ListOfResponseCodesOnViewPatientDemographicListPageEvent { get; set; }
        public bool IsSuccessfulIViewPatientDemographicListPage { get; set; }
        public bool IsSuccessfulIMandatoryPatientDetailsPopulate { get; set; }

        //Return Patient Info From This Model To Further Consume WIthin Requisition Page for Assertion Purposes
        public PatientDetailsResponseModel? PatientDetailsResponse { get; set; }
    }
    public class PatientDetailsResponseModel
    {
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DOB { get; set; }
        public string? Gender { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? FaxNo { get; set; }
        public string? Mobile { get; set; }
        public string? SocialSecurityNo { get; set; }
        public string? DLID { get; set; }
    }
    public class ReqFormDetailsResponseModel 
    {
        // ✅ Facility Info
        public string? Facility { get; set; }
        public string? Physician { get; set; }

        // ✅ Order Info
        public string? OrderType { get; set; }
        public string? DateOfCollection { get; set; }
        public string? TimeOfCollection { get; set; }
        public string? DateReceived { get; set; }
        public string? CollectedBy { get; set; }
        public string? StartOrder { get; set; }

        // ✅ Patient Info
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string? DOB { get; set; }
        public string? Gender { get; set; }
        public string? Address1 { get; set; }
        public string? Address2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? ZipCode { get; set; }
        public string? Phone { get; set; }
        public string? Mobile { get; set; }

        // ✅ Billing Info
        public string? BillingType { get; set; }

        //-------------------------------------✅ Tox Requisition Info--------------------------
        // ✅ Lab Info
        public string? LabName { get; set; }
        public string? LabType { get; set; }


        // ✅ Specimen Info
        public string? SpecimenId { get; set; }
        public string? SpecimenType { get; set; }

        // ✅ Testing Options Alcohol Category
        public string? Option1 { get; set; }
        public string? Option2 { get; set; }

        // ✅ Diaognosis ICD10 Codes
        public string? ICDCode { get; set; }
        public string? ICDCodeDescription { get; set; }

        // ✅ Req Info
        public string? ReqType { get; set; }

        // ✅ Insurance Info
        public string? InsuranceType { get; set; }

        // ✅ Panel Info
        public string? PanelName { get; set; }
    }

}
