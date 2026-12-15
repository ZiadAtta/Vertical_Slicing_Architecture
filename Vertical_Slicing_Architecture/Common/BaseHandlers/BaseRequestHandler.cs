using MediatR;
using Vertical_Slicing_Architecture.Common.Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Domain_Repository;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Common.BaseHandlers
{
    public abstract class BaseRequestHandler<
      TRequest, TResponse, TEntity, TKey>
      : IRequestHandler<TRequest, TResponse>

      where TRequest : IRequest<TResponse>
      where TEntity : BaseEntity<TKey>
      where TKey : notnull
    {
        protected readonly IMediator _mediator;
        protected readonly IRepository<TEntity, TKey> _repository;
        //protected readonly TokenHelper _tokenHelper;

        private readonly UserInfoProvider _userInfoProvider;

        protected UserInfo _userInfo =>
            _userInfoProvider.UserInfo;

        public BaseRequestHandler(BaseRequestHandlerParameter<TEntity, TKey> parameters)
        {
            _mediator = parameters.Mediator;
            _repository = parameters.Repository;
            _userInfoProvider = parameters.UserInfoProvider;
            //_tokenHelper = parameters.TokenHelper;


        }

        public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
    }
}
