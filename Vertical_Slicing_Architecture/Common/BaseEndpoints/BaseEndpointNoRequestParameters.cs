using MediatR;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    public class BaseEndpointNoRequestParameters
    {
        public IMediator Mediator { get; }
        public UserInfo UserInfo { get; }

        public BaseEndpointNoRequestParameters(IMediator mediator, UserInfoProvider userInfoProvider)
        {
            Mediator = mediator;
            UserInfo = userInfoProvider.UserInfo;
        }
    }
}
