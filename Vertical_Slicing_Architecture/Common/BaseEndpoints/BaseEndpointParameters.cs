using FluentValidation;
using MediatR;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    public class BaseEndpointParameters<TRequest>
    {
        public IMediator Mediator { get; }

        public IValidator<TRequest> Validator { get; }

        public UserInfoProvider UserInfoProvider { get; }

        public BaseEndpointParameters(
            IMediator mediator,
            IValidator<TRequest> validator,
            UserInfoProvider userInfoProvider)
        {
            Mediator = mediator;
            Validator = validator;
            UserInfoProvider = userInfoProvider;
        }
    }
}