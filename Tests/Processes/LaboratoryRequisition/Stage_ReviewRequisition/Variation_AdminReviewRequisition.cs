using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Playwright;
using Newtonsoft.Json;
using RapidLEI.Utilities;
using TrueMedLIS.AppConfig.ConfigManager.ConfigLoader;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.RequestModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.ResponseModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.RequestModel;
using TrueMedLIS.Tests.Reporting;
using TrueMedLIS.Tests.Shared.DataModel;
using TrueMedLIS.Tests.Shared.Enums;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.RequestModels.AdminEntry_RequestModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.RequestModel.AdminReviewReq_RequestModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.ResponseModel.ReviewRequisition_ResponseModel;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition
{
    public class Variation_AdminReviewRequisition
    {
        private readonly IPage _page;
        private readonly VariationModel? _data;

        private static GlobalConfigSettingsModel? _settings;
        readonly Util utilities = new();
        readonly Dictionary<string, string>? pageUrls;
        readonly Dictionary<string, string>? loc;
        readonly Dictionary<string, string>? test;
        readonly Dictionary<string, string>? apiURLS;
        PatientDetailsRequestModel_ViewPatientDemoGraphicPage ReqPagePatientDetails;



        //---------------------✅ Constructor to initilizae values for the fields--------------------------------
        public Variation_AdminReviewRequisition(IPage page, ClientConfigSettingsModel context)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));

            // context parameter is intentionally unused for this variation
            _ = context;

            var loader = new StageVariationDataLoader();
            loader.Initialize();

            _data = loader.GetVariation(
                processName: "LaboratoryRequisition",
                stageName: "ReviewRequisition",
                variationName: "AdminReviewRequisition"
            ) ?? throw new Exception("Variation data not found.");

            _settings = GlobalConfigSettingsLoader.GetSettings();

            //Set values for fields
            pageUrls = _data!.PageUrls;
            loc = _data.Locators;
            test = _data.TestData;
            apiURLS = _data.APIUrls;

            ReqPagePatientDetails = AdminEntry_RequestModel.PatientDetailsRequest
                ?? throw new Exception("PatientDetailsRequest was not populated before ReviewRequisition stage.");
        }




        //-----------------------------------✅ User Journeys----------------------------------------------------------
        public async Task ReachOntoRequisitionSummaryPageJourney()
        {
            string SaveButtonLocator = string.Empty;
            try
            {
                SaveButtonLocator = $"{loc!["SaveButton"]}";
                await _page!.WaitForSelectorAsync(SaveButtonLocator);
                await utilities.Click(SaveButtonLocator, "SaveButton", _page);
                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminReviewRequisition - [ERROR] ReachOntoRequisitionSummaryPageJourney failed: {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

      
















        //-----------------------------------✅ Sub Service Methods----------------------------------------------------------
        public async Task<ReachOntoRequisitionSummaryPage> RunReachOntoRequisitionSummaryPageJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnSaveReviewReqEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null; // optional, null since only one API here
                bool isSuccessfulRedirectionToRequisitionSummaryPage = false;
                bool isSuccessfulReqDataMatchWithReqSummaryFormData = false;

                var currentUrl = _page.Url;

                // ✅ Check starting page
                if (currentUrl != pageUrls!["RequisitionPageURL"])
                    throw new Exception($"Variation_AdminReviewRequisition - RunReachOntoRequisitionSummaryPageJourneyTests -  Not on expected page: {pageUrls["RequisitionPageURL"]}.");

                // ✅ Define APIs to intercept (single core API)
                var requestURLs = new[]
                {
                    apiURLS!["SubmitRequisitionAPI"],
                    apiURLS!["GetDefaultPrinterAPI"],
                    apiURLS!["GetPrintersInfoAPI"]
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run journey
                await ReachOntoRequisitionSummaryPageJourney();

                // ✅ Wait for network + UI element
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunReachOntoRequisitionSummaryPageJourneyTests", _settings.BrowserSettings.DefaultTimeout, loc!["ReqSubmissionSuccessLoc"], true);
                }
                catch
                {
                    stopwatch.Stop();
                    return new ReachOntoRequisitionSummaryPage
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnSaveReviewReqEvent = listOfResponseCodesOnSaveReviewReqEvent,
                        IsSuccessfulRedirectionToRequisitionSummaryPage = false,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                        IsSuccessfulReqDataMatchWithReqSummaryFormData = false,
                        UIValidationErrors = new List<string>(),

                        ReqSummaryDetailsResponse = new ReqSummaryDetailsResponseModel
                        {
                            OrderNo = null,
                            AccessionNo = null,
                        }
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(listOfResponseCodesOnSaveReviewReqEvent, requestURLs, responseTasks);

                    // Log API responses (for reporting)
                    apiLogs = requestURLs.Zip(listOfResponseCodesOnSaveReviewReqEvent, (url, code) => new { url, code }).ToList();
                }

                // ✅ Validate core API (first and only API)
                isCoreApiSuccess = listOfResponseCodesOnSaveReviewReqEvent.Count > 0 && listOfResponseCodesOnSaveReviewReqEvent[0] == 200;

                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnSaveReviewReqEvent
                    .Take(listOfResponseCodesOnSaveReviewReqEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);

                // ✅ Validate UI Redirection Success
                await _page.WaitForURLAsync($"{pageUrls["RequisitionSummaryPageURL"]}**", new PageWaitForURLOptions { Timeout = _settings.BrowserSettings.DefaultTimeout });

                currentUrl = _page.Url;

                if (currentUrl.Contains($"{pageUrls["RequisitionSummaryPageURL"]}"))
                {
                    await _page.Locator(loc["ReqSubmissionSuccessLoc"]).WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout,
                        State = WaitForSelectorState.Visible
                    });

                    isSuccessfulRedirectionToRequisitionSummaryPage = true;
                }
                else
                {
                    throw new Exception($" Variation_AdminReviewRequisition - RunReachOntoRequisitionSummaryPageJourneyTests - Failed to navigate to RequisitionSummaryPage. Expected: {pageUrls["RequisitionSummaryPageURL"]}");
                }

                // ✅----------------------Validate the Requisition Summary Page Data With Req form data--------------------------

                // ✅ Initialize UI validation errors
                var uiValidationErrors = new List<string>();

                // ✅ Grab the Req Info From Review Requisition Form
                string ReqSummary_FirstNameFieldLoc = $"{loc!["ReqSummary_FirstNameFieldLoc"]}";
                var actualReqSummary_FirstNameFieldLoc = await _page.Locator(ReqSummary_FirstNameFieldLoc).GetAttributeAsync("value");

                string ReqSummary_LastNameFieldLoc = $"{loc!["ReqSummary_LastNameFieldLoc"]}";
                var actualReqSummary_LastNameFieldLoc = await _page.Locator(ReqSummary_LastNameFieldLoc).GetAttributeAsync("value");

                string ReqSummary_PatientDOBFieldLoc = $"{loc!["ReqSummary_PatientDOBFieldLoc"]}";
                var actualReqSummary_PatientDOBFieldLoc = await _page.Locator(ReqSummary_PatientDOBFieldLoc).GetAttributeAsync("value");

                string ReqSummary_OrderNoFieldLoc = $"{loc!["ReqSummary_OrderNoFieldLoc"]}";
                var actualReqSummary_OrderNoFieldLoc = await _page.Locator(ReqSummary_OrderNoFieldLoc).GetAttributeAsync("value");
                if (string.IsNullOrEmpty(actualReqSummary_OrderNoFieldLoc))
                {
                    uiValidationErrors.Add("Variation_AdminReviewRequisition - RunReachOntoRequisitionSummaryPageJourneyTests - Field 'Order Number' is empty or not populated on the page.");
                }

                string ReqSummary_AccessionNoFieldLoc = $"{loc!["ReqSummary_AccessionNoFieldLoc"]}";
                var actualReqSummary_AccessionNoFieldLoc = await _page.Locator(ReqSummary_AccessionNoFieldLoc).GetAttributeAsync("value");
                if (string.IsNullOrEmpty(actualReqSummary_AccessionNoFieldLoc))
                {
                    uiValidationErrors.Add("Variation_AdminReviewRequisition - RunReachOntoRequisitionSummaryPageJourneyTests - Field 'Accession Number' is empty or not populated on the page.");
                }

                // Read the static request model
                var patient = ReqPagePatientDetails;
                // Defensive check
                if (patient == null)
                {
                    uiValidationErrors.Add("Variation_AdminReviewRequisition - RunReachOntoRequisitionSummaryPageJourneyTests - PatientDetailsRequest has not been initialized.");
                }

                // Now use it in your validations
                utilities.ValidateField("FirstName", patient!.FirstName, actualReqSummary_FirstNameFieldLoc, uiValidationErrors);
                utilities.ValidateField("LastName", patient.LastName, actualReqSummary_LastNameFieldLoc, uiValidationErrors);

                string? expectedDOB = patient.DOB?.Replace("-", "/");

                utilities.ValidateField("PatientDOB", expectedDOB, actualReqSummary_PatientDOBFieldLoc, uiValidationErrors);


                isSuccessfulReqDataMatchWithReqSummaryFormData = uiValidationErrors.Count == 0;


                // ✅ Return final result
                return new ReachOntoRequisitionSummaryPage
                {
                    ListOfResponseCodesOnSaveReviewReqEvent = listOfResponseCodesOnSaveReviewReqEvent,
                    TestDuration = testDuration,
                    IsSuccessfulRedirectionToRequisitionSummaryPage = isSuccessfulRedirectionToRequisitionSummaryPage,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess, // remains null for single API
                    ApiLogs = apiLogs,
                    IsSuccessfulReqDataMatchWithReqSummaryFormData = isSuccessfulReqDataMatchWithReqSummaryFormData,
                    UIValidationErrors = uiValidationErrors,

                    ReqSummaryDetailsResponse = new ReqSummaryDetailsResponseModel
                    {
                        OrderNo = actualReqSummary_OrderNoFieldLoc,
                        AccessionNo = actualReqSummary_AccessionNoFieldLoc
                    }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in Variation_AdminReviewRequisition - RunReachOntoRequisitionSummaryPageJourneyTests -: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }
      



































        //-----------------------------------✅ Orchestration Service For Workflow----------------------------------------------------------
        public async Task<Variation_BaseDataModel> RunVariation_AdminEntryTests(IPage page, int? startsWithMethod = null, int? jumpToMethod = null)      //If null then will execute sequentially
        {
            var workflowResult = new Variation_BaseDataModel();

            //--------------------------------------------------------------------------

            RequisitionSummaryDetailsRequestModel_RequisitionSummaryPage requisitionSummaryDetailsRequestModel_RequisitionSummaryPage = new();      //You can consume this RequestModel elsewhere in next steps

            // ✅ Step 1 : ReachOntoViewPatientDemographicListPage
            if (utilities.ShouldRunStep(7, startsWithMethod, jumpToMethod))
            {
                var ReachOntoRequisitionSummaryPage = await RunReachOntoRequisitionSummaryPageJourneyTests();

                // ✅---------------- Now initialize these so that we can consume within next steps------------------

                // ✅ Creating a mapper so that we can map the request model with the response model instead of mapping each property individually
                // ✅ This sets up AutoMapper to map Both Models ReqSummaryDetailsResponseModel → RequisitionSummaryDetailsRequestModel_RequisitionSummaryPage.
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<ReqSummaryDetailsResponseModel, RequisitionSummaryDetailsRequestModel_RequisitionSummaryPage>();
                });

                var mapper = config.CreateMapper();

                //Here each key from response model map to each key of request model
                requisitionSummaryDetailsRequestModel_RequisitionSummaryPage = mapper.Map<RequisitionSummaryDetailsRequestModel_RequisitionSummaryPage>(
                    ReachOntoRequisitionSummaryPage.ReqSummaryDetailsResponse!
                );

                // ✅ ADD THIS LINE — assign it to the static property
                AdminReviewReq_RequestModel.RequisitionSummaryDetailsRequest = requisitionSummaryDetailsRequestModel_RequisitionSummaryPage;

                // ✅ Core conditions (must-have)
                bool isCoreConditionsSuccess = ReachOntoRequisitionSummaryPage.IsSuccessfulRedirectionToRequisitionSummaryPage &&
                                                ReachOntoRequisitionSummaryPage.IsCoreApiSuccess.GetValueOrDefault();

                // ✅ General/optional conditions (not mandatory)
                bool isGeneralConditionSuccess = ReachOntoRequisitionSummaryPage.IsSuccessfulReqDataMatchWithReqSummaryFormData;

                // ✅ General/optional field-level validation logs
                var UIlValidationLogs = ReachOntoRequisitionSummaryPage.UIValidationErrors;

                // ✅ Determine overall step success (core required, general optional)
                bool isMandatoryConditionSuccess = isCoreConditionsSuccess;

                var ReachOntoRequisitionSummaryPageResult = utilities.ValidateStep(
                    stepName: "ReachOntoRequisitionSummaryPage",
                    isMandatoryConditionSuccess: isMandatoryConditionSuccess,
                    responseCodes: ReachOntoRequisitionSummaryPage.ListOfResponseCodesOnSaveReviewReqEvent,
                    failureMessageIfUnsuccessful: "RunReachOntoRequisitionSummaryPageResult journey failed (UI or API validation).",
                    duration: ReachOntoRequisitionSummaryPage.TestDuration,
                    coreApiSuccess: ReachOntoRequisitionSummaryPage.IsCoreApiSuccess,
                    generalApiSuccess: ReachOntoRequisitionSummaryPage.IsGeneralApiSuccess,
                    apiLogs: ReachOntoRequisitionSummaryPage.ApiLogs,
                    UIValidationErrors: UIlValidationLogs,
                    isGeneralConditionSuccess: isGeneralConditionSuccess
                );

                workflowResult.StepResults.Add(ReachOntoRequisitionSummaryPageResult);
                if (!ReachOntoRequisitionSummaryPageResult.IsSuccess)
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
            string targetStage = "ReviewRequisition";
            string targetVariation = "AdminReviewRequisition";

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
                var response = await RunVariation_AdminEntryTests(_page!);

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
