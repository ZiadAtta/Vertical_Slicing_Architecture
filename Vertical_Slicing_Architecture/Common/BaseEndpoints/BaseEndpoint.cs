using FluentValidation;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using Vertical_Slicing_Architecture.Common.Vertical_Slicing_Architecture.Common;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    [ApiController]
    [Route("Vertical_Slicing_Architecture/[controller]/[action]")]
    public abstract class BaseEndpoint<TRequest, TResponse>
        : ControllerBase
        where TResponse : class
    {
        protected readonly IMediator _mediator;

        protected readonly IValidator<TRequest> _validator;

        private readonly UserInfoProvider _userInfoProvider;

        protected UserInfo _userInfo =>
            _userInfoProvider.UserInfo;

        protected BaseEndpoint(
            BaseEndpointParameters<TRequest> parameters)
        {
            _mediator = parameters.Mediator;

            _validator = parameters.Validator;

            _userInfoProvider = parameters.UserInfoProvider;
        }

        protected async Task<ResultEndpoint<TResponse>> ValidateRequestAsync(
            TRequest request,
            CancellationToken cancellationToken = default)
        {
            var validationResult = await _validator.ValidateAsync(
                request,
                cancellationToken);

            if (validationResult.IsValid)
            {
                return ResultEndpoint<TResponse>.Success(null);
            }

            var errors = validationResult.Errors
                .GroupBy(x => JsonNamingPolicy.CamelCase
                    .ConvertName(x.PropertyName))
                .ToDictionary(
                    group => group.Key,
                    group => group
                        .Select(x => x.ErrorMessage)
                        .Distinct()
                        .ToArray());

            return ResultEndpoint<TResponse>
                .ValidationFailure(errors);
        }
    }
}