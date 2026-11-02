using FluentValidation;
using MediatR;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    public class BaseEndpointParameters<TRequest>
    {
        readonly IMediator _mediator;
        readonly IValidator<TRequest> _validator;
        //readonly UserInfo _userInfo;


        public IMediator Mediator => _mediator;
        public IValidator<TRequest> Validator => _validator;
        //public UserInfo UserInfo => _userInfo;
        public UserInfoProvider _userInfo { get; }

        public BaseEndpointParameters(IMediator mediator, IValidator<TRequest> validator, UserInfoProvider userInfoProvider)
        {
            _mediator = mediator;
            _validator = validator;
            //_userInfo = userInfoProvider.UserInfo;
            _userInfo = userInfoProvider;

        }
    }
}
