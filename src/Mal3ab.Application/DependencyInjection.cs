using FluentValidation;
using Mal3ab.Application.Common.Behaviors;
using Microsoft.Extensions.DependencyInjection;

namespace Mal3ab.Application;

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
        services.AddValidatorsFromAssembly(assembly);

        services.AddSingleton(TimeProvider.System);
        return services;
    }
}
