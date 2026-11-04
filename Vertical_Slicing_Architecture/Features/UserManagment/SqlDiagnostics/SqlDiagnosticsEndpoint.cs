using System.Text;
using Microsoft.AspNetCore.Mvc;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseEndpoints;
using Vertical_Slicing_Architecture.Common.Helper;
using Vertical_Slicing_Architecture.Features.UserManagment.SqlDiagnostics;

namespace Vertical_Slicing_Architecture.Features.UserManagment.SqlDiagnostics
{
    [ApiController]
    [Route("Vertical_Slicing_Architecture/User")]
    public class SqlDiagnosticsEndpoint : BaseEndpointNoRequest<SqlDiagnosticsDto>
    {
        private readonly ISqlDiagnosticsService _sqlDiagnosticsService;

        public SqlDiagnosticsEndpoint(
            BaseEndpointNoRequestParameters parameters,
            ISqlDiagnosticsService sqlDiagnosticsService) : base(parameters)
        {
            _sqlDiagnosticsService = sqlDiagnosticsService;
        }

        [HttpGet("GetSqlDiagnostics")]
        [ProducesResponseType(typeof(Result<SqlDiagnosticsDto>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<SqlDiagnosticsDto>>> GetSqlDiagnostics()
        {
            var result = await _mediator.Send(new GetSqlDiagnosticsQuery());
            return Ok(result);
        }

        [HttpGet("DownloadMissingSqlScript")]
        [Produces("application/sql")]
        public IActionResult DownloadMissingSqlScript()
        {
            var script = _sqlDiagnosticsService.GetCreateMissingSqlScript();
            var bytes = Encoding.UTF8.GetBytes(script);
            return File(bytes, "application/sql", "CreateMissingTablesAndSeedData.sql");
        }
    }
}

