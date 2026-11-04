using Microsoft.AspNetCore.Mvc;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseEndpoints;

namespace Vertical_Slicing_Architecture.Features.UserManagment.GetAllUsers
{
    [ApiController]
    [Route("Vertical_Slicing_Architecture/User")]
    public class GetAllUsersEndpoint : BaseEndpointNoRequest<GetAllUsersResponse>
    {
        public GetAllUsersEndpoint(BaseEndpointNoRequestParameters parameters) : base(parameters)
        {
        }

        [HttpGet("GetAll")]
        [ProducesResponseType(typeof(Result<GetAllUsersResponse>), StatusCodes.Status200OK)]
        public async Task<ActionResult<Result<GetAllUsersResponse>>> GetAll()
        {
            var result = await _mediator.Send(new GetAllUsersQuery());
            return Ok(result);
        }
    }
}

