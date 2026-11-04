using Microsoft.EntityFrameworkCore;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseHandlers;
using Vertical_Slicing_Architecture.Features.UserManagment.DTOs;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Features.UserManagment.GetAllUsers
{
    public class GetAllUsersHandler : BaseRequestHandler<GetAllUsersQuery, Result<GetAllUsersResponse>, User, Guid>
    {
        public GetAllUsersHandler(BaseRequestHandlerParameter<User, Guid> parameters) : base(parameters)
        {
        }

        public override async Task<Result<GetAllUsersResponse>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
        {
            var users = await _repository.GetAll(trackChanges: false)
                .OrderByDescending(u => u.CreatedDate)
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    FirstName = u.FirstName,
                    SecondName = u.SecondName,
                    DateOfBirth = u.DateOfBirth,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    UserType = u.UserType,
                    CreatedDate = u.CreatedDate
                })
                .ToListAsync(cancellationToken);

            var response = new GetAllUsersResponse
            {
                Users = users,
                TotalCount = users.Count
            };

            return Result<GetAllUsersResponse>.Success(response, $"Retrieved {users.Count} users successfully.");
        }
    }
}

