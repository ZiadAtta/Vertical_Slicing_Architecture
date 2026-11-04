namespace Vertical_Slicing_Architecture.Common.Helper
{
    public class SqlDiagnosticsDto
    {
        public bool IsDatabaseConnected { get; set; }
        public string DatabaseName { get; set; } = string.Empty;
        public string ServerHost { get; set; } = string.Empty;
        public List<string> AppliedMigrations { get; set; } = new();
        public List<string> PendingMigrations { get; set; } = new();
        public List<string> ExistingTables { get; set; } = new();
        public List<string> MissingTables { get; set; } = new();
        public List<string> MissingRecords { get; set; } = new();
        public string Summary { get; set; } = string.Empty;
        public string GeneratedSqlScript { get; set; } = string.Empty;
    }
}

