using ClosedXML.Excel;
using TrueMedLIS.Tests.Shared.DataModel;

namespace TrueMedLIS.Tests.Reporting
{
    public class GenerateTestResults
    {
        private readonly string _filePath;
        private static readonly List<TestSummaryReport> _resultsTestSummaryReport = new();
        private static readonly List<DetailedTestReport> _resultsTestDetailedReport = new();

        public GenerateTestResults(string filePath)
        {
            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cannot be null or empty.", nameof(filePath));

            _filePath = filePath;
        }

        public static void AddResultTestSummaryReport(TestSummaryReport result) =>
            _resultsTestSummaryReport.Add(result);

        public static void AddResultTestDetailedReport(DetailedTestReport entry) =>
            _resultsTestDetailedReport.Add(entry);

        public static List<DetailedTestReport> GetDetailedTestResults() =>
            _resultsTestDetailedReport;

        public void GenerateDetailedTestReport(List<DetailedTestReport> testCases)
        {
            XLWorkbook workbook;
            IXLWorksheet worksheet;

            if (File.Exists(_filePath))
            {
                workbook = new XLWorkbook(_filePath);
                worksheet = workbook.Worksheet(1);
            }
            else
            {
                workbook = new XLWorkbook();
                worksheet = workbook.AddWorksheet("Detailed Test Report");

                string[] headers =
                {
                    "Process Name", "Variation Name", "Test Status", "Case Execution Date", "Test Data",
                    "Variation Description", "Variation Steps", "Expected Outcome", "Actual Result",
                    "Priority", "Severity", "Bug/Defect Status", "ImagePathOrNote (If Any)", "Duration(s)",
                    "General API Success", "Core API Success", "API Logs", "IsMandatoryConditionSuccess"
                };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = worksheet.Cell(1, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }
            }

            int startRow = (worksheet.LastRowUsed()?.RowNumber() ?? 1) + 1;

            foreach (var tc in testCases)
            {
                int row = startRow++;

                worksheet.Cell(row, 1).Value = tc.ProcessName ?? "";
                worksheet.Cell(row, 2).Value = tc.VariationName ?? "";
                worksheet.Cell(row, 3).Value = tc.Status ?? "";
                worksheet.Cell(row, 4).Value = tc.CaseExecutionDate ?? "";
                worksheet.Cell(row, 5).Value = tc.TestData ?? "";
                worksheet.Cell(row, 6).Value = tc.Description ?? "";
                worksheet.Cell(row, 7).Value = tc.TestStepsToReproduce ?? "";
                worksheet.Cell(row, 8).Value = tc.ExpectedOutcome ?? "";
                worksheet.Cell(row, 9).Value = tc.ActualResult ?? "";
                worksheet.Cell(row, 10).Value = tc.Priority ?? "";
                worksheet.Cell(row, 11).Value = tc.Severity ?? "";
                worksheet.Cell(row, 12).Value = tc.BugOrDefectStatus ?? "";
                worksheet.Cell(row, 13).Value = tc.ImagePathOrNote ?? "";
                worksheet.Cell(row, 14).Value = tc.Duration?.ToString() ?? "00:00:00";

                worksheet.Cell(row, 15).Value = tc.GeneralApiSuccess == true ? "Pass" : "Fail";
                worksheet.Cell(row, 16).Value = tc.CoreApiSuccess == true ? "Pass" : "Fail";

                // Wrap long JSON in API Logs
                var apiLogsCell = worksheet.Cell(row, 17);
                apiLogsCell.Value = tc.ApiLogs ?? "";
                apiLogsCell.Style.Alignment.WrapText = true;

                worksheet.Cell(row, 18).Value = tc.IsMandatoryConditionSuccess == true ? "Pass" : "Fail";

                // Status highlighting
                var statusCell = worksheet.Cell(row, 3);
                if (tc.Status?.Equals("Pass", StringComparison.OrdinalIgnoreCase) == true)
                {
                    statusCell.Style.Fill.BackgroundColor = XLColor.Green;
                    statusCell.Style.Font.FontColor = XLColor.White;
                }
                else if (tc.Status?.Equals("Fail", StringComparison.OrdinalIgnoreCase) == true)
                {
                    statusCell.Style.Fill.BackgroundColor = XLColor.Red;
                    statusCell.Style.Font.FontColor = XLColor.White;
                }

                // Row styling
                for (int col = 1; col <= 18; col++)
                {
                    var cell = worksheet.Cell(row, col);
                    cell.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    cell.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Left;
                }
            }

            worksheet.Columns().AdjustToContents();
            workbook.SaveAs(_filePath);
        }

