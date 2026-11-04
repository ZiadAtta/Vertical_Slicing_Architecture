using MediatR;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.Helper;

namespace Vertical_Slicing_Architecture.Features.UserManagment.SqlDiagnostics
{
    public class GetSqlDiagnosticsQuery : IRequest<Result<SqlDiagnosticsDto>>
    {
    }
}

