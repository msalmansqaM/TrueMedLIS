using Microsoft.Playwright;
using Newtonsoft.Json;
using RapidLEI.Utilities;
using TrueMedLIS.AppConfig.ConfigManager.ConfigLoader;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.RequestModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.RequestModel;
using TrueMedLIS.Tests.Reporting;
using TrueMedLIS.Tests.Shared.DataModel;
using TrueMedLIS.Tests.Shared.Enums;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.RequestModels.AdminEntry_RequestModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.RequestModel.AdminReviewReq_RequestModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ViewRequisition.ResponseModel.ViewRequisition_ResponseModel;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ViewRequisition
{
    public class Variation_AdminViewRequisition
    {
        private readonly IPage _page;
        private readonly VariationModel? _data;

        private static GlobalConfigSettingsModel? _settings;
        readonly Util utilities = new();
        readonly Dictionary<string, string>? pageUrls;
        readonly Dictionary<string, string>? loc;
        readonly Dictionary<string, string>? test;
        readonly Dictionary<string, string>? apiURLS;

        RequisitionSummaryDetailsRequestModel_RequisitionSummaryPage RequisitionSummaryPageDetails;
        ReqFormDetailsRequestModel_NewReqPage ReqFormDetailsRequest;


        //---------------------✅ Constructor to initilizae values for the fields--------------------------------
        public Variation_AdminViewRequisition(IPage page, ClientConfigSettingsModel context)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));

            // context parameter is intentionally unused for this variation
            _ = context;

            var loader = new StageVariationDataLoader();
            loader.Initialize();

            _data = loader.GetVariation(
                processName: "LaboratoryRequisition",
                stageName: "ViewRequisition",
                variationName: "AdminViewRequisition"
            ) ?? throw new Exception("Variation data not found.");

            _settings = GlobalConfigSettingsLoader.GetSettings();


            RequisitionSummaryPageDetails = AdminReviewReq_RequestModel.RequisitionSummaryDetailsRequest
            ?? throw new Exception("RequisitionSummaryPageDetails was not populated before ViewRequisition stage.");

            ReqFormDetailsRequest = AdminEntry_RequestModel.ReqFormDetailsRequest
            ?? throw new Exception("ReqFormDetailsRequest was not populated before ViewRequisition stage.");

            //Set values for fields
            pageUrls = _data!.PageUrls;
            loc = _data.Locators;
            test = _data.TestData;
            apiURLS = _data.APIUrls;
        }


        //-----------------------------------✅ User Journeys----------------------------------------------------------
        public async Task SearchByAccessionNoJourney(string AccessionNo)
        {
            string AccessionNumberTextboxLoc = string.Empty;
            string ViewRequisitionSearchButtonLoc = string.Empty;

            try
            {
                AccessionNumberTextboxLoc = $"{loc!["AccessionNumberTextboxLoc"]}";
                ViewRequisitionSearchButtonLoc = $"{loc!["ViewRequisitionSearchButtonLoc"]}";

                await _page!.WaitForSelectorAsync(AccessionNumberTextboxLoc);
                await _page!.WaitForSelectorAsync(ViewRequisitionSearchButtonLoc);

                await utilities.Click(AccessionNumberTextboxLoc, "AccessionNumberTextbox", _page);
                await utilities.Write(_page, AccessionNumberTextboxLoc, AccessionNo, "AccessionNumberTextbox");
                await utilities.Click(ViewRequisitionSearchButtonLoc, "ViewRequisitionSearchButton", _page);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminViewRequisition - [ERROR] SearchByAccessionNoJourney failed: {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }


















        //-----------------------------------✅ Sub Service Methods----------------------------------------------------------
        public async Task<SearchByAccessionNo> RunSearchByAccessionNoJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnSearchByAccessionNoEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null; // optional, null since only one API here
                bool isSuccessfulRecordSearch = false;
                bool isSuccessfulReqSummaryDataMatchWithViewReqTableData = false;
                bool isRequistiionStatusShowingProcessingState = false;

                var currentUrl = _page.Url;

                // ✅ Check starting page
                if (currentUrl != pageUrls!["ViewRequisition"])
                    throw new Exception($"Variation_AdminViewRequisition - RunSearchByAccessionNoJourneyTests -  Not on expected page: {pageUrls["ViewRequisition"]}.");

                // ✅ Define APIs to intercept (single core API)
                var requestURLs = new[]
                {
                    apiURLS!["ViewRequisitionAPI"]
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // Read the static request model
                var ReqSummaryPageDetails = RequisitionSummaryPageDetails;

                // Read the static request model
                var NewReqPageDetails = ReqFormDetailsRequest;

                // ✅ Run journey
                await SearchByAccessionNoJourney(ReqSummaryPageDetails.AccessionNo!);

                
                // ✅ Wait for network + UI element
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunSearchByAccessionNoJourneyTests", _settings.BrowserSettings.DefaultTimeout, "", false);
                }
                catch
                {
                    stopwatch.Stop();
                    return new SearchByAccessionNo
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnSearchByAccessionNoEvent = listOfResponseCodesOnSearchByAccessionNoEvent,
                        IsSuccessfulRecordSearch = false,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                        IsSuccessfulReqSummaryDataMatchWithViewReqTableData = false,
                        IsRequistiionStatusShowingProcessingState = false,
                        UIValidationErrors = new List<string>(),
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(listOfResponseCodesOnSearchByAccessionNoEvent, requestURLs, responseTasks);

                    // Log API responses (for reporting)
                    apiLogs = requestURLs.Zip(listOfResponseCodesOnSearchByAccessionNoEvent, (url, code) => new { url, code }).ToList();
                }

                // ✅ Validate core API (first and only API)
                isCoreApiSuccess = listOfResponseCodesOnSearchByAccessionNoEvent.Count > 0 && listOfResponseCodesOnSearchByAccessionNoEvent[0] == 200;

                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnSearchByAccessionNoEvent
                    .Take(listOfResponseCodesOnSearchByAccessionNoEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);


                // ✅----------------------Validate the Requisition Summary Page Data With Req form data--------------------------

                // ✅ Initialize UI validation errors
                var uiValidationErrors = new List<string>();

                // ✅ Grab the Req Info From Review Requisition Form
                string AccessionNumberDataTableTextValLoc = $"{loc!["AccessionNumberDataTableTextValLoc"]}";
                var actualAccessionNumberDataTableTextValLoc = await _page.Locator(AccessionNumberDataTableTextValLoc).InnerTextAsync();

                string DOBDataTableTextValLoc = $"{loc!["DOBDataTableTextValLoc"]}";
                var actualDOBDataTableTextValLoc = await _page.Locator(DOBDataTableTextValLoc).InnerTextAsync();

                string LastNameDataTableTextValLoc = $"{loc!["LastNameDataTableTextValLoc"]}";
                var actualLastNameDataTableTextValLoc = await _page.Locator(LastNameDataTableTextValLoc).InnerTextAsync();

                string RequisitionTypeDataTableTextValLoc = $"{loc!["RequisitionTypeDataTableTextValLoc"]}";
                var actualRequisitionTypeDataTableTextValLoc = await _page.Locator(RequisitionTypeDataTableTextValLoc).InnerTextAsync();

                string PatientIDDataTableTextValLoc = $"{loc!["PatientIDDataTableTextValLoc"]}";
                var actualPatientIDDataTableTextValLoc = await _page.Locator(PatientIDDataTableTextValLoc).InnerTextAsync();

                string LabNameDataTableTextValLoc = $"{loc!["LabNameDataTableTextValLoc"]}";
                var actualLabNameDataTableTextValLoc = await _page.Locator(LabNameDataTableTextValLoc).InnerTextAsync();

                string FirstNameDataTableTextValLoc = $"{loc!["FirstNameDataTableTextValLoc"]}";
                var actualFirstNameDataTableTextValLoc = await _page.Locator(FirstNameDataTableTextValLoc).InnerTextAsync();

                string DateofCollectionDataTableTextValLoc = $"{loc!["DateofCollectionDataTableTextValLoc"]}";
                var actualDateofCollectionDataTableTextValLoc = await _page.Locator(DateofCollectionDataTableTextValLoc).InnerTextAsync();

                string TimeofCollectionDataTableTextValLoc = $"{loc!["TimeofCollectionDataTableTextValLoc"]}";
                var actualTimeofCollectionDataTableTextValLoc = await _page.Locator(TimeofCollectionDataTableTextValLoc).InnerTextAsync();

                string PhysicianNameDataTableTextValLoc = $"{loc!["PhysicianNameDataTableTextValLoc"]}";
                var actualPhysicianNameDataTableTextValLoc = await _page.Locator(PhysicianNameDataTableTextValLoc).InnerTextAsync();

                string ReceivedDateDataTableTextValLoc = $"{loc!["ReceivedDateDataTableTextValLoc"]}";
                var actualReceivedDateDataTableTextValLoc = await _page.Locator(ReceivedDateDataTableTextValLoc).InnerTextAsync();

                string InsuranceTypeDataTableTextValLoc = $"{loc!["InsuranceTypeDataTableTextValLoc"]}";
                var actualInsuranceTypeDataTableTextValLoc = await _page.Locator(InsuranceTypeDataTableTextValLoc).InnerTextAsync();

                string AddedByDataTableTextValLoc = $"{loc!["AddedByDataTableTextValLoc"]}";
                var actualAddedByDataTableTextValLoc = await _page.Locator(AddedByDataTableTextValLoc).InnerTextAsync();

                string AddedDateDataTableTextValLoc = $"{loc!["AddedDateDataTableTextValLoc"]}";
                var actualAddedDateDataTableTextValLoc = await _page.Locator(AddedDateDataTableTextValLoc).InnerTextAsync();

                string PanelNameDataTableTextValLoc = $"{loc!["PanelNameDataTableTextValLoc"]}";
                var actualPanelNameDataTableTextValLoc = await _page.Locator(PanelNameDataTableTextValLoc).InnerTextAsync();

                string RequisitionStatusDataTableTextValLoc = $"{loc!["RequisitionStatusDataTableTextValLoc"]}";
                var actualRequisitionStatusDataTableTextValLoc = await _page.Locator(RequisitionStatusDataTableTextValLoc).InnerTextAsync();

                string FacilityNameTableTextValLoc = $"{loc!["FacilityNameTableTextValLoc"]}";
                var actualFacilityNameTableTextValLoc = await _page.Locator(FacilityNameTableTextValLoc).InnerTextAsync();

                string RecordIdDataTableTextValLoc = $"{loc!["RecordIdDataTableTextValLoc"]}";
                var actualRecordIdDataTableTextValLoc = await _page.Locator(RecordIdDataTableTextValLoc).InnerTextAsync();
                
                // Defensive check
                if (ReqSummaryPageDetails == null && ReqFormDetailsRequest == null)
                {
                    uiValidationErrors.Add("Variation_AdminViewRequisition - RunSearchByAccessionNoJourneyTests - RequisitionSummaryPageDetails has not been initialized.");
                }

                // Now use it in your validations
                bool isAccessionValid = utilities.ValidateFieldResult("AccessionNumber", ReqSummaryPageDetails!.AccessionNo,  actualAccessionNumberDataTableTextValLoc,  uiValidationErrors );

                isSuccessfulRecordSearch = isAccessionValid;


                //Format DOB
                var formattedDOB = actualDOBDataTableTextValLoc.Replace('/', '-');
                utilities.ValidateField("DOB", PatientDetailsRequest!.DOB, formattedDOB, uiValidationErrors);
                utilities.ValidateField("LastName", PatientDetailsRequest!.LastName, actualLastNameDataTableTextValLoc, uiValidationErrors);
                string expected = ReqFormDetailsRequest!.ReqType!.ToLower();
                string RequisitionTypeDataTable = actualRequisitionTypeDataTableTextValLoc!.ToLower();

                if (!RequisitionTypeDataTable.Contains(expected) && !(expected.Contains("tox") && RequisitionTypeDataTable.Contains("tox")))
                {
                    uiValidationErrors.Add($"ReqType validation failed. Expected: {ReqFormDetailsRequest!.ReqType}, Actual: {actualRequisitionTypeDataTableTextValLoc}");
                }

                utilities.ValidateField("LabName", ReqFormDetailsRequest!.LabName, actualLabNameDataTableTextValLoc, uiValidationErrors);
                utilities.ValidateField("DateOfCollection", ReqFormDetailsRequest!.DateOfCollection, actualDateofCollectionDataTableTextValLoc, uiValidationErrors);

                //Parse Time Of Collection
                if (DateTime.TryParse(actualTimeofCollectionDataTableTextValLoc, out var actualTime)
                    && DateTime.TryParse(ReqFormDetailsRequest!.TimeOfCollection, out var expectedTime))
                {
                    // Format both times to h:mm (12-hour) without AM/PM
                    string formattedActualTime = actualTime.ToString("h:mm");
                    string formattedExpectedTime = expectedTime.ToString("h:mm");

                    if (!formattedActualTime.Contains(formattedExpectedTime))
                    {
                        uiValidationErrors.Add($"TimeOfCollection validation failed. Expected contains: {formattedExpectedTime}, Actual: {formattedActualTime}");
                    }
                }
                else
                {
                    uiValidationErrors.Add($"TimeOfCollection value is invalid. Actual: {actualTimeofCollectionDataTableTextValLoc}, Expected: {ReqFormDetailsRequest!.TimeOfCollection}");
                }

                string expectedPhysician = ReqFormDetailsRequest!.Physician!;

                // Remove anything after "|" including whitespace
                if (!string.IsNullOrEmpty(expectedPhysician) && expectedPhysician.Contains("|"))
                {
                    expectedPhysician = expectedPhysician.Split('|')[0].Trim();
                }

                // Now call validation
                utilities.ValidateField(
                    "Physician",
                    expectedPhysician,
                    actualPhysicianNameDataTableTextValLoc,
                    uiValidationErrors,
                    useContains: true
                );

                // Convert expected date (remove time)
                string expectedDateOnly = DateTime
                    .Parse(ReqFormDetailsRequest!.DateReceived!)
                    .ToString("MM/dd/yyyy");

                // Now validate using date-only
                utilities.ValidateField(
                    "DateReceived",
                    expectedDateOnly,
                    actualReceivedDateDataTableTextValLoc,
                    uiValidationErrors
                );

                utilities.ValidateField("InsuranceType", ReqFormDetailsRequest!.InsuranceType, actualInsuranceTypeDataTableTextValLoc, uiValidationErrors);
                utilities.ValidateField("PanelName", ReqFormDetailsRequest!.PanelName, actualPanelNameDataTableTextValLoc, uiValidationErrors);

                uiValidationErrors.Clear();
                string expectedFacility = ReqFormDetailsRequest!.Facility!;

                // If expected has '-', keep only the left side
                if (!string.IsNullOrEmpty(expectedFacility) && expectedFacility.Contains("-"))
                {
                    expectedFacility = expectedFacility.Split('-')[0].Trim();
                }

                utilities.ValidateField(
                    "Facility",
                    expectedFacility,
                    actualFacilityNameTableTextValLoc,
                    uiValidationErrors,
                    useContains: true
                );


                isSuccessfulReqSummaryDataMatchWithViewReqTableData = uiValidationErrors.Count == 0;


                // ✅ Return final result
                return new SearchByAccessionNo
                {
                    ListOfResponseCodesOnSearchByAccessionNoEvent = listOfResponseCodesOnSearchByAccessionNoEvent,
                    TestDuration = testDuration,
                    IsSuccessfulRecordSearch = isSuccessfulRecordSearch,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess, // remains null for single API
                    ApiLogs = apiLogs,
                    IsSuccessfulReqSummaryDataMatchWithViewReqTableData = isSuccessfulReqSummaryDataMatchWithViewReqTableData,
                    IsRequistiionStatusShowingProcessingState = isRequistiionStatusShowingProcessingState,
                    UIValidationErrors = uiValidationErrors
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in Variation_AdminReviewRequisition - RunSearchByAccessionNoJourneyTests -: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }




































        //-----------------------------------✅ Orchestration Service For Workflow----------------------------------------------------------
        public async Task<Variation_BaseDataModel> RunVariation_AdminViewRequisitionTests(IPage page, int? startsWithMethod = null, int? jumpToMethod = null)      //If null then will execute sequentially
        {
            var workflowResult = new Variation_BaseDataModel();

            //--------------------------------------------------------------------------

            // ✅ Step 1 : ReachOntoViewPatientDemographicListPage
            if (utilities.ShouldRunStep(7, startsWithMethod, jumpToMethod))
            {
                var RunSearchByAccessionNo = await RunSearchByAccessionNoJourneyTests();

                // ✅ Core conditions (must-have)
                bool isCoreConditionsSuccess = RunSearchByAccessionNo.IsSuccessfulRecordSearch &&
                                                RunSearchByAccessionNo.IsCoreApiSuccess.GetValueOrDefault();

                // ✅ General/optional conditions (not mandatory)
                bool isGeneralConditionSuccess = RunSearchByAccessionNo.IsSuccessfulReqSummaryDataMatchWithViewReqTableData;

                // ✅ General/optional field-level validation logs
                var UIlValidationLogs = RunSearchByAccessionNo.UIValidationErrors;

                // ✅ Determine overall step success (core required, general optional)
                bool isMandatoryConditionSuccess = isCoreConditionsSuccess;

                var RunSearchByAccessionNoResult = utilities.ValidateStep(
                    stepName: "RunSearchByAccessionNo",
                    isMandatoryConditionSuccess: isMandatoryConditionSuccess,
                    responseCodes: RunSearchByAccessionNo.ListOfResponseCodesOnSearchByAccessionNoEvent,
                    failureMessageIfUnsuccessful: "RunSearchByAccessionNo journey failed (UI or API validation).",
                    duration: RunSearchByAccessionNo.TestDuration,
                    coreApiSuccess: RunSearchByAccessionNo.IsCoreApiSuccess,
                    generalApiSuccess: RunSearchByAccessionNo.IsGeneralApiSuccess,
                    apiLogs: RunSearchByAccessionNo.ApiLogs,
                    UIValidationErrors: UIlValidationLogs,
                    isGeneralConditionSuccess: isGeneralConditionSuccess
                );

                workflowResult.StepResults.Add(RunSearchByAccessionNoResult);
                if (!RunSearchByAccessionNoResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Final duration aggregation
            workflowResult.TotalDuration = workflowResult.StepResults
                .Where(x => x.Duration.HasValue)
                .Select(x => x.Duration!.Value)
                .Aggregate(TimeSpan.Zero, (a, b) => a + b);

            return workflowResult;
        }






        //------------------------------------------✅Execution Layer-----------------------------------------
        public async Task Execute()
        {
            // ------------------- Metadata and Test Setup -------------------
            var feature = new FeatureModel();
            VariationModelForTestReport? meta = null;

            // Load all metadata from JSON
            var allMetadata = MetaDataLoader.GetAllMetaData();

            string targetProcess = "LaboratoryRequisition";
            string targetStage = "ViewRequisition";
            string targetVariation = "AdminViewRequisition";

            // Find the process, stage, and variation
            var processMeta = allMetadata
                .FirstOrDefault(p => p.Value.ProcessName.Equals(targetProcess, StringComparison.OrdinalIgnoreCase));
            var stage = processMeta.Value.Stages
                .FirstOrDefault(s => s.StageName.Equals(targetStage, StringComparison.OrdinalIgnoreCase));
            var variation = stage?.Variations
                .FirstOrDefault(v => v.VariationName.Equals(targetVariation, StringComparison.OrdinalIgnoreCase));

            if (variation == null)
                throw new Exception("Variation metadata not found for execution.");

            // ------------------- Build Variation Metadata -------------------
            meta = new VariationModelForTestReport
            {
                VariationName = variation.VariationName,
                VariationDescription = variation.VariationDescription,
                VariationSteps = variation.VariationSteps,
                ExpectedOutcome = variation.ExpectedOutcome,
                Priority = variation.Priority,
                Severity = variation.Severity,
                BugOrDefectStatus = variation.BugOrDefectStatus,
                ImagePathOrNote = variation.ImagePathOrNote,
                TestStatus = "Unknown",
                ProcessName = targetProcess
            };

            utilities.MapTestMetaData(feature, meta);

            // ------------------- Variable Declarations -------------------
            bool caseStatus;
            string? failureMessage = null;
            string? testData = null;
            string errorMessage = string.Empty;
            TimeSpan? testDuration = null;

            var TestCaseResponse = new TestCaseModel();

            // NEW FIELDS TO POPULATE
            bool? generalApiSuccess = null;
            bool? coreApiSuccess = null;
            string? apiLogs = null;
            bool? isMandatoryConditionSuccess = null;

            try
            {
                // ------------------- Test Execution -------------------
                var response = await RunVariation_AdminViewRequisitionTests(_page!);

                // Aggregate API results from workflow
                generalApiSuccess = response.StepResults.All(x => x.GeneralApiSuccess == true);
                coreApiSuccess = response.StepResults.All(x => x.CoreApiSuccess == true);
                apiLogs = JsonConvert.SerializeObject(response.StepResults.Select(x => x.ApiLogs));
                isMandatoryConditionSuccess = response.StepResults.All(x => x.IsGeneralConditionSuccess == true);

                // Assert overall workflow
                Assert.That(response.AllStepsSuccessful, Is.True,
                    $"Workflow failed at: {string.Join(", ", response.FailedStepNames)}");

                foreach (var step in response.StepResults)
                    Assert.That(step.IsSuccess, Is.True, $"{step.StepName} failed: {step.FailureMessage}");

                // Response details
                bool hasIssues = !response.AllStepsSuccessful;

                TestCaseResponse.TestDuration = response.TotalDuration;
                TestCaseResponse.CaseStatus = !hasIssues;

                caseStatus = TestCaseResponse.CaseStatus;
                failureMessage = TestCaseResponse.FailureMessage;
                testData = TestCaseResponse.TestData;
                testDuration = TestCaseResponse.TestDuration;

                feature.Status = caseStatus ? FeatureStatus.Pass : FeatureStatus.Fail;

                errorMessage = string.IsNullOrWhiteSpace(failureMessage)
                    ? "Test failed but no failure reason provided."
                    : failureMessage;
            }
            catch (TimeoutException)
            {
                feature.Status = FeatureStatus.Fail;
                errorMessage = "Timeout occurred during test execution.";
                Assert.Fail(errorMessage);
            }
            finally
            {
                string actualResult = feature.Status == FeatureStatus.Pass
                    ? "Working as expected"
                    : errorMessage;

                // ------------------- Generate Final Test Report -------------------
                var detailedReport = new DetailedTestReport
                {
                    VariationName = meta!.VariationName,
                    CaseExecutionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                    TestData = testData ?? string.Empty,
                    Description = meta.VariationDescription,
                    TestStepsToReproduce = meta.VariationSteps,
                    ExpectedOutcome = meta.ExpectedOutcome,
                    ActualResult = actualResult,
                    Status = feature.Status == FeatureStatus.Pass ? "Pass" : "Fail",
                    Priority = meta.Priority,
                    Severity = meta.Severity,
                    BugOrDefectStatus = meta.BugOrDefectStatus,
                    ImagePathOrNote = meta.ImagePathOrNote,
                    Duration = testDuration,

                    // ------------------- NEW FIELDS -------------------
                    ProcessName = meta.ProcessName,
                    GeneralApiSuccess = generalApiSuccess,
                    CoreApiSuccess = coreApiSuccess,
                    ApiLogs = apiLogs,
                    IsMandatoryConditionSuccess = isMandatoryConditionSuccess
                };

                GenerateTestResults.AddResultTestDetailedReport(detailedReport);
            }
        }
    }
}
