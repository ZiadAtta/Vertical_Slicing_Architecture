using System.ComponentModel.DataAnnotations;
using Vertical_Slicing_Architecture.Common.Enums;

namespace Vertical_Slicing_Architecture.Models
{
    public class User : BaseEntity<Guid>, IValidatableObject
    {
        public string FullName { get; set; } = string.Empty;
        public string? FirstName { get; set; }
        public string? SecondName { get; set; }
        public DateOnly DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public UserType UserType { get; set; } = UserType.Player;

        public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
        {
            if (DateOfBirth == DateOnly.MinValue || DateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
            {
                yield return new ValidationResult(
                    "Date of birth must not be in the future.",
                    [nameof(DateOfBirth)]);
            }

            if (string.IsNullOrWhiteSpace(FullName))
            {
                yield return new ValidationResult(
                    "Full name is required.",
                    [nameof(FullName)]);
            }
        }
    }
}
