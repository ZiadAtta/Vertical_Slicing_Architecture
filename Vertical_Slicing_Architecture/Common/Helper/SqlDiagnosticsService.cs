using System.Net.Sockets;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Vertical_Slicing_Architecture.Database;

namespace Vertical_Slicing_Architecture.Common.Helper
{
    public class SqlDiagnosticsService : ISqlDiagnosticsService
    {
        private readonly Context _context;
        private readonly IConfiguration _configuration;

        private static readonly string[] ExpectedTables = new[] { "Users", "__EFMigrationsHistory" };

        public SqlDiagnosticsService(Context context, IConfiguration configuration)
        {
            _context = context;
            _configuration = configuration;
        }

        public async Task<SqlDiagnosticsDto> AnalyzeAsync(CancellationToken cancellationToken = default)
        {
            var dto = new SqlDiagnosticsDto();

            var conn = _context.Database.GetDbConnection();
            dto.DatabaseName = conn.Database;
            dto.ServerHost = conn.DataSource;

            // Fast TCP reachability check to prevent 30+ second hanging on unreachable remote hosts
            bool isHostReachable = await CheckTcpReachabilityAsync(conn.DataSource, 1433, 2000);

            bool canConnect = false;
            if (isHostReachable)
            {
                try
                {
                    using var cts = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
                    cts.CancelAfter(TimeSpan.FromSeconds(4));
                    canConnect = await _context.Database.CanConnectAsync(cts.Token);
                }
                catch
                {
                    canConnect = false;
                }
            }

            dto.IsDatabaseConnected = canConnect;
            dto.GeneratedSqlScript = GetCreateMissingSqlScript();

            if (canConnect)
            {
                try
                {
                    var applied = await _context.Database.GetAppliedMigrationsAsync(cancellationToken);
                    dto.AppliedMigrations = applied.ToList();

                    var pending = await _context.Database.GetPendingMigrationsAsync(cancellationToken);
                    dto.PendingMigrations = pending.ToList();
                }
                catch
                {
                    // Migrations history table might not exist yet
                }

                // Query existing tables
                try
                {
                    using var command = conn.CreateCommand();
                    command.CommandText = "SELECT TABLE_NAME FROM INFORMATION_SCHEMA.TABLES WHERE TABLE_TYPE = 'BASE TABLE'";
                    if (conn.State != System.Data.ConnectionState.Open)
                    {
                        await conn.OpenAsync(cancellationToken);
                    }

                    using var reader = await command.ExecuteReaderAsync(cancellationToken);
                    while (await reader.ReadAsync(cancellationToken))
                    {
                        dto.ExistingTables.Add(reader.GetString(0));
                    }
                }
                catch
                {
                }

                // Determine missing tables
                foreach (var expected in ExpectedTables)
                {
                    if (!dto.ExistingTables.Any(t => string.Equals(t, expected, StringComparison.OrdinalIgnoreCase)))
                    {
                        dto.MissingTables.Add(expected);
                    }
                }

                // Check missing records
                if (dto.ExistingTables.Any(t => string.Equals(t, "Users", StringComparison.OrdinalIgnoreCase)))
                {
                    try
                    {
                        bool hasAdmin = await _context.Users.AnyAsync(u => (byte)u.UserType == 1, cancellationToken);
                        if (!hasAdmin)
                        {
                            dto.MissingRecords.Add("Admin User (UserType.Admin)");
                        }

                        int totalUsers = await _context.Users.CountAsync(cancellationToken);
                        if (totalUsers == 0)
                        {
                            dto.MissingRecords.Add("Initial Seed Data (Table [Users] has 0 records)");
                        }
                    }
                    catch
                    {
                        dto.MissingRecords.Add("Unable to verify user records due to schema mismatch");
                    }
                }
                else
                {
                    dto.MissingRecords.Add("All records missing because [Users] table is not yet created");
                }

                dto.Summary = dto.MissingTables.Count == 0 && dto.PendingMigrations.Count == 0
                    ? "Database is connected and all expected SQL schema tables exist."
                    : $"Database is connected, but found {dto.MissingTables.Count} missing tables and {dto.PendingMigrations.Count} pending migrations.";
            }
            else
            {
                // When external connection cannot be reached directly
                dto.MissingTables = ExpectedTables.ToList();
                dto.PendingMigrations.Add("InitialUserSchema");
                dto.MissingRecords.Add("Default Administrator User (Admin role)");
                dto.MissingRecords.Add("Standard User Records");
                dto.Summary = "Unable to connect directly to remote SQL Server host (db81510.databaseasp.net / 10.0.0.35). Note: MonsterASP.NET resolves this host internally to 10.0.0.35. For external access, enable 'Remote access' in the MonsterASP Control Panel, or execute the attached GeneratedSqlScript directly on the database.";
            }

            return dto;
        }

