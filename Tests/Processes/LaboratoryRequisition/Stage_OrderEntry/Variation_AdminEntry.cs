using AutoMapper;
using DocumentFormat.OpenXml.Spreadsheet;
using Microsoft.Playwright;
using Newtonsoft.Json;
using RapidLEI.Utilities;
using TrueMedLIS.AppConfig.ConfigManager.ConfigLoader;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.RequestModels;
using TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.ResponseModels;
using TrueMedLIS.Tests.Reporting;
using TrueMedLIS.Tests.Shared.DataModel;
using TrueMedLIS.Tests.Shared.Enums;
using TrueMedLIS.Tests.Shared.Helpers;
using static TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry.RequestModels.AdminEntry_RequestModel;

namespace TrueMedLIS.Tests.Processes.LaboratoryRequisition.Stage_OrderEntry
{
    public class Variation_AdminEntry
    {
        private static GlobalConfigSettingsModel? _settings;
        readonly Util utilities = new();
        private readonly IPage? _page;
        private readonly VariationModel? _data;
        readonly Dictionary<string, string>? pageUrls;
        readonly Dictionary<string, string>? loc;
        readonly Dictionary<string, string>? test;
        readonly Dictionary<string, string>? apiURLS;



        //---------------------✅ Specify the role and user type for this variation--------------------------------
        public static string LoginRole => "Admin";
        public static string LoginUserType => "Admin";



        //---------------------✅ Constructor to initilizae values for the fields--------------------------------
        public Variation_AdminEntry(IPage page, ClientConfigSettingsModel context)
        {
            _page = page ?? throw new ArgumentNullException(nameof(page));

            // ✅ Context parameter is intentionally unused for this variation
            _ = context;

            var loader = new StageVariationDataLoader();
            loader.Initialize();

            _data = loader.GetVariation(
                processName: "LaboratoryRequisition",
                stageName: "OrderEntry",
                variationName: "AdminEntry"
            ) ?? throw new Exception("LaboratoryRequisition - Variation_AdminEntry - Variation data not found.");

            _settings = GlobalConfigSettingsLoader.GetSettings();

            //Set values for fields
            pageUrls = _data!.PageUrls;
            loc = _data.Locators;
            test = _data.TestData;
            apiURLS = _data.APIUrls;
        }




        //-----------------------------------✅ User Journeys----------------------------------------------------------
        public async Task ReachOntoNewRequisitionPageJourney()
        {
            string RequisitionButtonLocator = string.Empty;
            string RequisitionPageLinkLocator = string.Empty;
            try
            {
                RequisitionButtonLocator = $"{loc!["RequisitionButton"]}";
                RequisitionPageLinkLocator = $"{loc!["RequisitionPageLink"]}";

                await _page!.WaitForSelectorAsync($"text={RequisitionButtonLocator}");
                await _page.ClickAsync($"text={RequisitionButtonLocator}");

                await _page.WaitForSelectorAsync(RequisitionPageLinkLocator);
                await _page.ClickAsync(RequisitionPageLinkLocator);
                await _page.WaitForLoadStateAsync(LoadState.NetworkIdle);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - [ERROR] ReachOntoNewRequisitionPageJourney failed: {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task SelectFacilityJourney()
        {
            string facilityDropdownLocator = string.Empty;
            string facilityDropdownIdLocator;
            string facilityDropdownValShorttestData;
            string facilityDropdownValCompletetestData;

            try
            {
                facilityDropdownLocator = $"{loc!["FacilityDropdown"]}";
                facilityDropdownIdLocator = $"{loc["FacilityDropdownId"]}";
                facilityDropdownValShorttestData = $"{test!["FacilityDropdownValShort"]}";
                facilityDropdownValCompletetestData = $"{test["FacilityDropdownValComplete"]}";

                // Facility Dropdown
                await utilities.Click(facilityDropdownLocator, "FacilityDropdown", _page!);
                await _page!.Locator(facilityDropdownIdLocator).Nth(1).FillAsync(facilityDropdownValShorttestData);

                var facilityDropdown = _page!.Locator(facilityDropdownLocator);

                await facilityDropdown.WaitForAsync(new LocatorWaitForOptions
                {
                    Timeout = _settings!.BrowserSettings.DefaultTimeout,
                    State = WaitForSelectorState.Visible
                });

                await _page.GetByRole(AriaRole.Option, new() { NameString = facilityDropdownValCompletetestData }).ClickAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - SelectFacilityJourney - Field {facilityDropdownLocator} not ready in time: {ex.Message}");
            }
        }

        public async Task PopulatePhysicianAndOrderInfoJourney()
        {
            try
            {
                // ------------ Test + Locator Data ------------
                string physicianNameTestData = $"{test!["PhysicianName"]}";
                string physicianIDTestData = $"{test["PhysicianID"]}";
                string physicianDropdown = $"{loc!["PhysicianDropdown"]}";
                string timeOfCollection = $"{loc["TimeOfCollection"]}";
                string collectionTimeTestData = $"{test["CollectionTime"]}";
                string dateReceived = $"{loc["DateReceived"]}";
                string officeStaffCheckbox = $"{loc!["OfficeStaffCheckbox"]}";
                string noCheckbox = $"{loc!["statNoCheckbox"]}";
                string normalCheckbox = $"{loc!["NormalCheckbox"]}";
                string collectionDate = $"{loc["CollectionDate"]}";

                string currentDate = DateTime.Now.ToString("MMMM dd, yyyy");


                // ✅ Physician Selection Validation

                await _page!.ClickAsync(physicianDropdown);

                var physicianLocator = _page.Locator($"text={physicianNameTestData} | {physicianIDTestData}");

                await physicianLocator.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = _settings!.BrowserSettings.DefaultTimeout
                });

                await physicianLocator.ClickAsync();


                // ✅ Order Information - Normal Checkbox
                var normalLocator = _page.Locator(normalCheckbox);
                await normalLocator.CheckAsync();


                // ✅ Collection Date Selection

                await _page.ClickAsync(collectionDate);

                var dateButton = _page.GetByRole(AriaRole.Button, new() { NameString = currentDate });

                await dateButton.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible
                });

                await dateButton.ClickAsync();


                // ✅ Collection Time Field Validation

                await _page.FillAsync(timeOfCollection, collectionTimeTestData);

                string filledTime = await _page.InputValueAsync(timeOfCollection);


                // ✅ Date Received Selection

                await _page.ClickAsync(dateReceived);
                await dateButton.ClickAsync(); // selecting same current date


                // ✅ Office Staff Checkbox

                var officeStaff = _page.Locator(officeStaffCheckbox);
                await officeStaff.CheckAsync();


                // ✅ StatOrder Checkbox

                var noCheckboxLocator = _page.Locator(noCheckbox);
                await noCheckboxLocator.CheckAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Variation_AdminEntry - PopulateRemainingDataJourney - Variation_AdminEntry - PopulateRemainingData - Error: {ex.Message}");
            }
        }

        public async Task GetPatientDetailsJourney()
        {
            string patientNameTestData;
            string firstNamePatientValShortTestData;

            try
            {
                patientNameTestData = $"{test!["FirstNamePatient"]}";
                firstNamePatientValShortTestData = $"{test!["FirstNamePatientValShort"]}";

                // Patient info
                var patientTextbox = _page!.GetByRole(AriaRole.Textbox, new() { NameString = patientNameTestData});
                await patientTextbox.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
                await patientTextbox.ClickAsync();
                await patientTextbox.FillAsync(firstNamePatientValShortTestData);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - GetPatientDetailsJourney - Field not ready in time: {ex.Message}");
            }
        }

        public async Task SelectPatientDetailsJourney()
        {
            string patientRecordVal;

            try
            {
                patientRecordVal = $"{loc!["PatientRecord"]}";

                var patientRecord = _page!.GetByText(patientRecordVal);
                await patientRecord.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
                await patientRecord.ClickAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - SelectPatientDetailsJourney - Field not ready in time: {ex.Message}");
            }
        }

        public async Task SelectBillingInfoJourney()
        {
            string billingTypeOptionSelfPayXpath;

            try
            {
                billingTypeOptionSelfPayXpath = $"{loc!["BillingTypeOptionSelfPayXpath"]}";

                // Billing Info
                var normalLocator = _page!.Locator(billingTypeOptionSelfPayXpath);
                await normalLocator.CheckAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - SelectBillingInfoJourney - Field not ready in time: {ex.Message}");
            }
        }

        public async Task<bool> SelectToxRequisitionCheckboxJourney()
        {
            try
            {
                // Get locator from JSON
                string toxRequisitionCheckbox = $"{loc!["ToxRequisitionCheckbox"]}";
                var checkboxLocator = _page!.Locator(toxRequisitionCheckbox);

                // Wait for API/network to finish
                await utilities.WaitForNetworkActivityComplete(
                    _page,
                    "SelectToxRequisitionCheckboxJourney",
                    _settings!.BrowserSettings.DefaultTimeout,
                    "",
                    false
                );

                // Wait for checkbox to be visible BEFORE clicking
                await _page.WaitForSelectorAsync(
                    toxRequisitionCheckbox,
                    new PageWaitForSelectorOptions
                    {
                        State = WaitForSelectorState.Visible,
                        Timeout = _settings!.BrowserSettings.DefaultTimeout
                    }
                );

                // First click
                await utilities.Click(toxRequisitionCheckbox, "toxRequisitionCheckbox", _page);

                // Wait for 5 seconds
                await Task.Delay(5000);

                // Validate if checkbox is checked
                bool isChecked = await checkboxLocator.IsCheckedAsync();

                if (!isChecked)
                {
                    Console.WriteLine("⚠️ Checkbox was unchecked after first 5-second wait. Re-clicking...");

                    // Click again
                    await utilities.Click(toxRequisitionCheckbox, "toxRequisitionCheckbox", _page);

                    // Optional: small safety wait
                    await Task.Delay(500);
                }

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Variation_AdminEntry - SelectToxRequisitionDetailsJourney - Exception: {ex.Message}");
                return false;
            }
        }

        public async Task GenerateSpecimenInfoJourney()
        {
            string generateSpecimen;

            try
            {
                generateSpecimen = $"{loc!["GenerateSpecimenButton"]}";

                var generateSpecimenButton = _page!.GetByRole(AriaRole.Button, new() { NameString = generateSpecimen });
                await generateSpecimenButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
                await generateSpecimenButton.ClickAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - SelectBillingInfoJourney - Field not ready in time: {ex.Message}");
            }
        }

