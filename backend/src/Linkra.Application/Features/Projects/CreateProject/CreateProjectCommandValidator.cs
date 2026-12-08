using System.Text.RegularExpressions;
using FluentValidation;

namespace Linkra.Application.Features.Projects.CreateProject;

public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
{
    private static readonly Regex CodePattern = new("^[A-Za-z][A-Za-z0-9]{1,9}$");

    public CreateProjectCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;
        
        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Proje adı zorunludur.")
            .MaximumLength(100).WithMessage("Proje adı en fazla 100 karakter olabilir.");
        
        RuleFor(x => x.Request.Code)
            .NotEmpty().WithMessage("Proje kodu zorunludur.")
            .Must(code => CodePattern.IsMatch(code.Trim()))
            .WithMessage("Proje kodu harfle başlamalı, sadece harf ve rakam içermeli, 2-10 karakter olmalıdır.");
        
        RuleFor(x => x.Request.Description)
            .MaximumLength(1500).WithMessage("Açıklama en fazla 1500 karakter olabilir.");
    }
}