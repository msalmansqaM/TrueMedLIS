using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.ResponseModels;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.RequestModels
{
    public class AdminEntry_RequestModel
    {
        public static PatientDetailsRequestModel_ViewPatientDemoGraphicPage? PatientDetailsRequest { get; set; }
        public static ReqFormDetailsRequestModel_NewReqPage? ReqFormDetailsRequest { get; set; }

        public class PatientDetailsRequestModel_ViewPatientDemoGraphicPage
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
        public class ReqFormDetailsRequestModel_NewReqPage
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
}
