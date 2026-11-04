using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    [ApiController]
    [Route("Vertical_Slicing_Architecture/[controller]/[action]")]
    public class BaseEndpointNoRequest<TResponse> : ControllerBase
    {
        protected readonly IMediator _mediator;
        protected readonly UserInfo _userInfo;

        public BaseEndpointNoRequest(BaseEndpointNoRequestParameters parameters)
        {
            _mediator = parameters.Mediator;
            _userInfo = parameters.UserInfo;
        }
    }
}