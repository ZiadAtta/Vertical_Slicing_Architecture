using Microsoft.AspNetCore.Mvc;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseEndpoints;

namespace Vertical_Slicing_Architecture.Features.AuthenticationManagment.SignUp
{
    public class SignUpUserEndpoint
        : BaseEndpoint<SignUpUserRequest, SignUpUserResponse>
    {
        public SignUpUserEndpoint(
            BaseEndpointParameters<SignUpUserRequest> parameters)
            : base(parameters)
        {
        }

        [HttpPost]
        public async Task<ResultEndpoint<SignUpUserResponse>> HandleAsync(
            SignUpUserRequest request,
            CancellationToken cancellationToken)
        {
            var validationResult = await ValidateRequestAsync(
                request,
                cancellationToken);

            if (!validationResult.IsSuccess)
            {
                return validationResult;
            }

            var result = await _mediator.Send(
                new SignUpUserCommand(
                    request.FullName,
                    request.Email,
                    request.Password,
                    request.ConfirmPassword),
                cancellationToken);

            return ResultEndpoint<SignUpUserResponse>.From(result);
        }
    }
}