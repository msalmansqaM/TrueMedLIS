namespace TrueMedLIS.Tests.Shared.DataModel
{
    public class APIAndUIValidationResultDataModel
    {
        public bool? IsCoreApiSuccess { get; set; }
        public bool? IsGeneralApiSuccess { get; set; }
        public object? ApiLogs { get; set; }
        public List<string> UIValidationErrors { get; set; } = new();         // ✅ Generic bucket for ANY UI validation errors or mismatches

    }
}
