using Vertical_Slicing_Architecture.Common;
using Vertical_Slicing_Architecture.Common.BaseHandlers;
using Vertical_Slicing_Architecture.Common.Enums;
using Vertical_Slicing_Architecture.Common.Helper;
using Vertical_Slicing_Architecture.Features.UserManagment.DTOs;
using Vertical_Slicing_Architecture.Models;

namespace Vertical_Slicing_Architecture.Features.UserManagment.CreateOrUpdateUser
{
    public class CreateOrUpdateUserHandler : BaseRequestHandler<CreateOrUpdateUserCommand, Result<CreateOrUpdateUserResponse>, User, Guid>
    {
        private readonly ISqlDiagnosticsService _sqlDiagnosticsService;

        public CreateOrUpdateUserHandler(
            BaseRequestHandlerParameter<User, Guid> parameters,
            ISqlDiagnosticsService sqlDiagnosticsService) : base(parameters)
        {
            _sqlDiagnosticsService = sqlDiagnosticsService;
        }

        public override async Task<Result<CreateOrUpdateUserResponse>> Handle(CreateOrUpdateUserCommand request, CancellationToken cancellationToken)
        {
            var sqlDiagnostics = await _sqlDiagnosticsService.AnalyzeAsync(cancellationToken);

            bool isNewUser = !request.Id.HasValue || request.Id.Value == Guid.Empty;
            var nameParts = (request.FullName ?? string.Empty).Split(' ', StringSplitOptions.RemoveEmptyEntries);

            var userDto = new UserDto
            {
                Id = isNewUser ? Guid.NewGuid() : request.Id!.Value,
                FullName = request.FullName?.Trim() ?? string.Empty,
                FirstName = !string.IsNullOrWhiteSpace(request.FirstName)
                    ? request.FirstName.Trim()
                    : (nameParts.Length > 0 ? nameParts[0] : null),
                SecondName = !string.IsNullOrWhiteSpace(request.SecondName)
                    ? request.SecondName.Trim()
                    : (nameParts.Length > 1 ? string.Join(' ', nameParts.Skip(1)) : null),
                DateOfBirth = request.DateOfBirth,
                Email = request.Email?.Trim(),
                PhoneNumber = request.PhoneNumber?.Trim(),
                UserType = request.UserType ?? UserType.Player,
                CreatedDate = DateTime.UtcNow
            };

            var response = new CreateOrUpdateUserResponse
            {
                IsNewUser = isNewUser,
                User = userDto,
                SqlDiagnostics = sqlDiagnostics,
                DownloadSqlScriptUrl = "/Vertical_Slicing_Architecture/User/DownloadMissingSqlScript"
            };

            // If SQL Server cannot be reached directly, return user data with diagnostics and SQL scripts immediately
            if (!sqlDiagnostics.IsDatabaseConnected)
            {
                return Result<CreateOrUpdateUserResponse>.Failure(
                    response,
                    ErrorCode.DatabaseError,
                    "Remote SQL Server is currently unreachable (internal host db81510.databaseasp.net / 10.0.0.35). User data prepared and SQL diagnostics generated. Enable 'Remote access' in MonsterASP Control Panel or execute the provided SQL script directly.");
            }

            // When database is connected, persist changes
            try
            {
                if (isNewUser)
                {
                    var user = new User
                    {
                        Id = userDto.Id,
                        FullName = userDto.FullName,
                        FirstName = userDto.FirstName,
                        SecondName = userDto.SecondName,
                        DateOfBirth = userDto.DateOfBirth,
                        Email = userDto.Email,
                        PhoneNumber = userDto.PhoneNumber,
                        UserType = userDto.UserType,
                        CreatedDate = userDto.CreatedDate,
                        Deleted = false
                    };

                    await _repository.AddAsync(user);
                    await _repository.SaveChangesAsync();
                }
                else
                {
                    var user = await _repository.GetByIDAsync(request.Id!.Value);
                    if (user == null)
                    {
                        return Result<CreateOrUpdateUserResponse>.Failure(
                            ErrorCode.NotFound,
                            $"User with ID '{request.Id}' was not found.");
                    }

                    user.FullName = userDto.FullName;
                    if (!string.IsNullOrWhiteSpace(userDto.FirstName)) user.FirstName = userDto.FirstName;
                    if (!string.IsNullOrWhiteSpace(userDto.SecondName)) user.SecondName = userDto.SecondName;
                    user.DateOfBirth = userDto.DateOfBirth;
                    if (!string.IsNullOrWhiteSpace(userDto.Email)) user.Email = userDto.Email;
                    if (!string.IsNullOrWhiteSpace(userDto.PhoneNumber)) user.PhoneNumber = userDto.PhoneNumber;
                    if (request.UserType.HasValue) user.UserType = userDto.UserType;

                    _repository.Update(user);
                    await _repository.SaveChangesAsync();

                    userDto.CreatedDate = user.CreatedDate;
                }
            }
            catch (Exception ex)
            {
                return Result<CreateOrUpdateUserResponse>.Failure(
                    response,
                    ErrorCode.DatabaseError,
                    $"Database operation failed: {ex.Message}. Check SQL Diagnostics and apply missing SQL script.");
            }

            string successMessage = isNewUser
                ? "User created successfully with SQL diagnostics analysis."
                : "User updated successfully with SQL diagnostics analysis.";

            return Result<CreateOrUpdateUserResponse>.Success(response, successMessage);
        }
    }
}
