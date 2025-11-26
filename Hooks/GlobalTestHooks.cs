using Microsoft.Extensions.Configuration;
using Microsoft.Playwright;
using NUnit.Framework.Internal;
using RapidLEI.AppConfig;
using RapidLEI.Utilities;
using TrueMedLIS.AppConfig.ConfigManager.ConfigLoader;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Reporting;
using TrueMedLIS.Tests.Shared.DataModel;
using static TrueMedLIS.Tests.Shared.DataModel.LoginHelper_DataModel;

[SetUpFixture]
public class GlobalTestHooks
{
    private readonly Util utilities = new();
    private static GlobalConfigSettingsModel? _globalSettings;

    private static ClientConfigSettingsLoader _clientConfigLoader = null!;
    private static IReadOnlyDictionary<string, ClientConfigSettingsModel>? _allClientConfigs;

    private static ProcessMappingLoader _processMappingLoader = null!;
    private static IReadOnlyDictionary<string, ProcessMappingModel>? _allProcessMappings;

    private StageVariationDataLoader _stageVariationLoader;
    private IReadOnlyList<StageVariationDataModel> _allStageVariations;

    private static MetaDataLoader _metaDataLoader = null!;
    private static IReadOnlyDictionary<string, MetaDataModel>? _allClientMetaData;

    private static LoginPageWrapper _loginPageData = null!;

    private static LoginMetaDatLoader _loginMetaDatLoader = null!;
    private LoginMetaDataModel _loginMetaData;

    private static GlobalConfigSettingsModel? _settings;


    //---------------------✅ Constructor to initilizae values for the fields--------------------------------
    public GlobalTestHooks()
    {
        _settings = GlobalConfigSettingsLoader.GetSettings();
    }

    private static void InitializeBrowser() //Helper
    {
        try
        {
            Setup.SetupMethod().GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Browser setup failed: {ex.Message}");
            throw;
        }
    }

    [OneTimeSetUp]
    public void InitializeTestConfiguration()
    {
        // Load global framework settings
        _globalSettings = GlobalConfigSettingsLoader.GetSettings();

        // Load all client configuration files
        _clientConfigLoader = new ClientConfigSettingsLoader();
        _clientConfigLoader.Initialize();
        _allClientConfigs = _clientConfigLoader.GetAllClientConfigs();

        // Load all process/workflow JSON files
        _processMappingLoader = new ProcessMappingLoader();
        _processMappingLoader.Initialize();
        _allProcessMappings = _processMappingLoader.GetAllProcessMappings();


        // ✅ Load all stage variation JSON files
        _stageVariationLoader = new StageVariationDataLoader();
        _stageVariationLoader.Initialize();
        _allStageVariations = _stageVariationLoader.GetAllVariations();

        // Load all client metadata JSON files
        _metaDataLoader = new MetaDataLoader();
        _metaDataLoader.Initialize();
        _allClientMetaData = MetaDataLoader.GetAllMetaData();

        // Load Login metadata JSON files
        _loginMetaDatLoader = new LoginMetaDatLoader();
        _loginMetaDatLoader.Initialize();
        _loginMetaData = _loginMetaDatLoader.GetLoginMetaData();

        // ✅ Initialize LoginPage JSON once
        LoginHelperResourcesLoader.Initialize();
        _loginPageData = LoginHelperResourcesLoader.GetLoginPageData();

        // Initialize browser once globally
        InitializeBrowser();
    }

    [OneTimeTearDown]
    public static async Task GlobalTeardown()
    {
        Console.WriteLine("🧹 Starting global teardown...");

        try
        {
            // ✅ Close the browser
            if (Setup.Browser != null)
            {
                await Setup.Browser.CloseAsync();
                Setup.Browser = null;
                Console.WriteLine("🧭 Browser closed successfully.");
            }

            // Confirm global settings exist
            if (_globalSettings == null)
            {
                Console.WriteLine("⚠️ Global settings not found. Skipping report generation.");
                return;
            }

            // Prepare paths for report
            string baseDirectory = AppDomain.CurrentDomain.BaseDirectory;
            string projectRoot = Path.GetFullPath(Path.Combine(baseDirectory, @"..\..\.."));
            string reportFileName = "TestReport.xlsx";

            // Combine project root with the ReportsPath from settings
            string detailedReportPath = Path.Combine(projectRoot, _settings!.Reporting.ReportsPath, reportFileName);

            // Ensure the folder exists
            Directory.CreateDirectory(Path.GetDirectoryName(detailedReportPath)!);

            // Delete existing report if it exists
            if (File.Exists(detailedReportPath))
            {
                Console.WriteLine("🗑 Deleting existing report...");
                File.Delete(detailedReportPath);
            }

            Console.WriteLine($"📄 Report Path: {detailedReportPath}");

            // ✅ Generate Reports
            Console.WriteLine("📊 Generating test results...");

            var reportGenerator = new GenerateTestResults(detailedReportPath);
            List<DetailedTestReport> detailedResults = GenerateTestResults.GetDetailedTestResults();

            reportGenerator.GenerateDetailedTestReport(detailedResults);
            reportGenerator.GenerateTestSummaryReport();

            Console.WriteLine("✅ Reports generated successfully.");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"❌ Global teardown failed: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("🏁 Global teardown completed.");
        }
    }

}
