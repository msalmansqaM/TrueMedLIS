using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using iText.Layout;
using Microsoft.Playwright;
using MimeKit;
using Newtonsoft.Json;
using Org.BouncyCastle.Bcpg.Sig;
using System.Collections.Specialized;
using System.Diagnostics;
using System.Text;
using System.Web;
using TrueMedLIS.Tests.Configs.ConfigModels;
using TrueMedLIS.Tests.Shared.DataModel;
using TrueMedLIS.Tests.Shared.Helpers;

namespace RapidLEI.Utilities
{
    public class Util
    {
        private static GlobalConfigSettingsModel? _settings;

        public bool ValidateFieldResult(string fieldName, string? expected, string? actual, List<string> errors, bool useContains = false)
        {
            bool isMismatch = useContains
                ? !(actual?.Contains(expected ?? "", StringComparison.OrdinalIgnoreCase) ?? false)
                : !string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase);

            if (isMismatch)
                errors.Add($"Field '{fieldName}' mismatch. Expected: '{expected}', Actual: '{actual}'");

            return !isMismatch; // true = match, false = mismatch
        }

        // Example utility method signature
        public void ValidateField(string fieldName, string? expected, string? actual, List<string> errors, bool useContains = false)
        {
            bool isMismatch = useContains
                ? !(actual?.Contains(expected ?? "", StringComparison.OrdinalIgnoreCase) ?? false)
                : !string.Equals(expected, actual, StringComparison.OrdinalIgnoreCase);

            if (isMismatch)
                errors.Add($"Field '{fieldName}' mismatch. Expected: '{expected}', Actual: '{actual}'");
        }
        public DetailedTestReport BuildDetailedTestReport(VariationModelForTestReport meta, string testData, string actualResult, TimeSpan? testDuration, FeatureModel feature)
        {
            return new DetailedTestReport
            {
                VariationName = meta!.VariationName,
                CaseExecutionDate = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"),
                TestData = testData ?? "No test data",
                Description = meta.VariationDescription,
                TestStepsToReproduce = meta.VariationSteps,
                ExpectedOutcome = meta.ExpectedOutcome,
                ActualResult = actualResult,
                Status = feature.Status.ToString(),
                Priority = feature.Priority.ToString(),
                Severity = feature.Severity.ToString(),
                BugOrDefectStatus = feature.BugOrDefectStatus.ToString(),
                ImagePathOrNote = meta.ImagePathOrNote,
                Duration = testDuration
            };
        }
        public void MapTestMetaData(FeatureModel feature, VariationModelForTestReport meta)
        {
            feature.Priority = MapTestPriority.TestPriority(meta!.Priority);
            feature.Severity = MapTestSeverity.Severity(meta.Severity);
            feature.Status = MapTestStatus.TestStatus(meta.TestStatus);
            feature.BugOrDefectStatus = MapTestBugOrDefectStatus.TestBugOrDefectStatus(meta.BugOrDefectStatus);
        }
        public bool ShouldBreakAfterStep(int stepNumber, int? startsWith, int? jumpToMethod)
        {
            if (jumpToMethod.HasValue && stepNumber == jumpToMethod.Value)
                return true; // stop at jump target

            if (startsWith.HasValue && !jumpToMethod.HasValue && stepNumber == startsWith.Value)
                return true; // stop if we only asked for a single step

            return false;
        }
        public bool ShouldRunStep(int stepNumber, int? startsWith, int? jumpToMethod)
        {
            if (!startsWith.HasValue && !jumpToMethod.HasValue)
                return true; // normal sequential flow

            if (startsWith.HasValue && jumpToMethod.HasValue)
                return stepNumber == startsWith.Value || stepNumber == jumpToMethod.Value;
            // only run start and jump targets

            if (startsWith.HasValue)
                return stepNumber == startsWith.Value;

            if (jumpToMethod.HasValue)
                return stepNumber == jumpToMethod.Value;

            return false;
        }
        public async Task WaitForNetworkActivityComplete(IPage page, string methodName, int totalTimeoutMs, string? keyElementCssOrXpath = null, bool? isNavigating = null)
        {
            try
            {
                if (isNavigating == false)
                {
                    // Step 1: Wait for network to become idle
                    await page.WaitForLoadStateAsync(LoadState.NetworkIdle, new PageWaitForLoadStateOptions
                    {
                        Timeout = totalTimeoutMs
                    });
                }
                else
                {
                    // Step 2: Wait for any loader/spinner to disappear
                    await WaitForAnyLoaderToDisappear(page);  // Ensure this method is implemented properly

                    // Step 3: Wait for key element to become visible (only if provided)
                    if (!string.IsNullOrEmpty(keyElementCssOrXpath))
                    {
                        var locator = page.Locator(keyElementCssOrXpath);
                        await locator.WaitForAsync(new LocatorWaitForOptions
                        {
                            Timeout = totalTimeoutMs,
                            State = WaitForSelectorState.Visible
                        });
                    }
                }
            }
            catch (TimeoutException ex)
            {
                Console.WriteLine($"{methodName} - [WaitForPageToFullyLoad] - Timeout waiting for page to fully load. Exception: {ex.Message}");
            }
        }
        public async Task WaitForAnyLoaderToDisappear(IPage page, int timeout = 10000)
        {
            var possibleLoaderSelectors = new[]
            {
                "#loader", ".loader", ".loading", ".spinner",
                ".loading-spinner", ".overlay", ".overlay-spinner",
                "[class*='loading']", "[class*='spinner']", "[id*='loader']"
            };

            foreach (var selector in possibleLoaderSelectors)
            {
                try
                {
                    var loader = page.Locator(selector);
                    if (await loader.CountAsync() > 0)
                    {
                        await loader.First.WaitForAsync(new LocatorWaitForOptions
                        {
                            State = WaitForSelectorState.Hidden,
                            Timeout = timeout
                        });
                    }
                }
                catch (TimeoutException)
                {
                    Console.WriteLine($"Loader with selector '{selector}' did not disappear within timeout.");
                }
            }
        }
        public string GenerateRandomAlphabet()
        {
            Random random = new Random();
            char randomChar = (char)('a' + random.Next(26));
            return randomChar.ToString();
        }
        public string BuildConsoleOutput(List<string> errors, List<string> warnings)
        {
            var output = new StringBuilder();

            if (errors.Count > 0)
            {
                output.AppendLine("Console Errors:");
                foreach (var err in errors)
                {
                    output.AppendLine(err);
                }
            }

            if (warnings.Count > 0)
            {
                output.AppendLine("Console Warnings:");
                foreach (var warn in warnings)
                {
                    output.AppendLine(warn);
                }
            }

            return output.ToString().Trim();
        }
        private static readonly HttpClient httpClient = new();
        public async Task WaitForCompletionStatusAsync(IEnumerable<Task> responseTasks)
        {
            // Wait for all tasks to be completed
            var tasksList = responseTasks.ToList();

            // Loop until all tasks are in the 'RanToCompletion' status
            while (tasksList.Any(task => task.Status != TaskStatus.RanToCompletion))
            {
                // Optionally, add a small delay to avoid busy-waiting
                await Task.Delay(1000);
            }
        }
        public async Task ProcessStatusCodeResponseTasksAsync(List<int> responseCodes, string[] requestURL, Task<IResponse>[]? responseTasks)
        {
            if (responseTasks != null)
            {
                // Wait until all response tasks are completed
                await WaitForCompletionStatusAsync(responseTasks);

                // Get status codes from responses
                List<int> responseCode = await HandleServiceResponseStatusOnly(responseTasks);

                // Add to the provided list
                responseCodes.AddRange(responseCode);
            }
        }
        public async Task<List<int>> HandleServiceResponseStatusOnly(Task<IResponse>[] responseTasks)
        {
            var statusCodes = new List<int>();

            try
            {
                var responses = await Task.WhenAll(responseTasks);

                foreach (var response in responses)
                {
                    statusCodes.Add(response.Status);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[HandleServiceResponseStatusOnly] Exception occurred: {ex.Message}");
            }

            return statusCodes;
        }
        public Stopwatch StartStopwatch()
        {
            var stopwatch = new Stopwatch();
            stopwatch.Start();
            return stopwatch;
        }
        public async Task Goto(string url, IPage page)
        {
            await page!.GotoAsync(url);
        }
        public string GetEmailBody(MimeMessage message)
        {
            //Helper method to extract the email body

            // Look for text/plain or text/html parts in the message
            var textPart = message.TextBody; // Default to text/plain
            if (string.IsNullOrEmpty(textPart))
            {
                var htmlPart = message.HtmlBody; // If no plain text, try to get HTML body
                if (!string.IsNullOrEmpty(htmlPart))
                {
                    textPart = htmlPart;
                }
            }
            return textPart ?? string.Empty; // Return the body or an empty string if not found
        }
        public string GenerateRandomPattern()
        {
            // Define the characters that can be part of the pattern
            const string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789";

            // Create a Random instance
            Random random = new Random();

            // Generate a random string of length 5
            char[] stringChars = new char[5];
            for (int i = 0; i < 5; i++)
            {
                // Select a random character from the 'chars' string
                stringChars[i] = chars[random.Next(chars.Length)];
            }

            // Return the random string
            return new string(stringChars);
        }
        public async Task LogoutFromPortalPreProfileComplete(IPage page)
        {
            //Click onto logout button

            await Task.Delay(2000);
            string logoutButtonXpath = "//button[text()='Logout']";
            await Click($"{logoutButtonXpath}", "logoutButton", page);
        }
        public async Task LogoutFromPortalPostProfileComplete(IPage page)
        {
            //Click onto logout button from profile
            string profileButtonXpath = "//p[text()='Search (Ctrl+/)']/../../following-sibling::div/span/div";
            await Click($"{profileButtonXpath}", "profileButton", page);

            await Task.Delay(2000);
            string logoutButtonXpath = "//div[text()='Sign Out']";
            await Click($"{logoutButtonXpath}", "profileButton", page);
        }
        public string ExtractTextFromPdf(string path)
        {
            try
            {
                // Open the PDF document with iText 7's PdfDocument class
                using (PdfReader pdfReader = new PdfReader(path))
                using (PdfDocument pdfDoc = new PdfDocument(pdfReader))
                {
                    StringBuilder text = new StringBuilder();

                    // Loop through all the pages
                    for (int i = 1; i <= pdfDoc.GetNumberOfPages(); i++)
                    {
                        // Extract text from each page
                        var page = pdfDoc.GetPage(i);
                        var textFromPage = PdfTextExtractor.GetTextFromPage(page);
                        text.Append(textFromPage);
                    }

                    return text.ToString();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error extracting text from PDF: " + ex.Message);
                return string.Empty;
            }
        }
        public async Task ProcessResponseTasksAsync(List<string> responses, string[] requestUrls, Task<IResponse>[]? responseTasks)
        {
            // Ensure responseTasks are not null
            if (responseTasks != null)
            {
                // Wait until all response tasks are completed (RanToCompletion)
                await WaitForCompletionStatusAsync(responseTasks);

                // Handle service responses
                List<string>? responseBodies = await HandleServiceResponse(responseTasks);
                if (responseBodies != null)
                {
                    // Add each response to the responses list
                    responses.AddRange(responseBodies);
                }
            }
        }
        public async Task Write(IPage page, string loc, string? text = null, string? elementName = null)
        {
            var locator = await page!.QuerySelectorAsync(loc);
            if (locator != null)
            {
                if (!string.IsNullOrEmpty(text)) // Check if text is not null or empty
                {
                    await locator.FillAsync(text); // Fill the field with text
                }
            }
            else
            {
                Console.WriteLine($"Util - Write - {elementName} Not Found");
            }
        }
        private async Task InternalClick(string loc, string stepdetail, IPage page)
        {
            var locator = await page.QuerySelectorAsync(loc);
            if (locator != null)
            {
                await locator.ClickAsync();
            }
            else
            {
                Console.WriteLine($"Util - Click - {stepdetail} Not Found");
                throw new Exception($"Click failed: {stepdetail} - Element not found: {loc}");
            }
        }
        public Task ClickAndReturn(string loc, string stepdetail, IPage page)
        {
            return InternalClick(loc, stepdetail, page);
        }
        public Task<IResponse>[]? WaitForServiceResponse(string[]? urls, IPage page)
        {
            if (urls == null || urls.Length == 0)
            {
                return null;
            }
            else
            {
                var responseTasks = urls.Select(url => page!.WaitForResponseAsync(response => response.Url.Contains(url), new PageWaitForResponseOptions { Timeout = 200000 })).ToArray(); 
                return responseTasks;
            }
        }
        public async Task Click(string selector, string elementName, IPage page)
        {
            try
            {
                var locator = page.Locator(selector);

                // Wait for the element to be visible
                await locator.WaitForAsync(new LocatorWaitForOptions
                {
                    State = WaitForSelectorState.Visible,
                    Timeout = 30000
                });

                // Perform the click
                await locator.ClickAsync();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Util - Click - {elementName} failed: {ex.Message}");
                throw; // rethrow to stop execution if click fails
            }
        }
        public async Task<List<string>?> HandleServiceResponse(Task<IResponse>[] responseTasks)
        {
            List<string> listOfResponses = new();
            List<int> StatusCodes = new()  // so that i do not need to metnion all cases within if block explicitly
            {
                200, 201, 202, 204, 205, 206, 207, 208, 226,500,401,404,409
            };

            try
            {
                // Await all responses
                var responses = await Task.WhenAll(responseTasks);

                foreach (var response in responses)
                {
                    Console.WriteLine($"Response URL: {response.Url}, Status: {response.Status}");

                    if (StatusCodes.Contains(response.Status))
                    {
                        string? responseBody = await LogResponse(response);

                        Console.WriteLine($"Response body length: {responseBody?.Length}");

                        if (responseBody != null)
                        {
                            listOfResponses.Add(responseBody);
                        }
                        else
                        {
                            Console.WriteLine("⚠️ LogResponse returned null");
                        }
                    }
                    else
                    {
                        Console.WriteLine($"❌ Status code {response.Status} not handled");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Util - HandleServiceResponse - An error occurred while validating login: {ex.Message}");
            }

            return listOfResponses.Count > 0 ? listOfResponses : null;
        }
        public async Task<string?> LogResponse(IResponse response)
        {
            if (response == null)
            {
                Console.WriteLine("Util - LogResponse - Response is null.");
                return null;
            }

            try
            {
                var bodyText = await response.TextAsync();
                if (string.IsNullOrWhiteSpace(bodyText))
                {
                    Console.WriteLine($"Util - LogResponse - Response body is empty for {response.Url} - Status {response.Status}");
                    return null;
                }

                // Optional: Validate JSON if content-type suggests it's JSON
                if (response.Headers.TryGetValue("content-type", out var contentType) &&
                    contentType.Contains("application/json"))
                {
                    try
                    {
                        var parsedJson = JsonConvert.DeserializeObject(bodyText);
                        return JsonConvert.SerializeObject(parsedJson);  // return prettified JSON
                    }
                    catch (JsonException ex)
                    {
                        Console.WriteLine($"Util - LogResponse - Invalid JSON format: {ex.Message}");
                        return bodyText;  // Return raw text even if parsing fails
                    }
                }

                // If not JSON, return plain body
                return bodyText;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Util - LogResponse - Exception: {ex.Message}");
                return null;
            }
        }
        public Task<IResponse>? WaitForServiceResponse(string url, IPage page)
        {
            if (url == null || url.Length == 0)
            {
                return null;
            }
            else
            {
                var responseTask = page!.WaitForResponseAsync(response => response.Url == (url), new PageWaitForResponseOptions {Timeout = 200000 });
                return responseTask;
            }
        }
        public Task<IResponse>[] WaitForMultipleServiceResponse(string[] urls, IPage page)
        {
            var tasks = new List<Task<IResponse>>();

            foreach (var url in urls)
            {
                var task = page.WaitForResponseAsync(
                    response => response.Url.Contains(url, StringComparison.OrdinalIgnoreCase),
                    new() { Timeout = 15000 }  // adjust as needed
                );

                tasks.Add(task);
            }

            return tasks.ToArray();
        }
        public Task<IResponse>[]? WaitForMultipleServiceResponse1(string[]? urls, IPage page)
        {
            if (urls == null || urls.Length == 0 || page == null)
            {
                return null; // Ensure that the page is not null
            }
            else
            {
                var responseTasks = new List<Task<IResponse>>();
                foreach (var url in urls)
                {
                    if (string.IsNullOrEmpty(url)) // Skip invalid URLs
                    {
                        continue;
                    }

                    var waitForResponseOptions = new PageWaitForResponseOptions
                    {
                        Timeout = 120000 // 120,000 milliseconds = 120 seconds
                    };

                    responseTasks.Add(page.WaitForResponseAsync(response =>
                    {
                        var request = response.Request;

                        // Match GET requests by URL
                        if (request.Method == "GET")
                        {
                            return request.Url.Contains(url);
                        }
                        // Match POST requests by URL and unique PostData
                        else if (request.Method == "POST")
                        {
                            if (request.PostData != null && IsUniquePostData(request.PostData))
                            {
                                return request.Url== url && IsUniquePostData(request.PostData);
                            }
                            return false;
                        }

                        return false;
                    }, waitForResponseOptions));
                }
                return responseTasks.ToArray();
            }
        }
        private bool IsUniquePostData(string postData)
        {
            HashSet<string> _seenPostData = new HashSet<string>();
            if (string.IsNullOrEmpty(postData))
                return false;
            // Check if this postData has been seen before
            if (_seenPostData.Contains(postData))
            {
                // If already seen, return false
                return false;
            }
            // Mark this postData as seen and return true
            _seenPostData.Add(postData);
            return true;
        }
        public Task<IResponse>? WaitForServiceResponseContains(string url, IPage page)
        {
            if (url == null || url.Length == 0)
            {
                return null;
            }
            else
            {
                var responseTask = page!.WaitForResponseAsync(response => response.Url.Contains((url)));
                return responseTask;
            }
        }
        public async Task<string?> HandleServiceResponse(Task<IResponse>? responseTask)
        {
            string? responseBody = null;
            List<int> validStatusCodes = new()  // so that i do not need to metnion all cases within if block explicitly
            {
                200, 201, 202, 204, 205, 206, 207, 208, 226,409,500,404,401
            };
            try
            {
                if (responseTask != null)
                {
                    var response = await responseTask;

                    if (validStatusCodes.Contains(response.Status))
                    {
                        responseBody = await LogResponse(response);
                    }
                    else
                    {
                        Console.WriteLine($"Util - HandleServiceResponse - Error response from: {response.Url} - Status: {response.Status}");
                    }
                }
                else
                {
                    return null;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Util - HandleServiceResponse - An error occurred while validating login: {ex.Message}");
            }

            return responseBody;
        }
        public string GetFormattedDecimalValue(string? value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "0";
            }

            // Try parsing the text to decimal
            if (decimal.TryParse(value, out var decimalValue))
            {
                // Handle integer and decimal parts
                int integerPart = (int)decimalValue;
                decimal fractionalPart = decimalValue - integerPart;

                // Determine the number of decimal places to format
                string formattedValue;

                if (integerPart != 0)
                {
                    // Non-zero integer part
                    if (fractionalPart == 0)
                    {
                        // If the fractional part is zero, format without decimal point
                        formattedValue = decimalValue.ToString("0");
                    }
                    else
                    {
                        // Split fractional part into two digits
                        var fractionalString = fractionalPart.ToString("0.##").Substring(2); // Extract decimal part as a string

                        if (fractionalString.Length == 1 || fractionalString[1] == '0')
                        {
                            // If there's only one digit after decimal or the second digit is zero, show one decimal place
                            formattedValue = decimalValue.ToString("0.0");
                        }
                        else
                        {
                            // Show two decimal places
                            formattedValue = decimalValue.ToString("0.00");
                        }
                    }
                }
                else
                {
                    // Integer part is zero, handle as previously
                    if (fractionalPart == 0)
                    {
                        formattedValue = decimalValue.ToString("0");
                    }
                    else
                    {
                        formattedValue = decimalValue.ToString("0.##");
                    }
                }

                return formattedValue;
            }

            // Fallback to the original value if parsing fails
            return value;
        }
        public string GetFormattedDecimalValueExcludingFractionalZero(string value)
        {
            if (string.IsNullOrEmpty(value))
            {
                return "0";
            }

            // Try parsing the text to decimal
            if (decimal.TryParse(value, out var decimalValue))
            {
                // Format based on value characteristics
                if (decimalValue == 0)
                {
                    return "0";
                }

                // Determine formatting
                string formattedValue;
                if (decimalValue % 1 == 0)
                {
                    // If there is no fractional part, format as an integer
                    formattedValue = decimalValue.ToString("0");
                }
                else
                {
                    // Round to two decimal places
                    formattedValue = Math.Round(decimalValue, 2).ToString("0.##");
                }

                return formattedValue;
            }

            // Fallback to the original value if parsing fails
            return value;
        }
        public string GetFormattedValueIfIntegerValueIsEmptyorNull(string? value)
        {
            // Check if the value is null or empty
            if (string.IsNullOrEmpty(value))
            {
                return "0";
            }

            // Split the value on the decimal point
            var parts = value.Split('.');

            // Check if the whole number part is null or empty
            if (parts.Length > 0 && string.IsNullOrEmpty(parts[0]))
            {
                return "0";
            }

            return value; // Return the original value if conditions are not met
        }
        public (Task<IResponse>[]? _responseTasks, Task<IResponse>? _responseTask)? InterceptSingleOrManyCalls(IPage page, string[] _urlsToIntercept, string _urlToIntercept = "")
        {
            var requestUrls = _urlsToIntercept;
            _ = string.Join(", ", requestUrls);

            // Await the response tasks
            var responseTasks = WaitForServiceResponse(requestUrls, page);
            string authUrlToIntercept = _urlToIntercept;
            var responseTask = WaitForServiceResponse(authUrlToIntercept, page);

            if (responseTasks != null && responseTask != null)
            {
                return (responseTasks, responseTask);
            }
            return null;
        }
        public async Task<(List<string>? _responseBodies, string _responseBody)?> HandleInterceptedSingleOrManyCalls(Task<IResponse>[]? _responseTasks, Task<IResponse>? _responseTask = null)
        {
            var responseTask = _responseTask;
            var responseTasks = _responseTasks;

            if (responseTasks != null && responseTask != null)
            {
                // Handle service responses and return the result
                List<string>? responseBodies = await HandleServiceResponse(responseTasks);
                string? responseBody = await HandleServiceResponse(responseTask);
                if (responseBodies != null && responseBody != null)
                {
                    return (responseBodies, responseBody);
                }
            }
            return null;
        }
        public async Task<string?> HandleAuthCall(Task<IResponse>? _responseTask)
        {
            var responseBody = await HandleServiceResponse(_responseTask);

            return responseBody;
        }
        public Task<IResponse>? InterceptAuthCall(string urlToIntercept, IPage page)
        {
            var requestUrl = urlToIntercept;
            var responseTask = WaitForServiceResponse(requestUrl, page);
            return responseTask;
        }
        public async Task SendEmail(string _functionXpath, string _functionName, string _emailInputElementXpath, string emailAddress, string sendEmailElementXpath, IPage page)
        {
            string functionaxpath = _functionXpath;
            var buttonElement = await page!.QuerySelectorAsync(functionaxpath);
            bool buttonElementClick;
            try
            {
                if (buttonElement != null)
                {
                    await buttonElement.ClickAsync();
                    buttonElementClick = true;
                    if (buttonElementClick)
                    {
                        string emailInputElementXpath = _emailInputElementXpath;
                        await Write(page, emailInputElementXpath, emailAddress);
                        string sendEmailButtonElementXpath = sendEmailElementXpath;
                        var sendEmailButtonElementLocator = page.Locator(sendEmailButtonElementXpath);
                        await sendEmailButtonElementLocator.ClickAsync();
                    }
                    else
                    {
                        Console.WriteLine($"Util - SendEmail - {_functionName}Button Element Click Not Happening");
                    }
                }
                else
                {
                    Console.WriteLine($"Util - SendEmail - {_functionName} Button Element Not Found");
                }
            }
            catch
            {
                return;
            }
        }
        public async Task ExcelFileDownload(IPage page, string _fileDownloadPath, string _baseUrl, string _functionXpath, string _functionName)
        {
            var fileDownloadPath = _fileDownloadPath;
            string baseUrl = _baseUrl;

            string downloadLink = baseUrl;
            string functionaxpath = _functionXpath;
            var buttonElement = await page!.QuerySelectorAsync(functionaxpath);
            bool buttonElementClick;
            try
            {
                if (buttonElement != null)
                {
                    await buttonElement.ClickAsync();
                    buttonElementClick = true;
                    if (buttonElementClick)
                    {
                        //Validate if file getting downloaded and storing at desired location or not
                        bool exportFileDownloadStatus = await DownloadFileAsync(downloadLink, fileDownloadPath);

                        if (exportFileDownloadStatus)
                        {
                            if (!File.Exists(fileDownloadPath))
                            {
                                Console.WriteLine($"Util - FileDownload - Export{_functionName} not found in the download directory.");
                                return;
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine($"Util - FileDownload - export{_functionName}Button Element Click Not Happening");
                    }
                }
                else
                {
                    Console.WriteLine($"Util - FileDownload - export {_functionName} Button Element Not Found");
                }
            }
            catch
            {
                return;
            }
        }
        public async Task ExcelFileUpload(IPage page, string _fileUploadPath, string _functionXpath, string _functionName)
        {
            string fileUploadPath = _fileUploadPath;
            string functionXpath = _functionXpath;

            var labelElement = await page!.QuerySelectorAsync(functionXpath);
            bool isFileUploadButtonVisible = await page.IsVisibleAsync($"{_functionXpath}");

            try
            {
                if (isFileUploadButtonVisible)
                {
                    // As label element contains input element that i am interested in so that to close native dialog box that prompt user to upload excel file
                    var fileInputElement = await labelElement!.QuerySelectorAsync("input[type='file']");

                    //Now triggering file upload progamitically without clicking the file upload button
                    if (fileInputElement != null)
                    {
                        // Set the file to the input element directly (this triggers the file dialog, which typically closes automatically)
                        await fileInputElement.SetInputFilesAsync(fileUploadPath);
                    }

                    var submitButton = await page.QuerySelectorAsync("//button[text()='Yes']");
                    if (submitButton != null)
                    {
                        await submitButton.ClickAsync();
                    }

                    await Task.Delay(5000);

                    var closeButtonExcelImportLogsDialogBox = await page.QuerySelectorAsync("//span[text()='Excel Import Logs']/../following-sibling::div/button");
                    if (closeButtonExcelImportLogsDialogBox != null)
                    {
                        await closeButtonExcelImportLogsDialogBox.ClickAsync();
                    }
                }
                else
                {
                    Console.WriteLine($"Util - ExcelFileUpload - UploadeFile Button Element Not Found");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Util - FileUpload - Error during file upload: {ex.Message}");
                return;
            }
        }
        public string BuildUrl(string baseUrl, NameValueCollection queryParams)
        {
            // Create a URI builder with the base URL
            var uriBuilder = new UriBuilder(baseUrl);

            // Add query parameters
            var query = HttpUtility.ParseQueryString(uriBuilder.Query);
            foreach (string key in queryParams)
            {
                query[key] = queryParams[key];
            }
            uriBuilder.Query = query.ToString();

            return uriBuilder.ToString();
        }
        public async Task<bool> DownloadFileAsync(string url, string filePath)
        {
            try
            {
                // Send an asynchronous request to the URL
                HttpResponseMessage response = await httpClient.GetAsync(url);

                response.EnsureSuccessStatusCode();

                // Read the response content as a byte array
                byte[] fileBytes = await response.Content.ReadAsByteArrayAsync();

                // Write the byte array to a file
                await File.WriteAllBytesAsync(filePath, fileBytes);

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Util - DownloadFileAsync - An error occurred: {ex.Message}");
                return false;
            }
        }
        public async Task LogOutFromCurrentSession(IPage page)
        {
            // Clear local storage (use JavaScript to clear it in the page context)
            await page.EvaluateAsync(@"window.localStorage.clear();");

            // Clear session storage (use JavaScript to clear it in the page context)
            await page.EvaluateAsync(@"window.sessionStorage.clear();");

            // Optionally, clear IndexedDB (if your application uses it)
            await page.EvaluateAsync(@"indexedDB.deleteDatabase('your-database-name');");

            // ✅ Clear HTTP-only cookies so the app fetches a new session token from the server automatically after reload and not from cookies
            await page.Context.ClearCookiesAsync();

            await page.ReloadAsync();
        }
        public StepExecutionResult ValidateStep(string stepName, bool isMandatoryConditionSuccess, List<int>? responseCodes = null, string failureMessageIfUnsuccessful = "", TimeSpan? duration = null, bool? coreApiSuccess = null, bool? generalApiSuccess = null, object? apiLogs = null,   List<string>? UIValidationErrors = null,     bool? isGeneralConditionSuccess = null )
        {
            return new StepExecutionResult
            {
                StepName = stepName,
                IsSuccess = isMandatoryConditionSuccess,
                FailureMessage = isMandatoryConditionSuccess ? null : failureMessageIfUnsuccessful,
                ResponseCodes = responseCodes,
                Duration = duration,
                CoreApiSuccess = coreApiSuccess,
                GeneralApiSuccess = generalApiSuccess,
                ApiLogs = apiLogs,
                UIValidationErrors = UIValidationErrors,              // ✅ Populate field-level validation logs
                IsGeneralConditionSuccess = isGeneralConditionSuccess // ✅ Populate optional general condition result
            };
        }
    }
}
