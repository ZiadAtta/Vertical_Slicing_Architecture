using MediatR;
using Vertical_Slicing_Architecture.Common;

namespace Vertical_Slicing_Architecture.Features.UserManagment.GetAllUsers
{
    public class GetAllUsersQuery : IRequest<Result<GetAllUsersResponse>>
    {
    }
}

