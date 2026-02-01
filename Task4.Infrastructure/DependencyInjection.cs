using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Task4.Application.Abstractions;
using Task4.Infrastructure.Email;
using Task4.Infrastructure.Options;
using Task4.Infrastructure.Security;

namespace Task4.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddHttpClient();

        services.Configure<JwtOptions>(configuration.GetSection("Jwt"));
        services.Configure<SmtpOptions>(configuration.GetSection("Email"));


        services.AddSingleton<IPasswordHasher, Pbkdf2PasswordHasher>();
        services.AddSingleton<IConfirmTokenService, Sha256ConfirmTokenService>();
        services.AddSingleton<ITokenService, JwtTokenService>();

        services.AddSingleton<IEmailQueue, InMemoryEmailQueue>();
        services.AddSingleton<IEmailSender, GmailApiEmailSender>();

        services.AddHostedService<EmailBackgroundService>();

        return services;
    }
}