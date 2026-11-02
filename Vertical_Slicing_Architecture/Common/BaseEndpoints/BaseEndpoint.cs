using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    [ApiController]
    [Route("Vertical_Slicing_Architecture/[controller]/[action]")]

    // [TypeFilter(typeof(UserInfoFilter))]
    public class BaseEndpoint<TRequest, TResponse> : ControllerBase
    {
        protected IMediator _mediator;
        protected IValidator<TRequest> _validator;
        private readonly BaseEndpointParameters<TRequest> _parameters;
        protected UserInfo _userInfo => _parameters._userInfo.UserInfo;
        public BaseEndpoint(BaseEndpointParameters<TRequest> parameters)
        {
            _parameters = parameters;
            _mediator = parameters.Mediator;
            _validator = parameters.Validator;
            //_userInfo = parameters.UserInfo;
        }
        protected Result<TResponse> ValidateRequest(TRequest request)
        {
            var validationResult = _validator.Validate(request);

            if (!validationResult.IsValid)
            {
                var validationError = string.Join(", ", validationResult.Errors.Select(x => x.ErrorMessage));

                return Result<TResponse>.Failure(ErrorCode.InValideData, validationError);
            }

            return Result<TResponse>.Success(default);
        }
    }
}