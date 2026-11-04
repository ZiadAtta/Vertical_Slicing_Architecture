using Microsoft.AspNetCore.Mvc;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseEndpoints;
using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Features.UserManagment.GetUserById
{
    [ApiController]
    [Route("Vertical_Slicing_Architecture/User")]
    public class GetUserByIdEndpoint : BaseEndpoint<GetUserByIdQuery, GetUserByIdResponse>
    {
        public GetUserByIdEndpoint(BaseEndpointParameters<GetUserByIdQuery> parameters) : base(parameters)
        {
        }

        [HttpGet("GetById")]
        [ProducesResponseType(typeof(Result<GetUserByIdResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<GetUserByIdResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Result<GetUserByIdResponse>), StatusCodes.Status404NotFound)]
        public async Task<ActionResult<Result<GetUserByIdResponse>>> GetById([FromQuery] Guid id)
        {
            var query = new GetUserByIdQuery { Id = id };
            var validationResult = ValidateRequest(query);
            if (!validationResult.IsSuccess)
            {
                return BadRequest(validationResult);
            }

            var result = await _mediator.Send(query);
            if (!result.IsSuccess)
            {
                return result.ErrorCode switch
                {
                    ErrorCode.NotFound => NotFound(result),
                    ErrorCode.InValideData => BadRequest(result),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result)
                };
            }

            return Ok(result);
        }
    }
}

