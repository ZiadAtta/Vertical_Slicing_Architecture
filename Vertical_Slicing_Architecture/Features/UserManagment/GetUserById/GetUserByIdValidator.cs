using FluentValidation;

namespace Vertical_Slicing_Architecture.Features.UserManagment.GetUserById
{
    public class GetUserByIdValidator : AbstractValidator<GetUserByIdQuery>
    {
        public GetUserByIdValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("User ID is required.")
                .Must(id => id != Guid.Empty).WithMessage("User ID must be a valid non-empty GUID.");
        }
    }
}

