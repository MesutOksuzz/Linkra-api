using FluentValidation;
using Linkra.Application.Common.Behaviors;
using Linkra.Application.Common.Interfaces;
using Linkra.Application.Common.Services;
using Microsoft.Extensions.DependencyInjection;

namespace Linkra.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        var assembly = typeof(DependencyInjection).Assembly;

        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(assembly);
            cfg.AddOpenBehavior(typeof(ValidationBehavior<,>));
        });
        services.AddAutoMapper(assembly);
        services.AddValidatorsFromAssembly(assembly);
        services.AddScoped<IWorkspaceAccessService, WorkspaceAccessService>();
        services.AddScoped<IProjectAccessService, ProjectAccessService>();

        return services;
    }
}