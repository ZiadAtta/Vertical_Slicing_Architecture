using Vertical_Slicing_Architecture.Common.Helper;
using Vertical_Slicing_Architecture.Features.UserManagment.DTOs;

namespace Vertical_Slicing_Architecture.Features.UserManagment.CreateOrUpdateUser
{
    public class CreateOrUpdateUserResponse
    {
        public UserDto User { get; set; } = new();
        public bool IsNewUser { get; set; }
        public SqlDiagnosticsDto SqlDiagnostics { get; set; } = new();
        public string DownloadSqlScriptUrl { get; set; } = "/Vertical_Slicing_Architecture/User/DownloadMissingSqlScript";
    }
}

