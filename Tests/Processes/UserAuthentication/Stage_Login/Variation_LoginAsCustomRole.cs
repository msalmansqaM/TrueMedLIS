using Microsoft.Playwright;
using Newtonsoft.Json;
using NUnit.Framework.Internal;
using RapidLEI.Utilities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using TrueMedLIS.AppConfig.ConfigManager.ConfigLoader;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.ResponseModels;
using TrueMedLIS.Tests.Reporting;
using TrueMedLIS.Tests.Shared.DataModel;
using TrueMedLIS.Tests.Shared.Enums;
using static TrueMedLIS.Tests.Processes.UserAuthentication.Stage_Login.ResponseModel.LoginAsCustomRole_ResponseModel;
using static TrueMedLIS.Tests.Shared.DataModel.LoginHelper_DataModel;

namespace TrueMedLIS.Tests.Processes.UserAuthentication.Stage_Login
{
    public class Variation_LoginAsCustomRole
    {
        private readonly IPage _page;
        private static GlobalConfigSettingsModel? _settings;
        private readonly Util utilities = new();
        private readonly LoginPageWrapper _data;
        private readonly LoginPageUrls pageUrls;
        private readonly LoginPageLocators loc;
        private readonly LoginPageAPIUrls apiURLS;

        //--------------------- Constructor --------------------------------
        public Variation_LoginAsCustomRole(IPage page)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));
            _data = LoginHelperResourcesLoader.GetLoginPageData()
                    ?? throw new Exception("Login page JSON not loaded.");
            _settings = GlobalConfigSettingsLoader.GetSettings()
                        ?? throw new Exception("Global settings not loaded.");

            pageUrls = _data.PageUrls;
            loc = _data.Locators;
            apiURLS = _data.APIUrls;
        }

        //--------------------- User Journey --------------------------------
        public async Task ReachOntoLoginPageJourney()
        {
            try
            {
                // Navigate to login page
                await _page.GotoAsync(pageUrls.LoginPage, new PageGotoOptions
                {
                    Timeout = 90000,
                    WaitUntil = WaitUntilState.Load
                });

                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - [ERROR] ReachOntoLoginPageJourney failed: {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task LoginAsCustomRoleAsync(ClientConfigSettingsModel clientConfig, string roleName, string userType)
        {
            var role = clientConfig.Roles
                .FirstOrDefault(r => r.RoleName.Equals(roleName, StringComparison.OrdinalIgnoreCase));
            var user = role?.UserTypes
                .FirstOrDefault(u => u.TypeName.Equals(userType, StringComparison.OrdinalIgnoreCase));

            if (user == null)
                throw new Exception($"User not found for role '{roleName}' and user type '{userType}'.");

            // ✅ Wait until the Login page is fully loaded and username field is visible
            await _page.WaitForSelectorAsync(loc.Username, new PageWaitForSelectorOptions
            {
                State = WaitForSelectorState.Visible,
                Timeout = _settings!.BrowserSettings.DefaultTimeout
            });

            // ✅ Fill credentials
            await _page.FillAsync(loc.Username, user.Username);
            await _page.FillAsync(loc.Password, user.Password);

            // ✅ Click Sign In
            await _page.ClickAsync(loc.SignInButton);

            // ✅ Wait for post-login network idle
            await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);
        }





        //--------------------- Core Login Journey with API Validation ------------------
        public async Task<ReachOntoLoginPage> RunReachOntoLoginPageJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnRedirectionEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null; // optional, null since only one API here
                bool isSuccessfulRedirectionToLoginPage = false;

                // ✅ Define APIs to intercept (single core API)
                var requestURLs = new[]
                {
                    apiURLS!.GetLogoV2API
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run journey
                await ReachOntoLoginPageJourney();

                // ✅ Wait for network + UI element
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunReachOntoLoginPageJourneyTests", _settings.BrowserSettings.DefaultTimeout, loc!.Username, true);
                }
                catch
                {
                    stopwatch.Stop();
                    return new ReachOntoLoginPage
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnRedirectionEvent = listOfResponseCodesOnRedirectionEvent,
                        IsSuccessfulRedirectionToLoginPage = false,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(listOfResponseCodesOnRedirectionEvent, requestURLs, responseTasks);

                    // Log API responses (for reporting)
                    apiLogs = requestURLs.Zip(listOfResponseCodesOnRedirectionEvent, (url, code) => new { url, code }).ToList();
                }

                // ✅ Validate core API (first and only API)
                isCoreApiSuccess = listOfResponseCodesOnRedirectionEvent.Count > 0 && listOfResponseCodesOnRedirectionEvent[0] == 200;

                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnRedirectionEvent
                    .Take(listOfResponseCodesOnRedirectionEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);

                // ✅ Validate UI Redirection Success
                await _page.WaitForURLAsync($"{pageUrls.LoginPage}**", new PageWaitForURLOptions { Timeout = _settings.BrowserSettings.DefaultTimeout });

                var currentUrl = _page.Url;

                // ✅ Check starting page
                if (currentUrl != pageUrls.LoginPage)
                    throw new Exception($"Not on expected page: {pageUrls.LoginPage}.");

                currentUrl = _page.Url;

                if (currentUrl.Contains($"{pageUrls.LoginPage}"))
                {
                    await _page.Locator(loc.Username).WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout,
                        State = WaitForSelectorState.Visible
                    });

                    isSuccessfulRedirectionToLoginPage = true;
                }
                else
                {
                    throw new Exception($"Failed to navigate to LoginPage. Expected: {pageUrls.LoginPage}");
                }

                // ✅ Return final result
                return new ReachOntoLoginPage
                {
                    ListOfResponseCodesOnRedirectionEvent = listOfResponseCodesOnRedirectionEvent,
                    TestDuration = testDuration,
                    IsSuccessfulRedirectionToLoginPage = isSuccessfulRedirectionToLoginPage,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess, // remains null for single API
                    ApiLogs = apiLogs
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in RunReachOntoLoginPageJourneyTests: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }

        public async Task<LoginAsCustomRoleAsync> RunLoginAsCustomRoleAsyncJourneyTests(ClientConfigSettingsModel clientConfig, string loginRole, string loginUserType)
        {
            var result = new LoginAsCustomRoleAsync
            {
                ListOfResponseCodesOnLoginEvent = new List<int>()
            };

            try
            {
                _page.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                var currentUrl = _page.Url;

                if (currentUrl != pageUrls.LoginPage)
                    throw new Exception($"Not on expected page: {pageUrls.LoginPage}.");

                // Define APIs
                var requestURLs = new[]
                {
                    apiURLS.TokenAPI,
                    apiURLS.GetUserFavouriteMenuAPI 
                };

                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                var stopwatch = utilities.StartStopwatch();

                // Execute login
                await LoginAsCustomRoleAsync(clientConfig, loginRole, loginUserType);

                // Wait for network idle or dashboard
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunLoginAsCustomRoleAsyncJourneyTests",
                        _settings.BrowserSettings.DefaultTimeout, loc.MyFavoriteMenuHeaderText, true);
                }
                catch
                {
                    stopwatch.Stop();
                    result.TestDuration = stopwatch.Elapsed;
                    result.IsSuccessfulRedirectionToAfterLogin = false;
                    return result;
                }

                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    result.TestDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(result.ListOfResponseCodesOnLoginEvent!, requestURLs, responseTasks);

                    result.ApiLogs = requestURLs.Zip(result.ListOfResponseCodesOnLoginEvent!, (url, code) => new { url, code }).ToList();
                }

                // Validate core API
                result.IsCoreApiSuccess = result.ListOfResponseCodesOnLoginEvent!.Count > 0 && result.ListOfResponseCodesOnLoginEvent[0] == 200;

                // Optional/general APIs
                var optionalApis = result.ListOfResponseCodesOnLoginEvent.Take(result.ListOfResponseCodesOnLoginEvent.Count - 1);
                result.IsGeneralApiSuccess = optionalApis.Any() ? optionalApis.All(code => code == 200) : null;

                // Validate UI redirection
                await _page.WaitForURLAsync($"{pageUrls.MyFavoritesPage}", new PageWaitForURLOptions { Timeout = _settings.BrowserSettings.DefaultTimeout });
                currentUrl = _page.Url;

                if (currentUrl.Contains($"{pageUrls.MyFavoritesPage}"))
                {
                    await _page.Locator(loc.MyFavoriteMenuHeaderText).WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout,
                        State = WaitForSelectorState.Visible
                    });
                    result.IsSuccessfulRedirectionToAfterLogin = true;
                }

                result.TestDuration ??= stopwatch.Elapsed;

                return result;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_LoginAsCustomRole - RunLoginAsCustomRoleAsyncJourneyTests - [ERROR] {ex.GetType().Name} - {ex.Message}");
                return result;
            }
        }




        //--------------------- Orchestration Workflow ------------------
        public async Task<Variation_BaseDataModel> RunVariation_LoginTests(IPage page, ClientConfigSettingsModel clientConfig, string loginRole, string loginUserType, int? startsWithMethod = null, int? jumpToMethod = null)
        {
            var workflowResult = new Variation_BaseDataModel();

            // ✅ Step No 1 ReachOntoLoginPageJourney
            if (utilities.ShouldRunStep(1, startsWithMethod, jumpToMethod))
            {
                var ReachOntoLoginPage = await RunReachOntoLoginPageJourneyTests();

                bool isCoreConditionsSuccess = ReachOntoLoginPage.IsSuccessfulRedirectionToLoginPage && ReachOntoLoginPage.IsCoreApiSuccess.GetValueOrDefault();

                var stepResult = utilities.ValidateStep(
                    stepName: "ReachOntoLoginPage",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: ReachOntoLoginPage.ListOfResponseCodesOnRedirectionEvent,
                    failureMessageIfUnsuccessful: "LoginAsCustomRoleAsync journey failed (UI or API validation).",
                    duration: ReachOntoLoginPage.TestDuration,
                    coreApiSuccess: ReachOntoLoginPage.IsCoreApiSuccess,
                    generalApiSuccess: ReachOntoLoginPage.IsGeneralApiSuccess,
                    apiLogs: ReachOntoLoginPage.ApiLogs
                );

                workflowResult.StepResults.Add(stepResult);

                if (!stepResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            // ✅ Step No 2 Perform Login Operation
            if (utilities.ShouldRunStep(1, startsWithMethod, jumpToMethod))
            {
                var loginResult = await RunLoginAsCustomRoleAsyncJourneyTests(clientConfig, loginRole, loginUserType);

                bool isCoreConditionsSuccess = loginResult.IsSuccessfulRedirectionToAfterLogin && loginResult.IsCoreApiSuccess.GetValueOrDefault();

                var stepResult = utilities.ValidateStep(
                    stepName: "LoginAsCustomRoleAsync",
                    isMandatoryConditionSuccess : isCoreConditionsSuccess,
                    responseCodes: loginResult.ListOfResponseCodesOnLoginEvent,
                    failureMessageIfUnsuccessful: "LoginAsCustomRoleAsync journey failed (UI or API validation).",
                    duration: loginResult.TestDuration,
                    coreApiSuccess: loginResult.IsCoreApiSuccess,
                    generalApiSuccess: loginResult.IsGeneralApiSuccess,
                    apiLogs: loginResult.ApiLogs
                );

                workflowResult.StepResults.Add(stepResult);

                if (!stepResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            workflowResult.TotalDuration = workflowResult.StepResults
                .Where(x => x.Duration.HasValue)
                .Select(x => x.Duration!.Value)
                .Aggregate(TimeSpan.Zero, (a, b) => a + b);

            return workflowResult;
        }




        //--------------------- Execution Layer ------------------
        public async Task ExecuteLoginAsCustomRoleAsync(ClientConfigSettingsModel clientConfig, string loginRole, string loginUserType)
        {
            // ------------------- Metadata and Test Setup -------------------
            var feature = new FeatureModel();
            VariationModelForTestReport? meta = null;

            var loginMetaLoader = new LoginMetaDatLoader();
            loginMetaLoader.Initialize();
            var loginMetaData = loginMetaLoader.GetLoginMetaData();

            string targetProcess = "UserAuthentication";
            string targetStage = "Login";
            string targetVariation = "LoginAsCustomRole";

            var processMeta = loginMetaData.Processes?.FirstOrDefault(p =>
                string.Equals(p.ProcessName, targetProcess, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Process '{targetProcess}' not found.");

            var stage = processMeta.Stages?.FirstOrDefault(s =>
                string.Equals(s.StageName, targetStage, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Stage '{targetStage}' not found.");

            var variation = stage.Variations?.FirstOrDefault(v =>
                string.Equals(v.VariationName, targetVariation, StringComparison.OrdinalIgnoreCase))
                ?? throw new Exception($"Variation '{targetVariation}' not found.");

            meta = new VariationModelForTestReport
            {
                VariationName = variation.VariationName!,
                VariationDescription = variation.VariationDescription!,
                VariationSteps = variation.VariationSteps!,
                ExpectedOutcome = variation.ExpectedOutcome!,
                Priority = variation.Priority!,
                Severity = variation.Severity!,
                BugOrDefectStatus = variation.BugOrDefectStatus!,
                ImagePathOrNote = variation.ImagePathOrNote!,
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

            var testCaseResponse = new TestCaseModel();

            // NEW FIELDS TO POPULATE
            bool? generalApiSuccess = null;
            bool? coreApiSuccess = null;
            string? apiLogs = null;
            bool? isMandatoryConditionSuccess = null;

            try
            {
                // ------------------- Test Execution -------------------
                var response = await RunVariation_LoginTests(_page!, clientConfig, loginRole, loginUserType);

                // Aggregate API results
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
                testCaseResponse.TestDuration = response.TotalDuration;
                testCaseResponse.CaseStatus = !hasIssues;

                caseStatus = testCaseResponse.CaseStatus;
                failureMessage = testCaseResponse.FailureMessage;
                testData = testCaseResponse.TestData;
                testDuration = testCaseResponse.TestDuration;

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
