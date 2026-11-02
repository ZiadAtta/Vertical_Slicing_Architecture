using MediatR;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    public class BaseEndpointNoRequestParameters
    {
        public IMediator? _mediator { get; internal set; }
        public UserInfo? _userInfo { get; internal set; }
        public IMediator Mediator => _mediator;

        public UserInfo UserInfo => _userInfo;
        public BaseEndpointNoRequestParameters(IMediator mediator, UserInfoProvider userInfoProvider)
        {
            _mediator = mediator;
            _userInfo = userInfoProvider.UserInfo;
        }

    }
}
