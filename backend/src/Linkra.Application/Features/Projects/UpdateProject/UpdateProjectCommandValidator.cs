using FluentValidation;

namespace Linkra.Application.Features.Projects.UpdateProject;

public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
{
    public UpdateProjectCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Proje adı zorunludur.")
            .MaximumLength(100).WithMessage("Proje adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Request.Code)
            .NotEmpty().WithMessage("Proje kodu zorunludur.")
            .Must(ProjectCode.IsValid).WithMessage(ProjectCode.FormatMessage);

        RuleFor(x => x.Request.Description)
            .MaximumLength(1500).WithMessage("Açıklama en fazla 1500 karakter olabilir.");
    }
}