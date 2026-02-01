using Microsoft.Extensions.DependencyInjection;
using Task4.Application.Core.Commands;
using Task4.Application.Options;
using Microsoft.Extensions.Configuration;

namespace Task4.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssemblyContaining<RegisterUserCommand>();
        });

        services.Configure<AppOptions>(configuration.GetSection("App"));

        return services;
    }
}