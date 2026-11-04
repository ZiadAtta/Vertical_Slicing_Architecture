using FluentValidation;

namespace Vertical_Slicing_Architecture.Features.UserManagment.CreateOrUpdateUser
{
    public class CreateOrUpdateUserValidator : AbstractValidator<CreateOrUpdateUserCommand>
    {
        public CreateOrUpdateUserValidator()
        {
            RuleFor(x => x.FullName)
                .NotEmpty().WithMessage("Full name is required.")
                .MinimumLength(3).WithMessage("Full name must be at least 3 characters long.")
                .MaximumLength(200).WithMessage("Full name cannot exceed 200 characters.");

            RuleFor(x => x.DateOfBirth)
                .NotEmpty().WithMessage("Date of birth is required.")
                .Must(dob => dob <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Date of birth cannot be in the future.")
                .Must(dob => dob >= DateOnly.FromDateTime(DateTime.UtcNow.AddYears(-120)))
                .WithMessage("Date of birth cannot be older than 120 years.");

            When(x => !string.IsNullOrWhiteSpace(x.Email), () =>
            {
                RuleFor(x => x.Email)
                    .EmailAddress().WithMessage("Email format is invalid.")
                    .MaximumLength(150).WithMessage("Email cannot exceed 150 characters.");
            });

            When(x => !string.IsNullOrWhiteSpace(x.PhoneNumber), () =>
            {
                RuleFor(x => x.PhoneNumber)
                    .MaximumLength(50).WithMessage("Phone number cannot exceed 50 characters.")
                    .Matches(@"^\+?[0-9\s\-()]{7,25}$").WithMessage("Phone number format is invalid.");
            });

            When(x => x.UserType.HasValue, () =>
            {
                RuleFor(x => x.UserType!.Value)
                    .IsInEnum().WithMessage("Provided UserType is invalid.");
            });
        }
    }
}

