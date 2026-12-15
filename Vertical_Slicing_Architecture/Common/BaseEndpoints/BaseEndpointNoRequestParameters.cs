using MediatR;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    public class BaseEndpointNoRequestParameters
    {
        public IMediator Mediator { get; }

        public UserInfoProvider UserInfoProvider { get; }

        public BaseEndpointNoRequestParameters(
            IMediator mediator,
            UserInfoProvider userInfoProvider)
        {
            Mediator = mediator;

            UserInfoProvider = userInfoProvider;
        }
    }
}