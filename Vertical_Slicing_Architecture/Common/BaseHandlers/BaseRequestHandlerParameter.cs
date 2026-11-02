using MediatR;
using Vertical_Slicing_Architecture.Domain_Repository;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Common.BaseHandlers
{
    public class BaseRequestHandlerParameter<Entity, TKey> where Entity : BaseEntity<TKey>
    {
        private readonly IMediator _mediator;
        private readonly IRepository<Entity, TKey> _repository;
        private readonly UserInfo _userInfo;
        //private readonly TokenHelper _tokenHelper;

        public IMediator Mediator => _mediator;
        public IRepository<Entity, TKey> Repository => _repository;
        //public TokenHelper TokenHelper => _tokenHelper;
        public UserInfo UserInfo => _userInfo;


        // Constructor accepts the generic repository type for flexibility
        public BaseRequestHandlerParameter(IMediator mediator, IRepository<Entity, TKey> repository, UserInfoProvider userInfoProvider)//, TokenHelper tokenHelper)
        {
            _mediator = mediator;
            _repository = repository;
            _userInfo = userInfoProvider.UserInfo;
            //_tokenHelper = tokenHelper;

        }

    }
}
