using MediatR;
using Microsoft.AspNetCore.Mvc;
using Vertical_Slicing_Architecture.Common.Vertical_Slicing_Architecture.Common;

namespace Vertical_Slicing_Architecture.Common.BaseEndpoints
{
    [ApiController]
    [Route("Vertical_Slicing_Architecture/[controller]/[action]")]
    public abstract class BaseEndpointNoRequest<TResponse>
        : ControllerBase
    {
        protected readonly IMediator _mediator;

        private readonly UserInfoProvider _userInfoProvider;

        protected UserInfo _userInfo =>
            _userInfoProvider.UserInfo;

        protected BaseEndpointNoRequest(
            BaseEndpointNoRequestParameters parameters)
        {
            _mediator = parameters.Mediator;

            _userInfoProvider = parameters.UserInfoProvider;
        }
    }
}