        public void GenerateTestSummaryReport()
        {
            var detailed = _resultsTestDetailedReport.ToList();

            using var workbook = File.Exists(_filePath)
                ? new XLWorkbook(_filePath)
                : new XLWorkbook();

            // Clean previous sheet
            var existing = workbook.Worksheets.FirstOrDefault(ws => ws.Name == "Test Summary");
            existing?.Delete();

            var sheet = workbook.Worksheets.Add("Test Summary");

            int row = 1;

            int totalTests = detailed.Count;
            int totalPass = detailed.Count(r => r.Status?.Equals("Pass", StringComparison.OrdinalIgnoreCase) == true);
            int totalFail = detailed.Count(r => r.Status?.Equals("Fail", StringComparison.OrdinalIgnoreCase) == true);

            double passPercentage = totalTests == 0 ? 0 : (double)totalPass / totalTests * 100;

            TimeSpan totalDuration = TimeSpan.FromMilliseconds(
                detailed.Where(d => d.Duration.HasValue).Sum(d => d.Duration!.Value.TotalMilliseconds)
            );

            // Summary section
            sheet.Cell(row++, 1).Value = "Total Tests";
            sheet.Cell(row - 1, 2).Value = totalTests;

            sheet.Cell(row++, 1).Value = "Total Passed";
            sheet.Cell(row - 1, 2).Value = totalPass;

            sheet.Cell(row++, 1).Value = "Total Failed";
            sheet.Cell(row - 1, 2).Value = totalFail;

            sheet.Cell(row++, 1).Value = "Pass Percentage";
            sheet.Cell(row - 1, 2).Value = $"{passPercentage:0.00}%";

            sheet.Cell(row++, 1).Value = "Total Duration (hh:mm:ss)";
            sheet.Cell(row - 1, 2).Value =
                $"{(int)totalDuration.TotalHours:D2}:{totalDuration.Minutes:D2}:{totalDuration.Seconds:D2}";

            row += 2;

            // Table header (No Case ID column anymore)
            sheet.Cell(row, 1).Value = "Status";
            sheet.Cell(row, 2).Value = "Actual Result";
            sheet.Cell(row, 3).Value = "Executed At";

            var header = sheet.Range(row, 1, row, 3);
            header.Style.Font.Bold = true;
            header.Style.Fill.BackgroundColor = XLColor.LightGray;

            row++;

            foreach (var d in detailed)
            {
                sheet.Cell(row, 1).Value = d.Status;
                sheet.Cell(row, 2).Value = d.ActualResult;
                sheet.Cell(row, 3).Value = d.CaseExecutionDate;

                var statusCell = sheet.Cell(row, 1);
                if (d.Status?.Equals("Pass", StringComparison.OrdinalIgnoreCase) == true)
                {
                    statusCell.Style.Fill.BackgroundColor = XLColor.Green;
                    statusCell.Style.Font.FontColor = XLColor.White;
                }
                else if (d.Status?.Equals("Fail", StringComparison.OrdinalIgnoreCase) == true)
                {
                    statusCell.Style.Fill.BackgroundColor = XLColor.Red;
                    statusCell.Style.Font.FontColor = XLColor.White;
                }

                row++;
            }

            sheet.Columns().AdjustToContents();
            workbook.SaveAs(_filePath);
        }
    }
}