        public async Task GenerateICDCodeJourney()
        {
            string iCDCodeTestData;
            string iCD10CodeValShort;
            string iCD10CodeListVal;

            try
            {
                iCDCodeTestData = $"{test!["ICD10Code"]}";
                iCD10CodeValShort = $"{test!["ICD10CodeValShort"]}";
                iCD10CodeListVal = $"{loc!["ICDCodeValLoc"]}";

                var icdTextbox = _page!.GetByRole(AriaRole.Textbox, new() { NameString = iCDCodeTestData });
                await icdTextbox.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });
                await icdTextbox.ClickAsync();
                await icdTextbox.FillAsync(iCD10CodeValShort);
                await utilities.Click(iCD10CodeListVal, "ICDCodeListItem", _page);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - GenerateICDCodeJourney - Field not ready in time: {ex.Message}");
            }
        }

        public async Task<bool> PopulateToxRequisitionDetailsJourney()
        {
            try
            {
                string specimenType = $"{test!["SpecimenType"]}";
                string alcoholsCheckboxCategory = $"{loc!["AlcoholsCheckbox"]}";
                string ComorbiditiesCheckboxLoc = $"{loc!["ComorbiditiesCheckboxLoc"]}";    //To remove afterwards


                // === SPECIMEN TYPE SELECTION ===
                var specimenTypeLocator = _page!.Locator($"[data-test-id='{specimenType}']");

                // Wait until visible
                await specimenTypeLocator.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible
                });

                // Click specimen type
                await specimenTypeLocator.ClickAsync();

                // Validate specimen type is selected/checked
                bool specimenTypeChecked = await specimenTypeLocator.IsCheckedAsync();

                if (!specimenTypeChecked)
                {
                    Console.WriteLine("❌ Variation_AdminEntry - PopulateToxRequisitionDetailsJourney - Specimen Type was clicked but NOT checked.");
                    return false;
                }

                Console.WriteLine("✔️ Variation_AdminEntry - PopulateToxRequisitionDetailsJourney - Specimen Type is successfully checked.");

                // === ALCOHOLS CHECKBOX ===
                var alcoholsCheckbox = _page.Locator(alcoholsCheckboxCategory);

                // Wait until visible
                await alcoholsCheckbox.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible
                });

                // Click it
                await alcoholsCheckbox.ClickAsync();

                // Validate checked
                bool alcoholChecked = await alcoholsCheckbox.IsCheckedAsync();

                if (!alcoholChecked)
                {
                    Console.WriteLine("❌ Variation_AdminEntry - PopulateToxRequisitionDetailsJourney - Alcohols checkbox is NOT checked after clicking.");
                    return false;
                }

                Console.WriteLine("✔️ Variation_AdminEntry - PopulateToxRequisitionDetailsJourney - Alcohols checkbox is successfully checked.");

                // Click the ComorbiditiesCheckbox (Later to remove)
                await utilities.Click(ComorbiditiesCheckboxLoc, "ComorbiditiesCheckboxLoc", _page);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"❌ Variation_AdminEntry - PopulateToxRequisitionDetailsJourney - PopulateToxRequisitionDetailsJourney - Exception: {ex.Message}");
                return false;
            }
        }

        public async Task<IPage> ReachOntoPatientDemographicListPageJourney()
        {
            string patientDemographicListPageUrl = string.Empty;

            try
            {
                // Create new tab
                var context = _page!.Context;
                var newTab = await context.NewPageAsync();

                // Build URL
                patientDemographicListPageUrl = $"{pageUrls!["PatientDemographicListPageURL"]}";

                // Navigate to target
                await newTab.GotoAsync(patientDemographicListPageUrl);

                // Wait for page load
                await newTab.WaitForLoadStateAsync(LoadState.NetworkIdle);

                // Return the newly opened tab
                return newTab;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - [ERROR] ReachOntoPatientDemographicListPageJourney failed: {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task SearchPatientRecordJourney(IPage newTab)
        {
            string patientDynamicGrid_FirstNameTextBoxLocator;
            string PatientDynamicGrid_dateOfBirthLoc;
            string PatientDemoGraphicSearchLocator;

            try
            {
                patientDynamicGrid_FirstNameTextBoxLocator = $"{loc!["PatientDynamicGrid_FirstNameTextBoxXpath"]}";
                PatientDynamicGrid_dateOfBirthLoc = $"{loc!["PatientDynamicGrid_dateOfBirthLoc"]}";

                PatientDemoGraphicSearchLocator = $"{loc!["PatientDemoGraphicSearchXpath"]}";

                await utilities.Click(patientDynamicGrid_FirstNameTextBoxLocator, "FirstNameTextbox", newTab!);
                await utilities.Write(newTab!, patientDynamicGrid_FirstNameTextBoxLocator, test!["PatientFirstNameVal"] );

                await utilities.Click(PatientDynamicGrid_dateOfBirthLoc, "PatientDynamicGrid_dateOfBirth", newTab!);
                await utilities.Write(newTab!, PatientDynamicGrid_dateOfBirthLoc, test!["PatientDOBVal"]);

                //Click onto Search Button
                await utilities.Click(PatientDemoGraphicSearchLocator, "SearchButton", newTab!);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - SelectPatientDetailsJourney - Field not ready in time: {ex.Message}");
            }
        }

        public async Task ReachOntoViewPatientDemographicListPageJourney(IPage newTab)
        {
            string ViewPatientDemographicListPageLoc = string.Empty;
            string PatientDemoGraphic_ActionButtonLOC = string.Empty;
            string PatientDemoGraphic_PatientDemoGraphic_ViewLOC = string.Empty;

            try
            {
                ViewPatientDemographicListPageLoc = $"{pageUrls!["ViewPatientDemographicListPageURL"]}";
                PatientDemoGraphic_ActionButtonLOC = $"{loc!["PatientDemoGraphic_ActionButtonLOC"]}";
                PatientDemoGraphic_PatientDemoGraphic_ViewLOC = $"{loc!["PatientDemoGraphic_PatientDemoGraphic_ViewLOC"]}";

                await newTab.ClickAsync(PatientDemoGraphic_ActionButtonLOC);
                await newTab.ClickAsync(PatientDemoGraphic_PatientDemoGraphic_ViewLOC);

                await newTab.WaitForLoadStateAsync(LoadState.NetworkIdle);

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - [ERROR] ReachOntoViewPatientDemographicListPageJourney failed: {ex.GetType().Name} - {ex.Message}");
                Console.WriteLine(ex.StackTrace);
                throw;
            }
        }

        public async Task<ReqFormDetailsResponseModel> SubmitRequistionFormJourney()
        {
            // declare and initialize all variables here so they are in scope for the return
            string actualFacilityText = string.Empty;
            string actualPhysicialText = string.Empty;

            string actualOrderTypeNormalText = string.Empty;
            string actualDateOfCollectionText = string.Empty;
            string actualDateReceivedText = string.Empty;
            string actualTimeOfCollectionTextLoc = string.Empty;
            string actualCollectedByTextLoc = string.Empty;
            string actualStartOrderTextLoc = string.Empty;
            string actualOrderInfoDateOfCollection = string.Empty;

            string actualBillingInfoSelfPayText = string.Empty;

            string actualPatient_FirstNameText = string.Empty;
            string actualPatient_LastNameText = string.Empty;
            string actualPatientDOB = string.Empty;
            string actualPatient_Address1Text = string.Empty;
            string actualPatient_Address2Text = string.Empty;
            string actualPatient_CityText = string.Empty;
            string actualPatient_StateText = string.Empty;
            string actualPatient_ZipCodeText = string.Empty;
            string actualPatient_PhoneText = string.Empty;
            string actualPatient_MobileText = string.Empty;
            string actualPatient_GenderTextLoc = string.Empty;

            string actualToxReq_LabNameTextLoc = string.Empty;
            string actualToxReq_LabTypeTextLoc = string.Empty;
            string actualPatient_SpecimenIdTextLoc = string.Empty;
            string actualPatient_SpecimenTypeTextLoc = string.Empty;

            string actualTestingOption_Alchohol_Option1 = string.Empty;
            string actualTestingOption_Alchohol_Option2 = string.Empty;

            string actualDiagnosisICDCodes_CodeLoc = string.Empty;
            string actualDiagnosisICDCodes_CodeDescriptionLoc = string.Empty;

            try
            {
                string submitReqFormButton = $"{loc!["SubmitFormButton"]}";

                var submitButton = _page!.GetByRole(AriaRole.Button, new() { NameString = submitReqFormButton }).First;
                await submitButton.WaitForAsync(new LocatorWaitForOptions { State = WaitForSelectorState.Visible });

                // ✅ Facility Info
                string FacilityTextLoc = $"{loc!["FacilityTextLoc"]}";
                actualFacilityText = await _page.Locator(FacilityTextLoc).InnerTextAsync();

                string PhysicialTextLoc = $"{loc!["PhysicianTextLoc"]}";
                actualPhysicialText = await _page.Locator(PhysicialTextLoc).InnerTextAsync();

                // ✅ Order Info
                string OrderTypeNormalTextLoc = $"{loc!["OrderTypeNormalTextLoc"]}";
                actualOrderTypeNormalText = await _page.Locator(OrderTypeNormalTextLoc).InnerTextAsync();

                string TimeOfCollectionTextLoc = $"{loc!["TimeOfCollectionTextLoc"]}";
                var TimeOfCollectionTextLoclocator = _page?.Locator(TimeOfCollectionTextLoc);
                actualTimeOfCollectionTextLoc = await TimeOfCollectionTextLoclocator!.GetAttributeAsync("value") ?? string.Empty;

                //Convert time to 12 hour clock instead of 25 hour
                string time24Hours = actualTimeOfCollectionTextLoc!;
                string time12Hours = string.Empty;
                if (DateTime.TryParse(time24Hours, out var parsedTime))
                {
                    time12Hours = parsedTime.ToString("h:mm");
                }
                actualTimeOfCollectionTextLoc = time12Hours;

                string CollectedByTextLoc = $"{loc!["CollectedByTextLoc"]}";
                actualCollectedByTextLoc = await _page!.Locator(CollectedByTextLoc).InnerTextAsync();

                string StartOrderTextLoc = $"{loc!["StartOrderTextLoc"]}";
                actualStartOrderTextLoc = await _page.Locator(StartOrderTextLoc).InnerTextAsync();

                // ✅ Patient DOC (Date Of Collection inputs)
                var OrderInfo_DOCMonth = $"{loc!["OrderInfo_DOCMonthLoc"]}";
                var OrderInfo_DOCDay = $"{loc!["OrderInfo_DOCDayLoc"]}";
                var OrderInfo_DOCYear = $"{loc!["OrderInfo_DOCYearLoc"]}";

                var DOCMonth = await _page.InputValueAsync(OrderInfo_DOCMonth);
                var DOCDay = await _page.InputValueAsync(OrderInfo_DOCDay);
                var DOCYear = await _page.InputValueAsync(OrderInfo_DOCYear);

                actualOrderInfoDateOfCollection = $"{DOCMonth.PadLeft(2, '0')}/{DOCDay.PadLeft(2, '0')}/{DOCYear}";

                // ✅ Patient Date Received (Date Received inputs)
                var OrderInfo_DateReceivedMonth = $"{loc!["OrderInfo_DateReceivedMonthLoc"]}";
                var OrderInfo_DateReceivedCDay = $"{loc!["OrderInfo_DateReceivedCDayLoc"]}";
                var OrderInfo_DateReceivedCYear = $"{loc!["OrderInfo_DateReceivedCYearLoc"]}";

                var DRMonth = await _page.InputValueAsync(OrderInfo_DateReceivedMonth);
                var DRCDay = await _page.InputValueAsync(OrderInfo_DateReceivedCDay);
                var DRYear = await _page.InputValueAsync(OrderInfo_DateReceivedCYear);

                actualDateReceivedText = $"{DRMonth.PadLeft(2, '0')}/{DRCDay.PadLeft(2, '0')}/{DRYear}";

                // ✅ Billing Info
                string BillingInfoSelfPayTextLoc = $"{loc!["BillingInfoSelfPayTextLoc"]}";
                actualBillingInfoSelfPayText = await _page.Locator(BillingInfoSelfPayTextLoc).InnerTextAsync();

                // ✅ Patient Info
                string Patient_FirstNameTextLoc = $"{loc!["Patient_FirstNameTextLoc"]}";
                var Patient_FirstNameTextLoclocator = _page?.Locator(Patient_FirstNameTextLoc);
                actualPatient_FirstNameText = await Patient_FirstNameTextLoclocator!.GetAttributeAsync("value") ?? string.Empty;

                string Patient_LastNameTextLoc = $"{loc!["Patient_LastNameTextLoc"]}";
                var Patient_LastNameTextLoclocator = _page?.Locator(Patient_FirstNameTextLoc);
                actualPatient_LastNameText = await Patient_LastNameTextLoclocator!.GetAttributeAsync("value") ?? string.Empty;

                var Patient_DOBMonthLoc = $"{loc!["Patient_DOBMonthLoc"]}";
                var Patient_DOBDayLoc = $"{loc!["Patient_DOBDayLoc"]}";
                var Patient_DOBYearLoc = $"{loc!["Patient_DOBYearLoc"]}";

                var DOBMonth = await _page!.InputValueAsync(Patient_DOBMonthLoc);
                var DOBDay = await _page.InputValueAsync(Patient_DOBDayLoc);
                var DOBYear = await _page.InputValueAsync(Patient_DOBYearLoc);

                actualPatientDOB = $"{DOBYear.PadLeft(2, '0')}-{DOBMonth.PadLeft(2, '0')}-{DOBDay}";

                string Patient_Address1TextLoc = $"{loc!["Patient_Address1TextLoc"]}";
                actualPatient_Address1Text = await _page.Locator(Patient_Address1TextLoc).InputValueAsync();

                string Patient_Address2TextLoc = $"{loc!["Patient_Address2TextLoc"]}";
                actualPatient_Address2Text = await _page.Locator(Patient_Address2TextLoc).InputValueAsync();

                string Patient_CityTextLoc = $"{loc!["Patient_CityTextLoc"]}";
                actualPatient_CityText = await _page.Locator(Patient_CityTextLoc).GetAttributeAsync("value") ?? string.Empty;

                string Patient_StateTextLoc = $"{loc!["Patient_StateTextLoc"]}";
                actualPatient_StateText = await _page.Locator(Patient_StateTextLoc).InnerTextAsync();

                string Patient_ZipCodeTextLoc = $"{loc!["Patient_ZipCodeTextLoc"]}";
                actualPatient_ZipCodeText = await _page.Locator(Patient_ZipCodeTextLoc).GetAttributeAsync("value") ?? string.Empty;
                string Patient_PhoneTextLoc = $"{loc!["Patient_PhoneTextLoc"]}";
                actualPatient_PhoneText = await _page.Locator(Patient_PhoneTextLoc).GetAttributeAsync("value") ?? string.Empty;

                string Patient_MobileTextLoc = $"{loc!["Patient_MobileTextLoc"]}";
                actualPatient_MobileText = await _page.Locator(Patient_MobileTextLoc).GetAttributeAsync("value") ?? string.Empty;

                string Patient_GenderTextLoc = $"{loc!["Patient_GenderTextLoc"]}";
                actualPatient_GenderTextLoc = await _page.Locator(Patient_GenderTextLoc).InnerTextAsync();

                // ✅ Tox Req Info
                string ToxReq_LabNameTextLoc = $"{loc!["ToxReq_LabNameTextLoc"]}";
                actualToxReq_LabNameTextLoc = await _page.Locator(ToxReq_LabNameTextLoc).InnerTextAsync();

                string ToxReq_LabTypeTextLoc = $"{loc!["ToxReq_LabTypeTextLoc"]}";
                actualToxReq_LabTypeTextLoc = await _page.Locator(ToxReq_LabTypeTextLoc).InnerTextAsync();

                string Patient_SpecimenIdTextLoc = $"{loc!["Patient_SpecimenIdTextLoc"]}";
                actualPatient_SpecimenIdTextLoc = await _page.Locator(Patient_SpecimenIdTextLoc).GetAttributeAsync("value") ?? string.Empty;

                string Patient_SpecimenTypeTextLoc = $"{loc!["Patient_SpecimenTypeTextLoc"]}";
                actualPatient_SpecimenTypeTextLoc = await _page.Locator(Patient_SpecimenTypeTextLoc).InnerTextAsync();

                // ✅ Tox Req Info - Testing Options
                string TestingOption_Alchohol_Option1 = $"{loc!["TestingOption_Alchohol_Option1"]}";
                actualTestingOption_Alchohol_Option1 = await _page.Locator(TestingOption_Alchohol_Option1).InnerTextAsync();

                string TestingOption_Alchohol_Option2 = $"{loc!["TestingOption_Alchohol_Option2"]}";
                actualTestingOption_Alchohol_Option2 = await _page.Locator(TestingOption_Alchohol_Option2).InnerTextAsync();

                // ✅ Diagnosis ICD Codes
                string DiagnosisICDCodes_CodeLoc = $"{loc!["DiagnosisICDCodes_CodeLoc"]}";
                actualDiagnosisICDCodes_CodeLoc = await _page.Locator(DiagnosisICDCodes_CodeLoc).InnerTextAsync();

                string DiagnosisICDCodes_CodeDescriptionLoc = $"{loc!["DiagnosisICDCodes_CodeDescriptionLoc"]}";
                actualDiagnosisICDCodes_CodeDescriptionLoc = await _page.Locator(DiagnosisICDCodes_CodeDescriptionLoc).InnerTextAsync();

                // Final Action: click submit
                await submitButton.ClickAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Variation_AdminEntry - SubmitRequistionFormJourney - Field not ready in time: {ex.Message}");                
            }

            // ✅ Return final result
            return new ReqFormDetailsResponseModel
            {
                // Facility
                Facility = actualFacilityText,
                Physician = actualPhysicialText,

                // Order
                OrderType = actualOrderTypeNormalText,
                DateOfCollection = actualOrderInfoDateOfCollection,
                TimeOfCollection = actualTimeOfCollectionTextLoc,
                DateReceived = actualDateReceivedText,
                CollectedBy = actualCollectedByTextLoc,
                StartOrder = actualStartOrderTextLoc,

                // Patient Info
                FirstName = actualPatient_FirstNameText,
                LastName = actualPatient_LastNameText,
                DOB = actualPatientDOB,
                Gender = actualPatient_GenderTextLoc,
                Address1 = actualPatient_Address1Text,
                Address2 = actualPatient_Address2Text,
                City = actualPatient_CityText,
                State = actualPatient_StateText,
                ZipCode = actualPatient_ZipCodeText,
                Phone = actualPatient_PhoneText,
                Mobile = actualPatient_MobileText,

                // Billing
                BillingType = actualBillingInfoSelfPayText,

                // Tox Req
                LabName = actualToxReq_LabNameTextLoc,
                LabType = actualToxReq_LabTypeTextLoc,
                SpecimenId = actualPatient_SpecimenIdTextLoc,
                SpecimenType = actualPatient_SpecimenTypeTextLoc,

                // Testing Options
                Option1 = actualTestingOption_Alchohol_Option1,
                Option2 = actualTestingOption_Alchohol_Option2,

                // ICD Codes
                ICDCode = actualDiagnosisICDCodes_CodeLoc,
                ICDCodeDescription = actualDiagnosisICDCodes_CodeDescriptionLoc
            };
        }
















        //-----------------------------------✅ Sub Service Methods----------------------------------------------------------
        public async Task<ReachOntoNewRequisitionPage> RunReachOntoNewRequisitionPageJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnNewRequisitionPageLoadEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null; // optional, null since only one API here
                bool isSuccessfulRedirectionToNewRequisitionPage = false;

                var currentUrl = _page.Url;

                // ✅ Check starting page
                if (currentUrl != pageUrls!["MyFavoritesPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["MyFavoritesPageURL"]}.");

                // ✅ Define APIs to intercept (single core API)
                var requestURLs = new[]
                {
                    apiURLS!["LoadCommonSectionForRequisitionAPI"]
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run journey
                await ReachOntoNewRequisitionPageJourney();

                // ✅ Wait for network + UI element
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunReachOntoNewRequisitionPageJourneyTests", _settings.BrowserSettings.DefaultTimeout, loc!["FacilityDropdown"], true);
                }
                catch
                {
                    stopwatch.Stop();
                    return new ReachOntoNewRequisitionPage
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnNewRequisitionPageLoadEvent = listOfResponseCodesOnNewRequisitionPageLoadEvent,
                        IsSuccessfulRedirectionToNewRequisitionPage = false,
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

                    await utilities.ProcessStatusCodeResponseTasksAsync(listOfResponseCodesOnNewRequisitionPageLoadEvent, requestURLs, responseTasks);

                    // Log API responses (for reporting)
                    apiLogs = requestURLs.Zip(listOfResponseCodesOnNewRequisitionPageLoadEvent, (url, code) => new { url, code }).ToList();
                }

                // ✅ Validate core API (first and only API)
                isCoreApiSuccess = listOfResponseCodesOnNewRequisitionPageLoadEvent.Count > 0 && listOfResponseCodesOnNewRequisitionPageLoadEvent[0] == 200;

                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnNewRequisitionPageLoadEvent
                    .Take(listOfResponseCodesOnNewRequisitionPageLoadEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);

                // ✅ Validate UI Redirection Success
                await _page.WaitForURLAsync($"{pageUrls["RequisitionPageURL"]}**", new PageWaitForURLOptions { Timeout = _settings.BrowserSettings.DefaultTimeout });

                currentUrl = _page.Url;

                if (currentUrl.Contains($"{pageUrls["RequisitionPageURL"]}"))
                {
                    await _page.Locator(loc["FacilityDropdown"]).WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout,
                        State = WaitForSelectorState.Visible
                    });

                    isSuccessfulRedirectionToNewRequisitionPage = true;
                }
                else
                {
                    throw new Exception($"Failed to navigate to RequisitionPage. Expected: {pageUrls["RequisitionPageURL"]}");
                }

                // ✅ Return final result
                return new ReachOntoNewRequisitionPage
                {
                    ListOfResponseCodesOnNewRequisitionPageLoadEvent = listOfResponseCodesOnNewRequisitionPageLoadEvent,
                    TestDuration = testDuration,
                    IsSuccessfulRedirectionToNewRequisitionPage = isSuccessfulRedirectionToNewRequisitionPage,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess, // remains null for single API
                    ApiLogs = apiLogs
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in RunReachOntoNewRequisitionPageJourneyTests: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }
        public async Task<SelectFacility> RunSelectFacilityJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);
                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnSelectFacilityEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null;
                bool isSuccessfulFacilityValSelect = false;

                var currentUrl = _page.Url;

                // ✅ Check starting page
                if (currentUrl != pageUrls!["RequisitionPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");

                // ✅ Define APIs to intercept
                var requestURLs = new[]
                {
                    apiURLS!["GetPhysiciansByFacilityIDAPI"],   // core API
                    apiURLS!["GetCollectorByFacilityIDAPI"]   // optional/general
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run journey
                await SelectFacilityJourney();

                // ✅ Wait for network + loader
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunSelectFacilityJourneyTests", _settings.BrowserSettings.DefaultTimeout, "", false);
                }
                catch
                {
                    stopwatch.Stop();
                    return new SelectFacility
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnSelectFacilityEvent = listOfResponseCodesOnSelectFacilityEvent,
                        IsSuccessfulFacilityValSelect = false,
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

                    await utilities.ProcessStatusCodeResponseTasksAsync(listOfResponseCodesOnSelectFacilityEvent, requestURLs, responseTasks);

                    // Log API responses (for reporting)
                    apiLogs = requestURLs.Zip(listOfResponseCodesOnSelectFacilityEvent, (url, code) => new { url, code }).ToList();
                }

                // ✅ Validate core API (first API)
                isCoreApiSuccess = listOfResponseCodesOnSelectFacilityEvent.Count > 0 && listOfResponseCodesOnSelectFacilityEvent[0] == 200;

                // ✅ Validate general/optional APIs (all except first) using simplified logic
                var optionalApis = listOfResponseCodesOnSelectFacilityEvent.Skip(1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);


                // ✅ UI VALIDATION
                string facilityDropdownLocator = $"{loc!["FacilityDropdownTextLoc"]}";
                var actual = await _page.Locator(facilityDropdownLocator).InnerTextAsync();
                bool hasValue = !string.IsNullOrWhiteSpace(actual);

                if (!hasValue)
                {
                    throw new Exception("Facilty Dropdown has no visible value.");
                }
                else
                {
                    isSuccessfulFacilityValSelect = true;
                }

                // ✅ Return final result
                return new SelectFacility
                {
                    ListOfResponseCodesOnSelectFacilityEvent = listOfResponseCodesOnSelectFacilityEvent,
                    TestDuration = testDuration,
                    IsSuccessfulFacilityValSelect = isSuccessfulFacilityValSelect,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess,
                    ApiLogs = apiLogs
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in RunSelectFacilityJourneyTests: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }
        public async Task<GetPatientDetails> RunGetPatientDetailsJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnGetPatientDetailsEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;

                var currentUrl = _page.Url;

                if (currentUrl != pageUrls!["RequisitionPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");

                // ✅ Define API endpoints to intercept
                var requestURLs = new[]
                {
                    apiURLS!["GetPatientByFNameLNameWithInsuranceDetailAPI"]
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run the journey
                await GetPatientDetailsJourney();

                // ✅ Wait for network + loader
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunGetPatientDetailsJourneyTests",  _settings.BrowserSettings.DefaultTimeout, "", false );
                }
                catch
                {
                    stopwatch.Stop();
                    return new GetPatientDetails
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnGetPatientDetailsEvent = listOfResponseCodesOnGetPatientDetailsEvent,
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

                    await utilities.ProcessStatusCodeResponseTasksAsync(
                        listOfResponseCodesOnGetPatientDetailsEvent,
                        requestURLs,
                        responseTasks
                    );

                    // Log API responses for reporting
                    apiLogs = requestURLs
                        .Zip(listOfResponseCodesOnGetPatientDetailsEvent, (url, code) => new { url, code })
                        .ToList();
                }

                // ✅ Core API validation (only API here is core)
                isCoreApiSuccess = listOfResponseCodesOnGetPatientDetailsEvent.Count > 0 &&
                                   listOfResponseCodesOnGetPatientDetailsEvent[0] == 200;

                return new GetPatientDetails
                {
                    ListOfResponseCodesOnGetPatientDetailsEvent = listOfResponseCodesOnGetPatientDetailsEvent,
                    TestDuration = testDuration,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = null,
                    ApiLogs = apiLogs
                };
            }
            catch (Exception ex)
            {
                // Keep exception logging minimal; no Console.WriteLine for success/failure
                throw new Exception($"Exception in RunGetPatientDetailsJourneyTests: {ex.GetType().Name} - {ex.Message}", ex);
            }
        }
        public async Task<SelectPatientDetails> RunSelectPatientDetailsJourneyTests(PatientDetailsRequestModel_ViewPatientDemoGraphicPage _patientDetailsRequestModel_ViewPatientDemoGraphicPage)
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnSelectPatientDetailsEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool isViewPatientDemographicInfoMatchWithReqPagePatientInfo = false;

                var currentUrl = _page.Url;

                if (currentUrl != pageUrls!["RequisitionPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");

                // ✅ Define API endpoints to intercept
                var requestURLs = new[]
                {
                    apiURLS!["ByFailityIDandInsuranceIdAPI"]
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run the journey
                await SelectPatientDetailsJourney();

                // ✅ Wait for network + loader
                try
                {
                    await utilities.WaitForNetworkActivityComplete(
                        _page,
                        "RunSelectPatientDetailsJourneyTests",
                        _settings.BrowserSettings.DefaultTimeout,
                        "",
                        false
                    );
                }
                catch
                {
                    stopwatch.Stop();
                    return new SelectPatientDetails
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnSelectPatientDetailsEvent = listOfResponseCodesOnSelectPatientDetailsEvent,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                        IsViewPatientDemographicInfoMatchWithReqPagePatientInfo = false
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(
                        listOfResponseCodesOnSelectPatientDetailsEvent,
                        requestURLs,
                        responseTasks
                    );

                    // Log API responses for reporting
                    apiLogs = requestURLs
                        .Zip(listOfResponseCodesOnSelectPatientDetailsEvent, (url, code) => new { url, code })
                        .ToList();
                }

                // ✅ Core API validation
                isCoreApiSuccess = listOfResponseCodesOnSelectPatientDetailsEvent.Count > 0 &&
                                   listOfResponseCodesOnSelectPatientDetailsEvent[0] == 200;


                // ✅---------------------- UI Validation--------------------------------------

                // ✅ Get Patient Record by First Name
                string patientFirstNameLocator = $"{loc!["PatientfirstNameXpath"]}";
                var actualPatientFirstName = await _page.InputValueAsync(patientFirstNameLocator);

                // ✅ Get Patient DOB
                var PatientDOBMonth = $"{loc!["PatientDOBMonthLoc"]}";
                var PatientDOBDay = $"{loc!["PatientDOBDayLoc"]}";
                var PatientDOBYear = $"{loc!["PatientDOBYearLoc"]}";

                var month = await _page.InputValueAsync(PatientDOBMonth);
                var day = await _page.InputValueAsync(PatientDOBDay);
                var year = await _page.InputValueAsync(PatientDOBYear);

                string actualPatientDOB = $"{month.PadLeft(2, '0')}-{day.PadLeft(2, '0')}-{year}";

                string PatientLastNameTextLoc = $"{loc!["PatientLastNameTextLoc"]}";
                var actualPatientLastNameText = await _page.InputValueAsync(PatientLastNameTextLoc);

                string PatientAddress1TextLoc = $"{loc!["PatientAddress1TextLoc"]}";
                var actualPatientAddress1Text = await _page.InputValueAsync(PatientAddress1TextLoc);

                string PatientAddress2TextLoc = $"{loc!["PatientAddress2TextLoc"]}";
                var actualPatientAddress2Text = await _page.InputValueAsync(PatientAddress2TextLoc);

                string PatientCityTextLoc = $"{loc!["PatientCityTextLoc"]}";
                var actualPatientCityText = await _page.InputValueAsync(PatientCityTextLoc);

                string PatientStateTextLoc = $"{loc!["PatientStateTextLoc"]}";
                var actualPatientStateText = await _page.Locator(PatientStateTextLoc).InnerTextAsync();

                string PatientZipCodeTextLoc = $"{loc!["PatientZipCodeTextLoc"]}";
                var actualPatientZipCodeText = await _page.InputValueAsync(PatientZipCodeTextLoc);

                string PatientPhoneTextLoc = $"{loc!["PatientPhoneTextLoc"]}";
                var actualPatientPhoneText = await _page.InputValueAsync(PatientPhoneTextLoc);

                string PatientMobileTextLoc = $"{loc!["PatientMobileTextLoc"]}";
                var actualPatientMobileText = await _page.InputValueAsync(PatientMobileTextLoc);

                string PatientFaxNoTextLoc = $"{loc!["PatientFaxNoTextLoc"]}";
                var actualPatientFaxNoText = await _page.InputValueAsync(PatientFaxNoTextLoc);

                string PatientSocialSecurityNumberTextLoc = $"{loc!["PatientSocialSecurityNumberTextLoc"]}";
                var actualPatientSocialSecurityNumberText = await _page.InputValueAsync(PatientSocialSecurityNumberTextLoc);

                string PatientDLIDTextLoc = $"{loc!["PatientDLIDTextLoc"]}";
                var actualPatientDLIDText = await _page.InputValueAsync(PatientDLIDTextLoc);


                // ✅ Also validate if PatientDetailsRequestModel_ViewPatientDemoGraphicPage (_patientDetailsRequestModel_ViewPatientDemoGraphicPage) Keys Match with Requisition Page Patient Info Keys

                // ✅ Compare each property with the actual values
                var expectedState = GetUSAStates.Normalize(_patientDetailsRequestModel_ViewPatientDemoGraphicPage.State!);
                var actualState = GetUSAStates.Normalize(actualPatientStateText);

                bool isMatching =
                    expectedState == actualState &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.FirstName == actualPatientFirstName &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.DOB == actualPatientDOB &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.LastName == actualPatientLastNameText &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.Address1 == actualPatientAddress1Text &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.Address2 == actualPatientAddress2Text &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.City == actualPatientCityText &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.ZipCode == actualPatientZipCodeText &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.Mobile == actualPatientMobileText &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.FaxNo == actualPatientFaxNoText &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.SocialSecurityNo == actualPatientSocialSecurityNumberText &&
                    _patientDetailsRequestModel_ViewPatientDemoGraphicPage.DLID == actualPatientDLIDText;


                if (!isMatching)
                {
                    throw new Exception("Variation_AdminEntry - RunSelectPatientDetailsJourneyTests - Either Patient Info Not Populated Or Matched.");
                }
                else
                {
                    isViewPatientDemographicInfoMatchWithReqPagePatientInfo = true;
                }



                // ✅ Return final result including the actual patient first name
                return new SelectPatientDetails
                {
                    ListOfResponseCodesOnSelectPatientDetailsEvent = listOfResponseCodesOnSelectPatientDetailsEvent,
                    TestDuration = testDuration,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = null,
                    ApiLogs = apiLogs,
                    IsViewPatientDemographicInfoMatchWithReqPagePatientInfo = isViewPatientDemographicInfoMatchWithReqPagePatientInfo
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception in RunSelectPatientDetailsJourneyTests: {ex.GetType().Name} - {ex.Message}", ex);
            }
        }
        public async Task<SelectBillingInfo> RunSelectBillingInfoJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnSelectBillingInfoEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null;
                bool IsSuccessfulBillingInfoSelected = false;

                var currentUrl = _page.Url;

                if (currentUrl != pageUrls!["RequisitionPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");

                // ✅ Define API endpoints to intercept
                var requestURLs = new[]
                {
                    apiURLS!["GetInsuranceProvidersAPI"],      // Optional/general API
                    apiURLS!["ByFailityIDandInsuranceIdAPI"], // Core API
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run the journey
                await SelectBillingInfoJourney();

                // ✅ Wait for network + loader
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunSelectBillingInfoJourneyTests", _settings.BrowserSettings.DefaultTimeout, "", false );
                }
                catch
                {
                    stopwatch.Stop();
                    return new SelectBillingInfo
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnSelectBillingInfoEvent = listOfResponseCodesOnSelectBillingInfoEvent,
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

                    await utilities.ProcessStatusCodeResponseTasksAsync(
                        listOfResponseCodesOnSelectBillingInfoEvent,
                        requestURLs,
                        responseTasks
                    );

                    // Log API responses for reporting
                    apiLogs = requestURLs
                        .Zip(listOfResponseCodesOnSelectBillingInfoEvent, (url, code) => new { url, code })
                        .ToList();
                }

                // ✅ Core API validation (last API in list)
                isCoreApiSuccess = listOfResponseCodesOnSelectBillingInfoEvent.Count > 0 &&
                                   listOfResponseCodesOnSelectBillingInfoEvent.Last() == 200;

                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnSelectBillingInfoEvent.Take(listOfResponseCodesOnSelectBillingInfoEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);


                // ✅---------------------- UI Validation--------------------------------------
               
                // ✅ Billing Information - SelfPay Checkbox
                string billingTypeOptionSelfPayXpath;
                billingTypeOptionSelfPayXpath = $"{loc!["BillingTypeOptionSelfPayXpath"]}";

                var selfPayLocator = _page.Locator(billingTypeOptionSelfPayXpath);

                if (await selfPayLocator.IsCheckedAsync())
                {
                    IsSuccessfulBillingInfoSelected = true;
                }
                else
                {
                    throw new Exception("❌ Variation_AdminEntry - SelectBillingInfoJourney - SelfPay checkbox was NOT checked.");
                }

                // ✅ Return final result
                return new SelectBillingInfo
                {
                    ListOfResponseCodesOnSelectBillingInfoEvent = listOfResponseCodesOnSelectBillingInfoEvent,
                    TestDuration = testDuration,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess,
                    IsSuccessfulBillingInfoSelected = IsSuccessfulBillingInfoSelected,
                    ApiLogs = apiLogs
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception in RunSelectBillingInfoJourneyTests: {ex.GetType().Name} - {ex.Message}", ex);
            }
        }
        public async Task<PopulatePhysicianAndOrderInfo> RunPopulatePhysicianAndOrderInfoJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);
                TimeSpan? testDuration = null;
                bool isSuccessfulDataPopulated = false;
                bool isPhyisicianValExost = false;
                bool isNormalChecboxValChecked = false;
                bool isDateOfCollectionValExist = false;
                bool isDateReceivedValExist = false;
                bool isCollectionTimeValExist = false;
                bool isOfficeStaffChecboxValChecked = false;
                bool isStatOrderChecboxValChecked = false;

                var currentUrl = _page.Url;

                if (currentUrl == pageUrls!["RequisitionPageURL"])
                {

                    // ✅ Start stopwatch
                    var stopwatch = utilities.StartStopwatch();

                    // ✅ Run the journey
                    await PopulatePhysicianAndOrderInfoJourney();

                    stopwatch.Stop();


                    // ✅------------------UI Validation-----------------------------------------------
                    string physicianNameTestData = $"{test!["PhysicianName"]}";
                    string physicianIDTestData = $"{test["PhysicianID"]}";
                    string physicianDropdown = $"{loc!["PhysicianDropdown"]}";
                    string timeOfCollection = $"{loc["TimeOfCollection"]}";
                    string collectionTimeTestData = $"{test["CollectionTime"]}";
                    string dateReceived = $"{loc["DateReceived"]}";
                    string officeStaffCheckbox = $"{loc!["OfficeStaffCheckbox"]}";
                    string noCheckbox = $"{loc!["statNoCheckbox"]}";
                    string normalCheckbox = $"{loc!["NormalCheckbox"]}";
                    string collectionDate = $"{loc["CollectionDate"]}";

                    // ✅ VALIDATE physician was selected
                    string physicianDropdownLocator = $"{loc!["PhysicianDropdownTextLoc"]}";
                    var actualphysicianDropdownVal = await _page.Locator(physicianDropdownLocator).InnerTextAsync();
                    bool hasactualphysicianDropdownVal = !string.IsNullOrWhiteSpace(actualphysicianDropdownVal);

                    if (!hasactualphysicianDropdownVal)
                    {
                        throw new Exception("❌ Variation_AdminEntry - PopulateRemainingDataJourney Facilty Dropdown has no visible value.");
                    }
                    else
                    {
                        isPhyisicianValExost = true;
                    }

                    // ✅ Order Information - Normal Checkbox
                    var normalLocator = _page.Locator(normalCheckbox);

                    if (await normalLocator.IsCheckedAsync())
                    {
                        isNormalChecboxValChecked = true;
                    }
                    else
                    {
                        throw new Exception("❌ ❌ Variation_AdminEntry - PopulateRemainingDataJourney - Normal checkbox was NOT checked.");
                    }

                    // ✅ Collection Date Selection

                    string dateOfCollectionTextLoc = $"{loc!["DateOfCollectionTextLoc"]}";
                    var dateOfCollectionTextVal = await _page.Locator(dateOfCollectionTextLoc).InnerTextAsync();
                    bool hasactualdateOfCollectionTextVal = !string.IsNullOrWhiteSpace(dateOfCollectionTextVal);

                    if (!hasactualdateOfCollectionTextVal)
                    {
                        throw new Exception("❌ Variation_AdminEntry - PopulateRemainingDataJourney DateOfCollection has no visible value.");
                    }
                    else
                    {
                        isDateOfCollectionValExist = true;
                    }


                    // ✅ Collection Time Field Validation

                    string filledTime = await _page.InputValueAsync(timeOfCollection);

                    if (filledTime == collectionTimeTestData)
                    {
                        isCollectionTimeValExist = true;
                    }
                    else
                    {
                        throw new Exception("❌ Variation_AdminEntry - PopulateRemainingDataJourney - Time of collection not filled correctly.");
                    }

                    // ✅ Date Received Selection

                    string ReceivedCollectionTextLoc = $"{loc!["DateReceivedTextLoc"]}";
                    var ReceivedCollectionTexVal = await _page.Locator(ReceivedCollectionTextLoc).InnerTextAsync();
                    bool hasactualReceivedCollectionTexVal = !string.IsNullOrWhiteSpace(ReceivedCollectionTexVal);

                    if (!hasactualReceivedCollectionTexVal)
                    {
                        throw new Exception("❌ Variation_AdminEntry - PopulateRemainingDataJourney DateReceived has no visible value.");
                    }
                    else
                    {
                        isDateReceivedValExist = true;
                    }


                    // ✅ Office Staff Checkbox

                    var officeStaff = _page.Locator(officeStaffCheckbox);

                    if (await officeStaff.IsCheckedAsync())
                    {
                        isOfficeStaffChecboxValChecked = true;
                    }
                    else
                    {
                        throw new Exception("❌ Variation_AdminEntry - PopulateRemainingDataJourney - Office Staff checkbox NOT checked.");
                    }


                    // ✅ StatOrder Checkbox

                    var noCheckboxLocator = _page.Locator(noCheckbox);

                    if (await noCheckboxLocator.IsCheckedAsync())
                    {
                        isStatOrderChecboxValChecked = true;
                    }
                    else
                    {
                        throw new Exception("❌ Variation_AdminEntry - PopulateRemainingDataJourney - StatOrder checkbox NOT checked.");
                    }

                    bool areAllPopulated =
                    isPhyisicianValExost &&
                    isCollectionTimeValExist &&
                    isDateOfCollectionValExist &&
                    isDateReceivedValExist &&
                    isNormalChecboxValChecked &&
                    isOfficeStaffChecboxValChecked &&
                    isStatOrderChecboxValChecked;

                    if (areAllPopulated)
                    {
                        isSuccessfulDataPopulated = true;
                    }
                    else
                    {
                        throw new Exception("❌ Variation_AdminEntry - PopulateRemainingDataJourney - Data fro fields not populated.");
                    }
                }
                else
                {
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");
                }

                return new PopulatePhysicianAndOrderInfo
                {
                    TestDuration = testDuration,
                    IsSuccessfulDataPopulated = isSuccessfulDataPopulated
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - [ERROR] Exception in RunPopulateRemainingDataJourneyTests: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }
        public async Task<SelectToxRequisitionDetails> RunSelectToxRequisitionCheckboxJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);
                TimeSpan? testDuration = null;
                bool isSuccessfulCheckboxClicked = false;

                var currentUrl = _page.Url;

                if (currentUrl == pageUrls!["RequisitionPageURL"])
                {

                    // ✅ Start stopwatch
                    var stopwatch = utilities.StartStopwatch();

                    // ✅ Run the journey
                    var isSuccess = await SelectToxRequisitionCheckboxJourney();

                    stopwatch.Stop();

                    // ✅ Validate the operation
                    if (isSuccess)
                    {
                        isSuccessfulCheckboxClicked = true;
                    }
                    else
                    {
                        isSuccessfulCheckboxClicked = false;
                        Console.WriteLine("Variation_AdminEntry - RunSelectToxRequisitionDetailsJourneyyTests - [FAILURE] To mark the checbox ticked.");
                    }
                }
                else
                {
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");
                }

                return new SelectToxRequisitionDetails
                {
                    TestDuration = testDuration,
                    IsSuccessfulCheckboxClicked = isSuccessfulCheckboxClicked
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - [ERROR] Exception in RunSelectToxRequisitionDetailsJourneyyTests: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }
        public async Task<GenerateSpecimenInfo> RunGenerateSpecimenInfoJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnGenerateSpecimenInfoEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null;
                bool isSuccessfulSpecimenInfoPopulated = false;

                var currentUrl = _page.Url;

                if (currentUrl != pageUrls!["RequisitionPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");

                // ✅ Define API endpoints to intercept
                var requestURLs = new[]
                {
                    apiURLS!["GenerateSpecimenIdAPI"], // Optional/general API
                    apiURLS!["CheckSpecimenIdAPI"],    // Core API
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run the journey
                await GenerateSpecimenInfoJourney();

                // ✅ Wait for network + loader
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunGenerateSpecimenInfoJourneyTests",  _settings.BrowserSettings.DefaultTimeout,   "",  false );
                }
                catch
                {
                    stopwatch.Stop();
                    return new GenerateSpecimenInfo
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnGenerateSpecimenInfoEvent = listOfResponseCodesOnGenerateSpecimenInfoEvent,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                        IsSuccessfulSpecimenInfoPopulated = false
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(
                        listOfResponseCodesOnGenerateSpecimenInfoEvent,
                        requestURLs,
                        responseTasks
                    );

                    // Log API responses for reporting
                    apiLogs = requestURLs
                        .Zip(listOfResponseCodesOnGenerateSpecimenInfoEvent, (url, code) => new { url, code })
                        .ToList();
                }

                // ✅ Core API validation (last API in list)
                isCoreApiSuccess = listOfResponseCodesOnGenerateSpecimenInfoEvent.Count > 0 &&
                                   listOfResponseCodesOnGenerateSpecimenInfoEvent.Last() == 200;

                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnGenerateSpecimenInfoEvent
                    .Take(listOfResponseCodesOnGenerateSpecimenInfoEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);

                // ✅ UI Validation
                var specimenIdValue = await _page
                .GetByRole(AriaRole.Textbox, new() { NameString = "Specimen ID" })
                .InputValueAsync();

                bool hasValue = !string.IsNullOrWhiteSpace(specimenIdValue);

                if (!hasValue)
                {
                    throw new Exception("Variation_AdminEntry - RunGenerateSpecimenInfoJourneyTests - Specimen textbox has no visible value.");
                }
                else
                {
                    isSuccessfulSpecimenInfoPopulated = true;
                }

                // ✅ Return final result
                return new GenerateSpecimenInfo
                {
                    ListOfResponseCodesOnGenerateSpecimenInfoEvent = listOfResponseCodesOnGenerateSpecimenInfoEvent,
                    TestDuration = testDuration,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess,
                    ApiLogs = apiLogs,
                    IsSuccessfulSpecimenInfoPopulated = isSuccessfulSpecimenInfoPopulated
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception in RunGenerateSpecimenInfoJourneyTests: {ex.GetType().Name} - {ex.Message}", ex);
            }
        }
        public async Task<GenerateICDCode> RunGenerateICDCodeJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnGenerateICDCodeEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null;
                bool isSuccessfulDiagnosisCodesDataTableValFill = false;
                var currentUrl = _page.Url;

                if (currentUrl != pageUrls!["RequisitionPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");

                // ✅ Define API endpoints to intercept
                var requestURLs = new[]
                {
                     apiURLS!["SearchICD10API"], // Only API, considered core
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run the journey
                await GenerateICDCodeJourney();

                // ✅ Wait for network + loader
                try
                {
                    await utilities.WaitForNetworkActivityComplete(  _page,  "RunGenerateICDCodeJourneyTests",   _settings.BrowserSettings.DefaultTimeout,    "",    false   );
                }
                catch
                {
                    stopwatch.Stop();
                    return new GenerateICDCode
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnGenerateICDCodeEvent = listOfResponseCodesOnGenerateICDCodeEvent,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                        IsSuccessfulDiagnosisCodesDataTableValFill = false
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(
                        listOfResponseCodesOnGenerateICDCodeEvent,
                        requestURLs,
                        responseTasks
                    );

                    // Log API responses for reporting
                    apiLogs = requestURLs
                        .Zip(listOfResponseCodesOnGenerateICDCodeEvent, (url, code) => new { url, code })
                        .ToList();
                }

                // ✅ Core API validation (only API in list)
                isCoreApiSuccess = listOfResponseCodesOnGenerateICDCodeEvent.Count > 0 &&
                                   listOfResponseCodesOnGenerateICDCodeEvent.All(code => code == 200);


                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnGenerateICDCodeEvent
                    .Take(listOfResponseCodesOnGenerateICDCodeEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);


                // ✅ UI Validation
                // Get the cell that contains the ICD code from JSON
                var codeCell = _page.Locator("td", new() { HasTextString = loc!["DiagnosisCodesTable_ICDCodeValLoc"] });
                var ICDCodeVal = await codeCell.InnerTextAsync();

                // Get the description cell next to it
                var descriptionCell = codeCell.Locator("xpath=following-sibling::td");
                var ICDCodeDescriptionVal = await descriptionCell.InnerTextAsync();

                bool hasValue = !string.IsNullOrWhiteSpace(ICDCodeVal) && !string.IsNullOrWhiteSpace(ICDCodeDescriptionVal);

                if (!hasValue)
                {
                    throw new Exception("Variation_AdminEntry - RunGenerateICDCodeJourneyTests - Specimen textbox has no visible value.");
                }
                else
                {
                    isSuccessfulDiagnosisCodesDataTableValFill = true;
                }

                // ✅ Return final result
                return new GenerateICDCode
                {
                    ListOfResponseCodesOnGenerateICDCodeEvent = listOfResponseCodesOnGenerateICDCodeEvent,
                    TestDuration = testDuration,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess,
                    ApiLogs = apiLogs,
                    IsSuccessfulDiagnosisCodesDataTableValFill = isSuccessfulDiagnosisCodesDataTableValFill
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception in RunGenerateICDCodeJourneyTests: {ex.GetType().Name} - {ex.Message}", ex);
            }
        }
        public async Task<PopulateToxRequisitionDetails> RunPopulateToxRequisitionDetailsJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);
                TimeSpan? testDuration = null;
                bool isSuccessfulDetailsPopulated = false;

                var currentUrl = _page.Url;

                if (currentUrl == pageUrls!["RequisitionPageURL"])
                {

                    // ✅ Start stopwatch
                    var stopwatch = utilities.StartStopwatch();

                    // ✅ Run the journey
                    var isSuccess = await PopulateToxRequisitionDetailsJourney();

                    stopwatch.Stop();

                    // ✅ Validate the operation
                    if (isSuccess)
                    {
                        isSuccessfulDetailsPopulated = true;
                    }
                    else
                    {
                        isSuccessfulDetailsPopulated = false;
                        Console.WriteLine("Variation_AdminEntry - RunPopulateToxRequisitionDetailsJourneyTests - [FAILURE] To populate the details.");
                    }
                }
                else
                {
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");
                }

                return new PopulateToxRequisitionDetails
                {
                    TestDuration = testDuration,
                    IsSuccessfulDetailsPopulated = isSuccessfulDetailsPopulated
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Variation_AdminEntry - [ERROR] Exception in RunPopulateToxRequisitionDetailsJourneyTests: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }
        public async Task<ReachOntoPatientDemographicList> RunReachOntoPatientDemographicListPageJourneyTests()
        { 
            try
            {
                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnReachOntoPatientDemographicListEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null; // optional, null since only one API here
                bool isSuccessfulIRedirectionToPatientDemographicPage = false;


                // ✅ Define APIs to intercept (single core API)
                var requestURLs = new[]
                {
                    apiURLS!["TabsConfigurationAPI"],
                    apiURLS!["GetAllPatientsV2API"]
                };


                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run journey
                var newTab =  await ReachOntoPatientDemographicListPageJourney();

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, newTab);

                newTab!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                var currentUrl = newTab.Url;

                // ✅ Check starting page
                if (currentUrl != pageUrls!["PatientDemographicListPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["PatientDemographicListPageURL"]}.");

                // ✅ Wait for network + UI element
                try
                {
                    await utilities.WaitForNetworkActivityComplete(newTab, "RunReachOntoPatientDemographicListPageJourneyTests", _settings.BrowserSettings.DefaultTimeout, loc!["PatientDemographicButtonXpath"], true);
                }
                catch
                {
                    stopwatch.Stop();
                    return new ReachOntoPatientDemographicList
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnReachOntoPatientDemographicListEvent = listOfResponseCodesOnReachOntoPatientDemographicListEvent,
                        IsSuccessfulIRedirectionToPatientDemographicPage = false,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                        NewTab = null
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(listOfResponseCodesOnReachOntoPatientDemographicListEvent, requestURLs, responseTasks);

                    // Log API responses (for reporting)
                    apiLogs = requestURLs.Zip(listOfResponseCodesOnReachOntoPatientDemographicListEvent, (url, code) => new { url, code }).ToList();
                }

                // ✅ Validate core API (first and only API)
                isCoreApiSuccess = listOfResponseCodesOnReachOntoPatientDemographicListEvent.Count > 0 && listOfResponseCodesOnReachOntoPatientDemographicListEvent[0] == 200;

                // ✅ Validate UI Redirection Success
                await newTab.WaitForURLAsync($"{pageUrls["PatientDemographicListPageURL"]}**", new PageWaitForURLOptions { Timeout = _settings.BrowserSettings.DefaultTimeout });

                currentUrl = newTab.Url;

                if (currentUrl.Contains($"{pageUrls["PatientDemographicListPageURL"]}"))
                {
                    await newTab.Locator(loc["PatientDemographicButtonXpath"]).WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout,
                        State = WaitForSelectorState.Visible
                    });

                    isSuccessfulIRedirectionToPatientDemographicPage = true;
                }
                else
                {
                    throw new Exception($"Failed to navigate to PatientDemographicList. Expected: {pageUrls["PatientDemographicListPageURL"]}");
                }

                // ✅ Return final result
                return new ReachOntoPatientDemographicList
                {
                    ListOfResponseCodesOnReachOntoPatientDemographicListEvent = listOfResponseCodesOnReachOntoPatientDemographicListEvent,
                    TestDuration = testDuration,
                    IsSuccessfulIRedirectionToPatientDemographicPage = isSuccessfulIRedirectionToPatientDemographicPage,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess, // remains null for single API
                    ApiLogs = apiLogs,
                    NewTab = newTab
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in RunReachOntoPatientDemographicListPageJourneyTests: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }
        public async Task<SearchPatientRecord> RunSearchPatientRecordJourneyTests(IPage newTab)
        {
            try
            {
                newTab!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnSearchPatientRecordEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool isSuccessfulISearchPatientRecord = false;

                var currentUrl = newTab.Url;

                if (currentUrl != pageUrls!["PatientDemographicListPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["PatientDemographicListPageURL"]}.");

                // ✅ Define API endpoints to intercept
                var requestURLs = new[]
                {
                    apiURLS!["GetAllPatientsV2API"]
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, newTab);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run the journey
                await SearchPatientRecordJourney(newTab);

                // ✅ Wait for network + loader
                try
                {
                    await utilities.WaitForNetworkActivityComplete(
                        newTab,
                        "RunSearchPatientRecordJourneyTests",
                        _settings.BrowserSettings.DefaultTimeout,
                        "",
                        false
                    );
                }
                catch
                {
                    stopwatch.Stop();
                    return new SearchPatientRecord
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnSearchPatientRecordEvent = listOfResponseCodesOnSearchPatientRecordEvent,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(
                        listOfResponseCodesOnSearchPatientRecordEvent,
                        requestURLs,
                        responseTasks
                    );

                    // Log API responses for reporting
                    apiLogs = requestURLs
                        .Zip(listOfResponseCodesOnSearchPatientRecordEvent, (url, code) => new { url, code })
                        .ToList();
                }

                // ✅ Core API validation
                isCoreApiSuccess = listOfResponseCodesOnSearchPatientRecordEvent.Count > 0 &&
                                   listOfResponseCodesOnSearchPatientRecordEvent[0] == 200;

                // ✅ UI Validation - Get Patient First Name
                string PatientDemoGraphic_FirstNameLOC = $"{loc!["PatientDemoGraphic_FirstNameLOC"]}";
                var PatientDemoGraphic_FirstName = await newTab.Locator(PatientDemoGraphic_FirstNameLOC).InnerTextAsync();

                string PatientDemoGraphic_dateOfBirthLOC = $"{loc!["PatientDemoGraphic_dateOfBirthLOC"]}";
                var PatientDemoGraphic_dateOfBirth = await newTab.Locator(PatientDemoGraphic_dateOfBirthLOC).InnerTextAsync();

                bool hasValue = !string.IsNullOrWhiteSpace(PatientDemoGraphic_FirstName) && !string.IsNullOrWhiteSpace(PatientDemoGraphic_dateOfBirth);

                if (!hasValue)
                {
                    throw new Exception("Variation_AdminEntry - RunSearchPatientRecordJourneyTests - Te has no visible value.");
                }
                else
                {
                    isSuccessfulISearchPatientRecord = true;
                }

                // ✅ Return final result including the actual patient first name
                return new SearchPatientRecord
                {
                    ListOfResponseCodesOnSearchPatientRecordEvent = listOfResponseCodesOnSearchPatientRecordEvent,
                    TestDuration = testDuration,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = null,
                    ApiLogs = apiLogs,
                    IsSuccessfulISearchPatientRecord = isSuccessfulISearchPatientRecord
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception in RunSearchPatientRecordJourneyTests: {ex.GetType().Name} - {ex.Message}", ex);
            }
        }
        public async Task<ViewPatientDemographicListPage> RunReachOntoViewPatientDemographicListPageJourneyTests(IPage newTab)
        {
            try
            {
                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnViewPatientDemographicListPageEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null; // optional, null since only one API here
                bool isSuccessfulIViewPatientDemographicListPage = false;
                bool isSuccessfulIMandatoryPatientDetailsPopulate = false;

                // ✅ Define APIs to intercept (single core API)
                var requestURLs = new[]
                {
                    apiURLS!["ViewPatientAPI"],
                };


                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run journey
                await ReachOntoViewPatientDemographicListPageJourney(newTab);

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, newTab);

                newTab!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                var currentUrl = newTab.Url;

                // ✅ Check if current URL contains the static path from JSON
                var expectedPartialUrl = pageUrls!["ViewPatientDemographicListPageURL"];
                // "view-patient-demographics-patient"

                if (!currentUrl.Contains(expectedPartialUrl, StringComparison.OrdinalIgnoreCase))
                {
                    throw new Exception(
                        $"Expected URL containing '{expectedPartialUrl}', but actual URL was: {currentUrl}"
                    );
                }



                // ✅ Wait for network + UI element
                try
                {
                    await utilities.WaitForNetworkActivityComplete(newTab, "RunReachOntoViewPatientDemographicListPageJourneyTests", _settings.BrowserSettings.DefaultTimeout, loc!["ViewPatientDemographicListItemLoc"], true);
                }
                catch
                {
                    stopwatch.Stop();
                    return new ViewPatientDemographicListPage
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnViewPatientDemographicListPageEvent = listOfResponseCodesOnViewPatientDemographicListPageEvent,
                        IsSuccessfulIViewPatientDemographicListPage = false,
                        IsSuccessfulIMandatoryPatientDetailsPopulate = false,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,

                        PatientDetailsResponse = new PatientDetailsResponseModel
                        {
                            FirstName = null,
                            LastName = null,
                            DOB = null,
                            Gender = null,
                            Address1 = null,
                            Address2 = null,
                            City = null,
                            State = null,
                            ZipCode = null,
                            FaxNo = null,
                            Mobile = null,
                            SocialSecurityNo = null,
                            DLID = null
                        }
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(listOfResponseCodesOnViewPatientDemographicListPageEvent, requestURLs, responseTasks);

                    // Log API responses (for reporting)
                    apiLogs = requestURLs.Zip(listOfResponseCodesOnViewPatientDemographicListPageEvent, (url, code) => new { url, code }).ToList();
                }

                // ✅ Validate core API (first and only API)
                isCoreApiSuccess = listOfResponseCodesOnViewPatientDemographicListPageEvent.Count > 0 && listOfResponseCodesOnViewPatientDemographicListPageEvent[0] == 200;

                // ✅ Validate UI Redirection Success
                await newTab.WaitForURLAsync(
                    $"**/{pageUrls["ViewPatientDemographicListPageURL"]}/**",
                    new PageWaitForURLOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout
                    }
                );

                currentUrl = newTab.Url;
                if (currentUrl.Contains($"{pageUrls["ViewPatientDemographicListPageURL"]}"))
                {
                    await newTab.Locator(loc["ViewPatientDemographicListItemLoc"]).WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout,
                        State = WaitForSelectorState.Visible
                    });

                    isSuccessfulIViewPatientDemographicListPage = true;
                }
                else
                {
                    throw new Exception($"Failed to navigate to ViewPatientDemographicList. Expected: {pageUrls["ViewPatientDemographicListPageURL"]}");
                }


                // ✅ Validate the mandatory fields to have values for within ViewPatientDemographics Page
                string ViewPatientDemographicList_FirstNameLOC = $"{loc!["ViewPatientDemographicList_FirstNameLOC"]}";
                var actualViewPatientDemographicList_FirstNameLOC = await newTab.Locator(ViewPatientDemographicList_FirstNameLOC).InnerTextAsync();

                string ViewPatientDemographicList_LastNameLOC = $"{loc!["ViewPatientDemographicList_LastNameLOC"]}";
                var actualViewPatientDemographicList_LastNameLOC = await newTab.Locator(ViewPatientDemographicList_LastNameLOC).InnerTextAsync();

                string ViewPatientDemographicList_DOBLOC = $"{loc!["ViewPatientDemographicList_DOBLOC"]}";
                var actualViewPatientDemographicList_DOBLOC = await newTab.Locator(ViewPatientDemographicList_DOBLOC).InnerTextAsync();

                //Validate the mandatory fields against patient to must have to be populated
                bool hasValue =
                    !string.IsNullOrWhiteSpace(actualViewPatientDemographicList_FirstNameLOC) &&
                    !string.IsNullOrWhiteSpace(actualViewPatientDemographicList_LastNameLOC) &&
                    !string.IsNullOrWhiteSpace(actualViewPatientDemographicList_DOBLOC);

                if (!hasValue)
                {
                    throw new Exception("Facilty Dropdown has no visible value.");
                }
                else
                {
                    isSuccessfulIMandatoryPatientDetailsPopulate = true;
                }


                // ✅ Grab the Patient Info From DOM and Pass it to ViewPatientDemographicListPage
                string ViewPatientDemographicList_GenderLOC = $"{loc!["ViewPatientDemographicList_GenderLOC"]}";
                var actualViewPatientDemographicList_GenderLOC = await newTab.Locator(ViewPatientDemographicList_GenderLOC).InnerTextAsync();

                string ViewPatientDemographicList_Address1_LOC = $"{loc!["ViewPatientDemographicList_Address1_LOC"]}";
                var actualViewPatientDemographicList_Address1_LOC = await newTab.Locator(ViewPatientDemographicList_Address1_LOC).InnerTextAsync();

                string ViewPatientDemographicList_Address2_LOC = $"{loc!["ViewPatientDemographicList_Address2_LOC"]}";
                var actualViewPatientDemographicList_Address2_LOC = await newTab.Locator(ViewPatientDemographicList_Address2_LOC).InnerTextAsync();

                string ViewPatientDemographicList_CityLOC = $"{loc!["ViewPatientDemographicList_CityLOC"]}";
                var actualViewPatientDemographicList_CityLOC = await newTab.Locator(ViewPatientDemographicList_CityLOC).InnerTextAsync();

                string ViewPatientDemographicList_StateLOC = $"{loc!["ViewPatientDemographicList_StateLOC"]}";
                var actualViewPatientDemographicList_StateLOC = await newTab.Locator(ViewPatientDemographicList_StateLOC).InnerTextAsync();

                string ViewPatientDemographicList_ZipCodeLOC = $"{loc!["ViewPatientDemographicList_ZipCodeLOC"]}";
                var actualViewPatientDemographicList_ZipCodeLOC = await newTab.Locator(ViewPatientDemographicList_ZipCodeLOC).InnerTextAsync();

                string ViewPatientDemographicList_FaxNoLOC = $"{loc!["ViewPatientDemographicList_FaxNoLOC"]}";
                var actualViewPatientDemographicList_FaxNoLOC = await newTab.Locator(ViewPatientDemographicList_FaxNoLOC).InnerTextAsync();

                string ViewPatientDemographicList_MobileLOC = $"{loc!["ViewPatientDemographicList_MobileLOC"]}";
                var actualViewPatientDemographicList_MobileLOC = await newTab.Locator(ViewPatientDemographicList_MobileLOC).InnerTextAsync();

                string ViewPatientDemographicList_SocialSecurityLOC = $"{loc!["ViewPatientDemographicList_SocialSecurityLOC"]}";
                var actualViewPatientDemographicList_SocialSecurityLOC = await newTab.Locator(ViewPatientDemographicList_SocialSecurityLOC).InnerTextAsync();

                string ViewPatientDemographicList_DLIDLOC = $"{loc!["ViewPatientDemographicList_DLIDLOC"]}";
                var actualViewPatientDemographicList_DLIDLOC = await newTab.Locator(ViewPatientDemographicList_DLIDLOC).InnerTextAsync();


                // ✅ Return final result
                return new ViewPatientDemographicListPage
                {
                    ListOfResponseCodesOnViewPatientDemographicListPageEvent = listOfResponseCodesOnViewPatientDemographicListPageEvent,
                    TestDuration = testDuration,
                    IsSuccessfulIViewPatientDemographicListPage = isSuccessfulIViewPatientDemographicListPage,
                    IsSuccessfulIMandatoryPatientDetailsPopulate = isSuccessfulIMandatoryPatientDetailsPopulate,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess, // remains null for single API
                    ApiLogs = apiLogs,

                    PatientDetailsResponse = new PatientDetailsResponseModel
                    {
                        FirstName = actualViewPatientDemographicList_FirstNameLOC,
                        LastName = actualViewPatientDemographicList_LastNameLOC,
                        DOB = actualViewPatientDemographicList_DOBLOC,
                        Gender = actualViewPatientDemographicList_GenderLOC,
                        Address1 = actualViewPatientDemographicList_Address1_LOC,
                        Address2 = actualViewPatientDemographicList_Address2_LOC,
                        City = actualViewPatientDemographicList_CityLOC,
                        State = actualViewPatientDemographicList_StateLOC,
                        ZipCode = actualViewPatientDemographicList_ZipCodeLOC,
                        FaxNo = actualViewPatientDemographicList_FaxNoLOC,
                        Mobile = actualViewPatientDemographicList_MobileLOC,
                        SocialSecurityNo = actualViewPatientDemographicList_SocialSecurityLOC,
                        DLID = actualViewPatientDemographicList_DLIDLOC
                    }
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] Exception in RunReachOntoViewPatientDemographicListPageJourneyTests: {ex.GetType().Name} - {ex.Message}");
                throw;
            }
        }
        public async Task<SubmitRequistionForm> RunSubmitRequistionFormJourneyTests()
        {
            try
            {
                _page!.SetDefaultTimeout(_settings!.BrowserSettings.DefaultTimeout);

                TimeSpan? testDuration = null;
                List<int> listOfResponseCodesOnSubmitRequistionFormEvent = new();
                object? apiLogs = null;
                bool isCoreApiSuccess = false;
                bool? isGeneralApiSuccess = null;
                bool isSuccessfulIRequistionFormSubmitted = false;
                bool isSuccessfulReqDataMatchWithVeiwReqFormData = false;

                var currentUrl = _page.Url;

                if (currentUrl != pageUrls!["RequisitionPageURL"])
                    throw new Exception($"Not on expected page: {pageUrls["RequisitionPageURL"]}.");

                // ✅ Define API endpoints to intercept
                var requestURLs = new[]
                {
                    apiURLS!["GetInsuranceProvidersAPI"] // Single API, considered core
                };

                // ✅ Intercept
                var responseTasks = utilities.WaitForServiceResponse(requestURLs, _page);

                // ✅ Start stopwatch
                var stopwatch = utilities.StartStopwatch();

                // ✅ Run the journey
                var ReqFormResponseFieldsTextModel = await SubmitRequistionFormJourney();

                // ✅ Wait for network + loader
                try
                {
                    await utilities.WaitForNetworkActivityComplete(_page, "RunSubmitRequistionFormJourneyTests", _settings.BrowserSettings.DefaultTimeout, loc!["ReqSubmissionSuccess_ReviewReqFormHeaderLoc"], true);
                }
                catch
                {
                    stopwatch.Stop();
                    return new SubmitRequistionForm
                    {
                        TestDuration = stopwatch.Elapsed,
                        ListOfResponseCodesOnSubmitRequistionFormEvent = listOfResponseCodesOnSubmitRequistionFormEvent,
                        IsCoreApiSuccess = false,
                        IsGeneralApiSuccess = null,
                        ApiLogs = null,
                        IsSuccessfulIRequistionFormSubmitted = false,
                        IsSuccessfulReqDataMatchWithVeiwReqFormData = false,
                        UIValidationErrors = new List<string>(),
                        ReqFormDetailsResponse = new ReqFormDetailsResponseModel()
                        {
                            Address1 = null,
                            Address2 = null,
                            BillingType = null,
                            City = null,
                            CollectedBy = null,
                            DateOfCollection = null,
                            DateReceived = null,
                            DOB = null,
                            Facility = null,
                            FirstName = null,
                            Gender = null,
                            ICDCode = null,
                            ICDCodeDescription = null,
                            InsuranceType = null,
                            LabName = null,
                            LabType = null,
                            LastName = null,
                            Mobile = null,
                            Option1 = null,
                            Option2 = null,
                            OrderType = null,
                            PanelName = null,
                            Phone = null,
                            Physician = null,
                            ReqType = null,
                            SpecimenId = null,
                            SpecimenType = null,
                            StartOrder = null,
                            State = null,
                            TimeOfCollection = null,
                            ZipCode = null
                        }
                    };
                }

                // ✅ Wait for responses
                if (responseTasks != null)
                {
                    await Task.WhenAll(responseTasks);
                    testDuration = stopwatch.Elapsed;

                    await utilities.ProcessStatusCodeResponseTasksAsync(
                        listOfResponseCodesOnSubmitRequistionFormEvent,
                        requestURLs,
                        responseTasks
                    );

                    // Log API responses for reporting
                    apiLogs = requestURLs
                        .Zip(listOfResponseCodesOnSubmitRequistionFormEvent, (url, code) => new { url, code })
                        .ToList();
                }

                // ✅ Core API validation (only API in list)
                isCoreApiSuccess = listOfResponseCodesOnSubmitRequistionFormEvent.Count > 0 &&
                                   listOfResponseCodesOnSubmitRequistionFormEvent.All(code => code == 200);

                // ✅ General/optional APIs validation (all except last)
                var optionalApis = listOfResponseCodesOnSubmitRequistionFormEvent
                    .Take(listOfResponseCodesOnSubmitRequistionFormEvent.Count - 1);
                isGeneralApiSuccess = !optionalApis.Any() ? (bool?)null : optionalApis.All(code => code == 200);

                // ✅---------------------------UI Validation----------------------------------

                // ✅ Validate the URL Redirection Success
                await _page.WaitForURLAsync($"{pageUrls["RequisitionPageURL"]}**", new PageWaitForURLOptions { Timeout = _settings.BrowserSettings.DefaultTimeout });

                currentUrl = _page.Url;

                if (currentUrl.Contains($"{pageUrls["RequisitionPageURL"]}"))
                {
                    await _page.Locator(loc["ReqSubmissionSuccess_ReviewReqFormHeaderLoc"]).WaitForAsync(new LocatorWaitForOptions
                    {
                        Timeout = _settings.BrowserSettings.DefaultTimeout,
                        State = WaitForSelectorState.Visible
                    });

                    isSuccessfulIRequistionFormSubmitted = true;
                }
                else
                {
                    throw new Exception($"Failed to navigate to Review RequisitionPage. Expected: {pageUrls["RequisitionPageURL"]}");
                }

                // ✅----------------------Validate the Review Req Page Data With Req form data--------------------------

                // ✅ Grab the Req Info From Review Requisition Form
                string ReviewReqForm_PhysicianFieldTextLoc = $"{loc!["ReviewReqForm_PhysicianFieldTextLoc"]}";
                var actualReviewReqForm_PhysicianFieldTextLoc = await _page.Locator(ReviewReqForm_PhysicianFieldTextLoc).InnerTextAsync();

                string FacilityDropdownTextLoc = $"{loc!["FacilityDropdownTextLoc"]}";
                var actualFacilityDropdownTextLoc = await _page.Locator(FacilityDropdownTextLoc).InnerTextAsync();

                string ReviewReqForm_OrderTypeFieldTextLoc = $"{loc!["ReviewReqForm_OrderTypeFieldTextLoc"]}";
                var actualReviewReqForm_OrderTypeFieldTextLoc = await _page.Locator(ReviewReqForm_OrderTypeFieldTextLoc).InnerTextAsync();

                string ReviewReqForm_DateOfcollectionFieldTextLoc = $"{loc!["ReviewReqForm_DateOfcollectionFieldTextLoc"]}";
                var actualReviewReqForm_DateOfcollectionFieldTextLoc = await _page.Locator(ReviewReqForm_DateOfcollectionFieldTextLoc).InnerTextAsync();

                string ReviewReqForm_TimeOfCollectionFieldTextLoc = $"{loc!["ReviewReqForm_TimeOfCollectionFieldTextLoc"]}";
                var actualReviewReqForm_TimeOfCollectionFieldTextLoc = await _page.Locator(ReviewReqForm_TimeOfCollectionFieldTextLoc).InnerTextAsync();

                string ReviewReqForm_DateReceivedLoc = $"{loc!["ReviewReqForm_DateReceivedLoc"]}";
                var actualReviewReqForm_DateReceivedLoc = await _page.Locator(ReviewReqForm_DateReceivedLoc).InnerTextAsync();

                string ReviewReqForm_CollectedByLoc = $"{loc!["ReviewReqForm_CollectedByLoc"]}";
                var actualReviewReqForm_CollectedByLoc = await _page.Locator(ReviewReqForm_CollectedByLoc).InnerTextAsync();

                string ReviewReqForm_StatOrderLoc = $"{loc!["ReviewReqForm_StatOrderLoc"]}";
                var actualReviewReqForm_StatOrderLoc = await _page.Locator(ReviewReqForm_StatOrderLoc).InnerTextAsync();

                string ReviewReqForm_FirstNameLoc = $"{loc!["ReviewReqForm_FirstNameLoc"]}";
                var actualReviewReqForm_FirstNameLoc = await _page.Locator(ReviewReqForm_FirstNameLoc).InnerTextAsync();

                string ReviewReqForm_LastNameLoc = $"{loc!["ReviewReqForm_LastNameLoc"]}";
                var actualReviewReqForm_LastNameLoc = await _page.Locator(ReviewReqForm_LastNameLoc).InnerTextAsync();

                string ReviewReqForm_DOBLoc = $"{loc!["ReviewReqForm_DOBLoc"]}";
                var actualReviewReqForm_DOBLoc = await _page.Locator(ReviewReqForm_DOBLoc).InnerTextAsync();

                string ReviewReqForm_Address1Loc = $"{loc!["ReviewReqForm_Address1Loc"]}";
                var actualReviewReqForm_Address1Loc = await _page.Locator(ReviewReqForm_Address1Loc).InnerTextAsync();

                string ReviewReqForm_Address2Loc = $"{loc!["ReviewReqForm_Address2Loc"]}";
                var actualReviewReqForm_Address2Loc = await _page.Locator(ReviewReqForm_Address2Loc).InnerTextAsync();

                string ReviewReqForm_CityLoc = $"{loc!["ReviewReqForm_CityLoc"]}";
                var actualReviewReqForm_CityLoc = await _page.Locator(ReviewReqForm_CityLoc).InnerTextAsync();

                string ReviewReqForm_StateLoc = $"{loc!["ReviewReqForm_StateLoc"]}";
                var actualReviewReqForm_StateLoc = await _page.Locator(ReviewReqForm_StateLoc).InnerTextAsync();

                string ReviewReqForm_ZipCodeLoc = $"{loc!["ReviewReqForm_ZipCodeLoc"]}";
                var actualReviewReqForm_ZipCodeLoc = await _page.Locator(ReviewReqForm_ZipCodeLoc).InnerTextAsync();

                string ReviewReqForm_PhoneLoc = $"{loc!["ReviewReqForm_PhoneLoc"]}";
                var actualReviewReqForm_PhoneLoc = await _page.Locator(ReviewReqForm_PhoneLoc).InnerTextAsync();

                string ReviewReqForm_MobileLoc = $"{loc!["ReviewReqForm_MobileLoc"]}";
                var actualReviewReqForm_MobileLoc = await _page.Locator(ReviewReqForm_MobileLoc).InnerTextAsync();

                string ReviewReqForm_GenderLoc = $"{loc!["ReviewReqForm_GenderLoc"]}";
                var actualReviewReqForm_GenderLoc = await _page.Locator(ReviewReqForm_GenderLoc).InnerTextAsync();

                string ReviewReqForm_BillingTypeLoc = $"{loc!["ReviewReqForm_BillingTypeLoc"]}";
                var actualReviewReqForm_BillingTypeLoc = await _page.Locator(ReviewReqForm_BillingTypeLoc).InnerTextAsync();

                string ReviewReqForm_LabNameLoc = $"{loc!["ReviewReqForm_LabNameLoc"]}";
                var actualReviewReqForm_LabNameLoc = await _page.Locator(ReviewReqForm_LabNameLoc).InnerTextAsync();

                string ReviewReqForm_LabTypeLoc = $"{loc!["ReviewReqForm_LabTypeLoc"]}";
                var actualReviewReqForm_LabTypeLoc = await _page.Locator(ReviewReqForm_LabTypeLoc).InnerTextAsync();

                string ReviewReqForm_SpecimenIdLoc = $"{loc!["ReviewReqForm_SpecimenIdLoc"]}";
                var actualReviewReqForm_SpecimenIdLoc = await _page.Locator(ReviewReqForm_SpecimenIdLoc).InnerTextAsync();

                string ReviewReqForm_SpecimenTypeLoc = $"{loc!["ReviewReqForm_SpecimenTypeLoc"]}";
                var actualReviewReqForm_SpecimenTypeLoc = await _page.Locator(ReviewReqForm_SpecimenTypeLoc).InnerTextAsync();

                string ReviewReqForm_AlcoholsOption1Loc = $"{loc!["ReviewReqForm_AlcoholsOption1Loc"]}";
                var actualReviewReqForm_AlcoholsOption1Loc = await _page.Locator(ReviewReqForm_AlcoholsOption1Loc).InnerTextAsync();

                string ReviewReqForm_AlcoholsOption2Loc = $"{loc!["ReviewReqForm_AlcoholsOption2Loc"]}";
                var actualReviewReqForm_AlcoholsOption2Loc = await _page.Locator(ReviewReqForm_AlcoholsOption2Loc).InnerTextAsync();

                string ReviewReqForm_ICDCodeLoc = $"{loc!["ReviewReqForm_ICDCodeLoc"]}";
                var actualReviewReqForm_ICDCodeLoc = await _page.Locator(ReviewReqForm_ICDCodeLoc).InnerTextAsync();

                string ReviewReqForm_ICDCodeDescriptionLoc = $"{loc!["ReviewReqForm_ICDCodeDescriptionLoc"]}";
                var actualReviewReqForm_ICDCodeDescriptionLoc = await _page.Locator(ReviewReqForm_ICDCodeDescriptionLoc).InnerTextAsync();

                string NewReqPage_ReqTypeLoc = $"{loc!["NewReqPage_ReqTypeLoc"]}";
                var actualNewReqPage_ReqTypeLoc = await _page.Locator(NewReqPage_ReqTypeLoc).InnerTextAsync();

                string NewReqPage_PanelNameLoc = $"{loc!["NewReqPage_PanelNameLoc"]}";
                var actualNewReqPage_PanelNameLoc = await _page.Locator(NewReqPage_PanelNameLoc).InnerTextAsync();

                // ✅ Initialize UI validation errors
                var uiValidationErrors = new List<string>();

                // ✅ Validate each field individually
                utilities.ValidateField("Physician", ReqFormResponseFieldsTextModel.Physician, actualReviewReqForm_PhysicianFieldTextLoc, uiValidationErrors);
                utilities.ValidateField("OrderType", ReqFormResponseFieldsTextModel.OrderType, actualReviewReqForm_OrderTypeFieldTextLoc, uiValidationErrors);
                utilities.ValidateField("DateOfCollection", ReqFormResponseFieldsTextModel.DateOfCollection, actualReviewReqForm_DateOfcollectionFieldTextLoc, uiValidationErrors);
                utilities.ValidateField("TimeOfCollection", ReqFormResponseFieldsTextModel.TimeOfCollection, actualReviewReqForm_TimeOfCollectionFieldTextLoc, uiValidationErrors, useContains: true);
                utilities.ValidateField("DateReceived", ReqFormResponseFieldsTextModel.DateReceived, actualReviewReqForm_DateReceivedLoc, uiValidationErrors, useContains: true);
                utilities.ValidateField("CollectedBy", ReqFormResponseFieldsTextModel.CollectedBy, actualReviewReqForm_CollectedByLoc, uiValidationErrors);
                utilities.ValidateField("StatOrder", ReqFormResponseFieldsTextModel.StartOrder, actualReviewReqForm_StatOrderLoc, uiValidationErrors);
                utilities.ValidateField("FirstName", ReqFormResponseFieldsTextModel.FirstName, actualReviewReqForm_FirstNameLoc, uiValidationErrors);
                utilities.ValidateField("LastName", ReqFormResponseFieldsTextModel.LastName, actualReviewReqForm_LastNameLoc, uiValidationErrors);
                var expectedDate = DateTime.Parse(ReqFormResponseFieldsTextModel.DOB!);
                var actualDate = DateTime.Parse(actualReviewReqForm_DOBLoc!);
                if (expectedDate != actualDate)
                    uiValidationErrors.Add($"Field 'DOB' mismatch. Expected: '{expectedDate:yyyy-MM-dd}', Actual: '{actualDate:yyyy-MM-dd}'");
                utilities.ValidateField("Address1", ReqFormResponseFieldsTextModel.Address1, actualReviewReqForm_Address1Loc, uiValidationErrors);
                utilities.ValidateField("Address2", ReqFormResponseFieldsTextModel.Address2, actualReviewReqForm_Address2Loc, uiValidationErrors);
                utilities.ValidateField("City", ReqFormResponseFieldsTextModel.City, actualReviewReqForm_CityLoc, uiValidationErrors);
                utilities.ValidateField("State", GetUSAStates.Normalize(ReqFormResponseFieldsTextModel.State!), GetUSAStates.Normalize(actualReviewReqForm_StateLoc), uiValidationErrors);
                utilities.ValidateField("ZipCode", ReqFormResponseFieldsTextModel.ZipCode, actualReviewReqForm_ZipCodeLoc, uiValidationErrors);
                utilities.ValidateField("Phone", ReqFormResponseFieldsTextModel.Phone, actualReviewReqForm_PhoneLoc, uiValidationErrors);
                utilities.ValidateField("Mobile", ReqFormResponseFieldsTextModel.Mobile, actualReviewReqForm_MobileLoc, uiValidationErrors);
                utilities.ValidateField("Gender", ReqFormResponseFieldsTextModel.Gender, actualReviewReqForm_GenderLoc, uiValidationErrors);
                utilities.ValidateField("BillingType", ReqFormResponseFieldsTextModel.BillingType, actualReviewReqForm_BillingTypeLoc, uiValidationErrors);
                utilities.ValidateField("LabName", ReqFormResponseFieldsTextModel.LabName, actualReviewReqForm_LabNameLoc, uiValidationErrors);
                utilities.ValidateField("LabType", ReqFormResponseFieldsTextModel.LabType, actualReviewReqForm_LabTypeLoc, uiValidationErrors);
                utilities.ValidateField("SpecimenId", ReqFormResponseFieldsTextModel.SpecimenId, actualReviewReqForm_SpecimenIdLoc, uiValidationErrors);
                utilities.ValidateField("SpecimenType", ReqFormResponseFieldsTextModel.SpecimenType, actualReviewReqForm_SpecimenTypeLoc, uiValidationErrors);
                utilities.ValidateField("AlcoholOption1", ReqFormResponseFieldsTextModel.Option1, actualReviewReqForm_AlcoholsOption1Loc, uiValidationErrors);
                utilities.ValidateField("AlcoholOption2", ReqFormResponseFieldsTextModel.Option2, actualReviewReqForm_AlcoholsOption2Loc, uiValidationErrors);
                utilities.ValidateField("ICDCode", ReqFormResponseFieldsTextModel.ICDCode, actualReviewReqForm_ICDCodeLoc, uiValidationErrors);
                utilities.ValidateField("ICDCodeDescription", ReqFormResponseFieldsTextModel.ICDCodeDescription, actualReviewReqForm_ICDCodeDescriptionLoc, uiValidationErrors);

                isSuccessfulReqDataMatchWithVeiwReqFormData = uiValidationErrors.Count == 0;

                // ✅ Return final result
                return new SubmitRequistionForm
                {
                    ListOfResponseCodesOnSubmitRequistionFormEvent = listOfResponseCodesOnSubmitRequistionFormEvent,
                    TestDuration = testDuration,
                    IsCoreApiSuccess = isCoreApiSuccess,
                    IsGeneralApiSuccess = isGeneralApiSuccess,
                    ApiLogs = apiLogs,
                    IsSuccessfulIRequistionFormSubmitted = isSuccessfulIRequistionFormSubmitted,
                    IsSuccessfulReqDataMatchWithVeiwReqFormData = isSuccessfulReqDataMatchWithVeiwReqFormData,
                    UIValidationErrors = uiValidationErrors,

                    ReqFormDetailsResponse = new ReqFormDetailsResponseModel()
                    {
                        Address1 = actualReviewReqForm_Address1Loc,
                        Address2 = actualReviewReqForm_Address2Loc,
                        BillingType = actualReviewReqForm_BillingTypeLoc,
                        City = actualReviewReqForm_CityLoc,
                        CollectedBy = actualReviewReqForm_CollectedByLoc,
                        DateOfCollection = actualReviewReqForm_DateOfcollectionFieldTextLoc,
                        DateReceived = actualReviewReqForm_DateReceivedLoc,
                        DOB = actualReviewReqForm_DOBLoc,
                        Facility = actualFacilityDropdownTextLoc,
                        FirstName = actualReviewReqForm_FirstNameLoc,
                        Gender = actualReviewReqForm_GenderLoc,
                        ICDCode = actualReviewReqForm_ICDCodeLoc,
                        ICDCodeDescription = actualReviewReqForm_ICDCodeDescriptionLoc,
                        InsuranceType = actualReviewReqForm_BillingTypeLoc,
                        LabName = actualReviewReqForm_LabNameLoc,
                        LabType = actualReviewReqForm_LabTypeLoc,
                        LastName = actualReviewReqForm_LastNameLoc,
                        Mobile = actualReviewReqForm_MobileLoc,
                        Option1 = actualReviewReqForm_AlcoholsOption1Loc,
                        Option2 = actualReviewReqForm_AlcoholsOption2Loc,
                        OrderType = actualReviewReqForm_OrderTypeFieldTextLoc,
                        PanelName = actualNewReqPage_PanelNameLoc,
                        Phone = actualReviewReqForm_PhoneLoc,
                        Physician = actualReviewReqForm_PhysicianFieldTextLoc,
                        ReqType = actualNewReqPage_ReqTypeLoc,
                        SpecimenId = actualReviewReqForm_SpecimenIdLoc,
                        SpecimenType = actualReviewReqForm_SpecimenTypeLoc,
                        StartOrder = actualReviewReqForm_StatOrderLoc,
                        State = actualReviewReqForm_StateLoc,
                        TimeOfCollection = actualReviewReqForm_TimeOfCollectionFieldTextLoc,
                        ZipCode = actualReviewReqForm_ZipCodeLoc
                    }
                };
            }
            catch (Exception ex)
            {
                throw new Exception($"Exception in RunSubmitRequistionFormJourneyTests: {ex.GetType().Name} - {ex.Message}", ex);
            }
        }



































        //-----------------------------------✅ Orchestration Service For Workflow----------------------------------------------------------
        public async Task<Variation_BaseDataModel> RunVariation_AdminEntryTests(IPage page, int? startsWithMethod = null, int? jumpToMethod = null)      //If null then will execute sequentially
        {
            var workflowResult = new Variation_BaseDataModel();

            //--------------------------------------------------------------------------

            // ✅ Step 1: Reach onto New RequisitionPage
            if (utilities.ShouldRunStep(1, startsWithMethod, jumpToMethod))
            {
                var reachOntoNewRequisitionPage = await RunReachOntoNewRequisitionPageJourneyTests();

                // Determine overall success using UI redirection + core API
                
                bool isCoreConditionsSuccess = reachOntoNewRequisitionPage.IsSuccessfulRedirectionToNewRequisitionPage &&
                                     reachOntoNewRequisitionPage.IsCoreApiSuccess.GetValueOrDefault();

                var reachOntoNewRequisitionPageResult = utilities.ValidateStep(
                    stepName: "ReachOntoNewRequisitionPage",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: reachOntoNewRequisitionPage.ListOfResponseCodesOnNewRequisitionPageLoadEvent,
                    failureMessageIfUnsuccessful: "ReachOntoNewRequisitionPage journey failed (UI or API validation).",
                    duration: reachOntoNewRequisitionPage.TestDuration,
                    coreApiSuccess: reachOntoNewRequisitionPage.IsCoreApiSuccess,
                    generalApiSuccess: reachOntoNewRequisitionPage.IsGeneralApiSuccess,
                    apiLogs: reachOntoNewRequisitionPage.ApiLogs
                );

                workflowResult.StepResults.Add(reachOntoNewRequisitionPageResult);
                if (!reachOntoNewRequisitionPageResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 2: SelectFacility
            if (utilities.ShouldRunStep(2, startsWithMethod, jumpToMethod))
            {
                var selectFacility = await RunSelectFacilityJourneyTests();

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = selectFacility.IsSuccessfulFacilityValSelect &&
                                     selectFacility.IsCoreApiSuccess.GetValueOrDefault();

                var reachOntoNewRequisitionPageResult = utilities.ValidateStep(
                    stepName: "selectFacility",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: selectFacility.ListOfResponseCodesOnSelectFacilityEvent,
                    failureMessageIfUnsuccessful: "RunSelectFacilityJourneyTests journey failed (UI or API validation).",
                    duration: selectFacility.TestDuration,
                    coreApiSuccess: selectFacility.IsCoreApiSuccess,
                    generalApiSuccess: selectFacility.IsGeneralApiSuccess,
                    apiLogs: selectFacility.ApiLogs
                );

                workflowResult.StepResults.Add(reachOntoNewRequisitionPageResult);
                if (!reachOntoNewRequisitionPageResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }


            //--------------------------------------------------------------------------

            // ✅ Step 3: PopulatePhysicianAndOrderInfo
            if (utilities.ShouldRunStep(3, startsWithMethod, jumpToMethod))
            {
                var PopulatePhysicianAndOrderInfo = await RunPopulatePhysicianAndOrderInfoJourneyTests();

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = PopulatePhysicianAndOrderInfo.IsSuccessfulDataPopulated;

                var PopulatePhysicianAndOrderInfoResult = utilities.ValidateStep(
                    stepName: "PopulatePhysicianAndOrderInfo",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: null,
                    failureMessageIfUnsuccessful: "RunPopulatePhysicianAndOrderInfoJourneyTests journey failed (UI or API validation).",
                    duration: PopulatePhysicianAndOrderInfo.TestDuration,
                    coreApiSuccess: null,
                    generalApiSuccess: null,
                    apiLogs: null
                );

                workflowResult.StepResults.Add(PopulatePhysicianAndOrderInfoResult);
                if (!PopulatePhysicianAndOrderInfoResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 4: RunSelectBillingInfoJourneyTests
            if (utilities.ShouldRunStep(4, startsWithMethod, jumpToMethod))
            {
                var SelectBillingInfo = await RunSelectBillingInfoJourneyTests();

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = SelectBillingInfo.IsSuccessfulBillingInfoSelected &&
                                        SelectBillingInfo.IsCoreApiSuccess.GetValueOrDefault();

                var SelectBillingInfoResult = utilities.ValidateStep(
                    stepName: "SelectBillingInfo",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: SelectBillingInfo.ListOfResponseCodesOnSelectBillingInfoEvent,
                    failureMessageIfUnsuccessful: "RunSelectBillingInfoJourneyTests journey failed (UI or API validation).",
                    duration: SelectBillingInfo.TestDuration,
                    coreApiSuccess: SelectBillingInfo.IsCoreApiSuccess,
                    generalApiSuccess: SelectBillingInfo.IsGeneralApiSuccess,
                    apiLogs: SelectBillingInfo.ApiLogs
                );

                workflowResult.StepResults.Add(SelectBillingInfoResult);
                if (!SelectBillingInfoResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 5: Reach onto PatientDemographicListPage
            IPage? newTab_PatientDemographicListPage = null;

            if (utilities.ShouldRunStep(5, startsWithMethod, jumpToMethod))
            {
                var ReachOntoPatientDemographicListPage = await RunReachOntoPatientDemographicListPageJourneyTests();

                newTab_PatientDemographicListPage = ReachOntoPatientDemographicListPage!.NewTab;

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = ReachOntoPatientDemographicListPage.IsSuccessfulIRedirectionToPatientDemographicPage &&
                                     ReachOntoPatientDemographicListPage.IsCoreApiSuccess.GetValueOrDefault();

                var ReachOntoPatientDemographicListPageResult = utilities.ValidateStep(
                    stepName: "ReachOntoPatientDemographicListPage",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: ReachOntoPatientDemographicListPage.ListOfResponseCodesOnReachOntoPatientDemographicListEvent,
                    failureMessageIfUnsuccessful: "ReachOntoPatientDemographicListPage journey failed (UI or API validation).",
                    duration: ReachOntoPatientDemographicListPage.TestDuration,
                    coreApiSuccess: ReachOntoPatientDemographicListPage.IsCoreApiSuccess,
                    generalApiSuccess: ReachOntoPatientDemographicListPage.IsGeneralApiSuccess,
                    apiLogs: ReachOntoPatientDemographicListPage.ApiLogs
                );

                workflowResult.StepResults.Add(ReachOntoPatientDemographicListPageResult);
                if (!ReachOntoPatientDemographicListPageResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 6 : RunSearchPatientRecordJourneyTests
            if (utilities.ShouldRunStep(6, startsWithMethod, jumpToMethod))
            {
                var SearchPatientRecord = await RunSearchPatientRecordJourneyTests(newTab_PatientDemographicListPage!);

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = SearchPatientRecord.IsCoreApiSuccess.GetValueOrDefault() &&
                                     SearchPatientRecord.IsSuccessfulISearchPatientRecord;

                var SearchPatientRecordResult = utilities.ValidateStep(
                    stepName: "SearchPatientRecord",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: SearchPatientRecord.ListOfResponseCodesOnSearchPatientRecordEvent,
                    failureMessageIfUnsuccessful: "RunSearchPatientRecordJourneyTests journey failed (UI or API validation).",
                    duration: SearchPatientRecord.TestDuration,
                    coreApiSuccess: SearchPatientRecord.IsCoreApiSuccess,
                    generalApiSuccess: SearchPatientRecord.IsGeneralApiSuccess,
                    apiLogs: SearchPatientRecord.ApiLogs
                );

                workflowResult.StepResults.Add(SearchPatientRecordResult);
                if (!SearchPatientRecordResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            PatientDetailsRequestModel_ViewPatientDemoGraphicPage patientDetailsRequestModel_ViewPatientDemoGraphicPage = new();      //You can consume this RequestModel elsewhere in next steps to grap patient info acquired from View Patient Demographic page

            // ✅ Step 7 : ReachOntoViewPatientDemographicListPage
            if (utilities.ShouldRunStep(7, startsWithMethod, jumpToMethod))
            {
                var ReachOntoViewPatientDemographicListPage = await RunReachOntoViewPatientDemographicListPageJourneyTests(newTab_PatientDemographicListPage!);

                // ✅---------------- Now initialize these so that we can consume within next steps------------------

                // ✅ Creating a mapper so that we can map the request model with the response model instead of mapping each property individually
                // ✅ This sets up AutoMapper to map Both Models PatientDetailsResponseModel → PatientDetailsRequestModel_ViewPatientDemoGraphicPage.
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<PatientDetailsResponseModel, PatientDetailsRequestModel_ViewPatientDemoGraphicPage>();
                });

                var mapper = config.CreateMapper();

                //Here each key from response model map to each key of request model
                patientDetailsRequestModel_ViewPatientDemoGraphicPage =  mapper.Map<PatientDetailsRequestModel_ViewPatientDemoGraphicPage>(                                 
                    ReachOntoViewPatientDemographicListPage.PatientDetailsResponse!   
                );


                // Map response → request model
                patientDetailsRequestModel_ViewPatientDemoGraphicPage =
                    mapper.Map<PatientDetailsRequestModel_ViewPatientDemoGraphicPage>(
                        ReachOntoViewPatientDemographicListPage.PatientDetailsResponse!
                    );


                // ✅ ADD THIS LINE — assign it to the static property
                AdminEntry_RequestModel.PatientDetailsRequest = patientDetailsRequestModel_ViewPatientDemoGraphicPage;


                // ✅ Close the newTab
                await newTab_PatientDemographicListPage!.CloseAsync();


                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = ReachOntoViewPatientDemographicListPage.IsSuccessfulIViewPatientDemographicListPage &&
                                     ReachOntoViewPatientDemographicListPage.IsSuccessfulIMandatoryPatientDetailsPopulate &&
                                     ReachOntoViewPatientDemographicListPage.IsCoreApiSuccess.GetValueOrDefault();

                var ReachOntoViewPatientDemographicListPageResult = utilities.ValidateStep(
                    stepName: "ReachOntoViewPatientDemographicListPage",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: ReachOntoViewPatientDemographicListPage.ListOfResponseCodesOnViewPatientDemographicListPageEvent,
                    failureMessageIfUnsuccessful: "ReachOntoViewPatientDemographicListPage journey failed (UI or API validation).",
                    duration: ReachOntoViewPatientDemographicListPage.TestDuration,
                    coreApiSuccess: ReachOntoViewPatientDemographicListPage.IsCoreApiSuccess,
                    generalApiSuccess: ReachOntoViewPatientDemographicListPage.IsGeneralApiSuccess,
                    apiLogs: ReachOntoViewPatientDemographicListPage.ApiLogs
                );

                workflowResult.StepResults.Add(ReachOntoViewPatientDemographicListPageResult);
                if (!ReachOntoViewPatientDemographicListPageResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 8: GetPatientDetails
            if (utilities.ShouldRunStep(8, startsWithMethod, jumpToMethod))
            {
                var GetPatientDetails = await RunGetPatientDetailsJourneyTests();

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = GetPatientDetails.IsCoreApiSuccess.GetValueOrDefault();

                var GetPatientDetailsResult = utilities.ValidateStep(
                    stepName: "GetPatientDetails",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: GetPatientDetails.ListOfResponseCodesOnGetPatientDetailsEvent,
                    failureMessageIfUnsuccessful: "RunGetPatientDetailsJourneyTests journey failed (UI or API validation).",
                    duration: GetPatientDetails.TestDuration,
                    coreApiSuccess: GetPatientDetails.IsCoreApiSuccess,
                    generalApiSuccess: GetPatientDetails.IsGeneralApiSuccess,
                    apiLogs: GetPatientDetails.ApiLogs
                );

                workflowResult.StepResults.Add(GetPatientDetailsResult);
                if (!GetPatientDetailsResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 9: SelectPatientDetails

            if (utilities.ShouldRunStep(9, startsWithMethod, jumpToMethod))
            {
                var SelectPatientDetails = await RunSelectPatientDetailsJourneyTests(patientDetailsRequestModel_ViewPatientDemoGraphicPage);

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = SelectPatientDetails.IsCoreApiSuccess.GetValueOrDefault() &&
                                     SelectPatientDetails.IsViewPatientDemographicInfoMatchWithReqPagePatientInfo;

                var SelectPatientDetailsResult = utilities.ValidateStep(
                    stepName: "SelectPatientDetails",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: SelectPatientDetails.ListOfResponseCodesOnSelectPatientDetailsEvent,
                    failureMessageIfUnsuccessful: "RunSelectPatientDetailsJourneyTests journey failed (UI or API validation).",
                    duration: SelectPatientDetails.TestDuration,
                    coreApiSuccess: SelectPatientDetails.IsCoreApiSuccess,
                    generalApiSuccess: SelectPatientDetails.IsGeneralApiSuccess,
                    apiLogs: SelectPatientDetails.ApiLogs
                );

                workflowResult.StepResults.Add(SelectPatientDetailsResult);
                if (!SelectPatientDetailsResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 10: RunSelectToxRequisitionCheckboxJourneyTests
            if (utilities.ShouldRunStep(10, startsWithMethod, jumpToMethod))
            {
                var SelectToxRequisitionCheckbox = await RunSelectToxRequisitionCheckboxJourneyTests();

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = SelectToxRequisitionCheckbox.IsSuccessfulCheckboxClicked;

                var SelectToxRequisitionCheckboxResult = utilities.ValidateStep(
                    stepName: "SelectToxRequisitionCheckbox",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: null,
                    failureMessageIfUnsuccessful: "RunSelectToxRequisitionCheckboxJourneyTests journey failed (UI or API validation).",
                    duration: SelectToxRequisitionCheckbox.TestDuration,
                    coreApiSuccess: null,
                    generalApiSuccess: null,
                    apiLogs: null
                );

                workflowResult.StepResults.Add(SelectToxRequisitionCheckboxResult);
                if (!SelectToxRequisitionCheckboxResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 11: RunGenerateSpecimenInfoJourneyTests
            if (utilities.ShouldRunStep(11, startsWithMethod, jumpToMethod))
            {
                var GenerateSpecimenInfo = await RunGenerateSpecimenInfoJourneyTests();

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = GenerateSpecimenInfo.IsCoreApiSuccess.GetValueOrDefault() &&
                                     GenerateSpecimenInfo.IsSuccessfulSpecimenInfoPopulated;

                var GenerateSpecimenInfoResult = utilities.ValidateStep(
                    stepName: "GenerateSpecimenInfo",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: GenerateSpecimenInfo.ListOfResponseCodesOnGenerateSpecimenInfoEvent,
                    failureMessageIfUnsuccessful: "RunGenerateSpecimenInfoJourneyTests journey failed (UI or API validation).",
                    duration: GenerateSpecimenInfo.TestDuration,
                    coreApiSuccess: GenerateSpecimenInfo.IsCoreApiSuccess,
                    generalApiSuccess: GenerateSpecimenInfo.IsGeneralApiSuccess,
                    apiLogs: GenerateSpecimenInfo.ApiLogs
                );

                workflowResult.StepResults.Add(GenerateSpecimenInfoResult);
                if (!GenerateSpecimenInfoResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }


            //--------------------------------------------------------------------------

            // ✅ Step 12: RunPopulateToxRequisitionDetailsJourneyTests
            if (utilities.ShouldRunStep(12, startsWithMethod, jumpToMethod))
            {
                var PopulateToxRequisitionDetails = await RunPopulateToxRequisitionDetailsJourneyTests();

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = PopulateToxRequisitionDetails.IsSuccessfulDetailsPopulated;

                var SelectToxRequisitionCheckboxResult = utilities.ValidateStep(
                    stepName: "PopulateToxRequisitionDetails",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: null,
                    failureMessageIfUnsuccessful: "RunPopulateToxRequisitionDetailsJourneyTests journey failed (UI or API validation).",
                    duration: PopulateToxRequisitionDetails.TestDuration,
                    coreApiSuccess: null,
                    generalApiSuccess: null,
                    apiLogs: null
                );

                workflowResult.StepResults.Add(SelectToxRequisitionCheckboxResult);
                if (!SelectToxRequisitionCheckboxResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }

            //--------------------------------------------------------------------------

            // ✅ Step 13: RunGenerateICDCodeJourneyTests
            if (utilities.ShouldRunStep(13, startsWithMethod, jumpToMethod))
            {
                var GenerateICDCode = await RunGenerateICDCodeJourneyTests();

                // Determine overall success using UI redirection + core API
                bool isCoreConditionsSuccess = GenerateICDCode.IsCoreApiSuccess.GetValueOrDefault() &&
                                     GenerateICDCode.IsSuccessfulDiagnosisCodesDataTableValFill;

                var GenerateICDCodeResult = utilities.ValidateStep(
                    stepName: "GenerateICDCode",
                    isMandatoryConditionSuccess: isCoreConditionsSuccess,
                    responseCodes: GenerateICDCode.ListOfResponseCodesOnGenerateICDCodeEvent,
                    failureMessageIfUnsuccessful: "RunGenerateICDCodeJourneyTests journey failed (UI or API validation).",
                    duration: GenerateICDCode.TestDuration,
                    coreApiSuccess: GenerateICDCode.IsCoreApiSuccess,
                    generalApiSuccess: GenerateICDCode.IsGeneralApiSuccess,
                    apiLogs: GenerateICDCode.ApiLogs
                );

                workflowResult.StepResults.Add(GenerateICDCodeResult);
                if (!GenerateICDCodeResult.IsSuccess)
                    return workflowResult;

                if (utilities.ShouldBreakAfterStep(1, startsWithMethod, jumpToMethod))
                    return workflowResult;
            }


            //--------------------------------------------------------------------------

            // ✅ Step 14: RunSubmitRequistionFormJourneyTests

            ReqFormDetailsRequestModel_NewReqPage ReqFormDetailsRequestModel_NewReqPage = new(); // Keep if needed later

            if (utilities.ShouldRunStep(14, startsWithMethod, jumpToMethod))
            {
                var SubmitRequistionForm = await RunSubmitRequistionFormJourneyTests();

                // ✅ Creating a mapper so that we can map the request model with the response model instead of mapping each property individually
                // ✅ This sets up AutoMapper to map Both Models PatientDetailsResponseModel → PatientDetailsRequestModel_ViewPatientDemoGraphicPage.
                var config = new MapperConfiguration(cfg =>
                {
                    cfg.CreateMap<ReqFormDetailsResponseModel, ReqFormDetailsRequestModel_NewReqPage>();
                });

                var mapper = config.CreateMapper();

                //Here each key from response model map to each key of request model
                ReqFormDetailsRequestModel_NewReqPage = mapper.Map<ReqFormDetailsRequestModel_NewReqPage>(
                    SubmitRequistionForm.ReqFormDetailsResponse!
                );


                // Map response → request model
                ReqFormDetailsRequestModel_NewReqPage =
                    mapper.Map<ReqFormDetailsRequestModel_NewReqPage>(
                    SubmitRequistionForm.ReqFormDetailsResponse!
                    );


                // ✅ ADD THIS LINE — assign it to the static property
                AdminEntry_RequestModel.ReqFormDetailsRequest = ReqFormDetailsRequestModel_NewReqPage;

                // --------------------- Core Conditions ---------------------
                bool isCoreConditionsSuccess =
                    SubmitRequistionForm.IsCoreApiSuccess.GetValueOrDefault() &&
                    SubmitRequistionForm.IsSuccessfulIRequistionFormSubmitted;

                bool isGeneralConditionSuccess = SubmitRequistionForm.IsSuccessfulReqDataMatchWithVeiwReqFormData;

                var UIlValidationLogs = SubmitRequistionForm.UIValidationErrors;

                bool isMandatoryConditionSuccess = isCoreConditionsSuccess;

                var SubmitRequistionFormResult = utilities.ValidateStep(
                    stepName: "SubmitRequistionForm",
                    isMandatoryConditionSuccess: isMandatoryConditionSuccess,
                    responseCodes: SubmitRequistionForm.ListOfResponseCodesOnSubmitRequistionFormEvent,
                    failureMessageIfUnsuccessful: "RunSubmitRequistionFormJourneyTests journey failed (UI or core API validation).",
                    duration: SubmitRequistionForm.TestDuration,
                    coreApiSuccess: SubmitRequistionForm.IsCoreApiSuccess,
                    generalApiSuccess: SubmitRequistionForm.IsGeneralApiSuccess,
                    apiLogs: SubmitRequistionForm.ApiLogs,
                    UIValidationErrors: UIlValidationLogs,
                    isGeneralConditionSuccess: isGeneralConditionSuccess
                );

                workflowResult.StepResults.Add(SubmitRequistionFormResult);
                if (!SubmitRequistionFormResult.IsSuccess)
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
            string targetStage = "OrderEntry";
            string targetVariation = "AdminEntry";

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
                isMandatoryConditionSuccess = response.StepResults.All(x => x.IsMandatoryConditionSuccess == true);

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

