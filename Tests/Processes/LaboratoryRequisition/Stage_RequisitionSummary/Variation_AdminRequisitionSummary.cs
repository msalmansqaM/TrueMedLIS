using AutoMapper;
using Microsoft.Playwright;
using Newtonsoft.Json;
using RapidLEI.Utilities;
using TrueMedLIS.AppConfig.ConfigManager.ConfigLoader;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.RequestModel;
using TrueMedLIS.Tests.Reporting;
using TrueMedLIS.Tests.Shared.DataModel;
using TrueMedLIS.Tests.Shared.Enums;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.RequestModels.AdminEntry_RequestModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_RequisitionSummary.ResponseModel.AdminRequisitionSummary_ResponseModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.RequestModel.AdminReviewReq_RequestModel;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_ReviewRequisition.ResponseModel.ReviewRequisition_ResponseModel;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_RequisitionSummary
{
    public class Variation_AdminRequisitionSummary
    {
        private readonly IPage _page;
        private readonly VariationModel? _data;

        private static GlobalConfigSettingsModel? _settings;
        readonly Util utilities = new();
        readonly Dictionary<string, string>? pageUrls;
        readonly Dictionary<string, string>? loc;
        readonly Dictionary<string, string>? test;
        readonly Dictionary<string, string>? apiURLS;

        public Variation_AdminRequisitionSummary(IPage page, ClientConfigSettingsModel context)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));

            // context parameter is intentionally unused for this variation
            _ = context;

            var loader = new StageVariationDataLoader();
            loader.Initialize();

            _data = loader.GetVariation(
                processName: "LaboratoryRequisition",
                stageName: "RequisitionSummary",
                variationName: "AdminRequisitionSummary"
            ) ?? throw new Exception("Variation data not found.");

            _settings = GlobalConfigSettingsLoader.GetSettings();

            //Set values for fields
            pageUrls = _data!.PageUrls;
            loc = _data.Locators;
            test = _data.TestData;
            apiURLS = _data.APIUrls;

        }

        //-----------------------------------✅ User Journeys----------------------------------------------------------
        public async Task ReachOntoViewRequisitionPageJourney()
        {
            string ViewRequisitionPageLinkLocator = string.Empty;
            try
            {
                ViewRequisitionPageLinkLocator = $"{loc!["ViewRequisitionPageLink"]}";

                await _page.WaitForSelectorAsync(ViewRequisitionPageLinkLocator);
                await utilities.Click(ViewRequisitionPageLinkLocator, "ViewRequisitionPageLinkLocator", _page);
                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminRequisitionSummary - [ERROR] ReachOntoViewRequisitionPageJourney failed: {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }


















        //-----------------------------------✅ Sub Service Methods----------------------------------------------------------
        public async Task<ReachOntoViewRequisitionPage> RunReachOntoViewRequisitionPageJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null; // optional, null since only one API here
                bool isSuccessfulRedirectionToViewRequisitionPage = false;
                List<int> listOfResponseCodesOnPageLoadEvent = new();

                var currentUrl = _page.Url;

                // ✅ Check starting page
                if (currentUrl != pageUrls!["RequisitionSummaryPageURL"])
                    throw new Exception($"Variation_AdminReviewRequisition - RunReachOntoRequisitionSummaryPageJourneyTests -  Not on expected page: {pageUrls["RequisitionSummaryPageURL"]}.");

                // ✅ Define APIs to intercept (single core API)
                var requestURLs = new[]
                {
                    apiURLS!["TabsConfigurationAPI"],
                    apiURLS!["RequisitionRejectionV2_LookupAPI"],
                    apiURLS!["GetPrintersInfoAPI"],
                    apiURLS!["GetFacilitiesLookupAPI"],
                    apiURLS!["GetWorkFlowStatusLookupAPI"],
                    apiURLS!["GetRequisitionTypesLookupAPI"],
                    apiURLS!["ViewRequisitionAPI"],
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run journey
                await ReachOntoViewRequisitionPageJourney();

                // ✅ Wait for network + UI element
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunReachOntoViewRequisitionPageJourneyTests", _settings.BrowserSettings.DefaultTimeout, loc!["CreatRequisitionButton"], true);
                }
                catch
                {
                    stopwatch.Stop();
                    return new ReachOntoViewRequisitionPage
                    {
                        TestDuration = stopwatch.Elapsed,
                        IsSuccessfulRedirectionToViewRequisitionPage = false,
                        ListOfResponseCodesOnPageLoadEvent = null,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                        UIValidationErrors = new List<string>(),
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(listOfResponseCodesOnPageLoadEvent, requestURLs, responseTasks);

                    // Log API responses (for reporting)
                    apiLogs = requestURLs.Zip(listOfResponseCodesOnPageLoadEvent, (url, code) => new { url, code }).ToList();
                }

                // ✅ Validate core API (first and only API)
                isCoreApiSuccess = listOfResponseCodesOnPageLoadEvent.Count > 0 && listOfResponseCodesOnPageLoadEvent[0] == 200;

                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnPageLoadEvent
                    .Take(listOfResponseCodesOnPageLoadEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);

                // ✅ Validate UI Redirection Success
                await _page.WaitForURLAsync($"{pageUrls["ViewReqPageURL"]}**", new PageWaitForURLOptions { Timeout = _settings.BrowserSettings.DefaultTimeout });

                currentUrl = _page.Url;

                if (currentUrl.Contains($"{pageUrls["ViewReqPageURL"]}"))
                {
                    await _page.Locator(loc["CreatRequisitionButton"]).WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout,
                        State = WaitForSelectorState.Visible
                    });

                    isSuccessfulRedirectionToViewRequisitionPage = true;
                }
                else
                {
                    throw new Exception($" Variation_AdminRequisitionSummary - RunReachOntoViewRequisitionPageJourneyTests - Failed to navigate to ViewReqPage. Expected: {pageUrls["ViewReqPageURL"]}");
                }

                // ✅----------------------Validate the Requisition Summary Page Data With Req form data--------------------------

                // ✅ Initialize UI validation errors
                var uiValidationErrors = new List<string>();


                // ✅ Return final result
                return new ReachOntoViewRequisitionPage
                {
                    ListOfResponseCodesOnPageLoadEvent = listOfResponseCodesOnPageLoadEvent,
                    TestDuration = testDuration,
                    IsSuccessfulRedirectionToViewRequisitionPage = isSuccessfulRedirectionToViewRequisitionPage,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess, // remains null for single API
                    ApiLogs = apiLogs,
                    UIValidationErrors = uiValidationErrors,
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in Variation_AdminRequisitionSummary - RunReachOntoRequisitionSummaryPageJourneyTests -: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }




































        //-----------------------------------✅ Orchestration Service For Workflow----------------------------------------------------------
        public async Task<Variation_BaseDataModel> RunVariation_AdminEntryTests(IPage page, int? startsWithMethod = null, int? jumpToMethod = null)      //If null then will execute sequentially
        {
            var workflowResult = new Variation_BaseDataModel();

            //--------------------------------------------------------------------------

            // ✅ Step 1 : ReachOntoViewPatientDemographicListPage
            if (utilities.ShouldRunStep(7, startsWithMethod, jumpToMethod))
            {
                var ReachOntoViewRequisitionPage = await RunReachOntoViewRequisitionPageJourneyTests();

                // ✅---------------- Now initialize these so that we can consume within next steps------------------

                // ✅ Core conditions (must-have)
                bool isCoreConditionsSuccess = ReachOntoViewRequisitionPage.IsSuccessfulRedirectionToViewRequisitionPage &&
                                                ReachOntoViewRequisitionPage.IsCoreApiSuccess.GetValueOrDefault();

                // ✅ General/optional conditions (not mandatory)
                bool isGeneralConditionSuccess = false;

                // ✅ General/optional field-level validation logs
                var UIlValidationLogs = ReachOntoViewRequisitionPage.UIValidationErrors;

                // ✅ Determine overall step success (core required, general optional)
                bool isMandatoryConditionSuccess = isCoreConditionsSuccess;

                var ReachOntoViewRequisitionPageResult = utilities.ValidateStep(
                    stepName: "ReachOntoViewRequisitionPage",
                    isMandatoryConditionSuccess: isMandatoryConditionSuccess,
                    responseCodes: ReachOntoViewRequisitionPage.ListOfResponseCodesOnPageLoadEvent,
                    failureMessageIfUnsuccessful: "RunReachOntoViewRequisitionPageJourneyTests journey failed (UI or API validation).",
                    duration: ReachOntoViewRequisitionPage.TestDuration,
                    coreApiSuccess: ReachOntoViewRequisitionPage.IsCoreApiSuccess,
                    generalApiSuccess: ReachOntoViewRequisitionPage.IsGeneralApiSuccess,
                    apiLogs: ReachOntoViewRequisitionPage.ApiLogs,
                    UIValidationErrors: UIlValidationLogs,
                    isGeneralConditionSuccess: isGeneralConditionSuccess
                );

                workflowResult.StepResults.Add(ReachOntoViewRequisitionPageResult);
                if (!ReachOntoViewRequisitionPageResult.IsSuccess)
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
            string targetStage = "RequisitionSummary";
            string targetVariation = "AdminRequisitionSummary";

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
