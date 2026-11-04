using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Features.UserManagment.DTOs
{
    public class UserDto
    {
        public Guid Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? SecondName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public UserType UserType { get; set; }
        public DateTime CreatedDate { get; set; }
    }
}

