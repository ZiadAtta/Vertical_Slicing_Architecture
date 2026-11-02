using System.ComponentModel.DataAnnotations;

namespace Vertical_Slicing_Architecture.Models
{
    public abstract class User : BaseEntity<Guid>, IValidatableObject
    {
       public string FirstName { get; set; }
       public string SecondName { get; set; }
       public DateOnly BirthDate { get; set; }

       public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
       {
           if (BirthDate == DateOnly.MinValue || BirthDate > DateOnly.FromDateTime(DateTime.UtcNow))
           {
               yield return new ValidationResult(
                   "Birth date must not be in the future.",
                   [nameof(BirthDate)]);
           }
       }
    }
}
