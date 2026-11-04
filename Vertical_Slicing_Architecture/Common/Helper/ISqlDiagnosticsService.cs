namespace Vertical_Slicing_Architecture.Common.Helper
{
    public interface ISqlDiagnosticsService
    {
        Task<SqlDiagnosticsDto> AnalyzeAsync(CancellationToken cancellationToken = default);
        string GetCreateMissingSqlScript();
    }
}

