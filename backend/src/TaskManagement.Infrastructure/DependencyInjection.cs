using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TaskManagement.Application.Interfaces;
using TaskManagement.Infrastructure.Persistence;
using TaskManagement.Infrastructure.Repositories;

namespace TaskManagement.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Opsi dibaca saat DbContext dibuat (bukan saat registrasi) supaya konfigurasi
        // dari integration test / environment variable dapat mengganti provider.
        services.AddDbContext<AppDbContext>((serviceProvider, options) =>
        {
            var config = serviceProvider.GetRequiredService<IConfiguration>();
            var provider = config["Database:Provider"] ?? "PostgreSQL";

            if (provider.Equals("InMemory", StringComparison.OrdinalIgnoreCase))
            {
                var databaseName = config["Database:InMemoryName"] ?? "TaskManagementDb";
                options.UseInMemoryDatabase(databaseName);
                return;
            }

            var connectionString = config.GetConnectionString("DefaultConnection")
                ?? throw new InvalidOperationException(
                    "Connection string 'DefaultConnection' belum dikonfigurasi.");

            options.UseNpgsql(connectionString, npgsql =>
                npgsql.MigrationsAssembly(typeof(AppDbContext).Assembly.FullName));
        });

        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();

        return services;
    }
}
