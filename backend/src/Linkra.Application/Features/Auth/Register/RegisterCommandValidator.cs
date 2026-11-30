using FluentValidation;

namespace Linkra.Application.Features.Auth.Register;

public class RegisterCommandValidator : AbstractValidator<RegisterCommand>
{
    public RegisterCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
        
        RuleFor(x => x.Request.Email)
            .NotEmpty().WithMessage("E-posta zorunludur.")
            .EmailAddress().WithMessage("Geçerli bir e-posta adresi girin.")
            .MaximumLength(100);

        RuleFor(x => x.Request.Password)
            .NotEmpty().WithMessage("Şifre zorunludur.")
            .MinimumLength(8).WithMessage("Şifre en az 8 karakter olmalıdır.")
            .MaximumLength(100);

        RuleFor(x => x.Request.FirstName)
            .NotEmpty().WithMessage("Ad zorunludur.")
            .MaximumLength(50);

        RuleFor(x => x.Request.LastName)
            .NotEmpty().WithMessage("Soyad zorunludur.")
            .MaximumLength(50);
    }
}