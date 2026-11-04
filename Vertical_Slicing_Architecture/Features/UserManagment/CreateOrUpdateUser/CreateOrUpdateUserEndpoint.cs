using Microsoft.AspNetCore.Mvc;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseEndpoints;
using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Features.UserManagment.CreateOrUpdateUser
{
    [ApiController]
    [Route("Vertical_Slicing_Architecture/User")]
    public class CreateOrUpdateUserEndpoint : BaseEndpoint<CreateOrUpdateUserCommand, CreateOrUpdateUserResponse>
    {
        public CreateOrUpdateUserEndpoint(BaseEndpointParameters<CreateOrUpdateUserCommand> parameters) : base(parameters)
        {
        }

        [HttpPost("CreateOrUpdate")]
        [ProducesResponseType(typeof(Result<CreateOrUpdateUserResponse>), StatusCodes.Status200OK)]
        [ProducesResponseType(typeof(Result<CreateOrUpdateUserResponse>), StatusCodes.Status400BadRequest)]
        [ProducesResponseType(typeof(Result<CreateOrUpdateUserResponse>), StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(Result<CreateOrUpdateUserResponse>), StatusCodes.Status500InternalServerError)]
        public async Task<ActionResult<Result<CreateOrUpdateUserResponse>>> CreateOrUpdate([FromBody] CreateOrUpdateUserCommand command)
        {
            var validationResult = ValidateRequest(command);
            if (!validationResult.IsSuccess)
            {
                return BadRequest(validationResult);
            }

            var result = await _mediator.Send(command);
            if (!result.IsSuccess)
            {
                return result.ErrorCode switch
                {
                    ErrorCode.NotFound => NotFound(result),
                    ErrorCode.InValideData => BadRequest(result),
                    ErrorCode.DatabaseError => StatusCode(StatusCodes.Status500InternalServerError, result),
                    _ => StatusCode(StatusCodes.Status500InternalServerError, result)
                };
            }

            return Ok(result);
        }
    }
}

