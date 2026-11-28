using MediatR;
using TeachMeWrong.Api.Cqrs;

namespace TeachMeWrong.Api.Configurations;

public static class CqrsServiceCollectionExtensions
{
    public static IServiceCollection AddTeachMeWrongCqrs(this IServiceCollection services)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(typeof(CqrsServiceCollectionExtensions).Assembly);
        });

        services.AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>));
        return services;
    }
}