        private static async Task<bool> CheckTcpReachabilityAsync(string dataSource, int defaultPort, int timeoutMs)
        {
            try
            {
                string host = dataSource;
                if (host.StartsWith("tcp:", StringComparison.OrdinalIgnoreCase))
                {
                    host = host.Substring(4);
                }
                int port = defaultPort;

                if (host.Contains(','))
                {
                    var parts = host.Split(',');
                    host = parts[0].Trim();
                    if (parts.Length > 1 && int.TryParse(parts[1].Trim(), out int customPort))
                    {
                        port = customPort;
                    }
                }

                using var client = new TcpClient();
                using var cts = new CancellationTokenSource(timeoutMs);

                var connectTask = client.ConnectAsync(host, port);
                var delayTask = Task.Delay(timeoutMs, cts.Token);

                var completedTask = await Task.WhenAny(connectTask, delayTask);
                return completedTask == connectTask && client.Connected;
            }
            catch
            {
                return false;
            }
        }

        public string GetCreateMissingSqlScript()
        {
            return @"-- ============================================================================
-- SQL Script: Create Missing Tables and Initial Records
-- Target: SQL Server (db81510)
-- Migration: 20261120234607_InitialUserSchema
-- ============================================================================

IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE [Users] (
        [Id] uniqueidentifier NOT NULL,
        [FullName] nvarchar(200) NOT NULL,
        [FirstName] nvarchar(100) NULL,
        [SecondName] nvarchar(100) NULL,
        [DateOfBirth] date NOT NULL,
        [Email] nvarchar(150) NULL,
        [PhoneNumber] nvarchar(50) NULL,
        [UserType] tinyint NOT NULL,
        [Deleted] bit NOT NULL DEFAULT CAST(0 AS bit),
        [CreatedDate] datetime2 NOT NULL DEFAULT GETUTCDATE(),
        CONSTRAINT [PK_Users] PRIMARY KEY ([Id])
    );

    CREATE INDEX [IX_Users_DateOfBirth] ON [Users] ([DateOfBirth]);
    CREATE INDEX [IX_Users_UserType] ON [Users] ([UserType]);
    CREATE INDEX [IX_Users_Deleted] ON [Users] ([Deleted]);

    PRINT 'Table [Users] created successfully.';
END;
GO

-- Register Migration in History Table if not present
IF NOT EXISTS (SELECT 1 FROM [__EFMigrationsHistory] WHERE [MigrationId] = N'20261120234607_InitialUserSchema')
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20261120234607_InitialUserSchema', N'9.0.22');
END;
GO

-- Seed Default Admin Record if not exists
IF NOT EXISTS (SELECT 1 FROM [Users] WHERE [UserType] = 1)
BEGIN
    INSERT INTO [Users] ([Id], [FullName], [FirstName], [SecondName], [DateOfBirth], [Email], [PhoneNumber], [UserType], [Deleted], [CreatedDate])
    VALUES (
        NEWID(),
        N'System Administrator',
        N'System',
        N'Administrator',
        '1990-01-01',
        'admin@verticalslicing.local',
        '+201000000000',
        1, -- Admin
        0,
        GETUTCDATE()
    );
    PRINT 'Default Admin record inserted successfully.';
END;
GO
";
        }
    }
}
