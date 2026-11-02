using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    [ApiController]
    [Route("Turfy/[controller]/[action]")]

    // [TypeFilter(typeof(UserInfoFilter))]
    public class BaseEndpointNoRequest<TResponse> : ControllerBase
    {
        protected IMediator _mediator;
        protected UserInfo _userInfo;

        public BaseEndpointNoRequest(BaseEndpointNoRequestParameters parameters)
        {
            _mediator = parameters.Mediator;
            _userInfo = parameters.UserInfo;
        }

    }
}
                                                                