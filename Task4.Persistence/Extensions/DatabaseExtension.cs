using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Task4.Persistence.Data;

namespace Task4.Persistence.Extensions;

public static class DatabaseExtension
{
    public static void AddApplicationDbContext(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("Db");

        services.AddDbContext<PostgreDbContext>(options =>
         options.UseNpgsql(connectionString,
         opt => opt.MigrationsAssembly(typeof(PostgreDbContext).Assembly.FullName)));

        ApplyMigrations(services.BuildServiceProvider());
    }

    private static void ApplyMigrations(IServiceProvider serviceProvider)
    {
        try
        {
            using var scope = serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<PostgreDbContext>();
            context.Database.Migrate();
        }
        catch (Exception ex)
        {
            Console.WriteLine("Migration Error: ", ex.Message);
        }
    }
}