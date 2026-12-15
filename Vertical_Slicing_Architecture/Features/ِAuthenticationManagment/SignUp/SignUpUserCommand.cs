using MediatR;
using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseHandlers;
using Vertical_Slicing_Architecture.Domain_Repository;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Features.AuthenticationManagment.SignUp
{
    public record class SignUpUserCommand
        (string FullName, string Email, string Password, string ConfirmPassword) : IRequest<Result<SignUpUserResponse>>;

    public class SignUpUserCommandHandler : BaseRequestHandler<SignUpUserCommand, Result<SignUpUserResponse>,User,Guid>
    {
        public SignUpUserCommandHandler(BaseRequestHandlerParameter<User,Guid> paramaters ): base(paramaters)
        {
        }
        public override async Task<Result<SignUpUserResponse>> Handle(SignUpUserCommand request, CancellationToken cancellationToken)
        {
            bool isFound = await _repository.AnyAsync(u => u.Email == request.Email);

            if(isFound)
            {
                return Result<SignUpUserResponse>.Failure(Common.Enums.ErrorCode.InvalidData,"User with this email already exists.");
            }
            var user = new User
            {
                FullName = request.FullName,
                Email = request.Email,
                //Password = request.Password,
                UserType = Common.Enums.UserType.Student
            };

            await _repository.AddAsync(user);
            await _repository.SaveChangesAsync();

            var response = new SignUpUserResponse
            {
                userId = user.Id,
                RequiredEmailVerification = false
            };

            return Result<SignUpUserResponse>.Success(response);
        }
    }
}
