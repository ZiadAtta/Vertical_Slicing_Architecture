using MediatR;
using Vertical_Slicing_Architecture.Common;

namespace Vertical_Slicing_Architecture.Features.UserManagment.GetUserById
{
    public class GetUserByIdQuery : IRequest<Result<GetUserByIdResponse>>
    {
        public Guid Id { get; set; }
    }
}

