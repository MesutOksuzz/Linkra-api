using FluentValidation;

namespace Linkra.Application.Features.Workspaces.CreateWorkspace;

public class CreateWorkspaceCommandValidator : AbstractValidator<CreateWorkspaceCommand>
{
    public CreateWorkspaceCommandValidator()
    {
        RuleLevelCascadeMode = CascadeMode.Stop;

        RuleFor(x => x.Request.Name)
            .NotEmpty().WithMessage("Workspace adı zorunludur.")
            .MaximumLength(100).WithMessage("Workspace adı en fazla 100 karakter olabilir.");

        RuleFor(x => x.Request.Description)
            .MaximumLength(1500).WithMessage("Açıklama en fazla 1500 karakter olabilir.");
    }
}