using MediatR;
using Vertical_Slicing_Architecture.Domain_Repository;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Common.BaseHandlers
{
    public abstract class BaseRequestHandler<TRequest, TResponse, TEntity, TKey> : IRequestHandler<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TEntity : BaseEntity<TKey>
    {
        protected readonly IMediator _mediator;
        protected readonly IRepository<TEntity, TKey> _repository;
        //protected readonly TokenHelper _tokenHelper;
        protected readonly UserInfo _userInfo;

        public BaseRequestHandler(BaseRequestHandlerParameter<TEntity, TKey> parameters)
        {
            _mediator = parameters.Mediator;
            _repository = parameters.Repository;
            _userInfo = parameters.UserInfo;
            //_tokenHelper = parameters.TokenHelper;


        }

        public abstract Task<TResponse> Handle(TRequest request, CancellationToken cancellationToken);
    }
}
