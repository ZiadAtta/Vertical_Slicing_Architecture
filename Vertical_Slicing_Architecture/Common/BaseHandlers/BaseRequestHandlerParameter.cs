using MediatR;
using Vertical_Slicing_Architecture.Domain_Repository;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Common.BaseHandlers
{
    public class BaseRequestHandlerParameter<Entity, TKey>
    where Entity : BaseEntity<TKey>
    where TKey : notnull
    {
        private readonly IMediator _mediator;
        private readonly IRepository<Entity, TKey> _repository;
        public readonly UserInfoProvider UserInfoProvider;
        public IMediator Mediator => _mediator;
        public IRepository<Entity, TKey> Repository => _repository;
        // Constructor accepts the generic repository type for flexibility
        public BaseRequestHandlerParameter(IMediator mediator, IRepository<Entity, TKey> repository, UserInfoProvider userInfoProvider)//, TokenHelper tokenHelper)
        {
            _mediator = mediator;
            _repository = repository;
            UserInfoProvider = userInfoProvider;
            //_tokenHelper = tokenHelper;

        }

    }
}
