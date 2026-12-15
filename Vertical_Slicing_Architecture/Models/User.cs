using System.ComponentModel.DataAnnotations;
using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Models
{
        public class User : BaseEntity<Guid>
        {
            public string FullName { get; set; } = string.Empty;

            public DateOnly? DateOfBirth { get; set; }

            public string Email { get; set; } = string.Empty;

            public string NormalizedEmail { get; set; } = string.Empty;

            public string PasswordHash { get; set; } = string.Empty;

            public string? PhoneNumber { get; set; }

            public UserType UserType { get; set; } = UserType.Student;

            public bool IsEmailVerified { get; set; } = false;

            public bool IsActive { get; set; } = true;
        
       }
}
