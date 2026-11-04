using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseHandlers;
using Vertical_Slicing_Architecture.Common.Enums;
using Vertical_Slicing_Architecture.Features.UserManagment.DTOs;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Features.UserManagment.GetUserById
{
    public class GetUserByIdHandler : BaseRequestHandler<GetUserByIdQuery, Result<GetUserByIdResponse>, User, Guid>
    {
        public GetUserByIdHandler(BaseRequestHandlerParameter<User, Guid> parameters) : base(parameters)
        {
        }

        public override async Task<Result<GetUserByIdResponse>> Handle(GetUserByIdQuery request, CancellationToken cancellationToken)
        {
            var user = await _repository.GetByIDAsync(request.Id);
            if (user == null)
            {
                return Result<GetUserByIdResponse>.Failure(
                    ErrorCode.NotFound,
                    $"User with ID '{request.Id}' was not found.");
            }

            var response = new GetUserByIdResponse
            {
                User = new UserDto
                {
                    Id = user.Id,
                    FullName = user.FullName,
                    FirstName = user.FirstName,
                    SecondName = user.SecondName,
                    DateOfBirth = user.DateOfBirth,
                    Email = user.Email,
                    PhoneNumber = user.PhoneNumber,
                    UserType = user.UserType,
                    CreatedDate = user.CreatedDate
                }
            };

            return Result<GetUserByIdResponse>.Success(response);
        }
    }
}

