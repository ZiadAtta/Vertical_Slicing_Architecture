using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseHandlers;
using Vertical_Slicing_Architecture.Common.Helper;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Features.UserManagment.SqlDiagnostics
{
    public class GetSqlDiagnosticsHandler : BaseRequestHandler<GetSqlDiagnosticsQuery, Result<SqlDiagnosticsDto>, User, Guid>
    {
        private readonly ISqlDiagnosticsService _sqlDiagnosticsService;

        public GetSqlDiagnosticsHandler(
            BaseRequestHandlerParameter<User, Guid> parameters,
            ISqlDiagnosticsService sqlDiagnosticsService) : base(parameters)
        {
            _sqlDiagnosticsService = sqlDiagnosticsService;
        }

        public override async Task<Result<SqlDiagnosticsDto>> Handle(GetSqlDiagnosticsQuery request, CancellationToken cancellationToken)
        {
            var diagnostics = await _sqlDiagnosticsService.AnalyzeAsync(cancellationToken);
            return Result<SqlDiagnosticsDto>.Success(diagnostics, "SQL Diagnostics retrieved successfully.");
        }
    }
}

