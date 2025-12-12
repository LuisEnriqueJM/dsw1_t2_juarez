using Library.Domain.Ports.Out;
using Library.Infrastructure.Data;
using Library.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Library.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, IConfiguration configuration)
    {
        // Variables de Entorno
        var host = Environment.GetEnvironmentVariable("BD_HOST");
        var port = Environment.GetEnvironmentVariable("DB_PORT") ;
        var database = Environment.GetEnvironmentVariable("DB_NAME");
        var user = Environment.GetEnvironmentVariable("DB_USER");
        var password = Environment.GetEnvironmentVariable("DB_PASSWORD");

        // Cadena de conexion
        var connectionString = $"Server={host};Port={port};Database={database};User={user};Password={password};";
        // var connectionString = "Server=192.168.100.78;Port=3306;Database=veterinary_db;User=root;Password=mysql@2025;"; 

        // Ver en consola
        Console.WriteLine($"Connection String: {connectionString}");

        // Database
        services.AddDbContext<ApplicationDbContext>(options =>
            options.UseMySql(
                configuration.GetConnectionString("DefaultConnection"),
                new MySqlServerVersion(new Version(8, 0, 21)),
                b => b.MigrationsAssembly(typeof(ApplicationDbContext).Assembly.FullName)));

        // Repositories
        services.AddScoped<IBookRepository, BookRepository>();
        services.AddScoped<ILoanRepository, LoanRepository>();
        services.AddScoped<IBookDeactivationRepository, BookDeactivationRepository>();
        services.AddScoped<IBookLiquidationRepository, BookLiquidationRepository>();
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        return services;
    }
}