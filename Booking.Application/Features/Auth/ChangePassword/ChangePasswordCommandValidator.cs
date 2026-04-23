using FluentValidation;

namespace Booking.Application.Features.Auth.ChangePassword;

public class ChangePasswordCommandValidator
    : AbstractValidator<ChangePasswordCommand>
{
    public ChangePasswordCommandValidator()
    {
        RuleFor(x => x.NewPassword)
            .MinimumLength(6);

        RuleFor(x => x.CurrentPassword)
            .NotEmpty();
    }
}